using Lens.Framework;

namespace Lens.Gameplay.UI;

public class KiboArenaRankShowData : IClass
{
	public EKiboArenaRankShowType type;

	public int prePoints;

	public int curPoints;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		type = EKiboArenaRankShowType.Null;
		prePoints = 0;
		curPoints = 0;
	}
}
