public class CapsuleAOManager
{
	private sealed class PerCameraAOData
	{
		public readonly Camera camera;

		public readonly AOShaderData shaderData = new AOShaderData();

		public readonly Plane[] frustumPlanes = new Plane[6];

		public CapsuleAOItem[] selectedItems = new CapsuleAOItem[8];

		public CapsuleAOItem[] scratchSelectedItems = new CapsuleAOItem[8];

		public int selectedCount = -1;

		public ulong lastBuiltSourceVersion = (ulong)-1;

		public int lastUsedFrame;

		public PerCameraAOData(Camera camera)
		{
			this.camera = camera;
		}
	}

	public class AOShaderData
	{
		public ulong version;

		public int characterCount;

		public Vector4[] posAndDistanceArray = new Vector4[8];

		public Vector4[] shadowParamsArray = new Vector4[8];

		public Vector4[] lightDirectionArray = new Vector4[8];

		public float[] startIDArray = new float[8];

		public float[] endIDArray = new float[8];

		public float[] shadowStartIDArray = new float[8];

		public float[] shadowEndIDArray = new float[8];

		public Vector4[] centerRadiusArray = new Vector4[128];

		public Vector4[] offsetDistanceArray = new Vector4[ExprUtility.Multiply((1057169443), (1866974592))];
	}

	[Serializable]
	public struct AOCharacter
	{
		public Vector4 posAndDistance;

		public Vector4 shadowParams;

		public Vector4 lightDirection;

		public Bounds cullingBounds;

		public int startID;

		public int endID;

		public List<AOCapsule> capsules;
	}

	[Serializable]
	public struct AOCapsule
	{
		public Vector4 centerAndRadius;

		public Vector4 offsetAndHeight;

		public bool castsShadow;
	}

	public static CapsuleAOManager instance;

	public const float UpdateIntervel = 0.1f;

	private const int ARRAY_CHARACTER_COUNT = 8;

	private const int CAPSULE_COUNT_PER_CHARACTER = 16;

	private const int ARRAY_COLLIDER_COUNT = 128;

	private const float MAX_CULLING_CAPSULE_RADIUS_SCALE = 2f;

	private const float CHARACTER_BOUNDS_PADDING = 3f;

	private const int CAMERA_CACHE_CLEANUP_INTERVAL_FRAMES = 300;

	private const int CAMERA_CACHE_STALE_FRAMES = 1800;

	private Dictionary<CapsuleAOItem, AOCharacter> capsuleAOCharacterDic = new Dictionary<CapsuleAOItem, AOCharacter>(8);

	private List<AOCapsule> capsules = new List<AOCapsule>(128);

	private List<AOCapsule> shadowCapsules = new List<AOCapsule>(16);

	private List<AOCapsule> occlusionOnlyCapsules = new List<AOCapsule>(16);

	private AOShaderData aoShaderData = new AOShaderData();

	private bool aoShaderDataDirty = true;

	private ulong sourceVersion;

	private ulong aoShaderDataVersion;

	private List<AOCharacter> tempCharacterList = new List<AOCharacter>(8);

	private readonly Dictionary<int, PerCameraAOData> perCameraData = new Dictionary<int, PerCameraAOData>(2);

	private readonly List<int> staleCameraIds = new List<int>(2);

	private int nextCameraCacheCleanupFrame;

	private UniversalRenderPipelineAsset cacheRenderPipeline;

	private CapsuleAORenderFeature cacheCapsuleAOFeature;

	private AOFusionRendererFeature aoFusionRendererFeature;

	static CapsuleAOManager()
	{
		if (instance == null)
		{
			instance = new CapsuleAOManager();
		}
	}

