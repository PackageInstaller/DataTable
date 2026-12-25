using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public interface IBattleActorCompBasicCtx : IBattleActorComp, ICommonActorComp, IBattleActorBasicCtx, ICommonActorBasicCtx
{
	bool _0024MPC();

	bool _0024nPC();

	void _0024NPC();

	void _0024oPC();

	void _0024OPC(IEnumerable<int> p1);

	void _0024pPC();

	void _0024PPC(DamageInfo p1);

	BattleActorBase _0024qPC();

	DamageSourceInfo _0024QPC();

	BattleActorBase _0024rPC();

	void _0024RPC();

	void _0024sPC();

	void _0024SPC();

	void _0024tPC();

	bool _0024TPC();

	void _0024uPC();
}
