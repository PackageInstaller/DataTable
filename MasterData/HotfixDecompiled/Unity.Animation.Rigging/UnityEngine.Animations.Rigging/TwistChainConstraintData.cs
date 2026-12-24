namespace UnityEngine.Animations.Rigging
{
	[Serializable]
	public struct TwistChainConstraintData : IAnimationJobData, ITwistChainConstraintData
	{
		[SerializeField]
		private Transform m_Root;

		[SerializeField]
		private Transform m_Tip;

		[SerializeField]
		[SyncSceneToStream]
		private Transform m_RootTarget;

		[SyncSceneToStream]
		[SerializeField]
		private Transform m_TipTarget;

		[SerializeField]
		private AnimationCurve m_Curve;

		public Transform root
		{
			get
			{
				return m_Root;
			}
			set
			{
				m_Root = value;
			}
		}

		public Transform tip
		{
			get
			{
				return m_Tip;
			}
			set
			{
				m_Tip = value;
			}
		}

		public Transform rootTarget
		{
			get
			{
				return m_RootTarget;
			}
			set
			{
				m_RootTarget = value;
			}
		}

		public Transform tipTarget
		{
			get
			{
				return m_TipTarget;
			}
			set
			{
				m_TipTarget = value;
			}
		}

		public AnimationCurve curve
		{
			get
			{
				return m_Curve;
			}
			set
			{
				m_Curve = value;
			}
		}

		bool IAnimationJobData.IsValid()
		{
			if (!(root == null) && !(tip == null) && tip.IsChildOf(root) && !(rootTarget == null) && !(tipTarget == null))
			{
				return curve != null;
			}
			return false;
		}

		void IAnimationJobData.SetDefaultValues()
		{
			Transform transform = (tipTarget = null);
			Transform transform3 = (rootTarget = transform);
			Transform transform5 = (tip = transform3);
			root = transform5;
			curve = AnimationCurve.Linear(0f, 0f, 1f, 1f);
		}
	}
}
