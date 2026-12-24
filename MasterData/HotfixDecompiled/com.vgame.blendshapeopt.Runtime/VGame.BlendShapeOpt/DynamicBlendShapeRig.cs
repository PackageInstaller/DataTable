namespace VGame.BlendShapeOpt
{
	[ExecuteAlways]
	[DisallowMultipleComponent]
	public class DynamicBlendShapeRig : MonoBehaviour
	{
		public enum HeroProcessMode
		{
			OnlyBattle = 1,
			OnlyNonBattle,
			All
		}

		private struct ActiveShape
		{
			public string RegistryKey;

			public BlendShapeData Data;
		}

		private struct Tier1Cache
		{
			public string Name;

			public float FrameWeight;

			public Vector3[] Verts;

			public Vector3[] Normals;

			public Vector3[] Tangents;
		}

		public static bool GlobalEnabled = false;

		public static HeroProcessMode ProcessMode = HeroProcessMode.OnlyNonBattle;

		public static bool TrackUsedShapes = false;

		public static float UsedShapeWeightThreshold = 0.01f;

		[Tooltip("The renderer whose mesh will be replaced with the runtime stripped+dynamic mesh.")]
		public SkinnedMeshRenderer Renderer;

		[Tooltip("Manifest produced by the extractor (defines stripped mesh + per-shape tiers).")]
		public BlendShapeManifest Manifest;

		private bool _activeRuntime;

		private readonly Dictionary<string, ActiveShape> _active = new Dictionary<string, ActiveShape>(8);

		private readonly Dictionary<string, int> _nameToIndex = new Dictionary<string, int>(64);

		private readonly Dictionary<string, float> _pendingWeights = new Dictionary<string, float>(4);

		private Mesh _runtimeMesh;

		private List<Tier1Cache> _tier1Cache;

		private bool _rebuildQueued;

		private readonly HashSet<string> _usedShapes = new HashSet<string>(StringComparer.Ordinal);

		public bool IsActiveRuntime => _activeRuntime;

		public IEnumerable<string> ActiveDynamicShapes => _active.Keys;

		public IReadOnlyCollection<string> UsedShapes => _usedShapes;

		public int UsedShapeCount => _usedShapes.Count;

		public static bool IsBattleHeroId(string characterId)
		{
			if (string.IsNullOrEmpty(characterId) || characterId.Length != 8)
			{
				return false;
			}
			for (int i = 0; i < 8; i++)
			{
				if (characterId[i] < '0' || characterId[i] > '9')
				{
					return false;
				}
			}
			return characterId[4] != '5';
		}

		private void Awake()
		{
			if (Renderer == null)
			{
				Renderer = GetComponentInChildren<SkinnedMeshRenderer>();
			}
			if (Renderer == null)
			{
				UnityEngine.Debug.LogError("[BlendShapeOpt] " + name + ": no SkinnedMeshRenderer assigned.", this);
				enabled = false;
				return;
			}
			BlendShapeBridge.InvalidateCache(Renderer);
			if (!GlobalEnabled)
			{
				_activeRuntime = false;
				return;
			}
			if (Manifest == null || Manifest.StrippedMesh == null)
			{
				UnityEngine.Debug.LogError("[BlendShapeOpt] " + name + ": manifest or its StrippedMesh is missing.", this);
				enabled = false;
				return;
			}
			if (Manifest.SourceVertexCount > 0 && Manifest.SourceVertexCount != Manifest.StrippedMesh.vertexCount)
			{
				UnityEngine.Debug.LogError("[BlendShapeOpt] " + name + ": vertex count mismatch in manifest. " + $"Manifest={Manifest.SourceVertexCount}, StrippedMesh={Manifest.StrippedMesh.vertexCount}.", this);
				enabled = false;
				return;
			}
			_runtimeMesh = UnityEngine.Object.Instantiate(Manifest.StrippedMesh);
			_runtimeMesh.name = Manifest.StrippedMesh.name + "_runtime";
			Renderer.sharedMesh = _runtimeMesh;
			CacheTier1Shapes();
			BuildNameToIndexMap();
			_activeRuntime = true;
		}

		private void OnDestroy()
		{
			if (_activeRuntime)
			{
				foreach (KeyValuePair<string, ActiveShape> item in _active)
				{
					BlendShapeRegistry.Release(item.Value.RegistryKey);
				}
				_active.Clear();
			}
			if (_runtimeMesh != null)
			{
				if (Application.isPlaying)
				{
					UnityEngine.Object.Destroy(_runtimeMesh);
				}
				else
				{
					UnityEngine.Object.DestroyImmediate(_runtimeMesh);
				}
				_runtimeMesh = null;
			}
			if (Renderer != null)
			{
				BlendShapeBridge.InvalidateCache(Renderer);
			}
		}

		private void LateUpdate()
		{
			if (_activeRuntime && _rebuildQueued)
			{
				FlushRebuild();
			}
			if (TrackUsedShapes && Application.isPlaying)
			{
				ScanUsedShapes();
			}
		}

		private void ScanUsedShapes()
		{
			if (Renderer == null)
			{
				return;
			}
			Mesh sharedMesh = Renderer.sharedMesh;
			if (sharedMesh == null)
			{
				return;
			}
			int blendShapeCount = sharedMesh.blendShapeCount;
			float usedShapeWeightThreshold = UsedShapeWeightThreshold;
			for (int i = 0; i < blendShapeCount; i++)
			{
				float blendShapeWeight = Renderer.GetBlendShapeWeight(i);
				if (blendShapeWeight > usedShapeWeightThreshold || blendShapeWeight < 0f - usedShapeWeightThreshold)
				{
					string blendShapeName = sharedMesh.GetBlendShapeName(i);
					if (!string.IsNullOrEmpty(blendShapeName))
					{
						_usedShapes.Add(blendShapeName);
					}
				}
			}
		}

		public bool SetWeight(string shapeName, float weight)
		{
			if (string.IsNullOrEmpty(shapeName))
			{
				return false;
			}
			if (!_activeRuntime)
			{
				return SetWeightOnRendererByName(shapeName, weight);
			}
			if (_nameToIndex.TryGetValue(shapeName, out var value))
			{
				Renderer.SetBlendShapeWeight(value, weight);
				return true;
			}
			BlendShapeManifest.Entry entry = Manifest.FindEntry(shapeName);
			if (entry == null)
			{
				UnityEngine.Debug.LogWarning("[BlendShapeOpt] Unknown shape: '" + shapeName + "'");
				return false;
			}
			if (entry.Tier == BlendShapeTier.Core)
			{
				UnityEngine.Debug.LogWarning("[BlendShapeOpt] Core shape '" + shapeName + "' missing from runtime mesh. Manifest may be out of sync with stripped mesh.");
				return false;
			}
			if (Application.isPlaying)
			{
				_pendingWeights[shapeName] = weight;
				StartCoroutine(LoadShapeAsync(shapeName, null));
				return false;
			}
			if (LoadShapeSync(shapeName) && _nameToIndex.TryGetValue(shapeName, out value))
			{
				Renderer.SetBlendShapeWeight(value, weight);
				return true;
			}
			return false;
		}

		public float GetWeight(string shapeName)
		{
			if (string.IsNullOrEmpty(shapeName))
			{
				return 0f;
			}
			if (!_activeRuntime)
			{
				return GetWeightOnRendererByName(shapeName);
			}
			if (_nameToIndex.TryGetValue(shapeName, out var value))
			{
				return Renderer.GetBlendShapeWeight(value);
			}
			if (!_pendingWeights.TryGetValue(shapeName, out var value2))
			{
				return 0f;
			}
			return value2;
		}

		public bool HasShape(string shapeName)
		{
			if (!_activeRuntime)
			{
				if (Renderer == null || Renderer.sharedMesh == null)
				{
					return false;
				}
				return Renderer.sharedMesh.GetBlendShapeIndex(shapeName) >= 0;
			}
			return _nameToIndex.ContainsKey(shapeName);
		}

		public bool IsLoaded(string shapeName)
		{
			if (!_activeRuntime)
			{
				return HasShape(shapeName);
			}
			return _nameToIndex.ContainsKey(shapeName);
		}

		public void ClearUsedShapes()
		{
			_usedShapes.Clear();
		}

		public void DumpUsedShapes()
		{
			if (_usedShapes.Count == 0)
			{
				UnityEngine.Debug.Log("[BlendShapeOpt] '" + name + "' 使用过的表情: (无)", this);
				return;
			}
			List<string> list = new List<string>(_usedShapes);
			list.Sort(StringComparer.Ordinal);
			UnityEngine.Debug.Log(string.Format("[BlendShapeOpt] '{0}' 使用过的表情 ({1}): {2}", name, list.Count, string.Join(", ", list)), this);
		}

		public int GetIndexByName(string shapeName)
		{
			if (!_activeRuntime)
			{
				if (Renderer == null || Renderer.sharedMesh == null)
				{
					return -1;
				}
				return Renderer.sharedMesh.GetBlendShapeIndex(shapeName);
			}
			if (!_nameToIndex.TryGetValue(shapeName, out var value))
			{
				return -1;
			}
			return value;
		}

		private bool SetWeightOnRendererByName(string shapeName, float weight)
		{
			if (Renderer == null || Renderer.sharedMesh == null)
			{
				return false;
			}
			int blendShapeIndex = Renderer.sharedMesh.GetBlendShapeIndex(shapeName);
			if (blendShapeIndex < 0)
			{
				return false;
			}
			Renderer.SetBlendShapeWeight(blendShapeIndex, weight);
			return true;
		}

		private float GetWeightOnRendererByName(string shapeName)
		{
			if (Renderer == null || Renderer.sharedMesh == null)
			{
				return 0f;
			}
			int blendShapeIndex = Renderer.sharedMesh.GetBlendShapeIndex(shapeName);
			if (blendShapeIndex < 0)
			{
				return 0f;
			}
			return Renderer.GetBlendShapeWeight(blendShapeIndex);
		}

		public string GetNameByOriginalIndex(int originalIndex)
		{
			if (Manifest == null || Manifest.OriginalShapeNames == null)
			{
				return null;
			}
			if ((uint)originalIndex >= (uint)Manifest.OriginalShapeNames.Count)
			{
				return null;
			}
			return Manifest.OriginalShapeNames[originalIndex];
		}

		public bool SetWeightByOriginalIndex(int originalIndex, float weight)
		{
			if (!_activeRuntime)
			{
				if (Renderer == null || Renderer.sharedMesh == null)
				{
					return false;
				}
				if ((uint)originalIndex >= (uint)Renderer.sharedMesh.blendShapeCount)
				{
					return false;
				}
				Renderer.SetBlendShapeWeight(originalIndex, weight);
				return true;
			}
			string nameByOriginalIndex = GetNameByOriginalIndex(originalIndex);
			if (string.IsNullOrEmpty(nameByOriginalIndex))
			{
				return false;
			}
			return SetWeight(nameByOriginalIndex, weight);
		}

		public float GetWeightByOriginalIndex(int originalIndex)
		{
			if (!_activeRuntime)
			{
				if (Renderer == null || Renderer.sharedMesh == null)
				{
					return 0f;
				}
				if ((uint)originalIndex >= (uint)Renderer.sharedMesh.blendShapeCount)
				{
					return 0f;
				}
				return Renderer.GetBlendShapeWeight(originalIndex);
			}
			string nameByOriginalIndex = GetNameByOriginalIndex(originalIndex);
			if (!string.IsNullOrEmpty(nameByOriginalIndex))
			{
				return GetWeight(nameByOriginalIndex);
			}
			return 0f;
		}

		public void ClearAllWeights()
		{
			if (Renderer == null)
			{
				return;
			}
			Mesh sharedMesh = Renderer.sharedMesh;
			if (!(sharedMesh == null))
			{
				int blendShapeCount = sharedMesh.blendShapeCount;
				for (int i = 0; i < blendShapeCount; i++)
				{
					Renderer.SetBlendShapeWeight(i, 0f);
				}
				if (_activeRuntime)
				{
					_pendingWeights.Clear();
				}
			}
		}

		public bool LoadShapeSync(string shapeName)
		{
			if (string.IsNullOrEmpty(shapeName))
			{
				return false;
			}
			if (!_activeRuntime)
			{
				if (Renderer == null || Renderer.sharedMesh == null)
				{
					return false;
				}
				return Renderer.sharedMesh.GetBlendShapeIndex(shapeName) >= 0;
			}
			BlendShapeManifest.Entry entry = ((Manifest != null) ? Manifest.FindEntry(shapeName) : null);
			if (entry == null)
			{
				UnityEngine.Debug.LogWarning("[BlendShapeOpt] LoadShapeSync: unknown shape '" + shapeName + "'");
				return false;
			}
			if (entry.Tier == BlendShapeTier.Core)
			{
				return _nameToIndex.ContainsKey(shapeName);
			}
			if (_active.ContainsKey(shapeName))
			{
				return true;
			}
			string text = ((!string.IsNullOrEmpty(entry.AssetPath)) ? entry.AssetPath : shapeName);
			BlendShapeData blendShapeData = BlendShapeRegistry.AcquireSync(text);
			if (blendShapeData == null)
			{
				UnityEngine.Debug.LogError("[BlendShapeOpt] LoadShapeSync failed for '" + shapeName + "' (key='" + text + "')");
				return false;
			}
			_active[shapeName] = new ActiveShape
			{
				RegistryKey = text,
				Data = blendShapeData
			};
			QueueRebuild();
			FlushRebuild();
			return true;
		}

		public int LoadShapesSync(IEnumerable<string> shapeNames)
		{
			if (shapeNames == null)
			{
				return 0;
			}
			if (!_activeRuntime)
			{
				int num = 0;
				if (Renderer != null && Renderer.sharedMesh != null)
				{
					foreach (string shapeName in shapeNames)
					{
						if (!string.IsNullOrEmpty(shapeName) && Renderer.sharedMesh.GetBlendShapeIndex(shapeName) >= 0)
						{
							num++;
						}
					}
				}
				return num;
			}
			int num2 = 0;
			bool flag = false;
			foreach (string shapeName2 in shapeNames)
			{
				if (string.IsNullOrEmpty(shapeName2))
				{
					continue;
				}
				BlendShapeManifest.Entry entry = ((Manifest != null) ? Manifest.FindEntry(shapeName2) : null);
				if (entry == null)
				{
					UnityEngine.Debug.LogWarning("[BlendShapeOpt] LoadShapesSync: unknown shape '" + shapeName2 + "'");
					continue;
				}
				if (entry.Tier == BlendShapeTier.Core)
				{
					if (_nameToIndex.ContainsKey(shapeName2))
					{
						num2++;
					}
					continue;
				}
				if (_active.ContainsKey(shapeName2))
				{
					num2++;
					continue;
				}
				string text = ((!string.IsNullOrEmpty(entry.AssetPath)) ? entry.AssetPath : shapeName2);
				BlendShapeData blendShapeData = BlendShapeRegistry.AcquireSync(text);
				if (blendShapeData == null)
				{
					UnityEngine.Debug.LogError("[BlendShapeOpt] LoadShapesSync failed for '" + shapeName2 + "' (key='" + text + "')");
				}
				else
				{
					_active[shapeName2] = new ActiveShape
					{
						RegistryKey = text,
						Data = blendShapeData
					};
					flag = true;
					num2++;
				}
			}
			if (flag)
			{
				QueueRebuild();
				FlushRebuild();
			}
			return num2;
		}

		public IEnumerator LoadShapeAsync(string shapeName, Action onComplete)
		{
			if (!_activeRuntime)
			{
				onComplete?.Invoke();
				yield break;
			}
			yield return AcquireOne(shapeName);
			QueueRebuild();
			yield return null;
			onComplete?.Invoke();
		}

		public IEnumerator LoadShapesAsync(IEnumerable<string> shapeNames, Action onComplete)
		{
			if (!_activeRuntime)
			{
				onComplete?.Invoke();
				yield break;
			}
			int pending = 0;
			bool flag = false;
			foreach (string shapeName in shapeNames)
			{
				pending++;
				flag = true;
				StartCoroutine(AcquireOneCounted(shapeName, () =>
				{
					pending--;
				}));
			}
			if (!flag)
			{
				onComplete?.Invoke();
				yield break;
			}
			while (pending > 0)
			{
				yield return null;
			}
			QueueRebuild();
			yield return null;
			onComplete?.Invoke();
		}

		public IEnumerator PreloadTierAsync(BlendShapeTier tier, Action onComplete = null)
		{
			if (!_activeRuntime || tier == BlendShapeTier.Core)
			{
				onComplete?.Invoke();
				yield break;
			}
			List<string> list = new List<string>();
			foreach (BlendShapeManifest.Entry entry in Manifest.Entries)
			{
				if (entry.Tier == tier && !string.IsNullOrEmpty(entry.AssetPath))
				{
					list.Add(entry.ShapeName);
				}
			}
			yield return LoadShapesAsync(list, onComplete);
		}

		public void UnloadShape(string shapeName)
		{
			if (_activeRuntime && !string.IsNullOrEmpty(shapeName) && _active.TryGetValue(shapeName, out var value))
			{
				BlendShapeRegistry.Release(value.RegistryKey);
				_active.Remove(shapeName);
				_pendingWeights.Remove(shapeName);
				QueueRebuild();
			}
		}

		public void ReleaseTier(BlendShapeTier tier)
		{
			if (!_activeRuntime || tier == BlendShapeTier.Core)
			{
				return;
			}
			List<string> list = new List<string>();
			foreach (string key in _active.Keys)
			{
				BlendShapeManifest.Entry entry = Manifest.FindEntry(key);
				if (entry != null && entry.Tier == tier)
				{
					list.Add(key);
				}
			}
			foreach (string item in list)
			{
				if (_active.TryGetValue(item, out var value))
				{
					BlendShapeRegistry.Release(value.RegistryKey);
				}
				_active.Remove(item);
				_pendingWeights.Remove(item);
			}
			if (list.Count > 0)
			{
				QueueRebuild();
			}
		}

		private IEnumerator AcquireOne(string shapeName)
		{
			BlendShapeManifest.Entry entry = Manifest.FindEntry(shapeName);
			if (entry == null)
			{
				UnityEngine.Debug.LogWarning("[BlendShapeOpt] AcquireOne: unknown shape '" + shapeName + "'");
			}
			else
			{
				if (entry.Tier == BlendShapeTier.Core || _active.ContainsKey(shapeName))
				{
					yield break;
				}
				string key = ((!string.IsNullOrEmpty(entry.AssetPath)) ? entry.AssetPath : shapeName);
				BlendShapeData loaded = null;
				yield return BlendShapeRegistry.AcquireAsync(key, (BlendShapeData d) =>
				{
					loaded = d;
				});
				if (loaded != null)
				{
					if (_active.ContainsKey(shapeName))
					{
						BlendShapeRegistry.Release(key);
						yield break;
					}
					_active[shapeName] = new ActiveShape
					{
						RegistryKey = key,
						Data = loaded
					};
				}
			}
		}

		private IEnumerator AcquireOneCounted(string shapeName, Action onDone)
		{
			yield return AcquireOne(shapeName);
			onDone?.Invoke();
		}

		private void QueueRebuild()
		{
			_rebuildQueued = true;
		}

		private void FlushRebuild()
		{
			_rebuildQueued = false;
			string text = "";
			if (BlendShapeOptPrefs.VerboseLogging)
			{
				foreach (KeyValuePair<string, ActiveShape> item in _active)
				{
					text = text + ((text.Length == 0) ? "" : ",") + item.Key;
				}
				UnityEngine.Debug.Log("BSLOG [FlushRebuild] on '" + name + "': " + $"{_active.Count} dynamic shape(s), " + $"{_tier1Cache?.Count ?? 0} Tier1 active=[{text}]\n" + Environment.StackTrace, this);
			}
			Dictionary<string, float> dictionary = new Dictionary<string, float>(_runtimeMesh.blendShapeCount);
			for (int i = 0; i < _runtimeMesh.blendShapeCount; i++)
			{
				dictionary[_runtimeMesh.GetBlendShapeName(i)] = Renderer.GetBlendShapeWeight(i);
			}
			_runtimeMesh.ClearBlendShapes();
			for (int j = 0; j < _tier1Cache.Count; j++)
			{
				Tier1Cache tier1Cache = _tier1Cache[j];
				_runtimeMesh.AddBlendShapeFrame(tier1Cache.Name, tier1Cache.FrameWeight, tier1Cache.Verts, tier1Cache.Normals, tier1Cache.Tangents);
			}
			int vertexCount = _runtimeMesh.vertexCount;
			foreach (KeyValuePair<string, ActiveShape> item2 in _active)
			{
				BlendShapeData data = item2.Value.Data;
				if (data.VertexCount != vertexCount)
				{
					UnityEngine.Debug.LogError("[BlendShapeOpt] Vertex count mismatch for shape '" + item2.Key + "': " + $"data has {data.VertexCount}, mesh has {vertexCount}. Skipping.");
					continue;
				}
				data.ExpandToDense(out var denseVerts, out var denseNormals, out var denseTangents);
				_runtimeMesh.AddBlendShapeFrame(item2.Key, data.FrameWeight, denseVerts, denseNormals, denseTangents);
			}
			BuildNameToIndexMap();
			for (int k = 0; k < _runtimeMesh.blendShapeCount; k++)
			{
				string blendShapeName = _runtimeMesh.GetBlendShapeName(k);
				if (_pendingWeights.TryGetValue(blendShapeName, out var value))
				{
					Renderer.SetBlendShapeWeight(k, value);
					_pendingWeights.Remove(blendShapeName);
				}
				else if (dictionary.TryGetValue(blendShapeName, out value))
				{
					Renderer.SetBlendShapeWeight(k, value);
				}
			}
		}

		private void CacheTier1Shapes()
		{
			int blendShapeCount = _runtimeMesh.blendShapeCount;
			int vertexCount = _runtimeMesh.vertexCount;
			_tier1Cache = new List<Tier1Cache>(blendShapeCount);
			for (int i = 0; i < blendShapeCount; i++)
			{
				int blendShapeFrameCount = _runtimeMesh.GetBlendShapeFrameCount(i);
				if (blendShapeFrameCount != 0)
				{
					int frameIndex = blendShapeFrameCount - 1;
					Vector3[] array = new Vector3[vertexCount];
					Vector3[] array2 = new Vector3[vertexCount];
					Vector3[] array3 = new Vector3[vertexCount];
					_runtimeMesh.GetBlendShapeFrameVertices(i, frameIndex, array, array2, array3);
					_tier1Cache.Add(new Tier1Cache
					{
						Name = _runtimeMesh.GetBlendShapeName(i),
						FrameWeight = _runtimeMesh.GetBlendShapeFrameWeight(i, frameIndex),
						Verts = array,
						Normals = array2,
						Tangents = array3
					});
				}
			}
		}

		private void BuildNameToIndexMap()
		{
			_nameToIndex.Clear();
			for (int i = 0; i < _runtimeMesh.blendShapeCount; i++)
			{
				_nameToIndex[_runtimeMesh.GetBlendShapeName(i)] = i;
			}
		}
	}
}
