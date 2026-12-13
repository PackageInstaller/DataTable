using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerSouShen : IGamePlayerSouShenBase
{
	SouShenCharacterMonsterRefinerCard _0024ywd(int _1);

	SouShenCharacterCard _0024Ywd(int _1);

	SouShenMonsterCard _0024zwd(int _1);

	SouShenSpellCard _0024Zwd(int _1);

	int _0024aWd(int _1);

	IStaticActor _0024xwd(int _1);

	IStaticActor _0024Xwd(int _1);

	IStaticActor _0024cWd(int _1);

	IStaticActor _0024CWd(int _1);

	IStaticActor _0024dWd(int _1);

	bool _0024AWd(int _1, out SouShenCharacterMonsterRefinerCard _1, out List<SouShenCharacterCard> _1, out List<SouShenMonsterCard> _1, out List<SouShenSpellCard> _1);

	SouShenCharacterCard _0024bWd(int _1, int _1);

	IStaticActor _0024BWd(int _1, int _1);

	SouShenCharacterMonsterRefinerCard _0024DWd(int _1);

	SouShenMonsterCard _0024eWd(int _1, int _1);

	SouShenSpellCard _0024EWd(int _1, int _1);

	IEnumerable<SouShenCharacterMonsterRefinerCard> _0024fWd();

	IEnumerable<int> _0024FWd();

	IEnumerable<SouShenCharacterCard> _0024gWd();

	IEnumerable<int> _0024GWd();

	IEnumerable<SouShenMonsterCard> _0024hWd();

	IEnumerable<int> _0024HWd();

	IEnumerable<SouShenSpellCard> _0024iWd();

	IEnumerable<int> _0024IWd();

	void _0024jWd(SouShenCardGroupInfo _1);

	void _0024JWd(int _1, int _1, List<int> _1, List<int> _1);

	void _0024kWd(bool _1, int _1, int _1, bool _1);

	void _0024KWd(int _1, string _1);

	void _0024lWd(int _1, List<int> _1);

	void _0024mWd(List<int> _1);

	void _0024MWd(int _1, int _1, int _1, bool _1, bool _1);

	void _0024nWd(int _1);

	void _0024NWd(int _1, List<int> _1);

	void _0024oWd(List<int> _1, List<BagItem> _1);

	void _0024OWd(int _1, SouShenCardGroupExportInfo _1);

	void _0024pWd(List<int> _1, DateTime _1);

	IEnumerable<SouShenMissionNPCInfo> _0024PWd();

	void _0024qWd(int _1);

	IEnumerable<SouShenBossChallengeInfo> _0024QWd();

	void _0024SWd(bool _1, int _1, int _1, int _1);

	void _0024tWd(BattleRecord _1, SouShenBattleResultInfo _1);

	IEnumerable<SouShenCardGroupInfo> _0024rWd();

	void _0024RWd(int _1);

	int _0024sWd();

	void _0024Swd(SouShenAchieveType _1);

	void _0024twd(int _1);

	bool _0024Twd(int _1);

	bool _0024uwd(int _1);

	bool _0024Uwd(int _1, SouShenExploreEventUnlockCondition _1);

	bool _0024vwd(int _1, out DateTime _1);

	void _0024Vwd(int _1, List<BagItem> _1);

	bool _0024wwd(int _1, out SouShenExploreClientData _1);

	void _0024TWd(List<BagItem> _1);

	void _0024uWd(SouShenPVPBattleReportInfo _1);

	IEnumerable<SouShenPVPBattleReportInfo> _0024UWd();

	void _0024vWd(SouShenCardPoolInfo _1, int _1, List<int> _1, List<int> _1, int _1);

	void _0024VWd(int _1);

	void _0024wWd(int _1);

	IEnumerable<ConfigDataSouShenSelectCardPoolInfo> _0024WWd();

	bool _0024xWd();

	int _0024XWd();

	int _0024yWd();
}
