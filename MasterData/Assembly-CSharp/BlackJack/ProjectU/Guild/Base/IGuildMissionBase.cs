using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Guild.Base;

public interface IGuildMissionBase
{
	List<ILBGuildProcessingMissionBase> _0024PBC();

	bool _0024qBC(string _1, int _1, bool _1, out int _1);

	void _0024QBC(int _1, string _1);

	bool _0024rBC(int _1, DateTime _1, int _1, int _1, out int _1, out ILBGuildProcessingMissionBase _1);

	bool _0024RBC(int _1, out int _1);
}
