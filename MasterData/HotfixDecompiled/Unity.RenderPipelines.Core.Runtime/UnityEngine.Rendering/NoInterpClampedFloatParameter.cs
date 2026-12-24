namespace UnityEngine.Rendering
{
	[Serializable]
	[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
	public class NoInterpClampedFloatParameter : VolumeParameter<float>
	{
		[NonSerialized]
		public float min;

		[NonSerialized]
		public float max;

		public override float value
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1790))
				{
					return WrappersManagerImpl.GetPatch(1790).__Gen_Wrap_0(this);
				}
				return m_Value;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1791))
				{
					WrappersManagerImpl.GetPatch(1791).__Gen_Wrap_2(this, value);
				}
				else
				{
					m_Value = Mathf.Clamp(value, min, max);
				}
			}
		}

		public NoInterpClampedFloatParameter(float value, float min, float max, bool overrideState = false)
			: base(value, overrideState)
		{
			this.min = min;
			this.max = max;
		}
	}
}
