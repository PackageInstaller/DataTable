using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface ISouShenDataContainerBase
{
	SouShenGuildHallInfo _0024CbE();

	IEnumerable<SouShenCardGroupInfo> _0024dbE();

	int _0024DbE();

	int _0024ebE(int _1);

	SouShenCardGroupInfo _0024EbE(int _1);

	bool _0024fbE(List<int> _1);

	void _0024FbE(List<int> _1);

	List<int> _0024gbE();

	SouShenCardGroupInfo _0024GbE(int _1);

	void _0024hbE(int _1);

	void _0024HbE(int _1, string _1);

	void _0024ibE(bool _1, int _1, int _1, bool _1);

	void _0024IbE(int _1, int _1, int _1, bool _1, bool _1);

	void _0024jbE(int _1, int _1, int _1, int _1);

	void _0024JbE(int _1, SouShenCardGroupExportInfo _1);

	int _0024kbE(int _1, SouShenCardType _1);

	int _0024KbE(int _1, SouShenCardType _1, int _1);

	void _0024lbE(int _1, SouShenCardType _1, int _1);

	void _0024LbE(int _1);

	void _0024mbE(SouShenGuildHallMonsterRefinerInfo _1);

	void _0024MbE(DateTime _1);

	void _0024nbE(List<int> _1);

	void _0024NbE(int _1, DateTime _1, List<int> _1);

	void _0024obE(SouShenMissionNPCInfo _1);

	void _0024ObE(int _1);

	void _0024pbE(SouShenBossChallengeInfo _1);

	void _0024PbE(int _1, int _1);

	void _0024qbE(int _1);

	void _0024QbE(SouShenAchieveType _1);

	bool _0024rbE(SouShenAchieveType _1);

	void _0024RbE(SouShenAchieveType _1, int _1);

	int _0024sbE(SouShenAchieveType _1);

	void _0024SbE(int _1);

	bool _0024tbE(int _1);

	void _0024TbE(int _1);

	void _0024ubE(List<int> _1, DateTime _1);

	bool _0024UbE(int _1, out DateTime _1);

	void _0024vbE(int _1);

	void _0024VbE(int _1, DateTime? _1);

	void _0024wbE(SouShenPVPBattleReportInfo _1, int _1);

	SouShenPVPBattleReportInfo _0024WbE(ulong _1);

	SouShenCardPoolInfo _0024xbE(int _1);

	void _0024XbE(int _1, bool _1, DateTime _1);

	int _0024ybE(SouShenSelectCardPoolType _1);

	void _0024YbE(SouShenSelectCardPoolType _1, int _1);

	SouShenActiveTaskInfo _0024zbE();

	void _0024ZbE();

	void _0024aBE(DateTime _1);

	void _0024ABE(int _1);
}
