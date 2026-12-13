using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerEnvBase
{
	void _0024irD(IGameEventPipeListener _1);

	void _0024IrD(IGameEventPipeListener _1);

	void _0024jrD(GameEvent _1);

	int _0024VdD();

	DateTime _0024Jpd();

	string _0024PeD();

	int _0024ErD(int _1);

	int _0024frD(Predicate<IStaticActor> _1 = null);

	IStaticActor _0024ahD(int _1);

	IEnumerable<IStaticActor> _0024AhD();

	int _0024FrD(int _1, int _1);

	int _0024grD(int _1);

	bool _0024MhD(int _1);

	bool _0024nhD(int _1);

	int _0024mRD(int _1);

	int _0024MRD(int _1);

	long _0024wkD(StatisticalDataType _1);

	long _0024WkD(StatisticalDataType _1, int _1);

	long _0024zkD(int _1, CharStatisticalDataType _1);

	long _0024ZkD(int _1, CharStatisticalDataType _1, int _1);

	int _0024BAD();

	int _0024zRD(PrestigeLevel _1);

	PrestigeLevel _0024rRD(DistrictType _1);

	bool _0024ZRD(int _1);

	bool _0024AsD(int _1);

	bool _0024bsD(int _1, out int _1);

	bool _0024BsD(int _1, int _1);

	int _0024csD(Rarity _1, int _1);

	IEnumerable<BagItem> _0024CsD(Predicate<BagItem> _1);

	int _0024dsD(int _1);

	long _0024dAe(int _1);

	bool _0024usD(SecretsCopyType _1, int _1);

	bool _0024hSD(SecretsCopyType _1, int _1);

	int _0024UsD();

	bool _0024ufd(int _1);

	int _0024SBD();

	int _0024zrD(int _1);

	bool _0024YrD(int _1);

	bool _0024aRD(int _1);

	bool _0024YSD();

	bool _0024LrD(int _1, int _1 = 0);

	bool _0024juD(int _1);

	bool _0024kuD(OperationalActivityType _1);

	bool _0024KuD(int _1);

	ILBOperationalActivityBase _0024fTD(OperationalActivityType _1);

	bool _0024luD();

	bool _0024GrD(JiuruTowerType _1, int _1);

	int _0024hrD(JiuruTowerType _1);

	int _0024xuD();

	PeakArenaPlayerInfo _0024cAD();

	int _0024KUD(int _1);

	IEnumerable<HomeTravelCharacterInfo> _0024xwD();

	int _0024lOD();

	IEnumerable<WayPointChapterInfo> _0024DsD(Predicate<WayPointChapterInfo> _1);

	int _0024esD(int _1);

	int _0024EsD();

	int _0024fsD();

	IEnumerable<IStaticActor> _0024FsD(Predicate<IStaticActor> _1);

	int _0024gsD();

	int _0024RsD(int _1);

	int _0024ssD();

	int _0024SsD();

	int _0024tsD(int _1, int _1);

	int _0024TsD(MissionType _1);

	bool _0024XZD(int _1, int _1);

	bool _0024Aae(int _1, int _1);

	bool _0024bae(int _1);

	int _0024LXD(Predicate<SBSectOrganInfo> _1);

	int _0024DAe(Predicate<SBSectHuanShouCrystalItemInfo> _1);

	int _0024eAe();

	int _0024nXD(int _1, Predicate<SBSectDefenceOrganInfo> _1);

	int _0024NXD();

	int _0024oXD();

	bool _0024szD(int _1);

	IEnumerable<SouShenCardGroupInfo> _0024SzD();

	int _0024tzD();

	int _0024CND(int _1);

	int _0024mYD();

	int _0024MYD();

	int _0024nYD();

	int _0024NYD();

	IEnumerable<FengShenTrainingPropertyType> _0024XND(int _1);

	IEnumerable<int> _0024yND(int _1);

	int _0024fxD(int _1);

	int _0024FxD(int _1);

	int _0024gxD(int _1, int _1, int _1);

	bool _0024GxD(int _1, int _1, int _1, int _1);

	bool _0024HxD(int _1, int _1);

	int _0024hxD(int _1, int _1);

	int _0024eZD(int _1, int _1, int _1);

	int _0024EZD(int _1);

	int _0024ixD(int _1, bool _1);

	bool _0024TYD(int _1, int _1);
}
