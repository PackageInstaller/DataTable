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
	void _0024TFd(Action p1);

	bool _0024wEd();

	void _0024WEd(int p1, FightCmd p2);

	int _0024uFd();

	Dijkstra _0024UFd();

	BattleGrid _0024vFd(Grid2D p1);

	IEnumerable<BattleGrid> _0024Jed(Grid2D p1, int p2);

	BattleGrid[,] _0024ked();

	void _0024VFd(Action<BattleGrid> p1);

	IEnumerable<BattleGrid> _0024Ked(int p1);

	bool _0024led();

	List<BattleGrid> _0024Led();

	BattleFogVisualFieldRuleType _0024med();

	bool _0024Med(int p1);

	void _0024wFd(IBattleMapChangeObserver p1);

	void _0024WFd(IBattleMapChangeObserver p1);

	void _0024xFd(BattleActorBase p1, BattleGrid p2);

	bool _0024XFd();

	void _0024yFd(bool p1);

	void _0024YFd(BattleGrid p1, BattleActorChar p2, bool p3);

	void _0024zFd();

	void _0024ZFd(BattleActorBase p1, bool p2);

	void _0024agd(BattleActorBase p1);

	void _0024Agd();

	void _0024bgd(BattleActorBase p1);

	BattleGrid _0024Bgd(BattleActorBase p1);

	void _0024cgd(IActorBufOnCharacterMove p1);

	void _0024Cgd(IActorBufOnCharacterMove p1);

	void _0024dgd(ActorBufCreateAreaBySelfLocation p1);

	void _0024Dgd(ActorBufCreateAreaBySelfLocation p1);

	void _0024egd();

	BattleActorBase _0024Ved(int p1);

	BattleActorChar _0024pVC(int p1, bool p2 = false);

	BattleActorChar _0024UVC(Grid2D p1);

	BattleActorGroundBuf _0024VVC(Grid2D p1);

	List<BattleActorChar> _0024qVC();

	List<BattleActorChar> _0024QVC();

	List<BattleActorChar> _0024rVC(bool p1 = false);

	List<BattleActorChar> _0024wed(ActorBufAura p1);

	void _0024bfd();

	void _0024Egd(FightCmd p1);

	bool _0024fgd(int p1, int p2, int p3, int p4, int p5, int p6, int p7, Dictionary<PropertiesId, Fix64> p8, out BattleActorBase p9, out int p10, BattleActorBase p11 = null, bool p12 = false);

	bool _0024Fgd(CharInstanceInfo p1, int p2, int p3, int p4, int p5, int p6, out BattleActorBase p7, out int p8, BattleActorBase p9 = null, Dictionary<PropertiesId, Fix64> p10 = null, bool p11 = false);

	void _0024dfd(BattleActorBase p1);

	bool _0024ggd(int p1, int p2, int p3, int p4, int p5, int p6, int p7, int p8, out BattleActorBase p9, out int p10, BattleActorChar p11, bool p12 = false, Dictionary<PropertiesId, Fix64> p13 = null);

	bool _0024Ggd(int p1, int p2, int p3, int p4, int p5, int p6, out BattleActorBase p7, out int p8, BattleActorBase p9);

	bool _0024hgd(BattleDir p1, Grid2D p2, int p3, BattleActorBase p4, BattleActorGroundBuf p5);

	bool _0024Hgd(BattleActorBase p1, int p2, int p3, int p4, int p5, int p6, int p7, out BattleActorBase p8, out int p9);

	bool _0024igd(BattleActorBase p1, int p2, int p3, int p4, int p5, int p6, int p7, out BattleActorBase p8, out int p9);

	bool _0024Ffd(int p1, BattleTeamBase p2, Grid2D p3, out BattleActorBase p4, out int p5);

	void _0024Igd(BattleActorBase p1, IEnumerable<BattleGrid> p2);

	void _0024hfd(BattleActorChar p1, Grid2D p2, BattleDir? p3 = null, bool p4 = false, bool p5 = false);

	FightCtx _0024Wed();

	MovePassThroughInfo _0024xed();

	BattleActorWeatherBuf _0024Xed();

	void _0024yed(BattleActorWeatherBuf p1);

	BattleActorEnclosureBuf _0024Yed();

	void _0024zed(BattleActorEnclosureBuf p1);

	ActorSkillBase _0024Zed();

	int _0024mZC(BattleActorChar p1);

	int _0024MZC(BattleActorChar p1, out List<int> p2);

	int _0024nZC(BattleActorChar p1, ActorSkillBase p2, BattleGrid p3, BattleGrid p4, out List<int> p5);

	int _0024NZC();

	int _0024OFd();

	void _0024jgd(BattleActorBase p1);

	void _0024Jgd(BattleActorBase p1);

	List<BattleActorBase> _0024kgd();

	IEnumerable<BattleTeamBase> _0024KVC(BattleTeamType p1);

	BattleType _0024HEC();

	int _0024CEd();

	BattleTeamType? _0024dEd();

	int _0024jad();

	BattleActorBase _0024kEd();

	void _0024KEd(BattleActorChar p1);

	void _0024lEd(BattleActorBase p1, SkillTypeEnum p2, int p3, bool p4);

	void _0024LEd(BattleActorBase p1, CharacterEquipType p2, int p3);

	void _0024mEd(BattleActorBase p1, CharacterEquipType p2);

	void _0024MEd(BattleActorBase p1);

	BattleActorChar _0024Kgd();

	void _0024lgd(BattleActorChar p1);

	BattleActorChar _0024Lgd();

	void _0024mgd(BattleActorChar p1);

	void _0024qEd(BattleActorChar p1);

	void _0024OOD(BattleActorChar p1);

	void _0024QEd(BattleActorChar p1);

	void _0024rEd(BattleActorChar p1);

	void _0024Mgd();

	void _0024ngd();

	void _0024Ngd();

	void _0024ogd();

	SkillCastPreview _0024Ogd();

	void _0024pgd(SkillCastPreview p1);

	void _0024Pgd(int p1, IEnumerable<BattleGrid> p2, BattleActorChar p3, ActorSkillBase p4, BattleDir? p5, bool p6);

	void _0024qgd();

	bool _0024Qgd(ControllerId p1, BattleActorBase p2);

	ConfigDataBattleSceneInfo _0024ied();

	void _0024Ied(BattleActorChar p1, ActorSkillBase p2, DamageInfo p3, bool p4, bool p5);

	bool _0024hEC(int p1);

	void _0024rgd(IEnumerator p1);

	int _0024Rgd(int p1);

	int _0024Ifd();

	int _0024jfd();

	ulong _0024Jfd();

	Func<int, int> _0024kfd();

	string _0024Kfd();

	void _0024sgd(bool p1);

	bool _0024Sgd();

	void _0024mfd();

	void _0024tgd(BattleEvent p1);

	void _0024nfd(string p1, bool p2 = false);

	void _0024Nfd(string p1);

	List<IBufProvider> _0024ofd(BattleActorChar p1);

	List<IBufProvider> _0024Ofd(BattleActorChar p1);

	ListPool<BattleGrid> _0024pfd();

	ListPool<BattleActorChar> _0024Pfd();

	IPropertiesCalculaterPool _0024qfd();

	SBSectHuanShouBattleInstanceInfo _0024dzC(ControllerId p1);

	bool _0024lad(ControllerId p1, int p2, out int p3);

	IEnumerable<BattleGrid> _0024mad(ControllerId p1, int p2);

	BattleTeamBase _0024JEd();

	Dictionary<int, int> _0024xfd();

	int _0024IEd(ControllerId p1);

	void _0024jEd(ControllerId p1, int p2);

	bool _0024XZC(ControllerId p1, Grid2D p2, Grid2D p3, out int p4);

	void _0024DEd(ControllerId p1, IEnumerable<int> p2);

	bool _0024Tgd(BattleTeamBase p1, int p2, out int p3);

	void _0024EEd(ControllerId p1);

	IBattlePlayerCardGroupEnv _0024ugd();

	List<int> _0024FEd(ControllerId p1, int p2, ConfigDataSouShenEffectInfo p3);

	IEnumerable<int> _0024Ugd(ControllerId p1);

	int _0024ovC(ControllerId p1);

	bool _0024vgd(BattleActorBase p1, List<int> p2, out int p3);

	bool _0024Vgd(BattleActorBase p1, List<int> p2, out int p3);

	int _0024cFd();

	int _0024CFd();

	int _0024dFd();

	void _0024EFd(int p1, bool p2);

	void _0024DFd(int p1);

	void _0024eFd(int p1);

	void _0024wgd(List<int> p1);

	void _0024cEd(int p1);

	bool _0024NEd();

	bool _0024nEd();

	void _0024Wgd();

	bool _0024xgd();

	int _0024Xgd(string p1, PlayerEnvExtType p2);

	void _0024ygd(int p1, int p2, int p3, int p4);
}
