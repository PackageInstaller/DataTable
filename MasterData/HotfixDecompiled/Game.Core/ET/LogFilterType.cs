namespace ET
{
	[Flags]
	public enum LogFilterType
	{
		Default = 0,
		Turn = 1,
		ChangeDef = 4,
		Input = 2,
		Token = 8,
		BattlePoint = 0x10,
		Perform = 0x20,
		Combo = 0x40,
		Skill = 0x80,
		Node = 0x100,
		Damage = 0x200,
		Debug = 0x400
	}
}
