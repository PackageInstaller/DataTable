namespace UnityEngine.Rendering
{
	[Serializable]
	[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
	public class MinIntParameter : IntParameter
	{
		[NonSerialized]
		public int min;

		public override int value
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1767))
				{
					return WrappersManagerImpl.GetPatch(1767).__Gen_Wrap_18(this);
				}
				return m_Value;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1768))
				{
					WrappersManagerImpl.GetPatch(1768).__Gen_Wrap_53(this, value);
				}
				else
				{
					m_Value = Mathf.Max(value, min);
				}
			}
		}

		public MinIntParameter(int value, int min, bool overrideState = false)
			: base(value, overrideState)
		{
			this.min = min;
		}
	}
}
