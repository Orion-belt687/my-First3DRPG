// 伪代码，建议用 .NET 6+ 控制台项目
using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Collections.Generic;
using System.Threading;

class PlayerInfo
{
    public string Nickname;
    public float X, Y, Z;
    public string Color;
    public TcpClient Client;
}

class Server
{
    static List<PlayerInfo> players = new List<PlayerInfo>();
    static TcpListener listener;

    static void Main()
    {
        listener = new TcpListener(IPAddress.Any, 8888);
        listener.Start();
        Console.WriteLine("Server started...");
        while (true)
        {
            var client = listener.AcceptTcpClient();
            new Thread(() => HandleClient(client)).Start();
        }
    }

    static void HandleClient(TcpClient client)
    {
        // 1. 接收昵称
        // 2. 创建PlayerInfo，分配随机颜色和初始位置
        // 3. 广播新玩家加入
        // 4. 循环接收移动指令，广播位置
        // 5. 断开时移除并广播
    }
}
