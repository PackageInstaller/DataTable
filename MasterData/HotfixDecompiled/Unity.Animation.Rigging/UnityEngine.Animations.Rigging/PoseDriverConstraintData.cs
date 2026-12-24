namespace UnityEngine.Animations.Rigging
{
	[Serializable]
	public struct PoseDriverConstraintData : IAnimationJobData, IPoseDriverConstraintData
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

		[WeightRange(0f, 1f)]
		[SyncSceneToStream]
		[SerializeField]
		private WeightedTransformArray m_Targets;

		[SerializeField]
		[NotKeyable]
		private bool m_IgnoreTwist;

		[NotKeyable]
		[SerializeField]
		private Axis m_TwistAxis;

		[NotKeyable]
		[Range(0.25f, 4f)]
		[SerializeField]
		private float m_RadiusScale;

		[SerializeField]
		[NotKeyable]
		private Quaternion[] m_SourceRotations;

		[NotKeyable]
		[SerializeField]
		private PoseDriverTransform[] m_TargetTransforms;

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

		public WeightedTransformArray targets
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

		public bool ignoreTwist
		{
			get
			{
				return m_IgnoreTwist;
			}
			set
			{
				m_IgnoreTwist = value;
			}
		}

		public Axis twistAxis
		{
			get
			{
				return m_TwistAxis;
			}
			set
			{
				m_TwistAxis = value;
			}
		}

		public float radiusScale
		{
			get
			{
				return m_RadiusScale;
			}
			set
			{
				m_RadiusScale = value;
			}
		}

		public Quaternion[] sourceRotations
		{
			get
			{
				return m_SourceRotations;
			}
			set
			{
				m_SourceRotations = value;
			}
		}

		public PoseDriverTransform[] targetTransforms
		{
			get
			{
				return m_TargetTransforms;
			}
			set
			{
				m_TargetTransforms = value;
			}
		}

		Transform IPoseDriverConstraintData.source => m_Source;

		Vector3 IPoseDriverConstraintData.twistAxis => Convert(m_TwistAxis);

		string IPoseDriverConstraintData.targetsProperty => ConstraintsUtils.ConstructConstraintDataPropertyName("m_Targets");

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
				if (transform == null || transform == m_Source)
				{
					return false;
				}
			}
			int num = m_SourceRotations?.Length ?? 0;
			if (num < 2 || num - 1 > 8)
			{
				return false;
			}
			if (m_TargetTransforms != null)
			{
				return m_TargetTransforms.Length == num * m_Targets.Count;
			}
			return false;
		}

		void IAnimationJobData.SetDefaultValues()
		{
			m_Source = null;
			m_Targets.Clear();
			m_IgnoreTwist = false;
			m_TwistAxis = Axis.X;
			m_RadiusScale = 1f;
			m_SourceRotations = null;
			m_TargetTransforms = null;
		}
	}
}
