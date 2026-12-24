namespace UnityEngine.Rendering
{
	public sealed class ProbeReferenceVolumeProfile : ScriptableObject
	{
		internal enum Version
		{
			Initial
		}

		[SerializeField]
		private Version version = CoreUtils.GetLastEnumValue<Version>();

		[SerializeField]
		internal bool freezePlacement;

		[Range(2f, 5f)]
		public int simplificationLevels = 3;

		[Min(0.1f)]
		public float minDistanceBetweenProbes = 1f;

		public LayerMask renderersLayerMask = -1;

		[Min(0f)]
		public float minRendererVolumeSize = 0.1f;

		public int cellSizeInBricks
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1135))
				{
					return WrappersManagerImpl.GetPatch(1135).__Gen_Wrap_18(this);
				}
				return (int)Mathf.Pow(3f, simplificationLevels);
			}
		}

		public int maxSubdivision
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1136))
				{
					return WrappersManagerImpl.GetPatch(1136).__Gen_Wrap_18(this);
				}
				return simplificationLevels + 1;
			}
		}

		public float minBrickSize
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1137))
				{
					return WrappersManagerImpl.GetPatch(1137).__Gen_Wrap_0(this);
				}
				return Mathf.Max(0.01f, minDistanceBetweenProbes * 3f);
			}
		}

		public float cellSizeInMeters
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1138))
				{
					return WrappersManagerImpl.GetPatch(1138).__Gen_Wrap_0(this);
				}
				return (float)cellSizeInBricks * minBrickSize;
			}
		}

		private void OnEnable()
		{
			if (WrappersManagerImpl.IsPatched(1139))
			{
				WrappersManagerImpl.GetPatch(1139).__Gen_Wrap_12(this);
				return;
			}
			_ = version;
			CoreUtils.GetLastEnumValue<Version>();
		}

		public bool IsEquivalent(ProbeReferenceVolumeProfile otherProfile)
		{
			if (WrappersManagerImpl.IsPatched(1140))
			{
				return WrappersManagerImpl.GetPatch(1140).__Gen_Wrap_60(this, otherProfile);
			}
			if (minDistanceBetweenProbes == otherProfile.minDistanceBetweenProbes && cellSizeInMeters == otherProfile.cellSizeInMeters && simplificationLevels == otherProfile.simplificationLevels)
			{
				return (int)renderersLayerMask == (int)otherProfile.renderersLayerMask;
			}
			return false;
		}
	}
}
