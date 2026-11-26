using System;

namespace Lens.Gameplay.Modules.BigWorld.UI;

[Serializable]
public class DamageTextDistributionInfo
{
	public float widthRange = 200f;

	public float heightRange = 200f;

	public float offsetX = 40f;

	public float offsetY = 40f;

	public float revertTime = 30f;

	public float centerOffsetX = 40f;

	public float centerOffsetY = 40f;

	public float scaleTimePer = 60f;

	public float scaleTimeSpeed = 1.5f;
}
