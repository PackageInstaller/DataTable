using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IPeakArenaDataContainerBase
{
	byte NextPVPLobbyBattleReportIndex { get; set; }

	byte NextBattleReportIndex { get; set; }

	GSPVPLobbyInfo _0024efE();

	void _0024EfE(int p1, List<int> p2, List<int> p3);

	void _0024ffE(int p1);

	int _0024FfE();

	List<PVPLobbyBattleReportInfo> _0024gfE();

	int _0024GfE();

	void _0024hfE(int p1, PVPLobbyBattleReportInfo p2);

	void _0024HfE(PVPLobbyBattleReportInfo p1);

	void _0024ifE(ulong p1);

	void _0024IfE(PeakArenaPlayerInfo p1);

	PeakArenaPlayerInfo _0024jfE();

	void _0024JfE(PeakArenaSeasonInfo p1);

	PeakArenaSeasonInfo _0024kfE();

	IEnumerable<PeakArenaInfo> _0024KfE();

	PeakArenaInfo _0024lfE(int p1);

	bool _0024LfE(int p1);

	void _0024mfE(PeakArenaInfo p1);

	void _0024MfE(int p1);

	int _0024nfE();

	void _0024NfE(int p1);

	void _0024ofE(int p1, int p2);

	void _0024OfE(DateTime p1);

	void _0024pfE();

	void _0024PfE();

	void _0024qfE(DateTime p1);

	PeakArenaBattleReportInfo _0024QfE(ulong p1);

	int _0024rfE();

	void _0024RfE();

	void _0024sfE(int p1, PeakArenaBattleReportInfo p2);

	void _0024SfE(PeakArenaBattleReportInfo p1);

	void _0024tfE(ulong p1);

	int _0024TfE();

	void _0024ufE(int p1);

	List<PeakArenaBattleReportInfo> _0024UfE();

	void _0024vfE();

	void _0024VfE(List<int> p1, List<int> p2, List<int> p3, List<int> p4);

	void _0024wfE(List<int> p1, List<int> p2);

	void _0024WfE(List<int> p1);

	bool _0024xfE(int p1);

	bool _0024XfE(int p1);

	bool _0024yfE(int p1);

	bool _0024YfE(int p1);

	void _0024zfE(List<int> p1, List<int> p2);

	void _0024ZfE(List<PeakArenaSelectedPublicBoxCharacterInfo> p1);

	void _0024aFE(int p1, List<int> p2, List<int> p3);

	void _0024AFE(int p1, List<int> p2, List<int> p3);

	PeakArenaPublicBoxCharacterCustomInfo _0024bFE(int p1);

	void _0024BFE(int p1, int p2);

	void _0024cFE(int p1, int p2, string p3, int p4);

	void _0024CFE(int p1);

	void _0024dFE(int p1);

	void _0024DFE(int p1);

	int _0024eFE();

	void _0024EFE(int p1);

	int _0024fFE();

	void _0024FFE(int p1);

	void _0024gFE();

	void _0024GFE();

	void _0024hFE();

	void _0024HFE();

	void _0024iFE(List<int> p1);

	void _0024IFE(int p1, int p2, PeakArenaCharCategoryType p3, bool p4, Dictionary<PeakArenaBattleCharStatisticType, int> p5, bool p6);

	void _0024jFE(int p1, int p2, int p3, bool p4);

	int _0024JFE(int p1, int p2, int p3, int p4);

	bool _0024kFE(int p1);

	PeakArenaPlayerSeasonInfo _0024KFE(int p1);

	void _0024lFE(int p1, PeakArenaInfo p2);

	IEnumerable<PeakArenaPlayerSeasonInfo> _0024LFE();

	IEnumerable<PeakArenaCharacterTotalInfo> _0024mFE();

	PeakArenaCharacterTotalInfo _0024MFE(int p1);

	PeakArenaAchieveInfo _0024nFE();

	void _0024NFE(int p1, int p2);

	void _0024oFE(int p1);

	void _0024OFE(List<int> p1);

	void _0024pFE(int p1, int p2);

	void _0024PFE(int p1);
}
