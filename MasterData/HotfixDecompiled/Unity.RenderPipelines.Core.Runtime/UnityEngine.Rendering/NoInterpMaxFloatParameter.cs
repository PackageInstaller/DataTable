namespace UnityEngine.Rendering
{
	[Serializable]
	[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
	public class NoInterpMaxFloatParameter : VolumeParameter<float>
	{
		[NonSerialized]
		public float max;

		public override float value
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1786))
				{
					return WrappersManagerImpl.GetPatch(1786).__Gen_Wrap_0(this);
				}
				return m_Value;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1787))
				{
					WrappersManagerImpl.GetPatch(1787).__Gen_Wrap_2(this, value);
				}
				else
				{
					m_Value = Mathf.Min(value, max);
				}
			}
		}

		public NoInterpMaxFloatParameter(float value, float max, bool overrideState = false)
			: base(value, overrideState)
		{
			this.max = max;
		}
	}
}
