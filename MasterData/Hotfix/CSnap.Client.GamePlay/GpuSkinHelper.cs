using CSnap.Client;
using GPUSkinning;
using UnityEngine;

public class GpuSkinHelper : MonoBehaviour
{
	public GPUSkinningInstance SkinningInstance;

	public GPUSkinningAnimationPlayer SkinningAnimationPlayer;

	public void Initialize()
	{
		if (SkinningInstance != null)
		{
			SkinningInstance.enabled = true;
			if (SkinningAnimationPlayer != null)
			{
				SkinningAnimationPlayer.enabled = true;
			}
			SkinnedMeshRenderer component = SkinningInstance.gameObject.GetComponent<SkinnedMeshRenderer>();
			if (component != null && component.enabled)
			{
				component.enabled = false;
			}
		}
	}

	public void Terminate()
	{
		if (SkinningInstance != null)
		{
			SkinningInstance.enabled = false;
		}
		if (SkinningAnimationPlayer != null)
		{
			SkinningAnimationPlayer.enabled = false;
		}
	}
}
