namespace VGame.BlendShapeOpt
{
	[CreateAssetMenu(fileName = "AnimationClipBlendShapeIndex", menuName = "VGame/BlendShape/AnimationClip BlendShape Index")]
	public class AnimationClipBlendShapeIndex : ScriptableObject
	{
		[Serializable]
		public class Entry
		{
			[Tooltip("AnimationClip.name — unique across the project.")]
			public string ClipName;

			[Tooltip("All blendshape names this clip's curves drive (extracted from blendShape.* curve bindings).")]
			public string[] BlendShapeNames;
		}

		[Serializable]
		public class ShapeRef
		{
			public string ShapeName;

			public int RefCount;
		}

		[Serializable]
		public class CharacterShapeRefs
		{
			public string CharacterId;

			public int AnimCount;

			public List<ShapeRef> Shapes = new List<ShapeRef>();
		}

		[Tooltip("One entry per AnimationClip that drives blendshapes. Rebuilt by the baker.")]
		public List<Entry> Entries = new List<Entry>();

		[Tooltip("Blendshape ref counts from clips NOT tied to a specific character (treated as shared/common animations). Used by Tier auto-assignment.")]
		public List<ShapeRef> CommonShapeRefs = new List<ShapeRef>();

		[Tooltip("Blendshape ref counts bucketed by character ID, derived from clip filenames.")]
		public List<CharacterShapeRefs> PerCharacterShapeRefs = new List<CharacterShapeRefs>();

		[NonSerialized]
		private Dictionary<string, string[]> _byName;

		[NonSerialized]
		private bool _indexBuilt;

		private static AnimationClipBlendShapeIndex s_instance;

		private static bool s_addressableTried;

		public const string AddressableAddress = "BlendShapesCfg/AnimationClipBlendShapeIndex";

		public static AnimationClipBlendShapeIndex Instance
		{
			get
			{
				if (s_instance != null)
				{
					return s_instance;
				}
				if (!DynamicBlendShapeRig.GlobalEnabled)
				{
					return null;
				}
				if (!s_addressableTried)
				{
					s_addressableTried = true;
					s_instance = TryLoadAddressableSync();
					_ = s_instance != null;
					return s_instance;
				}
				return s_instance;
			}
			set
			{
				s_instance = value;
			}
		}

		public static IEnumerator PreloadAsync(Action<AnimationClipBlendShapeIndex> onComplete = null)
		{
			if (s_instance != null)
			{
				onComplete?.Invoke(s_instance);
				yield break;
			}
			AsyncOperationHandle<AnimationClipBlendShapeIndex> handle = default;
			bool flag = false;
			try
			{
				handle = Addressables.LoadAssetAsync<AnimationClipBlendShapeIndex>("BlendShapesCfg/AnimationClipBlendShapeIndex");
				flag = true;
			}
			catch (Exception)
			{
			}
			if (flag)
			{
				yield return handle;
				if (handle.Status == AsyncOperationStatus.Succeeded && handle.Result != null)
				{
					s_instance = handle.Result;
					s_addressableTried = true;
				}
				else if (handle.IsValid())
				{
					Addressables.Release(handle);
				}
			}
			onComplete?.Invoke(s_instance);
		}

		private static AnimationClipBlendShapeIndex TryLoadAddressableSync()
		{
			try
			{
				AsyncOperationHandle<AnimationClipBlendShapeIndex> handle = Addressables.LoadAssetAsync<AnimationClipBlendShapeIndex>("BlendShapesCfg/AnimationClipBlendShapeIndex");
				AnimationClipBlendShapeIndex animationClipBlendShapeIndex = handle.WaitForCompletion();
				if (handle.Status == AsyncOperationStatus.Succeeded && animationClipBlendShapeIndex != null)
				{
					return animationClipBlendShapeIndex;
				}
				if (handle.IsValid())
				{
					Addressables.Release(handle);
				}
			}
			catch (Exception)
			{
			}
			return null;
		}

		public string[] Lookup(string clipName)
		{
			if (string.IsNullOrEmpty(clipName))
			{
				return Array.Empty<string>();
			}
			EnsureIndexBuilt();
			if (_byName.TryGetValue(clipName, out var value))
			{
				return value ?? Array.Empty<string>();
			}
			return Array.Empty<string>();
		}

		public void RebuildIndex()
		{
			_byName = new Dictionary<string, string[]>(Entries?.Count ?? 0);
			if (Entries != null)
			{
				for (int i = 0; i < Entries.Count; i++)
				{
					Entry entry = Entries[i];
					if (entry != null && !string.IsNullOrEmpty(entry.ClipName))
					{
						_byName[entry.ClipName] = entry.BlendShapeNames ?? Array.Empty<string>();
					}
				}
			}
			_indexBuilt = true;
		}

		public int CountRefsForCharacter(string shapeName, string characterId)
		{
			return GetCommonRefs(shapeName) + GetPerCharacterRefs(shapeName, characterId);
		}

		public int GetCommonRefs(string shapeName)
		{
			if (string.IsNullOrEmpty(shapeName) || CommonShapeRefs == null)
			{
				return 0;
			}
			for (int i = 0; i < CommonShapeRefs.Count; i++)
			{
				if (CommonShapeRefs[i].ShapeName == shapeName)
				{
					return CommonShapeRefs[i].RefCount;
				}
			}
			return 0;
		}

		public int GetPerCharacterRefs(string shapeName, string characterId)
		{
			if (string.IsNullOrEmpty(shapeName) || string.IsNullOrEmpty(characterId) || PerCharacterShapeRefs == null)
			{
				return 0;
			}
			for (int i = 0; i < PerCharacterShapeRefs.Count; i++)
			{
				CharacterShapeRefs characterShapeRefs = PerCharacterShapeRefs[i];
				if (characterShapeRefs == null || characterShapeRefs.CharacterId != characterId)
				{
					continue;
				}
				if (characterShapeRefs.Shapes == null)
				{
					return 0;
				}
				for (int j = 0; j < characterShapeRefs.Shapes.Count; j++)
				{
					if (characterShapeRefs.Shapes[j].ShapeName == shapeName)
					{
						return characterShapeRefs.Shapes[j].RefCount;
					}
				}
				return 0;
			}
			return 0;
		}

		public int GetPerCharacterAnimCount(string characterId)
		{
			if (string.IsNullOrEmpty(characterId) || PerCharacterShapeRefs == null)
			{
				return 0;
			}
			for (int i = 0; i < PerCharacterShapeRefs.Count; i++)
			{
				CharacterShapeRefs characterShapeRefs = PerCharacterShapeRefs[i];
				if (characterShapeRefs != null && characterShapeRefs.CharacterId == characterId)
				{
					return characterShapeRefs.AnimCount;
				}
			}
			return 0;
		}

		private void EnsureIndexBuilt()
		{
			if (!_indexBuilt)
			{
				RebuildIndex();
			}
		}

		private void OnEnable()
		{
			RebuildIndex();
		}
	}
}
