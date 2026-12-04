namespace CustomGamePlay;

public enum EConditionCheckType
{
	None = 0,
	CheckHealth = 2,
	CheckPassiveExist = 3,
	CheckBuffExist = 5,
	CheckWeaponExist = 6,
	CheckPassiveStack = 7,
	CheckMoveState = 9,
	CheckEntityTag = 10,
	CheckGamePlayTagPassive = 11,
	CheckProperty = 12,
	CheckTargetFilter = 13,
	CheckAbilityCD = 14,
	CheckAbilityUsageCount = 15,
	CheckWeaponTypeID = 16,
	CheckNotPropertyValue = 17,
	CheckEntityDistance = 18,
	CheckPropertyCompareCondition = 19,
	CheckBodyPartDestroyed = 20,
	CheckAbilityInState = 21,
	CheckAbilityInDisable = 22,
	CheckComposite = 23,
	CheckAbilityInFreeze = 24
}
