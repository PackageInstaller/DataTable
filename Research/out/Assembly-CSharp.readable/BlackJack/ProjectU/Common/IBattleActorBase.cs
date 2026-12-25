namespace BlackJack.ProjectU.Common;

public interface IBattleActorBase : IBattleActorUnsfae, ICommonActorPropertiesEntry, IBattleActorTalent, ICommonActorSkill, ICommonActorExtraProperties, IBattleActorBasicCtx, ICommonActorBasicCtx, IBattleActorPropertiesCalc, IPropertiesCalculater, IBattleActorPlainPropertiesEntry, IBattleActorEventPipe, IBattleActorGridCtx, IBattleActorFightCtx, IBattleActorBufContainer, IBattleActorSkill, IBattleActorPassiveSkill, ICommonActorWeapon, IProcessQueue, IBattleActorEventDispatcher, IBattleActorAI, IBattleActorEquip, ICommonActorGodDemon
{
	void _0024ZfC();

	void _0024aFC(int p1 = -1);

	void _0024dFC();

	void _0024DFC(bool p1 = true);

	void _0024eFC();

	void _0024EFC();

	void _0024fFC();
}
