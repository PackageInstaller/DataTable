namespace GameLogic.GameModules.PlayerModule;

public class PlayerDataFlag
{
	public enum EnumRequestFlag
	{
		BaseData = 0,
		Buddy = 1,
		Team = 3,
		Talent = 4,
		BaseDataExt = 7,
		EquipItem = 9,
		END = 10
	}

	public const int BaseData = 1;

	public const int Buddy = 2;

	public const int Team = 8;

	public const int Talent = 16;

	public const int BaseDataExt = 128;

	public const int CompositeValue = 256;

	public const int EquipItem = 512;
}
