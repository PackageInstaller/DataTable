namespace ET
{
	[Flags]
	public enum EntityStatus : byte
	{
		None = 0,
		IsFromPool = 1,
		IsRegister = 2,
		IsComponent = 4,
		IsCreated = 8
	}
}