	public bool IsEnabled()
	{
		UniversalRenderPipelineAsset universalRenderPipelineAsset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
		if ((object)cacheRenderPipeline != universalRenderPipelineAsset)
		{
			cacheRenderPipeline = universalRenderPipelineAsset;
			aoFusionRendererFeature = null;
		}
		if ((UnityEngine.Object)(cacheRenderPipeline) == (UnityEngine.Object)(null))
		{
			return false;
		}
		if ((UnityEngine.Object)(aoFusionRendererFeature) == (UnityEngine.Object)(null))
		{
			ScriptableRenderer scriptableRenderer = ((UniversalRenderPipelineAsset)(cacheRenderPipeline)).scriptableRenderer;
			object obj;
			if (scriptableRenderer == null)
			{
				obj = null;
			}
			else
			{
				List<ScriptableRendererFeature> list = ((ScriptableRenderer)(scriptableRenderer)).rendererFeatures;
				obj = ((list != null) ? ((IEnumerable<AOFusionRendererFeature>)(((IEnumerable)(list)).OfType<AOFusionRendererFeature>())).FirstOrDefault() : null);
			}
			aoFusionRendererFeature = (AOFusionRendererFeature)obj;
		}
		if ((UnityEngine.Object)(aoFusionRendererFeature) != (UnityEngine.Object)(null))
		{
			return aoFusionRendererFeature.settings.enable;
		}
		return false;
	}

	public void EnsureRegistered(CapsuleAOItem item)
	{
		if (!(UnityEngine.Object)(item) == (UnityEngine.Object)(null))
		{
			if (!capsuleAOCharacterDic.TryGetValue(item, out var value))
			{
				((CapsuleAOManager)(this)).AddCapsule((CapsuleAOItem)(item));
			}
			else if (value.capsules == null || value.capsules.Count == 0)
			{
				((CapsuleAOManager)(this)).UpdateCapsule((CapsuleAOItem)(item));
			}
		}
	}

	public void ClearRegistry()
	{
		capsuleAOCharacterDic.Clear();
		perCameraData.Clear();
		tempCharacterList.Clear();
		capsules.Clear();
		shadowCapsules.Clear();
		occlusionOnlyCapsules.Clear();
		((CapsuleAOManager)(this)).MarkAOShaderDataDirty();
	}

	public void AddCapsule(CapsuleAOItem item)
	{
		if ((UnityEngine.Object)(item) == (UnityEngine.Object)(null))
		{
			UnityEngine.Debug.LogWarning(("CapsuleAOManager: Attempted to add null capsule item"));
			return;
		}
		if (!capsuleAOCharacterDic.ContainsKey(item))
		{
			capsuleAOCharacterDic.Add(item, new AOCharacter
			{
				capsules = new List<AOCapsule>(16),
				shadowParams = new Vector4(1f, 2f, 0f, 0f),
				lightDirection = new Vector4(0f, 0f, 1f, 0f)
			});
			((CapsuleAOManager)(this)).MarkAOShaderDataDirty();
		}
		((CapsuleAOManager)(this)).UpdateCapsule((CapsuleAOItem)(item));
	}

	public void RemoveCapsule(CapsuleAOItem item)
	{
		if ((object)item == null)
		{
			UnityEngine.Debug.LogWarning(("CapsuleAOManager: Attempted to remove null capsule item"));
		}
		else if (capsuleAOCharacterDic.Remove(item))
		{
			((CapsuleAOManager)(this)).MarkAOShaderDataDirty();
		}
	}

