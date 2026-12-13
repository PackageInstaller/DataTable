using System;

namespace BlackJack.BJFramework.Runtime.PlayerContext;

public interface IPlayerContextNetworkClient
{
	bool LoginByAuthToken(string _1, int _1, string _1, string _1, string _1, string _1, int _1, int _1, string _1);

	bool LoginBySessionToken(string _1, string _1, string _1, int _1, int _1, string _1);

	bool Disconnect();

	bool SendMessage(object _1);

	void Tick();

	void Close();

	void BlockProcessMsg(bool _1);

	void RegConnectionLogEvent(Action<string> _1);
}
