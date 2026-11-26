using System;

namespace Lens.Framework.Managers;

[Serializable]
public class SceneQualityData
{
	public string sceneName;

	public bool enableTextureStreaming;

	public int textureStreamingMemoryBudget;

	public int maxLevelReduction;
}
