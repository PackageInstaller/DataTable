using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerEnvBase
{
	void _0024ZwD(IGameEventPipeListener _1);

	void _0024aWD(IGameEventPipeListener _1);

	void _0024AWD(GameEvent _1);

	int _0024uiD();

	DateTime _0024NTd();

	string _0024ojD();

	int _0024wwD(int _1);

	int _0024WwD(Predicate<IStaticActor> _1 = null);

	IStaticActor _0024qmD(int _1);

	IEnumerable<IStaticActor> _0024QmD();

	int _0024xwD(int _1, int _1);

	int _0024XwD(int _1);

	bool _0024CMD(int _1);

	bool _0024dMD(int _1);

	int _0024DxD(int _1);

	int _0024exD(int _1);

	long _0024mPD(StatisticalDataType _1);

	long _0024MPD(StatisticalDataType _1, int _1);

	long _0024pPD(int _1, CharStatisticalDataType _1);

	long _0024PPD(int _1, CharStatisticalDataType _1, int _1);

	int _0024aFD();

	int _0024QxD(PrestigeLevel _1);

	PrestigeLevel _0024IxD(DistrictType _1);

	bool _0024rxD(int _1);

	bool _0024sxD(int _1);

	bool _0024SxD(int _1, out int _1);

	bool _0024txD(int _1, int _1);

	int _0024TxD(Rarity _1, int _1);

	IEnumerable<BagItem> _0024uxD(Predicate<BagItem> _1);

	int _0024UxD(int _1);

	long _0024AGe(int _1);

	bool _0024LXD(SecretsCopyType _1, int _1);

	bool _0024YXD(SecretsCopyType _1, int _1);

	int _0024mXD();

	bool _0024wJd(int _1);

	int _0024rGD();

	int _0024QWD(int _1);

	bool _0024qWD(int _1);

	bool _0024RWD(int _1);

	bool _0024qyD();

	bool _0024dWD(int _1, int _1 = 0);

	bool _0024AZD(int _1);

	bool _0024BZD(OperationalActivityType _1);

	bool _0024cZD(int _1);

	ILBOperationalActivityBase _0024WYD(OperationalActivityType _1);

	bool _0024CZD();

	bool _0024ywD(JiuruTowerType _1, int _1);

	int _0024YwD(JiuruTowerType _1);

	int _0024OZD();

	PeakArenaPlayerInfo _0024AFD();

	int _0024cae(int _1);

	IEnumerable<HomeTravelCharacterInfo> _0024OBe();

	int _0024buD();

	IEnumerable<WayPointChapterInfo> _0024vxD(Predicate<WayPointChapterInfo> _1);

	int _0024VxD(int _1);

	int _0024wxD();

	int _0024WxD();

	IEnumerable<IStaticActor> _0024xxD(Predicate<IStaticActor> _1);

	int _0024XxD();

	int _0024jXD(int _1);

	int _0024JXD();

	int _0024kXD();

	int _0024KXD(int _1, int _1);

	int _0024lXD(MissionType _1);

	bool _0024UFe(int _1, int _1);

	bool _0024XFe(int _1, int _1);

	bool _0024yFe(int _1);

	int _0024Jde(Predicate<SBSectOrganInfo> _1);

	int _0024bGe(Predicate<SBSectHuanShouCrystalItemInfo> _1);

	int _0024BGe();

	int _0024lde(int _1, Predicate<SBSectDefenceOrganInfo> _1);

	int _0024Lde();

	int _0024mde();

	bool _0024qEe(int _1);

	IEnumerable<SouShenCardGroupInfo> _0024QEe();

	int _0024rEe();

	int _0024SSD(int _1);

	int _0024kee();

	int _0024Kee();

	int _0024lee();

	int _0024Lee();

	IEnumerable<FengShenTrainingPropertyType> _0024NtD(int _1);

	IEnumerable<int> _0024otD(int _1);

	int _0024Wce(int _1);

	int _0024xce(int _1);

	int _0024Xce(int _1, int _1, int _1);

	bool _0024yce(int _1, int _1, int _1, int _1);

	bool _0024zce(int _1, int _1);

	int _0024Yce(int _1, int _1);

	int _0024cfe(int _1, int _1, int _1);

	int _0024Cfe(int _1);

	int _0024Zce(int _1, bool _1);

	bool _0024Ree(int _1, int _1);
}
