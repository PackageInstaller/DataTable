namespace UnityEngine.Rendering
{
	[Serializable]
	[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
	public class FloatParameter : VolumeParameter<float>
	{
		public FloatParameter(float value, bool overrideState = false)
			: base(value, overrideState)
		{
		}

		public sealed override void Interp(float from, float to, float t)
		{
			if (WrappersManagerImpl.IsPatched(1779))
			{
				WrappersManagerImpl.GetPatch(1779).__Gen_Wrap_683(this, from, to, t);
			}
			else
			{
				m_Value = from + (to - from) * t;
			}
		}
	}
}
