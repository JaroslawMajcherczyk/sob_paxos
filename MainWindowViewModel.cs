using Paxos.Monitor.Services;
using Paxos.Shared;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace Paxos.Monitor.ViewModels;

public class MainWindowViewModel : INotifyPropertyChanged
{
    private readonly NodeClient _client = new();

    private int _nodeId = 0;
    private int _port = 5000;
    private string _statusText = "Ustaw NodeId i Port, potem kliknij 'Get status'.";
    private string _proposedValue = "A";

    public int NodeId
    {
        get => _nodeId;
        set { _nodeId = value; OnPropertyChanged(); }
    }

    public int Port
    {
        get => _port;
        set { _port = value; OnPropertyChanged(); }
    }

    public string StatusText
    {
        get => _statusText;
        set { _statusText = value; OnPropertyChanged(); }
    }

    public string ProposedValue
    {
        get => _proposedValue;
        set { _proposedValue = value; OnPropertyChanged(); }
    }

    public async Task GetStatusAsync()
    {
        try
        {
            var status = await _client.GetStatusAsync(NodeId, Port);
            if (status is null)
            {
                StatusText = "Brak odpowiedzi (node wyłączony lub crash).";
                return;
            }

            StatusText =
                $"Node {status.NodeId}, Leader={status.IsLeader}, " +
                $"Fault={status.CurrentFault}, " +
                $"HighestSlot={status.HighestSlotDecided}, " +
                $"LastValue={status.LastDecidedValue}";

            if (!string.IsNullOrWhiteSpace(status.AdditionalInfo))
            {
                StatusText += Environment.NewLine +
                              $"Internal: {status.AdditionalInfo}";
            }
        }
        catch (Exception ex)
        {
            StatusText = $"Błąd: {ex.Message}";
        }
    }


    public async Task SetFaultAsync(FaultMode mode)
    {
        try
        {
            await _client.InjectFaultAsync(NodeId, Port, mode);
            StatusText = $"Wstrzyknięto fault {mode} do node {NodeId}.";
            Debug.WriteLine(StatusText);
        }
        catch (Exception ex)
        {
            StatusText = $"Błąd przy fault: {ex.Message}";
            Debug.WriteLine(StatusText);
        }
    }

    public async Task ClearFaultAsync()
    {
        try
        {
            await _client.ClearFaultAsync(NodeId, Port);
            StatusText = $"Wyczyszczono fault na node {NodeId}.";
            Debug.WriteLine(StatusText);
        }
        catch (Exception ex)
        {
            StatusText = $"Błąd przy clear: {ex.Message}";
            Debug.WriteLine(StatusText);
        }
    }

    // 🔥 Metoda wywoływana po kliknięciu "Propose (to leader)"
    public async Task ProposeAsync()
    {
        try
        {
            if (string.IsNullOrWhiteSpace(ProposedValue))
            {
                StatusText = "Wpisz wartość do zaproponowania.";
                Debug.WriteLine(StatusText);
                return;
            }

            await _client.ProposeValueAsync(NodeId, Port, ProposedValue);
            StatusText = $"Wysłano propozycję '{ProposedValue}' do node {NodeId}.";
            Debug.WriteLine(StatusText);

            await GetStatusAsync();
          

        }
        catch (Exception ex)
        {
            StatusText = $"Błąd przy propose: {ex.Message}";
            Debug.WriteLine(StatusText);
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    private void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
