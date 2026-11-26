using System;

namespace Lens.Gameplay.Story;

[Serializable]
public class DummyActor : StoryActor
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
