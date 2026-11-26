using System;
using Lens.Gameplay.Story.Identity;

namespace Lens.Gameplay.Story.ResStream;

[Serializable]
public struct StoryRefIndexRecord
{
	public bool isUnderBPlus;

	public StoryObjectRef holder;

	public EStreamRefHolder holderKind;

	public int nthHolder;

	public int slot;

	public StoryObjectRef target;
}
