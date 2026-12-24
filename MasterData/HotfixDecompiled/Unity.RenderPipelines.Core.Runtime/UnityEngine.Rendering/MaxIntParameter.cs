namespace UnityEngine.Rendering
{
	[Serializable]
	[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
	public class MaxIntParameter : IntParameter
	{
		[NonSerialized]
		public int max;

		public override int value
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1771))
				{
					return WrappersManagerImpl.GetPatch(1771).__Gen_Wrap_18(this);
				}
				return m_Value;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1772))
				{
					WrappersManagerImpl.GetPatch(1772).__Gen_Wrap_53(this, value);
				}
				else
				{
					m_Value = Mathf.Min(value, max);
				}
			}
		}

		public MaxIntParameter(int value, int max, bool overrideState = false)
			: base(value, overrideState)
		{
			this.max = max;
		}
	}
}
