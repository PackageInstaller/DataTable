namespace UnityEngine.Rendering
{
	[Serializable]
	[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
	public class ClampedFloatParameter : FloatParameter
	{
		[NonSerialized]
		public float min;

		[NonSerialized]
		public float max;

		public override float value
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1788))
				{
					return WrappersManagerImpl.GetPatch(1788).__Gen_Wrap_0(this);
				}
				return m_Value;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1789))
				{
					WrappersManagerImpl.GetPatch(1789).__Gen_Wrap_2(this, value);
				}
				else
				{
					m_Value = Mathf.Clamp(value, min, max);
				}
			}
		}

		public ClampedFloatParameter(float value, float min, float max, bool overrideState = false)
			: base(value, overrideState)
		{
			this.min = min;
			this.max = max;
		}
	}
}
