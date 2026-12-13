using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerChatBase
{
	bool _0024XND(ChatChannelType _1, out int _1);

	void _0024yND(ChatChannelType _1, string _1 = null, string _1 = null);

	DateTime _0024YND();

	string _0024zND();

	bool _0024ZND();

	bool _0024aoD();

	void _0024AoD(int _1, DateTime _1, string _1 = "");

	void _0024boD();

	string _0024BoD();

	void _0024coD(string _1, int _1, string _1);

	List<string> _0024CoD();

	void _0024doD(string _1);
}
