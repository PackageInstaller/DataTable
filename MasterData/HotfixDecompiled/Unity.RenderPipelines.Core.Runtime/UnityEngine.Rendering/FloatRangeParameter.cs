namespace UnityEngine.Rendering
{
	[Serializable]
	[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
	public class FloatRangeParameter : VolumeParameter<Vector2>
	{
		[NonSerialized]
		public float min;

		[NonSerialized]
		public float max;

		public override Vector2 value
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1792))
				{
					return WrappersManagerImpl.GetPatch(1792).__Gen_Wrap_210(this);
				}
				return m_Value;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1793))
				{
					WrappersManagerImpl.GetPatch(1793).__Gen_Wrap_684(this, value);
					return;
				}
				m_Value.x = Mathf.Max(value.x, min);
				m_Value.y = Mathf.Min(value.y, max);
			}
		}

		public FloatRangeParameter(Vector2 value, float min, float max, bool overrideState = false)
			: base(value, overrideState)
		{
			this.min = min;
			this.max = max;
		}

		public override void Interp(Vector2 from, Vector2 to, float t)
		{
			if (WrappersManagerImpl.IsPatched(1794))
			{
				WrappersManagerImpl.GetPatch(1794).__Gen_Wrap_685(this, from, to, t);
				return;
			}
			m_Value.x = from.x + (to.x - from.x) * t;
			m_Value.y = from.y + (to.y - from.y) * t;
		}
	}
}
