using System.Collections;
using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public interface IBattleCompFightBase : IBattleCompBase, IBattleFightBase, IBattleEventProcessor
{
	bool _0024EUC();

	bool _0024fUC();

	bool _0024FUC();

	BattleTeamBase _0024KUC();

	BattleActorBase _0024lUC();

	void _0024LUC(BattleActorChar _1);

	void _0024iuC(BattleActorChar _1, ActorSkillBase _1, DamageInfo _1, bool _1, bool _1);

	void _0024gvC(BattleViewProcessType _1);

	void _0024GvC(FightCmd _1);

	void _0024hvC(int _1);

	BattleActorChar _0024HvC();

	bool _0024ivC(ControllerId _1, int _1, out int _1);

	bool _0024IvC(ControllerId _1, int _1);

	bool _0024jvC(ControllerId _1, int _1);

	bool _0024JvC(ControllerId _1, int _1, Grid2D _1);

	bool _0024kvC(ControllerId _1, int _1, int _1, Grid2D _1, Grid2D _1, Grid2D _1, out int _1, List<int> _1 = null, bool _1 = false);

	bool _0024KvC(ControllerId _1, int _1, Grid2D _1, out int _1);

	bool _0024lvC(ControllerId _1, int _1, Grid2D _1, bool _1, out int _1);

	bool _0024LvC(ControllerId _1, int _1, int _1, Grid2D _1, Grid2D _1, out int _1);

	bool _0024mvC(ControllerId _1, out int _1);

	void _0024MvC(ControllerId _1, bool _1);

	bool _0024QTC(ControllerId _1, GiveUpType _1, out int _1);

	bool _0024nvC(ControllerId _1, int _1, Grid2D _1, out int _1);

	bool _0024WuC(ControllerId _1, int _1, int _1, Grid2D _1, Grid2D _1, out int _1);

	bool _0024xuC(ControllerId _1, int _1, out int _1);

	bool _0024XuC(ControllerId _1, int _1, Grid2D _1, Grid2D _1, out int _1);

	bool _0024yuC(ControllerId _1, int _1, out int _1);

	bool _0024zuC(ControllerId _1, Grid2D _1, Grid2D _1, int _1, out int _1);

	bool _0024TvC(ControllerId _1, string _1, out int _1);

	void _0024eUC();

	void _0024OwC(IEnumerator _1);

	BattleActorChar _0024pwC();

	void _0024PwC(BattleActorChar _1);

	BattleActorChar _0024qwC();

	void _0024QwC(BattleActorChar _1);

	FightCtx _0024oUC();

	MovePassThroughInfo _0024OUC();

	BattleActorWeatherBuf _0024pUC();

	void _0024PUC(BattleActorWeatherBuf _1);

	BattleActorEnclosureBuf _0024qUC();

	void _0024QUC(BattleActorEnclosureBuf _1);

	void _0024sUC(BattleActorBase _1, SkillTypeEnum _1, int _1, bool _1);

	void _0024SUC(BattleActorBase _1, CharacterEquipType _1, int _1);

	void _0024tUC(BattleActorBase _1, CharacterEquipType _1);

	void _0024TUC(BattleActorBase _1);

	void _0024rUC(BattleActorChar _1);

	void _0024RUC(BattleActorChar _1);

	void _0024uUC(BattleActorChar _1);

	void _0024UUC();

	void _0024vUC();

	void _0024VUC();

	void _0024wUC(ActorBufCreateAreaBySelfLocation _1);

	void _0024WUC(ActorBufCreateAreaBySelfLocation _1);

	void _0024xUC();

	void _0024XUC(BattleGrid _1, BattleGrid _1);

	void _0024YUC();

	void _0024yUC(int _1);

	void _0024tvC(BattleEvent _1);

	string _0024zUC();

	void _0024ZUC(string _1);

	bool _0024avC(int _1, int _1, int _1, int _1, int _1, int _1, int _1, Dictionary<PropertiesId, Fix64> _1, out BattleActorBase _1, out int _1, BattleActorBase _1 = null, bool _1 = false, int _1 = 0);

	bool _0024AvC(CharInstanceInfo _1, int _1, int _1, int _1, int _1, int _1, out BattleActorBase _1, out int _1, BattleActorBase _1 = null, Dictionary<PropertiesId, Fix64> _1 = null, bool _1 = false);

	bool _0024BvC(int _1, int _1, int _1, int _1, int _1, int _1, int _1, int _1, out BattleActorBase _1, out int _1, BattleActorChar _1, bool _1 = false, Dictionary<PropertiesId, Fix64> _1 = null);

	bool _0024cvC(int _1, int _1, int _1, int _1, int _1, int _1, out BattleActorBase _1, out int _1, BattleActorBase _1);

	bool _0024dvC(BattleActorBase _1, int _1, int _1, int _1, int _1, int _1, int _1, out BattleActorBase _1, out int _1);

	bool _0024CvC(BattleActorBase _1, int _1, int _1, int _1, int _1, int _1, int _1, out BattleActorBase _1, out int _1);

	bool _0024DvC(int _1, BattleTeamBase _1, Grid2D _1, out BattleActorBase _1, out int _1);

	bool _0024quC(BattleTeamBase _1, int _1, out int _1);

	SkillCastPreview _0024evC();

	void _0024EvC(SkillCastPreview _1);

	bool _0024fvC();

	bool _0024fuC();

	bool _0024YuC();

	ActorSkillBase _0024FvC();

	Grid2D _0024QuC(BattleActorSouShenMonsterRefiner _1, BattleSouShenCard _1, List<Grid2D> _1);

	Grid2D _0024ruC(BattleActorSouShenMonsterRefiner _1, IEnumerable<int> _1, List<Grid2D> _1);

	void _0024FuC(int _1);

	int _0024guC(ControllerId _1);

	void _0024cUC(BattleEvent _1);

	bool _0024rwC(int _1);

	void _0024RwC(IBattleMapChangeObserver _1);

	void _0024swC(IBattleMapChangeObserver _1);
}
