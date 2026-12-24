namespace uLipSync
{
	public static class Util
	{
		public static Transform FindChildRecursively(Transform tform, string name)
		{
			if (tform.name == name)
			{
				return tform;
			}
			for (int i = 0; i < tform.childCount; i++)
			{
				Transform transform = FindChildRecursively(tform.GetChild(i), name);
				if ((bool)transform)
				{
					return transform;
				}
			}
			return null;
		}

		public static int GetBlendShapeIndex(SkinnedMeshRenderer smr, string name)
		{
			Mesh sharedMesh = smr.sharedMesh;
			for (int i = 0; i < sharedMesh.blendShapeCount; i++)
			{
				if (sharedMesh.GetBlendShapeName(i) == name)
				{
					return i;
				}
			}
			if (!string.IsNullOrEmpty(name) && name.ToLower() != "none")
			{
				UnityEngine.Debug.LogError("[uLipSync] BlendShape \"" + name + "\",\"" + name.ToLower() + "\" not found in " + smr.name + "!");
			}
			return -1;
		}

		public static int GetBlendShapeIndexFuzzy(SkinnedMeshRenderer smr, string subStr)
		{
			Mesh sharedMesh = smr.sharedMesh;
			for (int i = 0; i < sharedMesh.blendShapeCount; i++)
			{
				if (sharedMesh.GetBlendShapeName(i).Contains(subStr))
				{
					return i;
				}
			}
			return -1;
		}
	}
}
