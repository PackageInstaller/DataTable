namespace Cfg.Cultivation
{
	public enum EObjectType
	{
		[OriginalName("EObjectType_EMPTY_PLACEHOLDER")]
		EmptyPlaceholder,
		[OriginalName("EObjectType_Self")]
		Self,
		[OriginalName("EObjectType_Everyone")]
		Everyone,
		[OriginalName("EObjectType_RandomTeammate")]
		RandomTeammate,
		[OriginalName("EObjectType_NegativeRelation")]
		NegativeRelation,
		[OriginalName("EObjectType_PositiveRelation")]
		PositiveRelation,
		[OriginalName("EObjectType_SameScheduleToday")]
		SameScheduleToday,
		[OriginalName("EObjectType_SpecificCharacter")]
		SpecificCharacter,
		[OriginalName("EObjectType_EveryoneNoSelf")]
		EveryoneNoSelf
	}
}
