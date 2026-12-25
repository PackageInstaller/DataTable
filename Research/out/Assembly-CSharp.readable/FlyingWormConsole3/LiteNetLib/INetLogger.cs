namespace FlyingWormConsole3.LiteNetLib;

public interface INetLogger
{
	void WriteNet(NetLogLevel p1, string p2, params object[] p3);
}
