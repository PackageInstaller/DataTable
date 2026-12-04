using System.Collections.Generic;
using UnityEngine;

namespace GPUSkinning;

public class GPUSkinningAnimData : ScriptableObject
{
	public Mesh mesh;

	public Material[] materials;

	public Texture2D animTex;

	public int totalBoneNum;

	public int texWidth;

	public int texHeight;

	public GPUSkinningAnimClip[] clips;

	public int totalFrame;

	public float min;

	public float max;

	public int bingPointCount;

	public Matrix4x4[] bingPointAnim;

	private Dictionary<string, GPUSkinningAnimClip> animClipsDict;

	private Dictionary<string, int> clipName2Id;

	public GPUSkinningAnimClip[] clipsById;

	public Dictionary<string, GPUSkinningAnimClip> GetAnimationClipsDict()
	{
		if (animClipsDict != null)
		{
			return animClipsDict;
		}
		animClipsDict = new Dictionary<string, GPUSkinningAnimClip>();
		for (int i = 0; i < clips.Length; i++)
		{
			if (!animClipsDict.ContainsKey(clips[i].name))
			{
				animClipsDict.Add(clips[i].name, clips[i]);
			}
		}
		return animClipsDict;
	}

	private void EnsureClipIdIndex()
	{
		if (clipsById == null)
		{
			clipsById = clips;
		}
		if (clipName2Id != null)
		{
			return;
		}
		clipName2Id = new Dictionary<string, int>();
		for (int i = 0; i < clips.Length; i++)
		{
			string key = clips[i].name;
			if (!clipName2Id.ContainsKey(key))
			{
				clipName2Id.Add(key, i);
			}
		}
	}

	public bool TryGetClipId(string name, out int id)
	{
		EnsureClipIdIndex();
		return clipName2Id.TryGetValue(name, out id);
	}

	public GPUSkinningAnimClip GetClipById(int id)
	{
		EnsureClipIdIndex();
		return clipsById[id];
	}

	public GPUSkinningAnimClip GetClipByNameCached(string name)
	{
		EnsureClipIdIndex();
		int num = clipName2Id.get_Item(name);
		return clipsById[num];
	}
}
