using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface IBattleActorBufContainer
{
	ActorBufBase _0024ihC(int p1);

	ActorBufBase _0024IhC(int p1, BattleActorChar p2);

	ActorBufBase _0024lhC(int p1);

	List<ActorBufBase> _0024LhC();

	List<ActorBufBase> _0024mhC();

	List<ActorBufBase> _0024MhC();

	IEnumerable<ActorBufBase> _0024nhC();

	List<ActorBufBase> _0024NhC(BufFuncType p1);

	List<T> _0024NhC<T>(BufFuncType p1) where T : ActorBufBase;

	IEnumerable<T> _0024ohC<T>(BufFuncType p1) where T : ActorBufBase;

	int _0024OhC();

	void _0024phC(BufFuncType p1, bool p2 = false);

	List<ActorBufBase> _0024PhC(List<BufFuncType> p1);

	IEnumerable<ActorBufBase> _0024qhC(List<BufFuncType> p1);

	IEnumerable<ActorBufBase> _0024QhC(BufCategory p1);

	IEnumerable<ActorBufBase> _0024RhC(FightLogicFlag p1, bool p2 = true, List<BufCategory> p3 = null);

	IEnumerable<ActorBufBase> _0024shC();

	IEnumerable<ActorBufBase> _0024ShC();

	ActorBufBase _0024thC(ActorBufCreateAreaBySelfLocation p1);

	void _0024ThC(ActorBufCreateAreaBySelfLocation p1);

	ActorBufBase _0024uhC(ActorBufAura p1);

	List<ActorBufBase> _0024rhC(int p1, List<ActorBufBase> p2 = null);

	bool _0024xhC(FightLogicFlag p1, bool p2 = false);

	bool _0024XhC(bool p1, bool p2 = true);

	bool _0024yhC(FightLogicFlag p1, List<int> p2, bool p3 = true);

	void _0024YhC(BufDetachPeriod p1);

	bool _0024zhC(int p1, int p2, bool p3, bool p4 = false);

	void _0024AHC(int p1, int p2, int p3, BufSrcType p4, BattleActorChar p5, ActorSkillBase p6, ActorPassiveSkill p7, ActorBufBase p8, bool p9 = false, BuffExtraLifeTimeSetByThisInfoWhenAttach p10 = null, bool p11 = true, bool p12 = true);

	void _0024bHC(ActorBufBase p1);

	void _0024BHC(int p1);

	void _0024cHC(ActorBufBase p1, int p2);

	int _0024CHC(BufCategory p1, int p2, bool p3);

	int _0024dHC(IEnumerable<BufCategory> p1, int p2, bool p3, BattleActorChar p4 = null, bool p5 = false);

	int _0024DHC(IEnumerable<BufCategory> p1, int p2, bool p3, BattleActorChar p4, bool p5, Func<ActorBufBase, bool> p6, bool p7 = false);

	int _0024mHC(int p1, int p2, bool p3);

	int _0024MHC(IEnumerable<BufCategory> p1, int p2, bool p3, BattleActorChar p4 = null);

	int _0024nHC(BattleActorBase p1, IEnumerable<BufCategory> p2, int p3, List<BattleActorBase> p4 = null);

	void _0024NHC(BattleActorBase p1, IEnumerable<BufCategory> p2, int p3);

	int _0024cIe(BattleActorBase p1, IEnumerable<BufCategory> p2, int p3, bool p4 = false);

	void _0024OHC();

	void _0024pHC(IEnumerable<int> p1);

	void _0024PHC();

	bool _0024QHC();

	bool _0024rHC();

	bool _0024RHC();

	bool _0024sHC(BattleActorBase p1);

	bool _0024SHC(BattleActorBase p1);

	bool _0024tHC(BattleActorBase p1, bool p2 = false);

	bool _0024THC(BattleActorBase p1);

	bool _0024uHC();

	bool _0024UHC();

	void _0024VHC();

	bool _0024wHC();

	IEnumerable<ActorBufBase> _0024UhC();

	bool _0024vhC();

	void _0024VhC(bool p1 = true);

	List<ActorBufBase> _0024WhC();

	bool _0024whC();

	bool _0024WHC(BufCategory p1);

	bool _0024xHC(BufCategory p1);

	int _0024XHC(BufCategory p1);

	void _0024jhC();

	void _0024JhC();

	void _0024khC();

	void _0024KhC();

	int _0024ZhC(int p1, bool p2 = false);

	ActorBufExtraMove _0024aHC();

	int _0024eHC(IEnumerable<BufCategory> p1, int p2, int p3, int p4, int p5, int p6, int p7);

	void _0024yHC();

	int _0024EHC(IEnumerable<BufCategory> p1, int p2, int p3);

	void _0024fHC(int p1, int p2, int p3);

	List<BufCategory> _0024FHC();

	void _0024gHC(int p1);

	void _0024GHC(BufSrcType p1, List<int> p2, List<int> p3);

	void _0024hHC(ActorBufBase p1);

	void _0024HHC(ActorBufBase p1);

	void _0024iHC<T>(ref List<T> p1, Func<BattleGrid, BattleActorChar, bool> p2, bool p3, int p4) where T : IBattleGridWrapper, new();

	bool _0024IHC(HealInfo p1);

	void _0024jHC(IBufProvider p1);

	void _0024JHC(BufSrcType p1, int p2);

	void _0024kHC(IEnumerable<BufCategory> p1, int p2, int p3, bool p4, bool p5);

	bool _0024KHC(ActorBufBase p1, bool p2);

	void _0024lHC();

	void _0024LHC();
}
