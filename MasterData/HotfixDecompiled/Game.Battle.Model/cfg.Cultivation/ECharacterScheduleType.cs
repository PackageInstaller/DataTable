namespace cfg.Cultivation
{
	[Flags]
	public enum ECharacterScheduleType
	{
		None = 1,
		Live = 2,
		Training = 4,
		Rest = 8,
		Date = 0x10,
		All = -1
	}
}
