using System.Collections;
using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public interface IBattleCompFightBase : IBattleCompBase, IBattleFightBase, IBattleEventProcessor
{
	bool _0024GzC();

	bool _0024hzC();

	bool _0024HzC();

	BattleTeamBase _0024MzC();

	BattleActorBase _0024nzC();

	void _0024NzC(BattleActorChar _1);

	void _0024kYC(BattleActorChar _1, ActorSkillBase _1, DamageInfo _1, bool _1, bool _1);

	void _0024iZC(BattleViewProcessType _1);

	void _0024IZC(FightCmd _1);

	void _0024jZC(int _1);

	BattleActorChar _0024JZC();

	bool _0024kZC(ControllerId _1, int _1, out int _1);

	bool _0024KZC(ControllerId _1, int _1);

	bool _0024lZC(ControllerId _1, int _1);

	bool _0024LZC(ControllerId _1, int _1, Grid2D _1);

	bool _0024mZC(ControllerId _1, int _1, int _1, Grid2D _1, Grid2D _1, Grid2D _1, out int _1, List<int> _1 = null, bool _1 = false);

	bool _0024MZC(ControllerId _1, int _1, Grid2D _1, out int _1);

	bool _0024nZC(ControllerId _1, int _1, Grid2D _1, bool _1, out int _1);

	bool _0024NZC(ControllerId _1, int _1, int _1, Grid2D _1, Grid2D _1, out int _1);

	bool _0024oZC(ControllerId _1, out int _1);

	void _0024OZC(ControllerId _1, bool _1);

	bool _0024SyC(ControllerId _1, GiveUpType _1, out int _1);

	bool _0024pZC(ControllerId _1, int _1, Grid2D _1, out int _1);

	bool _0024YYC(ControllerId _1, int _1, int _1, Grid2D _1, Grid2D _1, out int _1);

	bool _0024zYC(ControllerId _1, int _1, out int _1);

	bool _0024ZYC(ControllerId _1, int _1, Grid2D _1, Grid2D _1, out int _1);

	bool _0024azC(ControllerId _1, int _1, out int _1);

	bool _0024bzC(ControllerId _1, Grid2D _1, Grid2D _1, int _1, out int _1);

	bool _0024VZC(ControllerId _1, string _1, out int _1);

	void _0024gzC();

	void _0024QAd(IEnumerator _1);

	BattleActorChar _0024rAd();

	void _0024RAd(BattleActorChar _1);

	BattleActorChar _0024sAd();

	void _0024SAd(BattleActorChar _1);

	FightCtx _0024qzC();

	MovePassThroughInfo _0024QzC();

	BattleActorWeatherBuf _0024rzC();

	void _0024RzC(BattleActorWeatherBuf _1);

	BattleActorEnclosureBuf _0024szC();

	void _0024SzC(BattleActorEnclosureBuf _1);

	void _0024uzC(BattleActorBase _1, SkillTypeEnum _1, int _1, bool _1);

	void _0024UzC(BattleActorBase _1, CharacterEquipType _1, int _1);

	void _0024vzC(BattleActorBase _1, CharacterEquipType _1);

	void _0024VzC(BattleActorBase _1);

	void _0024tzC(BattleActorChar _1);

	void _0024TzC(BattleActorChar _1);

	void _0024wzC(BattleActorChar _1);

	void _0024WzC();

	void _0024xzC();

	void _0024XzC();

	void _0024yzC(ActorBufCreateAreaBySelfLocation _1);

	void _0024YzC(ActorBufCreateAreaBySelfLocation _1);

	void _0024zzC();

	void _0024ZzC(BattleGrid _1, BattleGrid _1);

	void _0024AZC();

	void _0024aZC(int _1);

	void _0024vZC(BattleEvent _1);

	string _0024bZC();

	void _0024BZC(string _1);

	bool _0024cZC(int _1, int _1, int _1, int _1, int _1, int _1, int _1, Dictionary<PropertiesId, Fix64> _1, out BattleActorBase _1, out int _1, BattleActorBase _1 = null, bool _1 = false, int _1 = 0);

	bool _0024CZC(CharInstanceInfo _1, int _1, int _1, int _1, int _1, int _1, out BattleActorBase _1, out int _1, BattleActorBase _1 = null, Dictionary<PropertiesId, Fix64> _1 = null, bool _1 = false);

	bool _0024DZC(int _1, int _1, int _1, int _1, int _1, int _1, int _1, int _1, out BattleActorBase _1, out int _1, BattleActorChar _1, bool _1 = false, Dictionary<PropertiesId, Fix64> _1 = null);

	bool _0024eZC(int _1, int _1, int _1, int _1, int _1, int _1, out BattleActorBase _1, out int _1, BattleActorBase _1);

	bool _0024fZC(BattleActorBase _1, int _1, int _1, int _1, int _1, int _1, int _1, out BattleActorBase _1, out int _1);

	bool _0024EZC(BattleActorBase _1, int _1, int _1, int _1, int _1, int _1, int _1, out BattleActorBase _1, out int _1);

	bool _0024FZC(int _1, BattleTeamBase _1, Grid2D _1, out BattleActorBase _1, out int _1);

	bool _0024sYC(BattleTeamBase _1, int _1, out int _1);

	SkillCastPreview _0024gZC();

	void _0024GZC(SkillCastPreview _1);

	bool _0024hZC();

	bool _0024hYC();

	bool _0024AzC();

	ActorSkillBase _0024HZC();

	Grid2D _0024SYC(BattleActorSouShenMonsterRefiner _1, BattleSouShenCard _1, List<Grid2D> _1);

	Grid2D _0024tYC(BattleActorSouShenMonsterRefiner _1, IEnumerable<int> _1, List<Grid2D> _1);

	void _0024HYC(int _1);

	int _0024iYC(ControllerId _1);

	void _0024ezC(BattleEvent _1);

	bool _0024tAd(int _1);

	void _0024TAd(IBattleMapChangeObserver _1);

	void _0024uAd(IBattleMapChangeObserver _1);
}
