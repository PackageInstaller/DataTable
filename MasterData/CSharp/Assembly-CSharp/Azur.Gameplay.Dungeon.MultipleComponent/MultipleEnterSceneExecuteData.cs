using System;
using Lens.Framework;

namespace Azur.Gameplay.Dungeon.MultipleComponent;

public class MultipleEnterSceneExecuteData : IDungeonComponentData, IClass
{
	public int dungeonSceneId;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		throw new NotImplementedException();
	}
}
