using System;

namespace Lens.Gameplay.UI;

public struct HeroShowData
{
	public int Id;

	public int ClothingId;

	public long PlayerId;

	public Action FinishCallback;

	public string PosName;
}
