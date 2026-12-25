using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerSouShenBase
{
	bool _0024AFe(out int p1);

	bool _0024bFe(out int p1);

	bool _0024BFe(out int p1);

	bool _0024cFe(out int p1);

	bool _0024CFe(out int p1);

	SouShenTimeInfo _0024dFe();

	SouShenGuildHallInfo _0024DFe();

	SouShenGuildHallMonsterRefinerInfo _0024eFe(int p1);

	IEnumerable<SouShenGuildHallMonsterRefinerInfo> _0024EFe();

	bool _0024fFe(out int p1);

	bool _0024FFe(int p1, int p2, out int p3);

	bool _0024gFe(bool p1, int p2, int p3, bool p4, out int p5);

	bool _0024GFe(int p1, string p2, out int p3);

	bool _0024hFe(int p1, out int p2);

	bool _0024HFe(List<int> p1, out int p2);

	bool _0024iFe(int p1, int p2, int p3, bool p4, bool p5, out int p6);

	SouShenCardGroupInfo _0024IFe(int p1);

	IEnumerable<SouShenCardGroupInfo> _0024jFe();

	int _0024JFe(SouShenDayPeriod p1);

	bool _0024kFe(int p1, out int p2);

	int _0024KFe();

	bool _0024lFe(int p1, out int p2);

	bool _0024LFe(List<int> p1, out int p2);

	bool _0024mFe(int p1, out int p2);

	bool _0024MFe(SouShenCardGroupExportInfo p1, out SouShenCardGroupExportInfo p2, out bool p3);

	bool _0024nFe(int p1, SouShenCardGroupExportInfo p2, out int p3);

	bool _0024NFe(int p1, out int p2);

	SouShenFengYaoLuInfo _0024oFe(int p1);

	IEnumerable<SouShenFengYaoLuInfo> _0024OFe();

	int _0024UFe();

	void _0024uFe(SouShenCardGroupInfo p1);

	bool _0024pFe(bool p1, int p2, int p3, out int p4);

	bool _0024PFe(BattleRecord p1, out int p2);

	void _0024qFe(int p1);

	bool _0024QFe(SouShenAchieveType p1, out int p2);

	int _0024rFe(SouShenAchieveType p1);

	bool _0024RFe(SouShenAchieveType p1);

	bool _0024sFe(int p1, out int p2);

	bool _0024vFe(int p1);

	bool _0024VFe(int p1, out int p2);

	bool _0024wFe(int p1, out BattleType p2, out int p3, out int p4, out int p5);

	bool _0024SFe(out int p1);

	bool _0024tFe(out int p1);

	bool _0024TFe(ulong p1, out int p2);

	bool _0024WFe(int p1, int p2, out int p3);

	bool _0024xFe(int p1, out int p2);

	bool _0024XFe(int p1, out int p2);

	bool _0024yFe(out int p1);
}
