using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface IBattleActorBufContainer
{
	ActorBufBase _0024mgC(int _1);

	ActorBufBase _0024MgC(int _1, BattleActorChar _1);

	ActorBufBase _0024pgC(int _1);

	List<ActorBufBase> _0024PgC();

	List<ActorBufBase> _0024qgC();

	List<ActorBufBase> _0024QgC();

	IEnumerable<ActorBufBase> _0024rgC();

	List<ActorBufBase> _0024RgC(BufFuncType _1);

	List<T> _0024RgC<T>(BufFuncType _1) where T : ActorBufBase;

	IEnumerable<T> _0024sgC<T>(BufFuncType _1) where T : ActorBufBase;

	int _0024SgC();

	void _0024tgC(BufFuncType _1, bool _1 = false);

	List<ActorBufBase> _0024TgC(List<BufFuncType> _1);

	IEnumerable<ActorBufBase> _0024ugC(List<BufFuncType> _1);

	IEnumerable<ActorBufBase> _0024UgC(BufCategory _1);

	IEnumerable<ActorBufBase> _0024VgC(FightLogicFlag _1, bool _1 = true, List<BufCategory> _1 = null);

	IEnumerable<ActorBufBase> _0024wgC();

	IEnumerable<ActorBufBase> _0024WgC();

	ActorBufBase _0024xgC(ActorBufCreateAreaBySelfLocation _1);

	void _0024XgC(ActorBufCreateAreaBySelfLocation _1);

	ActorBufBase _0024ygC(ActorBufAura _1);

	List<ActorBufBase> _0024vgC(int _1, List<ActorBufBase> _1 = null);

	bool _0024bGC(FightLogicFlag _1, bool _1 = false);

	bool _0024BGC(bool _1, bool _1 = true);

	bool _0024cGC(FightLogicFlag _1, List<int> _1, bool _1 = true);

	void _0024CGC(BufDetachPeriod _1);

	bool _0024dGC(int _1, int _1, bool _1, bool _1 = false);

	void _0024EGC(int _1, int _1, int _1, BufSrcType _1, BattleActorChar _1, ActorSkillBase _1, ActorPassiveSkill _1, ActorBufBase _1, bool _1 = false, BuffExtraLifeTimeSetByThisInfoWhenAttach _1 = null, bool _1 = true, bool _1 = true);

	void _0024fGC(ActorBufBase _1);

	void _0024FGC(int _1);

	void _0024gGC(ActorBufBase _1, int _1);

	int _0024GGC(BufCategory _1, int _1, bool _1);

	int _0024hGC(IEnumerable<BufCategory> _1, int _1, bool _1, BattleActorChar _1 = null, bool _1 = false);

	int _0024HGC(IEnumerable<BufCategory> _1, int _1, bool _1, BattleActorChar _1, bool _1, Func<ActorBufBase, bool> _1, bool _1 = false);

	int _0024qGC(int _1, int _1, bool _1);

	int _0024QGC(IEnumerable<BufCategory> _1, int _1, bool _1, BattleActorChar _1 = null);

	int _0024rGC(BattleActorBase _1, IEnumerable<BufCategory> _1, int _1, List<BattleActorBase> _1 = null);

	void _0024RGC(BattleActorBase _1, IEnumerable<BufCategory> _1, int _1);

	int _0024sGC(BattleActorBase _1, IEnumerable<BufCategory> _1, int _1);

	void _0024SGC();

	void _0024tGC(IEnumerable<int> _1);

	void _0024TGC();

	bool _0024UGC();

	bool _0024vGC();

	bool _0024VGC();

	bool _0024wGC(BattleActorBase _1);

	bool _0024WGC(BattleActorBase _1);

	bool _0024xGC(BattleActorBase _1, bool _1 = false);

	bool _0024XGC(BattleActorBase _1);

	bool _0024yGC();

	bool _0024YGC();

	void _0024ZGC();

	bool _0024ahC();

	IEnumerable<ActorBufBase> _0024YgC();

	bool _0024zgC();

	void _0024ZgC(bool _1 = true);

	List<ActorBufBase> _0024AGC();

	bool _0024aGC();

	bool _0024AhC(BufCategory _1);

	bool _0024bhC(BufCategory _1);

	int _0024BhC(BufCategory _1);

	void _0024ngC();

	void _0024NgC();

	void _0024ogC();

	void _0024OgC();

	int _0024DGC(int _1, bool _1 = false);

	ActorBufExtraMove _0024eGC();

	int _0024iGC(IEnumerable<BufCategory> _1, int _1, int _1, int _1, int _1, int _1, int _1);

	void _0024chC();

	int _0024IGC(IEnumerable<BufCategory> _1, int _1, int _1);

	void _0024jGC(int _1, int _1, int _1);

	List<BufCategory> _0024JGC();

	void _0024kGC(int _1);

	void _0024KGC(BufSrcType _1, List<int> _1, List<int> _1);

	void _0024lGC(ActorBufBase _1);

	void _0024LGC(ActorBufBase _1);

	void _0024mGC<T>(ref List<T> _1, Func<BattleGrid, BattleActorChar, bool> _1, bool _1, int _1) where T : IBattleGridWrapper, new();

	bool _0024MGC(HealInfo _1);

	void _0024nGC(IBufProvider _1);

	void _0024NGC(BufSrcType _1, int _1);

	void _0024oGC(IEnumerable<BufCategory> _1, int _1, int _1, bool _1, bool _1);

	bool _0024OGC(ActorBufBase _1, bool _1);

	void _0024pGC();

	void _0024PGC();
}
