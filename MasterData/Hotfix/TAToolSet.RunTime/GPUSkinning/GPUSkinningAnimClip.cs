using System;

namespace GPUSkinning;

[Serializable]
public class GPUSkinningAnimClip
{
	public string name;

	public int startFrame;

	public int endFrame;

	public float frameRate;

	public bool isLooping;

	public GPUSkinningAnimClip(string n, int sf, int ef, bool looping, float fr = 30f)
	{
		name = n;
		startFrame = sf;
		endFrame = ef;
		frameRate = fr;
		isLooping = looping;
	}

	public int Length()
	{
		return endFrame - startFrame + 1;
	}

	public float GetDuration()
	{
		return (float)Length() / frameRate;
	}

	public float GetPerFrameDuration()
	{
		return 1f / frameRate;
	}

	public bool GetIsLooping()
	{
		return isLooping;
	}
}