	public unsafe void UpdateCapsule(CapsuleAOItem item)
	{
		if ((UnityEngine.Object)(item) == (UnityEngine.Object)(null))
		{
			UnityEngine.Debug.LogWarning(("CapsuleAOManager: Attempted to update null capsule item"));
		}
		else
		{
			if (!capsuleAOCharacterDic.TryGetValue(item, out var value))
			{
				return;
			}
			if ((UnityEngine.Object)(((UnityEngine.Component)(item)).transform) == (UnityEngine.Object)(null))
			{
				UnityEngine.Debug.LogWarning(("CapsuleAOManager: Item transform is null for " + ((UnityEngine.Object)(item)).name));
				return;
			}
			Vector3 center = ((Transform)(((UnityEngine.Component)(item)).transform)).position;
			Vector4 vector = new Vector4(center.x, center.y, center.z, item.distance);
			bool flag = !((Vector4*)((nint)(&value.posAndDistance)))->Equals((vector));
			value.posAndDistance = vector;
			if (value.capsules == null)
			{
				value.capsules = new List<AOCapsule>(16);
				flag = true;
			}
			int num = 0;
			bool flag2 = false;
			Vector3 vector2 = default;
			Vector3 vector3 = default;
			if (item.capsuleColliders != null)
			{
				CapsuleCollider[] capsuleColliders = item.capsuleColliders;
				foreach (CapsuleCollider capsuleCollider in capsuleColliders)
				{
					if ((UnityEngine.Object)(capsuleCollider) == (UnityEngine.Object)(null))
					{
						continue;
					}
					AOCapsule aOCapsule = ((CapsuleAOManager)(this)).CapsuleColliderToCapsule((CapsuleCollider)(capsuleCollider));
					CapsuleAOManager.EncapsulateCapsuleBounds(ref *(Vector3*)((UIntPtr)(&vector2)), ref *(Vector3*)((UIntPtr)(&vector3)), ref *(bool*)((UIntPtr)(&flag2)), (aOCapsule));
					if (num < value.capsules.Count)
					{
						if (!CapsuleAOManager.CapsuleEquals((value.capsules[num]), (aOCapsule)))
						{
							value.capsules[num] = aOCapsule;
							flag = true;
						}
					}
					else
					{
						value.capsules.Add(aOCapsule);
						flag = true;
					}
					num++;
				}
			}
			if (num < value.capsules.Count)
			{
				value.capsules.RemoveRange(num, value.capsules.Count - num);
				flag = true;
			}
			Bounds bounds;
			if (flag2)
			{
				Vector3 vector4 = (Vector3.one) * (3f);
				bounds = default;
				((Bounds*)((nint)(&bounds)))->SetMinMax(((vector2) - (vector4)), ((vector3) + (vector4)));
			}
			else
			{
				bounds = new Bounds(center, Vector3.zero);
			}
			if (!((Bounds*)((nint)(&value.cullingBounds)))->Equals((bounds)))
			{
				value.cullingBounds = bounds;
				flag = true;
			}
			if (flag)
			{
				capsuleAOCharacterDic[item] = value;
				((CapsuleAOManager)(this)).MarkAOShaderDataDirty();
			}
		}
	}

	public AOShaderData GetAOShaderData()
	{
		if (!aoShaderDataDirty)
		{
			return aoShaderData;
		}
		tempCharacterList.Clear();
		foreach (KeyValuePair<CapsuleAOItem, AOCharacter> item in capsuleAOCharacterDic)
		{
			if (CapsuleAOManager.IsValidCharacter((CapsuleAOItem)(item.Key), (item.Value)))
			{
				tempCharacterList.Add(item.Value);
				if (tempCharacterList.Count >= 8)
				{
					break;
				}
			}
		}
		((CapsuleAOManager)(this)).PackAOShaderData((CapsuleAOManager.AOShaderData)(aoShaderData), (List<CapsuleAOManager.AOCharacter>)(tempCharacterList));
		aoShaderDataDirty = false;
		aoShaderData.version = ((CapsuleAOManager)(this)).NextAOShaderDataVersion();
		return aoShaderData;
	}

