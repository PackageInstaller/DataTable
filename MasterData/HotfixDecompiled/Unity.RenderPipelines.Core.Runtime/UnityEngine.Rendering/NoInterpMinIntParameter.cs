namespace UnityEngine.Rendering
{
	[Serializable]
	[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
	public class NoInterpMinIntParameter : VolumeParameter<int>
	{
		[NonSerialized]
		public int min;

		public override int value
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1769))
				{
					return WrappersManagerImpl.GetPatch(1769).__Gen_Wrap_18(this);
				}
				return m_Value;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1770))
				{
					WrappersManagerImpl.GetPatch(1770).__Gen_Wrap_53(this, value);
				}
				else
				{
					m_Value = Mathf.Max(value, min);
				}
			}
		}

		public NoInterpMinIntParameter(int value, int min, bool overrideState = false)
			: base(value, overrideState)
		{
			this.min = min;
		}
	}
}
