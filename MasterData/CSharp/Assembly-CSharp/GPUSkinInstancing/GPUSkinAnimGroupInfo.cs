using System.Collections.Generic;
using UnityEngine;

namespace GPUSkinInstancing;

public class GPUSkinAnimGroupInfo : ScriptableObject
{
	public Texture2D animationTexture;

	public int frameRate = 30;

	public int totalFrameCount;

	public bool ignoreScale;

	public bool animationSmooth;

	public List<AnimInfo> animInfoList;

	public bool IsValid()
	{
		return (byte)(1u & ((animationTexture != null) ? 1u : 0u) & ((animInfoList != null && animInfoList.Count != 0) ? 1u : 0u)) != 0;
	}
}
