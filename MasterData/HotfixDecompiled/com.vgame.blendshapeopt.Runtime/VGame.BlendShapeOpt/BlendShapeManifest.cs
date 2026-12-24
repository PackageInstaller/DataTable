namespace VGame.BlendShapeOpt
{
	[CreateAssetMenu(fileName = "BlendShapeManifest", menuName = "VGame/BlendShape/Manifest")]
	public class BlendShapeManifest : ScriptableObject
	{
		[Serializable]
		public class Entry
		{
			[Tooltip("Original blendshape name (e.g. \"A_phoneme\", \"Smile\").")]
			public string ShapeName;

			[Tooltip("Tier classification (drives loading strategy).")]
			public BlendShapeTier Tier = BlendShapeTier.OnDemand;

			[Tooltip("Path to the .bsdata file (Addressables address). Empty for Tier 1 (baked into stripped mesh).")]
			public string AssetPath;

			[Tooltip("Original frame weight (typically 100).")]
			public float FrameWeight = 100f;

			[Tooltip("Bytes on disk (info only).")]
			public int FileSizeBytes;

			[Tooltip("Fraction of vertices affected (info only, 0..1).")]
			public float SparsityRatio;

			public bool IsBaked => Tier == BlendShapeTier.Core;
		}

		[Tooltip("Character identifier (e.g. \"hero_001\"). Used for addressable group naming.")]
		public string CharacterId;

		[Tooltip("Source SkinnedMeshRenderer's mesh vertex count (sanity check at runtime).")]
		public int SourceVertexCount;

		[Tooltip("Reference to the stripped base mesh (Tier 1 shapes baked in, Tier 2/3 removed).")]
		public Mesh StrippedMesh;

		[Tooltip("Source mesh blendshape names by original index (filled by extractor). Lets the runtime translate legacy int-index calls (e.g. uLipSync, Animator-driven paths) into names so Tier 2/3 shapes can lazy-load on demand.")]
		public List<string> OriginalShapeNames = new List<string>();

		[Tooltip("Entries for ALL blendshapes including Tier 1 (kept on stripped mesh) so runtime can build name->index map.")]
		public List<Entry> Entries = new List<Entry>();

		[NonSerialized]
		private Dictionary<string, Entry> _lookup;

		public Entry FindEntry(string shapeName)
		{
			if (string.IsNullOrEmpty(shapeName))
			{
				return null;
			}
			EnsureLookupBuilt();
			if (!_lookup.TryGetValue(shapeName, out var value))
			{
				return null;
			}
			return value;
		}

		private void EnsureLookupBuilt()
		{
			if (_lookup != null && _lookup.Count == Entries.Count)
			{
				return;
			}
			_lookup = new Dictionary<string, Entry>(Entries.Count);
			for (int i = 0; i < Entries.Count; i++)
			{
				Entry entry = Entries[i];
				if (entry != null && !string.IsNullOrEmpty(entry.ShapeName) && !_lookup.ContainsKey(entry.ShapeName))
				{
					_lookup[entry.ShapeName] = entry;
				}
			}
		}

		private void OnEnable()
		{
			_lookup = null;
		}
	}
}
