using System;

[Serializable]
public class FlareOcclusion
{
	public enum JKCBFHEFOFP
	{
		Visible,
		CullCountDown,
		CanCull,
		Culled,
		NeverCull
	}

	public bool occluded;

	public float occlusionScale = 1f;

	public JKCBFHEFOFP _CullingState;

	public float CullTimer;

	public float cullFader = 1f;
}
