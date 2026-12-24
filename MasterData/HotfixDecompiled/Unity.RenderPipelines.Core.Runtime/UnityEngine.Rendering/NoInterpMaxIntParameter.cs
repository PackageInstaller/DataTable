namespace UnityEngine.Rendering
{
	[Serializable]
	[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
	public class NoInterpMaxIntParameter : VolumeParameter<int>
	{
		[NonSerialized]
		public int max;

		public override int value
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1773))
				{
					return WrappersManagerImpl.GetPatch(1773).__Gen_Wrap_18(this);
				}
				return m_Value;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1774))
				{
					WrappersManagerImpl.GetPatch(1774).__Gen_Wrap_53(this, value);
				}
				else
				{
					m_Value = Mathf.Min(value, max);
				}
			}
		}

		public NoInterpMaxIntParameter(int value, int max, bool overrideState = false)
			: base(value, overrideState)
		{
			this.max = max;
		}
	}
}
