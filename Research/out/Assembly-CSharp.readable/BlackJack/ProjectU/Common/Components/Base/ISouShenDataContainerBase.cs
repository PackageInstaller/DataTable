using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface ISouShenDataContainerBase
{
	SouShenGuildHallInfo _0024BjE();

	IEnumerable<SouShenCardGroupInfo> _0024cjE();

	int _0024CjE();

	int _0024djE(int p1);

	SouShenCardGroupInfo _0024DjE(int p1);

	bool _0024ejE(List<int> p1);

	void _0024EjE(List<int> p1);

	List<int> _0024fjE();

	SouShenCardGroupInfo _0024FjE(int p1);

	void _0024gjE(int p1);

	void _0024GjE(int p1, string p2);

	void _0024hjE(bool p1, int p2, int p3, bool p4);

	void _0024HjE(int p1, int p2, int p3, bool p4, bool p5);

	void _0024ijE(int p1, int p2, int p3, int p4);

	void _0024IjE(int p1, SouShenCardGroupExportInfo p2);

	int _0024jjE(int p1, SouShenCardType p2);

	int _0024JjE(int p1, SouShenCardType p2, int p3);

	void _0024kjE(int p1, SouShenCardType p2, int p3);

	void _0024KjE(int p1);

	void _0024ljE(SouShenGuildHallMonsterRefinerInfo p1);

	void _0024LjE(DateTime p1);

	void _0024mjE(List<int> p1);

	void _0024MjE(int p1, DateTime p2, List<int> p3);

	void _0024njE(SouShenMissionNPCInfo p1);

	void _0024NjE(int p1);

	void _0024ojE(SouShenBossChallengeInfo p1);

	void _0024OjE(int p1, int p2);

	void _0024pjE(int p1);

	void _0024PjE(SouShenAchieveType p1);

	bool _0024qjE(SouShenAchieveType p1);

	void _0024QjE(SouShenAchieveType p1, int p2);

	int _0024rjE(SouShenAchieveType p1);

	void _0024RjE(int p1);

	bool _0024sjE(int p1);

	void _0024SjE(int p1);

	void _0024tjE(List<int> p1, DateTime p2);

	bool _0024TjE(int p1, out DateTime p2);

	void _0024ujE(int p1);

	void _0024UjE(int p1, DateTime? p2);

	void _0024vjE(SouShenPVPBattleReportInfo p1, int p2);

	SouShenPVPBattleReportInfo _0024VjE(ulong p1);

	SouShenCardPoolInfo _0024wjE(int p1);

	void _0024WjE(int p1, bool p2, DateTime p3);

	int _0024xjE(SouShenSelectCardPoolType p1);

	void _0024XjE(SouShenSelectCardPoolType p1, int p2);

	SouShenActiveTaskInfo _0024yjE();

	void _0024YjE();

	void _0024zjE(DateTime p1);

	void _0024ZjE(int p1);
}
