namespace UnityEngine.Rendering
{
	[Serializable]
	[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
	public class MinFloatParameter : FloatParameter
	{
		[NonSerialized]
		public float min;

		public override float value
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1780))
				{
					return WrappersManagerImpl.GetPatch(1780).__Gen_Wrap_0(this);
				}
				return m_Value;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1781))
				{
					WrappersManagerImpl.GetPatch(1781).__Gen_Wrap_2(this, value);
				}
				else
				{
					m_Value = Mathf.Max(value, min);
				}
			}
		}

		public MinFloatParameter(float value, float min, bool overrideState = false)
			: base(value, overrideState)
		{
			this.min = min;
		}
	}
}
