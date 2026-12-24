namespace UnityEngine.Rendering
{
	[Serializable]
	[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
	public class ClampedIntParameter : IntParameter
	{
		[NonSerialized]
		public int min;

		[NonSerialized]
		public int max;

		public override int value
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1775))
				{
					return WrappersManagerImpl.GetPatch(1775).__Gen_Wrap_18(this);
				}
				return m_Value;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1776))
				{
					WrappersManagerImpl.GetPatch(1776).__Gen_Wrap_53(this, value);
				}
				else
				{
					m_Value = Mathf.Clamp(value, min, max);
				}
			}
		}

		public ClampedIntParameter(int value, int min, int max, bool overrideState = false)
			: base(value, overrideState)
		{
			this.min = min;
			this.max = max;
		}
	}
}
