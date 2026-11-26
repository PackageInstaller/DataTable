using Lens.Framework;

namespace Lens.Gameplay.UI;

public class TeamKiboData : IClass
{
	public int KiboId { get; private set; }

	public int KiboLevel { get; private set; }

	public int IsSpecial { get; private set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		KiboId = 0;
		KiboLevel = 0;
		IsSpecial = 0;
	}

	public TeamKiboData(int kiboId, int kiboLevel)
	{
		KiboId = kiboId;
		KiboLevel = kiboLevel;
	}

	public TeamKiboData(int kiboId, int kiboLevel, int isSpecial)
	{
		KiboId = kiboId;
		KiboLevel = kiboLevel;
		IsSpecial = isSpecial;
	}

	public void Clear()
	{
		KiboId = 0;
		KiboLevel = 0;
		IsSpecial = 0;
	}

	public void ChangeKiboId(int newKiboId)
	{
		KiboId = newKiboId;
	}

	public void ChangeKiboLevel(int newLevel)
	{
		KiboLevel = newLevel;
	}

	public void ChangeKiboSpecial(int special)
	{
		IsSpecial = special;
	}
}
