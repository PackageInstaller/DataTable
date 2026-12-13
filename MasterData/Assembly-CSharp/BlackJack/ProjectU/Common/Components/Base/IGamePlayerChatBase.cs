using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerChatBase
{
	bool _0024HID(ChatChannelType _1, out int _1);

	void _0024iID(ChatChannelType _1, string _1 = null, string _1 = null);

	DateTime _0024IID();

	string _0024jID();

	bool _0024JID();

	bool _0024kID();

	void _0024KID(int _1, DateTime _1, string _1 = "");

	void _0024lID();

	string _0024LID();

	void _0024mID(string _1, int _1, string _1);

	List<string> _0024MID();

	void _0024nID(string _1);
}
