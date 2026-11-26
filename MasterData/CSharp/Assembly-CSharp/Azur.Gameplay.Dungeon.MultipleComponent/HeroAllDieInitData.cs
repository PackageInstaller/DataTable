using System;
using Lens.Framework;

namespace Azur.Gameplay.Dungeon.MultipleComponent;

public class HeroAllDieInitData : IDungeonComponentData, IClass
{
	public Action<bool> allDieCallback;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		allDieCallback = null;
	}
}
