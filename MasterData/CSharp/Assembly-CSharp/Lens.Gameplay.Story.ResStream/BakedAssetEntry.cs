using System;

namespace Lens.Gameplay.Story.ResStream;

[Serializable]
public class BakedAssetEntry : StoryResEntry
{
	public override ResCategory Category => ResCategory.Baked;
}
