namespace UnityEngine
{
	[Serializable]
	[NativeHeader("Modules/Physics2D/Public/Collider2D.h")]
	[NativeClass("ContactFilter", "struct ContactFilter;")]
	[RequiredByNativeCode(Optional = true, GenerateProxy = true)]
	public struct ContactFilter2D
	{
		[NativeName("m_UseTriggers")]
		public bool useTriggers;

		[NativeName("m_UseLayerMask")]
		public bool useLayerMask;

		[NativeName("m_UseDepth")]
		public bool useDepth;

		[NativeName("m_UseOutsideDepth")]
		public bool useOutsideDepth;

		[NativeName("m_UseNormalAngle")]
		public bool useNormalAngle;

		[NativeName("m_UseOutsideNormalAngle")]
		public bool useOutsideNormalAngle;

		[NativeName("m_LayerMask")]
		public LayerMask layerMask;

		[NativeName("m_MinDepth")]
		public float minDepth;

		[NativeName("m_MaxDepth")]
		public float maxDepth;

		[NativeName("m_MinNormalAngle")]
		public float minNormalAngle;

		[NativeName("m_MaxNormalAngle")]
		public float maxNormalAngle;

		public ContactFilter2D NoFilter()
		{
			useTriggers = true;
			useLayerMask = false;
			layerMask = -1;
			useDepth = false;
			useOutsideDepth = false;
			minDepth = float.NegativeInfinity;
			maxDepth = float.PositiveInfinity;
			useNormalAngle = false;
			useOutsideNormalAngle = false;
			minNormalAngle = 0f;
			maxNormalAngle = 359.9999f;
			return this;
		}

		private void CheckConsistency()
		{
			CheckConsistency_Injected(ref this);
		}

		public void SetLayerMask(LayerMask layerMask)
		{
			this.layerMask = layerMask;
			useLayerMask = true;
		}

		public void SetDepth(float minDepth, float maxDepth)
		{
			this.minDepth = minDepth;
			this.maxDepth = maxDepth;
			useDepth = true;
			CheckConsistency();
		}

		internal static ContactFilter2D CreateLegacyFilter(int layerMask, float minDepth, float maxDepth)
		{
			ContactFilter2D result = default;
			result.useTriggers = Physics2D.queriesHitTriggers;
			result.SetLayerMask(layerMask);
			result.SetDepth(minDepth, maxDepth);
			return result;
		}

		[MethodImpl((MethodImplOptions)4096)]
		private static extern void CheckConsistency_Injected(ref ContactFilter2D _unity_self);
	}
}
