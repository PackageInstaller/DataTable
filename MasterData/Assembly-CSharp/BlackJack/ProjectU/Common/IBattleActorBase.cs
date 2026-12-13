namespace BlackJack.ProjectU.Common;

public interface IBattleActorBase : IBattleActorUnsfae, ICommonActorPropertiesEntry, IBattleActorTalent, ICommonActorSkill, ICommonActorExtraProperties, IBattleActorBasicCtx, ICommonActorBasicCtx, IBattleActorPropertiesCalc, IPropertiesCalculater, IBattleActorPlainPropertiesEntry, IBattleActorEventPipe, IBattleActorGridCtx, IBattleActorFightCtx, IBattleActorBufContainer, IBattleActorSkill, IBattleActorPassiveSkill, ICommonActorWeapon, IProcessQueue, IBattleActorEventDispatcher, IBattleActorAI, IBattleActorEquip, ICommonActorGodDemon
{
	void _0024eEC();

	void _0024EEC(int _1 = -1);

	void _0024HEC();

	void _0024iEC(bool _1 = true);

	void _0024IEC();

	void _0024jEC();

	void _0024JEC();
}
