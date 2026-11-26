using System;

namespace Lens.Gameplay.DormProcess;

[Serializable]
public class DormProcessDummyActor : DormProcessActor
{
	public override void Init()
	{
		base.Init();
		IsLoadCompleted = true;
	}

	public override string ToString()
	{
		return $"虚拟体{id}";
	}
}
