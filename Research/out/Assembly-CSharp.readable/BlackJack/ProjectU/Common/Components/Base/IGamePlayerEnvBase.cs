using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerEnvBase
{
	void _0024BXD(IGameEventPipeListener p1);

	void _0024cXD(IGameEventPipeListener p1);

	void _0024CXD(GameEvent p1);

	int _0024wjD();

	DateTime _0024PUd();

	string _0024qkD();

	int _0024yxD(int p1);

	int _0024YxD(Predicate<IStaticActor> p1 = null);

	IStaticActor _0024snD(int p1);

	IEnumerable<IStaticActor> _0024SnD();

	int _0024zxD(int p1, int p2);

	int _0024ZxD(int p1);

	bool _0024END(int p1);

	bool _0024fND(int p1);

	int _0024FyD(int p1);

	int _0024gyD(int p1);

	long _0024oQD(StatisticalDataType p1);

	long _0024OQD(StatisticalDataType p1, int p2);

	long _0024rQD(int p1, CharStatisticalDataType p2);

	long _0024RQD(int p1, CharStatisticalDataType p2, int p3);

	int _0024cGD();

	int _0024SyD(PrestigeLevel p1);

	PrestigeLevel _0024KyD(DistrictType p1);

	bool _0024tyD(int p1);

	bool _0024uyD(int p1);

	bool _0024UyD(int p1, out int p2);

	bool _0024vyD(int p1, int p2);

	int _0024VyD(Rarity p1, int p2);

	IEnumerable<BagItem> _0024wyD(Predicate<BagItem> p1);

	int _0024WyD(int p1);

	long _0024lHe(int p1);

	bool _0024NYD(SecretsCopyType p1, int p2);

	bool _0024AzD(SecretsCopyType p1, int p2);

	int _0024oYD();

	bool _0024yKd(int p1);

	int _0024tHD();

	int _0024SXD(int p1);

	bool _0024sXD(int p1);

	bool _0024TXD(int p1);

	bool _0024szD();

	bool _0024fXD(int p1, int p2 = 0);

	bool _0024CAe(int p1);

	bool _0024DAe(OperationalActivityType p1);

	bool _0024eAe(int p1);

	ILBOperationalActivityBase _0024YZD(OperationalActivityType p1);

	bool _0024EAe();

	bool _0024aXD(JiuruTowerType p1, int p2);

	int _0024AXD(JiuruTowerType p1);

	int _0024QAe();

	PeakArenaPlayerInfo _0024CGD();

	int _0024ebe(int p1);

	IEnumerable<HomeTravelCharacterInfo> _0024QCe();

	int _0024dvD();

	IEnumerable<WayPointChapterInfo> _0024xyD(Predicate<WayPointChapterInfo> p1);

	int _0024XyD(int p1);

	int _0024yyD();

	int _0024YyD();

	IEnumerable<IStaticActor> _0024zyD(Predicate<IStaticActor> p1);

	int _0024ZyD();

	int _0024lYD(int p1);

	int _0024LYD();

	int _0024mYD();

	int _0024MYD(int p1, int p2);

	int _0024nYD(MissionType p1);

	bool _0024fhe(int p1, int p2);

	bool _0024ihe(int p1, int p2);

	bool _0024Ihe(int p1);

	int _0024see(Predicate<SBSectOrganInfo> p1);

	int _0024LHe(Predicate<SBSectHuanShouCrystalItemInfo> p1);

	int _0024mHe();

	int _0024Tee(int p1, Predicate<SBSectDefenceOrganInfo> p2);

	int _0024uee();

	int _0024Uee();

	bool _0024YFe(int p1);

	IEnumerable<SouShenCardGroupInfo> _0024zFe();

	int _0024ZFe();

	int _0024UTD(int p1);

	int _0024Sfe();

	int _0024tfe();

	int _0024Tfe();

	int _0024ufe();

	IEnumerable<FengShenTrainingPropertyType> _0024PuD(int p1);

	IEnumerable<int> _0024quD(int p1);

	int _0024Yde(int p1);

	int _0024zde(int p1);

	int _0024Zde(int p1, int p2, int p3);

	bool _0024aDe(int p1, int p2, int p3, int p4);

	bool _0024bDe(int p1, int p2);

	int _0024ADe(int p1, int p2);

	int _0024Kge(int p1, int p2, int p3);

	int _0024lge(int p1);

	int _0024BDe(int p1, bool p2);

	bool _0024aFe(int p1, int p2);
}
