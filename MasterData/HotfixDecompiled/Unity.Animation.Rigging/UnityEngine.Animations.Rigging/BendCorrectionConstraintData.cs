namespace UnityEngine.Animations.Rigging
{
	[Serializable]
	public struct BendCorrectionConstraintData : IAnimationJobData, IBendCorrectionConstraintData
	{
		public enum Axis
		{
			X,
			Y,
			Z
		}

		[SerializeField]
		[SyncSceneToStream]
		private Transform m_Source;

		[SyncSceneToStream]
		[SerializeField]
		private BendCorrectionTargetArray m_Targets;

		[SerializeField]
		[NotKeyable]
		private Axis m_BoneAxis;

		[SerializeField]
		[NotKeyable]
		[Range(1f, 180f)]
		private float m_MaxAngle;

		[SerializeField]
		[NotKeyable]
		[Range(0f, 1f)]
		[FormerlySerializedAs("m_FollowRatio")]
		private float m_BendFollow;

		[SerializeField]
		[NotKeyable]
		private bool m_TwistFollow;

		public Transform sourceObject
		{
			get
			{
				return m_Source;
			}
			set
			{
				m_Source = value;
			}
		}

		public BendCorrectionTargetArray targets
		{
			get
			{
				return m_Targets;
			}
			set
			{
				m_Targets = value;
			}
		}

		public Axis boneAxis
		{
			get
			{
				return m_BoneAxis;
			}
			set
			{
				m_BoneAxis = value;
			}
		}

		public float maxAngle
		{
			get
			{
				return m_MaxAngle;
			}
			set
			{
				m_MaxAngle = Mathf.Clamp(value, 1f, 180f);
			}
		}

		public float bendFollow
		{
			get
			{
				return m_BendFollow;
			}
			set
			{
				m_BendFollow = Mathf.Clamp01(value);
			}
		}

		public bool twistFollow
		{
			get
			{
				return m_TwistFollow;
			}
			set
			{
				m_TwistFollow = value;
			}
		}

		Transform IBendCorrectionConstraintData.source => m_Source;

		Vector3 IBendCorrectionConstraintData.boneAxis => Convert(m_BoneAxis);

		string IBendCorrectionConstraintData.targetsProperty => ConstraintsUtils.ConstructConstraintDataPropertyName("m_Targets");

		private static Vector3 Convert(Axis axis)
		{
			return axis switch
			{
				Axis.X => Vector3.right, 
				Axis.Y => Vector3.up, 
				_ => Vector3.forward, 
			};
		}

		bool IAnimationJobData.IsValid()
		{
			if (m_Source == null || m_Targets.Count == 0)
			{
				return false;
			}
			for (int i = 0; i < m_Targets.Count; i++)
			{
				Transform transform = m_Targets[i].transform;
				if (transform == null || transform.parent != m_Source)
				{
					return false;
				}
			}
			return true;
		}

		void IAnimationJobData.SetDefaultValues()
		{
			m_Source = null;
			m_Targets.Clear();
			m_BoneAxis = Axis.X;
			m_MaxAngle = 180f;
			m_BendFollow = 0.5f;
			m_TwistFollow = true;
		}
	}
}
