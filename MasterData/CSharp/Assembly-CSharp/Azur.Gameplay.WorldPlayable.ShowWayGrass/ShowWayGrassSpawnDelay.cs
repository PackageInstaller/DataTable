using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Azur.Gameplay.WorldPlayable.ShowWayGrass;

[Serializable]
public class ShowWayGrassSpawnDelay
{
	[Name("第一个光线生成延迟(s)", 0)]
	public float firstLightDelay;

	[Name("光线生成间隔(s)", 0)]
	public float LightInterval = 2f;

	[Name("目标区生成延迟-相对最后一个光线(s)", 0)]
	public float targetDelay = 1f;
}
