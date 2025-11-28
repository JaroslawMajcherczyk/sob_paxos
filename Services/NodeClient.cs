using Paxos.Shared;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Paxos.Monitor.Services;

public class NodeClient
{
    public async Task<NodeStatusDto?> GetStatusAsync(int targetNodeId, int port)
    {
        using var client = new TcpClient();
        await client.ConnectAsync("127.0.0.1", port);

        using var stream = client.GetStream();
        using var reader = new StreamReader(stream, Encoding.UTF8);
        using var writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true };

        var msg = new PaxosMessage
        {
            Type = MessageType.AdminGetStatus,
            FromNodeId = -1,
            ToNodeId = targetNodeId
        };

        var json = JsonSerializer.Serialize(msg);
        await writer.WriteLineAsync(json);

        var line = await reader.ReadLineAsync();
        if (line is null)
            return null;

        var response = JsonSerializer.Deserialize<PaxosMessage>(line);
        return response?.Status;
    }

    public async Task InjectFaultAsync(int targetNodeId, int port, FaultMode mode)
    {
        using var client = new TcpClient();
        await client.ConnectAsync("127.0.0.1", port);

        using var stream = client.GetStream();
        using var writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true };

        var msg = new PaxosMessage
        {
            Type = MessageType.AdminInjectFault,
            FromNodeId = -1,
            ToNodeId = targetNodeId,
            FaultToSet = mode
        };

        var json = JsonSerializer.Serialize(msg);
        await writer.WriteLineAsync(json);
    }

    public async Task ClearFaultAsync(int targetNodeId, int port)
    {
        using var client = new TcpClient();
        await client.ConnectAsync("127.0.0.1", port);

        using var stream = client.GetStream();
        using var writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true };

        var msg = new PaxosMessage
        {
            Type = MessageType.AdminClearFault,
            FromNodeId = -1,
            ToNodeId = targetNodeId
        };

        var json = JsonSerializer.Serialize(msg);
        await writer.WriteLineAsync(json);
    }

    // 🔥 PROPOSE VALUE GUI → NODE
    public async Task ProposeValueAsync(int targetNodeId, int port, string value)
    {
        using var client = new TcpClient();
        await client.ConnectAsync("127.0.0.1", port);

        using var stream = client.GetStream();
        using var writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true };

        var msg = new PaxosMessage
        {
            Type = MessageType.ClientProposeValue,   // ✅ to
            FromNodeId = -1,
            ToNodeId = targetNodeId,
            Slot = 0,
            Value = value
        };

        var json = JsonSerializer.Serialize(msg);
        await writer.WriteLineAsync(json);
    }

}
