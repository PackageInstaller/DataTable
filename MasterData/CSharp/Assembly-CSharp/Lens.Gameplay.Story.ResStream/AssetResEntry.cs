using System;

namespace Lens.Gameplay.Story.ResStream;

[Serializable]
public class AssetResEntry : StoryResEntry
{
	public override ResCategory Category => ResCategory.Asset;
}