	public AOShaderData GetAOShaderData(Camera camera)
	{
		if ((UnityEngine.Object)(camera) == (UnityEngine.Object)(null))
		{
			return ((CapsuleAOManager)(this)).GetAOShaderData();
		}
		((CapsuleAOManager)(this)).CleanupCameraCachesIfNeeded();
		int key = ((UnityEngine.Object)(camera)).GetInstanceID();
		if (!perCameraData.TryGetValue(key, out var value) || (object)value.camera != camera)
		{
			value = new PerCameraAOData(camera);
			perCameraData[key] = value;
		}
		value.lastUsedFrame = Time.frameCount;
		GeometryUtility.CalculateFrustumPlanes((Camera)(camera), (value.frustumPlanes));
		int num = ((CapsuleAOManager)(this)).CollectVisibleCharacters((value.frustumPlanes), (value.scratchSelectedItems));
		bool flag = !CapsuleAOManager.IsSameSelection((value.selectedItems), (value.selectedCount), (value.scratchSelectedItems), (num));
		if ((value.lastBuiltSourceVersion != sourceVersion) | flag)
		{
			((CapsuleAOManager)(this)).RebuildCameraAOShaderData((CapsuleAOManager.AOShaderData)(value.shaderData), (value.scratchSelectedItems), (num));
			value.shaderData.version = ((CapsuleAOManager)(this)).NextAOShaderDataVersion();
			value.lastBuiltSourceVersion = sourceVersion;
			value.selectedCount = num;
			CapsuleAOItem[] selectedItems = value.selectedItems;
			value.selectedItems = value.scratchSelectedItems;
			value.scratchSelectedItems = selectedItems;
			for (int i = num; i < 8; i++)
			{
				value.selectedItems[i] = null;
			}
			for (int j = 0; j < 8; j++)
			{
				value.scratchSelectedItems[j] = null;
			}
		}
		return value.shaderData;
	}

	private int CollectVisibleCharacters(Plane[] frustumPlanes, CapsuleAOItem[] result)
	{
		int num = 0;
		foreach (KeyValuePair<CapsuleAOItem, AOCharacter> item in capsuleAOCharacterDic)
		{
			if (CapsuleAOManager.IsValidCharacter((CapsuleAOItem)(item.Key), (item.Value)) && GeometryUtility.TestPlanesAABB((frustumPlanes), (item.Value.cullingBounds)))
			{
				result[num++] = item.Key;
				if (num >= 8)
				{
					break;
				}
			}
		}
		return num;
	}

	private void RebuildCameraAOShaderData(AOShaderData target, CapsuleAOItem[] selectedItems, int selectedCount)
	{
		tempCharacterList.Clear();
		for (int i = 0; i < selectedCount; i++)
		{
			if (capsuleAOCharacterDic.TryGetValue(selectedItems[i], out var value) && CapsuleAOManager.IsValidCharacter((CapsuleAOItem)(selectedItems[i]), (value)))
			{
				tempCharacterList.Add(value);
			}
		}
		((CapsuleAOManager)(this)).PackAOShaderData((CapsuleAOManager.AOShaderData)(target), (List<CapsuleAOManager.AOCharacter>)(tempCharacterList));
	}

