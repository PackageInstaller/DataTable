namespace Cfg.Cultivation
{
	public enum ECharacterScheduleType
	{
		[OriginalName("ECharacterScheduleType_EMPTY_PLACEHOLDER")]
		EmptyPlaceholder = 0,
		[OriginalName("ECharacterScheduleType_None")]
		None = 1,
		[OriginalName("ECharacterScheduleType_Live")]
		Live = 2,
		[OriginalName("ECharacterScheduleType_Training")]
		Training = 4,
		[OriginalName("ECharacterScheduleType_Rest")]
		Rest = 8,
		[OriginalName("ECharacterScheduleType_Date")]
		Date = 16,
		[OriginalName("ECharacterScheduleType_All")]
		All = -1
	}
}
