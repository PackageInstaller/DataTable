using BlackJack.ProjectU.Common.BattlePower;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IStaticActor : ICommonActorBase, ICommonActorWeapon, ICommonActorEquip, ICommonActorBasic, ICommonActorPropertiesEntry, ICommonActorSkill, ICommonActorStargazing, ICommonActorBattlePower, ICommonActorInnerPower, ICommonActorFetterGroup, ICommonActorDivineWeapon, ICommonActorStarCrystal, ICommonActorGodDemon, ICommonActorBasePropertiesEntry, ICommonActorWeaponPropertiesEntry, IStaticActorSkill, IStaticActorWeapon, IStaticActorEquip, IStaticActorBasic, IStaticActorStargazing, IStaticActorAchievement, IStaticActorCompEventDispatcher, IStaticActorEventDispatcher, IStaticActorInnerPower, IStaticActorFetterGroup, IStaticActorDivineWeapon, IStaticActorStarCrystal, IStaticActorItemUse, ICharacterSkillHelper, ICommonActorShield, IStaticActorCondition
{
	CharInstanceInfo _0024MLD();

	CharSimpleInfo _0024nLD();

	CharSimplestInfo _0024NLD();

	StaticActorSourceFromType _0024oLD();

	void _0024OLD();

	IStaticActor _0024pLD();
}