	private void PackAOShaderData(AOShaderData target, List<AOCharacter> characters)
	{
		capsules.Clear();
		int num = 0;
		for (int i = 0; i < characters.Count; i++)
		{
			if (num >= 8)
			{
				break;
			}
			AOCharacter aOCharacter = characters[i];
			int val = Math.Min(aOCharacter.capsules.Count, 16);
			val = Math.Min(val, 128 - capsules.Count);
			if (val <= 0)
			{
				continue;
			}
			shadowCapsules.Clear();
			occlusionOnlyCapsules.Clear();
			for (int j = 0; j < val; j++)
			{
				if (aOCharacter.capsules[j].castsShadow)
				{
					shadowCapsules.Add(aOCharacter.capsules[j]);
				}
				else
				{
					occlusionOnlyCapsules.Add(aOCharacter.capsules[j]);
				}
			}
			int count = capsules.Count;
			int num2 = count;
			capsules.AddRange(shadowCapsules);
			int count2 = capsules.Count;
			capsules.AddRange(occlusionOnlyCapsules);
			int count3 = capsules.Count;
			target.posAndDistanceArray[num] = aOCharacter.posAndDistance;
			Vector4 shadowParams = aOCharacter.shadowParams;
			shadowParams.z = 1f;
			target.shadowParamsArray[num] = shadowParams;
			target.lightDirectionArray[num] = aOCharacter.lightDirection;
			target.startIDArray[num] = count;
			target.endIDArray[num] = count3;
			target.shadowStartIDArray[num] = num2;
			target.shadowEndIDArray[num] = count2;
			num++;
		}
		target.characterCount = num;
		for (int k = num; k < 8; k++)
		{
			Vector4 vector = target.shadowParamsArray[k];
			vector.z = 0f;
			target.shadowParamsArray[k] = vector;
			target.startIDArray[k] = 0f;
			target.endIDArray[k] = 0f;
			target.shadowStartIDArray[k] = 0f;
			target.shadowEndIDArray[k] = 0f;
		}
		int count4 = capsules.Count;
		for (int l = 0; l < count4; l++)
		{
			target.centerRadiusArray[l] = capsules[l].centerAndRadius;
			target.offsetDistanceArray[l] = capsules[l].offsetAndHeight;
		}
	}

	private static bool IsValidCharacter(CapsuleAOItem item, AOCharacter character)
	{
		if ((UnityEngine.Object)(item) != (UnityEngine.Object)(null) && ((CapsuleAOItem)(item)).Show && character.capsules != null)
		{
			return character.capsules.Count > 0;
		}
		return false;
	}

	private static bool IsSameSelection(CapsuleAOItem[] previous, int previousCount, CapsuleAOItem[] current, int currentCount)
	{
		if (previousCount != currentCount)
		{
			return false;
		}
		for (int i = 0; i < currentCount; i++)
		{
			if ((object)previous[i] != current[i])
			{
				return false;
			}
		}
		return true;
	}

	private ulong NextAOShaderDataVersion()
	{
		return ++aoShaderDataVersion;
	}

	private void CleanupCameraCachesIfNeeded()
	{
		int num = Time.frameCount;
		if (num < nextCameraCacheCleanupFrame)
		{
			return;
		}
		nextCameraCacheCleanupFrame = num + 300;
		staleCameraIds.Clear();
		foreach (KeyValuePair<int, PerCameraAOData> perCameraDatum in perCameraData)
		{
			if ((UnityEngine.Object)(perCameraDatum.Value.camera) == (UnityEngine.Object)(null) || num - perCameraDatum.Value.lastUsedFrame > 1800)
			{
				staleCameraIds.Add(perCameraDatum.Key);
			}
		}
		for (int i = 0; i < staleCameraIds.Count; i++)
		{
			perCameraData.Remove(staleCameraIds[i]);
		}
	}

	public unsafe void SetCharacterSettings(CapsuleAOItem item, float shadowIntensity, float shadowSharpness, Vector3 lightDirection)
	{
		if ((UnityEngine.Object)(item) == (UnityEngine.Object)(null) || !capsuleAOCharacterDic.TryGetValue(item, out var value))
		{
			return;
		}
		Vector4 vector = new Vector4(1f - shadowIntensity, shadowSharpness, 1f, 0f);
		Vector4 vector2 = new Vector4(lightDirection.x, lightDirection.y, lightDirection.z, 0f);
		if (!((Vector4*)((nint)(&value.shadowParams)))->Equals((vector)) || !((Vector4*)((nint)(&value.lightDirection)))->Equals((vector2)))
		{
			value.shadowParams = vector;
			value.lightDirection = vector2;
			capsuleAOCharacterDic[item] = value;
			if (((CapsuleAOItem)(item)).Show && value.capsules != null && value.capsules.Count > 0)
			{
				((CapsuleAOManager)(this)).MarkAOShaderDataDirty();
			}
		}
	}

