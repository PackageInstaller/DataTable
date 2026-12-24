namespace VGame.BlendShapeOpt
{
	public static class BlendShapeBridge
	{
		private static readonly Dictionary<int, DynamicBlendShapeRig> s_rigCache = new Dictionary<int, DynamicBlendShapeRig>(32);

		private static readonly HashSet<int> s_negativeCache = new HashSet<int>();

		public static DynamicBlendShapeRig GetRig(SkinnedMeshRenderer smr)
		{
			if (smr == null)
			{
				return null;
			}
			int instanceID = smr.GetInstanceID();
			if (s_rigCache.TryGetValue(instanceID, out var value))
			{
				if (value != null)
				{
					return value;
				}
				s_rigCache.Remove(instanceID);
			}
			if (s_negativeCache.Contains(instanceID))
			{
				return null;
			}
			DynamicBlendShapeRig dynamicBlendShapeRig = smr.GetComponent<DynamicBlendShapeRig>();
			if (dynamicBlendShapeRig == null)
			{
				dynamicBlendShapeRig = smr.GetComponentInParent<DynamicBlendShapeRig>(includeInactive: true);
			}
			if (dynamicBlendShapeRig != null && dynamicBlendShapeRig.Renderer != smr)
			{
				dynamicBlendShapeRig = null;
			}
			if (dynamicBlendShapeRig != null)
			{
				s_rigCache[instanceID] = dynamicBlendShapeRig;
				return dynamicBlendShapeRig;
			}
			s_negativeCache.Add(instanceID);
			return null;
		}

		public static void InvalidateCache(SkinnedMeshRenderer smr)
		{
			if (!(smr == null))
			{
				int instanceID = smr.GetInstanceID();
				s_rigCache.Remove(instanceID);
				s_negativeCache.Remove(instanceID);
			}
		}

		public static void SetWeightByName(SkinnedMeshRenderer smr, string shapeName, float weight)
		{
			if (smr == null || string.IsNullOrEmpty(shapeName))
			{
				return;
			}
			DynamicBlendShapeRig rig = GetRig(smr);
			if (rig != null)
			{
				rig.SetWeight(shapeName, weight);
			}
			else if (!(smr.sharedMesh == null))
			{
				int blendShapeIndex = smr.sharedMesh.GetBlendShapeIndex(shapeName);
				if (blendShapeIndex >= 0)
				{
					smr.SetBlendShapeWeight(blendShapeIndex, weight);
				}
			}
		}

		public static float GetWeightByName(SkinnedMeshRenderer smr, string shapeName)
		{
			if (smr == null || string.IsNullOrEmpty(shapeName))
			{
				return 0f;
			}
			DynamicBlendShapeRig rig = GetRig(smr);
			if (rig != null)
			{
				return rig.GetWeight(shapeName);
			}
			if (smr.sharedMesh == null)
			{
				return 0f;
			}
			int blendShapeIndex = smr.sharedMesh.GetBlendShapeIndex(shapeName);
			if (blendShapeIndex < 0)
			{
				return 0f;
			}
			return smr.GetBlendShapeWeight(blendShapeIndex);
		}

		public static int GetIndexByName(SkinnedMeshRenderer smr, string shapeName)
		{
			if (smr == null || string.IsNullOrEmpty(shapeName))
			{
				return -1;
			}
			DynamicBlendShapeRig rig = GetRig(smr);
			if (rig != null)
			{
				return rig.GetIndexByName(shapeName);
			}
			if (!(smr.sharedMesh != null))
			{
				return -1;
			}
			return smr.sharedMesh.GetBlendShapeIndex(shapeName);
		}

		public static bool HasShape(SkinnedMeshRenderer smr, string shapeName)
		{
			if (smr == null || string.IsNullOrEmpty(shapeName))
			{
				return false;
			}
			DynamicBlendShapeRig rig = GetRig(smr);
			if (rig != null)
			{
				if (rig.HasShape(shapeName))
				{
					return true;
				}
				if (rig.Manifest != null)
				{
					return rig.Manifest.FindEntry(shapeName) != null;
				}
				return false;
			}
			if (smr.sharedMesh != null)
			{
				return smr.sharedMesh.GetBlendShapeIndex(shapeName) >= 0;
			}
			return false;
		}

		public static bool PreloadShape(SkinnedMeshRenderer smr, string shapeName)
		{
			if (smr == null || string.IsNullOrEmpty(shapeName))
			{
				return false;
			}
			DynamicBlendShapeRig rig = GetRig(smr);
			if (rig == null)
			{
				return false;
			}
			if (!rig.IsActiveRuntime)
			{
				return false;
			}
			if (rig.IsLoaded(shapeName))
			{
				return false;
			}
			rig.StartCoroutine(rig.LoadShapeAsync(shapeName, null));
			return true;
		}

		public static void SetWeightByOriginalIndex(SkinnedMeshRenderer smr, int originalIndex, float weight)
		{
			if (!(smr == null))
			{
				DynamicBlendShapeRig rig = GetRig(smr);
				if (rig != null)
				{
					rig.SetWeightByOriginalIndex(originalIndex, weight);
				}
				else if (!(smr.sharedMesh == null) && (uint)originalIndex < (uint)smr.sharedMesh.blendShapeCount)
				{
					smr.SetBlendShapeWeight(originalIndex, weight);
				}
			}
		}

		public static float GetWeightByOriginalIndex(SkinnedMeshRenderer smr, int originalIndex)
		{
			if (smr == null)
			{
				return 0f;
			}
			DynamicBlendShapeRig rig = GetRig(smr);
			if (rig != null)
			{
				return rig.GetWeightByOriginalIndex(originalIndex);
			}
			if (smr.sharedMesh == null)
			{
				return 0f;
			}
			if ((uint)originalIndex >= (uint)smr.sharedMesh.blendShapeCount)
			{
				return 0f;
			}
			return smr.GetBlendShapeWeight(originalIndex);
		}

		public static string GetNameByOriginalIndex(SkinnedMeshRenderer smr, int originalIndex)
		{
			if (smr == null)
			{
				return null;
			}
			DynamicBlendShapeRig rig = GetRig(smr);
			if (rig != null)
			{
				return rig.GetNameByOriginalIndex(originalIndex);
			}
			if (smr.sharedMesh == null)
			{
				return null;
			}
			if ((uint)originalIndex >= (uint)smr.sharedMesh.blendShapeCount)
			{
				return null;
			}
			return smr.sharedMesh.GetBlendShapeName(originalIndex);
		}

		public static int GetOriginalIndexByName(SkinnedMeshRenderer smr, string shapeName)
		{
			if (smr == null || string.IsNullOrEmpty(shapeName))
			{
				return -1;
			}
			DynamicBlendShapeRig rig = GetRig(smr);
			if (rig != null && rig.Manifest != null && rig.Manifest.OriginalShapeNames != null)
			{
				List<string> originalShapeNames = rig.Manifest.OriginalShapeNames;
				for (int i = 0; i < originalShapeNames.Count; i++)
				{
					if (originalShapeNames[i] == shapeName)
					{
						return i;
					}
				}
				return -1;
			}
			if (!(smr.sharedMesh != null))
			{
				return -1;
			}
			return smr.sharedMesh.GetBlendShapeIndex(shapeName);
		}

		public static bool PreloadShapeByOriginalIndex(SkinnedMeshRenderer smr, int originalIndex)
		{
			if (smr == null)
			{
				return false;
			}
			DynamicBlendShapeRig rig = GetRig(smr);
			if (rig == null)
			{
				return false;
			}
			if (!rig.IsActiveRuntime)
			{
				return false;
			}
			string nameByOriginalIndex = rig.GetNameByOriginalIndex(originalIndex);
			if (string.IsNullOrEmpty(nameByOriginalIndex) || rig.IsLoaded(nameByOriginalIndex))
			{
				return false;
			}
			rig.StartCoroutine(rig.LoadShapeAsync(nameByOriginalIndex, null));
			return true;
		}
	}
}
