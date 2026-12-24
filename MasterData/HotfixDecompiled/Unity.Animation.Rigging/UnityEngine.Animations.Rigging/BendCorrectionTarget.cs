namespace UnityEngine.Animations.Rigging
{
	[Serializable]
	public struct BendCorrectionTarget(Transform transform)
	{
		[SyncSceneToStream]
		[SerializeField]
		private Transform m_Transform = transform;

		[SyncSceneToStream]
		[SerializeField]
		[Range(0f, 1f)]
		private float m_Weight = 1f;

		[SerializeField]
		[SyncSceneToStream]
		private float m_Push1Positive = 0f;

		[SyncSceneToStream]
		[SerializeField]
		private float m_Push1Negative = 0f;

		[SyncSceneToStream]
		[SerializeField]
		private float m_Push2Positive = 0f;

		[SyncSceneToStream]
		[SerializeField]
		private float m_Push2Negative = 0f;

		public Transform transform
		{
			get
			{
				return m_Transform;
			}
			set
			{
				m_Transform = value;
			}
		}

		public float weight
		{
			get
			{
				return m_Weight;
			}
			set
			{
				m_Weight = Mathf.Clamp01(value);
			}
		}

		public float push1Positive
		{
			get
			{
				return m_Push1Positive;
			}
			set
			{
				m_Push1Positive = value;
			}
		}

		public float push1Negative
		{
			get
			{
				return m_Push1Negative;
			}
			set
			{
				m_Push1Negative = value;
			}
		}

		public float push2Positive
		{
			get
			{
				return m_Push2Positive;
			}
			set
			{
				m_Push2Positive = value;
			}
		}

		public float push2Negative
		{
			get
			{
				return m_Push2Negative;
			}
			set
			{
				m_Push2Negative = value;
			}
		}
	}
}