	private AOCapsule CapsuleColliderToCapsule(CapsuleCollider collider)
	{
		if ((UnityEngine.Object)(collider) == (UnityEngine.Object)(null))
		{
			UnityEngine.Debug.LogWarning(("CapsuleAOManager: Attempted to convert null capsule collider"));
			return default;
		}
		if ((UnityEngine.Object)(((UnityEngine.Component)(collider)).transform) == (UnityEngine.Object)(null))
		{
			UnityEngine.Debug.LogWarning(("CapsuleAOManager: Collider transform is null"));
			return default;
		}
		float x = ((Transform)(((UnityEngine.Component)(collider)).transform)).lossyScale.x;
		Vector3 vector = (((Transform)(((UnityEngine.Component)(collider)).transform)).rotation) * ((((CapsuleCollider)(collider)).center) * (x));
		Vector3 vector2 = (((Transform)(((UnityEngine.Component)(collider)).transform)).position) + (vector);
		float w = ((CapsuleCollider)(collider)).radius * x;
		float num = (((CapsuleCollider)(collider)).height / 2f - ((CapsuleCollider)(collider)).radius) * x;
		return new AOCapsule
		{
			centerAndRadius = 
			{
				x = vector2.x,
				y = vector2.y,
				z = vector2.z,
				w = w
			},
			offsetAndHeight = (Vector4)(((CapsuleCollider)(collider)).direction switch
			{
				0 => (((Transform)(((UnityEngine.Component)(collider)).transform)).right) * (num), 
				1 => (((Transform)(((UnityEngine.Component)(collider)).transform)).up) * (num), 
				2 => (((Transform)(((UnityEngine.Component)(collider)).transform)).forward) * (num), 
				_ => (((Transform)(((UnityEngine.Component)(collider)).transform)).up) * (num), 
			}),
			castsShadow = CapsuleAOManager.IsCapsuleShadowCollider((string)(((UnityEngine.Object)(collider)).name))
		};
	}

	private static void EncapsulateCapsuleBounds(ref Vector3 min, ref Vector3 max, ref bool initialized, AOCapsule capsule)
	{
		Vector3 vector = new Vector3(capsule.centerAndRadius.x, capsule.centerAndRadius.y, capsule.centerAndRadius.z);
		Vector3 vector2 = new Vector3(capsule.offsetAndHeight.x, capsule.offsetAndHeight.y, capsule.offsetAndHeight.z);
		float num = Mathf.Abs((capsule.centerAndRadius.w)) * 2f;
		Vector3 vector3 = new Vector3(Mathf.Abs((vector2.x)) + num, Mathf.Abs((vector2.y)) + num, Mathf.Abs((vector2.z)) + num);
		Vector3 vector4 = (vector) - (vector3);
		Vector3 vector5 = (vector) + (vector3);
		if (!initialized)
		{
			min = vector4;
			max = vector5;
			initialized = true;
		}
		else
		{
			min = Vector3.Min((min), (vector4));
			max = Vector3.Max((max), (vector5));
		}
	}

	private unsafe static bool CapsuleEquals(AOCapsule lhs, AOCapsule rhs)
	{
		if (((Vector4*)((nint)(&lhs.centerAndRadius)))->Equals((rhs.centerAndRadius)) && ((Vector4*)((nint)(&lhs.offsetAndHeight)))->Equals((rhs.offsetAndHeight)))
		{
			return lhs.castsShadow == rhs.castsShadow;
		}
		return false;
	}

	private void MarkAOShaderDataDirty()
	{
		aoShaderDataDirty = true;
		sourceVersion++;
	}

	private static bool IsCapsuleShadowCollider(string colliderName)
	{
		if (!string.Equals(colliderName, "Left foot", StringComparison.OrdinalIgnoreCase) && !string.Equals(colliderName, "Left calf", StringComparison.OrdinalIgnoreCase) && !string.Equals(colliderName, "Right foot", StringComparison.OrdinalIgnoreCase))
		{
			return string.Equals(colliderName, "Right calf", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}
}
