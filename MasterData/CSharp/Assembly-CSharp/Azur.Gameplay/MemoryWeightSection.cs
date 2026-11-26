using System;

namespace Azur.Gameplay;

[Serializable]
public struct MemoryWeightSection
{
	public int PC { get; set; }

	public int PCLowMemory { get; set; }

	public int Mobile { get; set; }

	public int MobileLowMemory { get; set; }

	public int PageDefaultWeight { get; set; }

	public int SceneUIDefaultWeight { get; set; }
}
