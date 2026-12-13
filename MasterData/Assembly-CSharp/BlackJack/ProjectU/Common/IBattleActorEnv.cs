using System;
using System.Collections;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.PathFinding;
using FixMath.NET;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public interface IBattleActorEnv : IProcessQueue, IGridEnv<BattleGrid>
{
	void _0024REd(Action _1);

	bool _0024uDd();

	void _0024UDd(int _1, FightCmd _1);

	int _0024sEd();

	Dijkstra _0024SEd();

	BattleGrid _0024tEd(Grid2D _1);

	IEnumerable<BattleGrid> _0024Hdd(Grid2D _1, int _1);

	BattleGrid[,] _0024idd();

	void _0024TEd(Action<BattleGrid> _1);

	IEnumerable<BattleGrid> _0024Idd(int _1);

	bool _0024jdd();

	List<BattleGrid> _0024Jdd();

	BattleFogVisualFieldRuleType _0024kdd();

	bool _0024Kdd(int _1);

	void _0024uEd(IBattleMapChangeObserver _1);

	void _0024UEd(IBattleMapChangeObserver _1);

	void _0024vEd(BattleActorBase _1, BattleGrid _1);

	bool _0024VEd();

	void _0024wEd(bool _1);

	void _0024WEd(BattleGrid _1, BattleActorChar _1, bool _1);

	void _0024xEd();

	void _0024XEd(BattleActorBase _1, bool _1);

	void _0024yEd(BattleActorBase _1);

	void _0024YEd();

	void _0024zEd(BattleActorBase _1);

	BattleGrid _0024ZEd(BattleActorBase _1);

	void _0024afd(IActorBufOnCharacterMove _1);

	void _0024Afd(IActorBufOnCharacterMove _1);

	void _0024bfd(ActorBufCreateAreaBySelfLocation _1);

	void _0024Bfd(ActorBufCreateAreaBySelfLocation _1);

	void _0024cfd();

	BattleActorBase _0024Tdd(int _1);

	BattleActorChar _0024OUC(int _1, bool _1 = false);

	BattleActorChar _0024uUC(Grid2D _1);

	BattleActorGroundBuf _0024vUC(Grid2D _1);

	List<BattleActorChar> _0024PUC();

	List<BattleActorChar> _0024qUC();

	List<BattleActorChar> _0024QUC(bool _1 = false);

	List<BattleActorChar> _0024udd(ActorBufAura _1);

	void _0024zDd();

	void _0024Cfd(FightCmd _1);

	bool _0024dfd(int _1, int _1, int _1, int _1, int _1, int _1, int _1, Dictionary<PropertiesId, Fix64> _1, out BattleActorBase _1, out int _1, BattleActorBase _1 = null, bool _1 = false);

	bool _0024Dfd(CharInstanceInfo _1, int _1, int _1, int _1, int _1, int _1, out BattleActorBase _1, out int _1, BattleActorBase _1 = null, Dictionary<PropertiesId, Fix64> _1 = null, bool _1 = false);

	void _0024bed(BattleActorBase _1);

	bool _0024efd(int _1, int _1, int _1, int _1, int _1, int _1, int _1, int _1, out BattleActorBase _1, out int _1, BattleActorChar _1, bool _1 = false, Dictionary<PropertiesId, Fix64> _1 = null);

	bool _0024Efd(int _1, int _1, int _1, int _1, int _1, int _1, out BattleActorBase _1, out int _1, BattleActorBase _1);

	bool _0024ffd(BattleDir _1, Grid2D _1, int _1, BattleActorBase _1, BattleActorGroundBuf _1);

	bool _0024Ffd(BattleActorBase _1, int _1, int _1, int _1, int _1, int _1, int _1, out BattleActorBase _1, out int _1);

	bool _0024gfd(BattleActorBase _1, int _1, int _1, int _1, int _1, int _1, int _1, out BattleActorBase _1, out int _1);

	bool _0024Ded(int _1, BattleTeamBase _1, Grid2D _1, out BattleActorBase _1, out int _1);

	void _0024Gfd(BattleActorBase _1, IEnumerable<BattleGrid> _1);

	void _0024fed(BattleActorChar _1, Grid2D _1, BattleDir? _1 = null, bool _1 = false, bool _1 = false);

	FightCtx _0024Udd();

	MovePassThroughInfo _0024vdd();

	BattleActorWeatherBuf _0024Vdd();

	void _0024wdd(BattleActorWeatherBuf _1);

	BattleActorEnclosureBuf _0024Wdd();

	void _0024xdd(BattleActorEnclosureBuf _1);

	ActorSkillBase _0024Xdd();

	int _0024lYC(BattleActorChar _1);

	int _0024LYC(BattleActorChar _1, out List<int> _1);

	int _0024mYC(BattleActorChar _1, ActorSkillBase _1, BattleGrid _1, BattleGrid _1, out List<int> _1);

	int _0024MYC();

	void _0024hfd(BattleActorBase _1);

	void _0024Hfd(BattleActorBase _1);

	List<BattleActorBase> _0024ifd();

	IEnumerable<BattleTeamBase> _0024kUC(BattleTeamType _1);

	BattleType _0024MDC();

	int _0024ADd();

	BattleTeamType? _0024bDd();

	int _0024izC();

	BattleActorBase _0024iDd();

	void _0024IDd(BattleActorChar _1);

	void _0024jDd(BattleActorBase _1, SkillTypeEnum _1, int _1, bool _1);

	void _0024JDd(BattleActorBase _1, CharacterEquipType _1, int _1);

	void _0024kDd(BattleActorBase _1, CharacterEquipType _1);

	void _0024KDd(BattleActorBase _1);

	BattleActorChar _0024Ifd();

	void _0024jfd(BattleActorChar _1);

	BattleActorChar _0024Jfd();

	void _0024kfd(BattleActorChar _1);

	void _0024oDd(BattleActorChar _1);

	void _0024ODd(BattleActorChar _1);

	void _0024pDd(BattleActorChar _1);

	void _0024Kfd();

	void _0024lfd();

	void _0024Lfd();

	void _0024mfd();

	SkillCastPreview _0024Mfd();

	void _0024nfd(SkillCastPreview _1);

	void _0024Nfd(int _1, IEnumerable<BattleGrid> _1, BattleActorChar _1, ActorSkillBase _1, BattleDir? _1, bool _1);

	void _0024ofd();

	bool _0024Ofd(ControllerId _1, BattleActorBase _1);

	ConfigDataBattleSceneInfo _0024gdd();

	void _0024Gdd(BattleActorChar _1, ActorSkillBase _1, DamageInfo _1, bool _1, bool _1);

	bool _0024mDC(int _1);

	void _0024pfd(IEnumerator _1);

	int _0024Pfd(int _1);

	int _0024Ged();

	int _0024hed();

	ulong _0024Hed();

	Func<int, int> _0024ied();

	string _0024Ied();

	void _0024qfd(bool _1);

	bool _0024Qfd();

	void _0024ked();

	void _0024rfd(BattleEvent _1);

	void _0024led(string _1, bool _1 = false);

	void _0024Led(string _1);

	List<IBufProvider> _0024med(BattleActorChar _1);

	List<IBufProvider> _0024Med(BattleActorChar _1);

	ListPool<BattleGrid> _0024ned();

	ListPool<BattleActorChar> _0024Ned();

	IPropertiesCalculaterPool _0024oed();

	SBSectHuanShouBattleInstanceInfo _0024CyC(ControllerId _1);

	bool _0024kzC(ControllerId _1, int _1, out int _1);

	IEnumerable<BattleGrid> _0024lzC(ControllerId _1, int _1);

	BattleTeamBase _0024HDd();

	Dictionary<int, int> _0024ved();

	int _0024GDd(ControllerId _1);

	void _0024hDd(ControllerId _1, int _1);

	bool _0024WYC(ControllerId _1, Grid2D _1, Grid2D _1, out int _1);

	void _0024BDd(ControllerId _1, IEnumerable<int> _1);

	bool _0024Rfd(BattleTeamBase _1, int _1, out int _1);

	void _0024CDd(ControllerId _1);

	IBattlePlayerCardGroupEnv _0024sfd();

	List<int> _0024DDd(ControllerId _1, int _1, ConfigDataSouShenEffectInfo _1);

	IEnumerable<int> _0024Sfd(ControllerId _1);

	int _0024NuC(ControllerId _1);

	bool _0024tfd(BattleActorBase _1, List<int> _1, out int _1);

	bool _0024Tfd(BattleActorBase _1, List<int> _1, out int _1);

	int _0024aEd();

	int _0024AEd();

	int _0024bEd();

	void _0024CEd(int _1, bool _1);

	void _0024BEd(int _1);

	void _0024cEd(int _1);

	void _0024ufd(List<int> _1);

	void _0024aDd(int _1);

	bool _0024LDd();

	bool _0024lDd();

	void _0024Ufd();

	bool _0024vfd();

	int _0024Vfd(string _1, PlayerEnvExtType _1);

	void _0024wfd(int _1, int _1, int _1, int _1);
}
