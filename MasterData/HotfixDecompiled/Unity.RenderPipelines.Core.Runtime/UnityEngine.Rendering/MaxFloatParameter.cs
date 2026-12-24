namespace UnityEngine.Rendering
{
	[Serializable]
	[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
	public class MaxFloatParameter : FloatParameter
	{
		[NonSerialized]
		public float max;

		public override float value
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1784))
				{
					return WrappersManagerImpl.GetPatch(1784).__Gen_Wrap_0(this);
				}
				return m_Value;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1785))
				{
					WrappersManagerImpl.GetPatch(1785).__Gen_Wrap_2(this, value);
				}
				else
				{
					m_Value = Mathf.Min(value, max);
				}
			}
		}

		public MaxFloatParameter(float value, float max, bool overrideState = false)
			: base(value, overrideState)
		{
			this.max = max;
		}
	}
}
