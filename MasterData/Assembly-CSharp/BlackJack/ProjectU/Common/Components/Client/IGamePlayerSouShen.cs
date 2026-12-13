using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerSouShen : IGamePlayerSouShenBase
{
	SouShenCharacterMonsterRefinerCard _0024ibD(int _1);

	SouShenCharacterCard _0024IbD(int _1);

	SouShenMonsterCard _0024jbD(int _1);

	SouShenSpellCard _0024JbD(int _1);

	int _0024kbD(int _1);

	IStaticActor _0024hbD(int _1);

	IStaticActor _0024HbD(int _1);

	IStaticActor _0024mbD(int _1);

	IStaticActor _0024MbD(int _1);

	IStaticActor _0024nbD(int _1);

	bool _0024KbD(int _1, out SouShenCharacterMonsterRefinerCard _1, out List<SouShenCharacterCard> _1, out List<SouShenMonsterCard> _1, out List<SouShenSpellCard> _1);

	SouShenCharacterCard _0024lbD(int _1, int _1);

	IStaticActor _0024LbD(int _1, int _1);

	SouShenCharacterMonsterRefinerCard _0024NbD(int _1);

	SouShenMonsterCard _0024obD(int _1, int _1);

	SouShenSpellCard _0024ObD(int _1, int _1);

	IEnumerable<SouShenCharacterMonsterRefinerCard> _0024pbD();

	IEnumerable<int> _0024PbD();

	IEnumerable<SouShenCharacterCard> _0024qbD();

	IEnumerable<int> _0024QbD();

	IEnumerable<SouShenMonsterCard> _0024rbD();

	IEnumerable<int> _0024RbD();

	IEnumerable<SouShenSpellCard> _0024sbD();

	IEnumerable<int> _0024SbD();

	void _0024tbD(SouShenCardGroupInfo _1);

	void _0024TbD(int _1, int _1, List<int> _1, List<int> _1);

	void _0024ubD(bool _1, int _1, int _1, bool _1);

	void _0024UbD(int _1, string _1);

	void _0024vbD(int _1, List<int> _1);

	void _0024wbD(List<int> _1);

	void _0024WbD(int _1, int _1, int _1, bool _1, bool _1);

	void _0024xbD(int _1);

	void _0024XbD(int _1, List<int> _1);

	void _0024ybD(List<int> _1, List<BagItem> _1);

	void _0024YbD(int _1, SouShenCardGroupExportInfo _1);

	void _0024zbD(List<int> _1, DateTime _1);

	IEnumerable<SouShenMissionNPCInfo> _0024ZbD();

	void _0024aBD(int _1);

	IEnumerable<SouShenBossChallengeInfo> _0024ABD();

	void _0024CBD(bool _1, int _1, int _1, int _1);

	void _0024dBD(BattleRecord _1, SouShenBattleResultInfo _1);

	IEnumerable<SouShenCardGroupInfo> _0024bBD();

	void _0024BBD(int _1);

	int _0024cBD();

	void _0024CbD(SouShenAchieveType _1);

	void _0024dbD(int _1);

	bool _0024DbD(int _1);

	bool _0024ebD(int _1);

	bool _0024EbD(int _1, SouShenExploreEventUnlockCondition _1);

	bool _0024fbD(int _1, out DateTime _1);

	void _0024FbD(int _1, List<BagItem> _1);

	bool _0024gbD(int _1, out SouShenExploreClientData _1);

	void _0024DBD(List<BagItem> _1);

	void _0024eBD(SouShenPVPBattleReportInfo _1);

	IEnumerable<SouShenPVPBattleReportInfo> _0024EBD();

	void _0024fBD(SouShenCardPoolInfo _1, int _1, List<int> _1, List<int> _1, int _1);

	void _0024FBD(int _1);

	void _0024gBD(int _1);

	IEnumerable<ConfigDataSouShenSelectCardPoolInfo> _0024GBD();

	bool _0024hBD();

	int _0024HBD();

	int _0024iBD();
}
