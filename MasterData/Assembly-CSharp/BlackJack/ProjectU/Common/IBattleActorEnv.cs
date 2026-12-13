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
	void _0024Pad(Action _1);

	bool _0024szC();

	void _0024SzC(int _1, FightCmd _1);

	int _0024qad();

	Dijkstra _0024Qad();

	BattleGrid _0024rad(Grid2D _1);

	IEnumerable<BattleGrid> _0024FYC(Grid2D _1, int _1);

	BattleGrid[,] _0024gYC();

	void _0024Rad(Action<BattleGrid> _1);

	IEnumerable<BattleGrid> _0024GYC(int _1);

	bool _0024hYC();

	List<BattleGrid> _0024HYC();

	BattleFogVisualFieldRuleType _0024iYC();

	bool _0024IYC(int _1);

	void _0024sad(IBattleMapChangeObserver _1);

	void _0024Sad(IBattleMapChangeObserver _1);

	void _0024tad(BattleActorBase _1, BattleGrid _1);

	bool _0024Tad();

	void _0024uad(bool _1);

	void _0024Uad(BattleGrid _1, BattleActorChar _1, bool _1);

	void _0024vad();

	void _0024Vad(BattleActorBase _1, bool _1);

	void _0024wad(BattleActorBase _1);

	void _0024Wad();

	void _0024xad(BattleActorBase _1);

	BattleGrid _0024Xad(BattleActorBase _1);

	void _0024yad(IActorBufOnCharacterMove _1);

	void _0024Yad(IActorBufOnCharacterMove _1);

	void _0024zad(ActorBufCreateAreaBySelfLocation _1);

	void _0024Zad(ActorBufCreateAreaBySelfLocation _1);

	void _0024aAd();

	BattleActorBase _0024RYC(int _1);

	BattleActorChar _0024mqC(int _1, bool _1 = false);

	BattleActorChar _0024RqC(Grid2D _1);

	BattleActorGroundBuf _0024SqC(Grid2D _1);

	List<BattleActorChar> _0024nqC();

	List<BattleActorChar> _0024NqC();

	List<BattleActorChar> _0024oqC(bool _1 = false);

	List<BattleActorChar> _0024sYC(ActorBufAura _1);

	void _0024xzC();

	void _0024AAd(FightCmd _1);

	bool _0024bAd(int _1, int _1, int _1, int _1, int _1, int _1, int _1, Dictionary<PropertiesId, Fix64> _1, out BattleActorBase _1, out int _1, BattleActorBase _1 = null, bool _1 = false);

	bool _0024BAd(CharInstanceInfo _1, int _1, int _1, int _1, int _1, int _1, out BattleActorBase _1, out int _1, BattleActorBase _1 = null, Dictionary<PropertiesId, Fix64> _1 = null, bool _1 = false);

	void _0024zzC(BattleActorBase _1);

	bool _0024cAd(int _1, int _1, int _1, int _1, int _1, int _1, int _1, int _1, out BattleActorBase _1, out int _1, BattleActorChar _1, bool _1 = false, Dictionary<PropertiesId, Fix64> _1 = null);

	bool _0024CAd(int _1, int _1, int _1, int _1, int _1, int _1, out BattleActorBase _1, out int _1, BattleActorBase _1);

	bool _0024dAd(BattleDir _1, Grid2D _1, int _1, BattleActorBase _1, BattleActorGroundBuf _1);

	bool _0024DAd(BattleActorBase _1, int _1, int _1, int _1, int _1, int _1, int _1, out BattleActorBase _1, out int _1);

	bool _0024eAd(BattleActorBase _1, int _1, int _1, int _1, int _1, int _1, int _1, out BattleActorBase _1, out int _1);

	bool _0024BZC(int _1, BattleTeamBase _1, Grid2D _1, out BattleActorBase _1, out int _1);

	void _0024EAd(BattleActorBase _1, IEnumerable<BattleGrid> _1);

	void _0024dZC(BattleActorChar _1, Grid2D _1, BattleDir? _1 = null, bool _1 = false, bool _1 = false);

	FightCtx _0024SYC();

	MovePassThroughInfo _0024tYC();

	BattleActorWeatherBuf _0024TYC();

	void _0024uYC(BattleActorWeatherBuf _1);

	BattleActorEnclosureBuf _0024UYC();

	void _0024vYC(BattleActorEnclosureBuf _1);

	ActorSkillBase _0024VYC();

	int _0024juC(BattleActorChar _1);

	int _0024JuC(BattleActorChar _1, out List<int> _1);

	int _0024kuC(BattleActorChar _1, ActorSkillBase _1, BattleGrid _1, BattleGrid _1, out List<int> _1);

	int _0024KuC();

	void _0024fAd(BattleActorBase _1);

	void _0024FAd(BattleActorBase _1);

	List<BattleActorBase> _0024gAd();

	IEnumerable<BattleTeamBase> _0024HqC(BattleTeamType _1);

	BattleType _0024Qzc();

	int _0024YYC();

	BattleTeamType? _0024zYC();

	int _0024gUC();

	BattleActorBase _0024gzC();

	void _0024GzC(BattleActorChar _1);

	void _0024hzC(BattleActorBase _1, SkillTypeEnum _1, int _1, bool _1);

	void _0024HzC(BattleActorBase _1, CharacterEquipType _1, int _1);

	void _0024izC(BattleActorBase _1, CharacterEquipType _1);

	void _0024IzC(BattleActorBase _1);

	BattleActorChar _0024GAd();

	void _0024hAd(BattleActorChar _1);

	BattleActorChar _0024HAd();

	void _0024iAd(BattleActorChar _1);

	void _0024mzC(BattleActorChar _1);

	void _0024MzC(BattleActorChar _1);

	void _0024nzC(BattleActorChar _1);

	void _0024IAd();

	void _0024jAd();

	void _0024JAd();

	void _0024kAd();

	SkillCastPreview _0024KAd();

	void _0024lAd(SkillCastPreview _1);

	void _0024LAd(int _1, IEnumerable<BattleGrid> _1, BattleActorChar _1, ActorSkillBase _1, BattleDir? _1, bool _1);

	void _0024mAd();

	bool _0024MAd(ControllerId _1, BattleActorBase _1);

	ConfigDataBattleSceneInfo _0024eYC();

	void _0024EYC(BattleActorChar _1, ActorSkillBase _1, DamageInfo _1, bool _1, bool _1);

	bool _0024qzc(int _1);

	void _0024nAd(IEnumerator _1);

	int _0024NAd(int _1);

	int _0024EZC();

	int _0024fZC();

	ulong _0024FZC();

	Func<int, int> _0024gZC();

	string _0024GZC();

	void _0024oAd(bool _1);

	bool _0024OAd();

	void _0024iZC();

	void _0024pAd(BattleEvent _1);

	void _0024jZC(string _1, bool _1 = false);

	void _0024JZC(string _1);

	List<IBufProvider> _0024kZC(BattleActorChar _1);

	List<IBufProvider> _0024KZC(BattleActorChar _1);

	ListPool<BattleGrid> _0024lZC();

	ListPool<BattleActorChar> _0024LZC();

	IPropertiesCalculaterPool _0024mZC();

	SBSectHuanShouBattleInstanceInfo _0024aTC(ControllerId _1);

	bool _0024iUC(ControllerId _1, int _1, out int _1);

	IEnumerable<BattleGrid> _0024jUC(ControllerId _1, int _1);

	BattleTeamBase _0024FzC();

	Dictionary<int, int> _0024tZC();

	int _0024EzC(ControllerId _1);

	void _0024fzC(ControllerId _1, int _1);

	bool _0024UuC(ControllerId _1, Grid2D _1, Grid2D _1, out int _1);

	void _0024ZYC(ControllerId _1, IEnumerable<int> _1);

	bool _0024PAd(BattleTeamBase _1, int _1, out int _1);

	void _0024AzC(ControllerId _1);

	IBattlePlayerCardGroupEnv _0024qAd();

	List<int> _0024BzC(ControllerId _1, int _1, ConfigDataSouShenEffectInfo _1);

	IEnumerable<int> _0024QAd(ControllerId _1);

	int _0024qPC(ControllerId _1);

	bool _0024rAd(BattleActorBase _1, List<int> _1, out int _1);

	bool _0024RAd(BattleActorBase _1, List<int> _1, out int _1);

	int _0024yZC();

	int _0024YZC();

	int _0024zZC();

	void _0024Aad(int _1, bool _1);

	void _0024ZZC(int _1);

	void _0024aad(int _1);

	void _0024sAd(List<int> _1);

	void _0024yYC(int _1);

	bool _0024JzC();

	bool _0024jzC();

	void _0024SAd();

	bool _0024tAd();

	int _0024TAd(string _1, PlayerEnvExtType _1);

	void _0024uAd(int _1, int _1, int _1, int _1);
}
