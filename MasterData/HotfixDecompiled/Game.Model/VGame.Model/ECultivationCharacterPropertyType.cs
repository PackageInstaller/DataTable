namespace VGame.Model
{
	[Flags]
	public enum ECultivationCharacterPropertyType
	{
		None = 0,
		Leader = 1,
		Position = 2,
		Form = 4,
		Pressure = 8,
		Attribute = 0x10,
		Speciality = 0x20,
		RelationToPlayer = 0x40,
		RelationToCharacter = 0x80,
		Status = 0x100,
		Schedule = 0x200,
		ScheduleLock = 0x400,
		All = -1
	}
}
