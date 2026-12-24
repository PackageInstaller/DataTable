namespace UnityEngine.Rendering
{
	[Serializable]
	[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
	public class NoInterpClampedIntParameter : VolumeParameter<int>
	{
		[NonSerialized]
		public int min;

		[NonSerialized]
		public int max;

		public override int value
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1777))
				{
					return WrappersManagerImpl.GetPatch(1777).__Gen_Wrap_18(this);
				}
				return m_Value;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1778))
				{
					WrappersManagerImpl.GetPatch(1778).__Gen_Wrap_53(this, value);
				}
				else
				{
					m_Value = Mathf.Clamp(value, min, max);
				}
			}
		}

		public NoInterpClampedIntParameter(int value, int min, int max, bool overrideState = false)
			: base(value, overrideState)
		{
			this.min = min;
			this.max = max;
		}
	}
}
