using Lens.Gameplay.UI;
using Protocal.Cs;

namespace Azur.Gameplay.PlayerModule;

public class PlayerBirthday : IStoreData<PlayerBirthdayInfo>
{
	public uint month;

	public uint day;

	public void Populate(PlayerBirthdayInfo data)
	{
		if (data.ShouldSerializeMonth())
		{
			month = data.month;
		}
		if (data.ShouldSerializeDay())
		{
			day = data.day;
		}
	}

	public void Clear()
	{
		month = 0u;
		day = 0u;
	}
}
