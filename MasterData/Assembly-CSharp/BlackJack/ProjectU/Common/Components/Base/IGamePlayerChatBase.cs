using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerChatBase
{
	bool _0024ZOD(ChatChannelType p1, out int p2);

	void _0024apD(ChatChannelType p1, string p2 = null, string p3 = null);

	DateTime _0024ApD();

	string _0024bpD();

	bool _0024BpD();

	bool _0024cpD();

	void _0024CpD(int p1, DateTime p2, string p3 = "");

	void _0024dpD();

	string _0024DpD();

	void _0024epD(string p1, int p2, string p3);

	List<string> _0024EpD();

	void _0024fpD(string p1);
}
