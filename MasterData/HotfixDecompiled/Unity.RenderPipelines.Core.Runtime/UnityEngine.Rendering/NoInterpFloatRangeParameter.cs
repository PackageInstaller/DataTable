namespace UnityEngine.Rendering
{
	[Serializable]
	[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
	public class NoInterpFloatRangeParameter : VolumeParameter<Vector2>
	{
		[NonSerialized]
		public float min;

		[NonSerialized]
		public float max;

		public override Vector2 value
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1795))
				{
					return WrappersManagerImpl.GetPatch(1795).__Gen_Wrap_210(this);
				}
				return m_Value;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1796))
				{
					WrappersManagerImpl.GetPatch(1796).__Gen_Wrap_684(this, value);
					return;
				}
				m_Value.x = Mathf.Max(value.x, min);
				m_Value.y = Mathf.Min(value.y, max);
			}
		}

		public NoInterpFloatRangeParameter(Vector2 value, float min, float max, bool overrideState = false)
			: base(value, overrideState)
		{
			this.min = min;
			this.max = max;
		}
	}
}
