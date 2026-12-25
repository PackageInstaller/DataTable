using System;

namespace BlackJack.BJFramework.Runtime.PlayerContext;

public interface IPlayerContextNetworkClient
{
	bool LoginByAuthToken(string p1, int p2, string p3, string p4, string p5, string p6, int p7, int p8, string p9);

	bool LoginBySessionToken(string p1, string p2, string p3, int p4, int p5, string p6);

	bool Disconnect();

	bool SendMessage(object p1);

	void Tick();

	void Close();

	void BlockProcessMsg(bool p1);

	void RegConnectionLogEvent(Action<string> p1);
}
