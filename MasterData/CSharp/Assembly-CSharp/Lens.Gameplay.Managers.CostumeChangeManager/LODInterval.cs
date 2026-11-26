using System;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

[Serializable]
public class LODInterval
{
	public enum ELodType
	{
		Hero,
		Small,
		Middle,
		Large
	}

	public ELodType lodType;

	public float[] lodIntervals;
}
