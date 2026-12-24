namespace UnityEngine.Rendering
{
	[Serializable]
	[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
	public class NoInterpMinFloatParameter : VolumeParameter<float>
	{
		[NonSerialized]
		public float min;

		public override float value
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1782))
				{
					return WrappersManagerImpl.GetPatch(1782).__Gen_Wrap_0(this);
				}
				return m_Value;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1783))
				{
					WrappersManagerImpl.GetPatch(1783).__Gen_Wrap_2(this, value);
				}
				else
				{
					m_Value = Mathf.Max(value, min);
				}
			}
		}

		public NoInterpMinFloatParameter(float value, float min, bool overrideState = false)
			: base(value, overrideState)
		{
			this.min = min;
		}
	}
}
