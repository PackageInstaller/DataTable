namespace UnityEngine.Rendering
{
	[Serializable]
	public class AnimationCurveParameter : VolumeParameter<AnimationCurve>
	{
		public AnimationCurveParameter(AnimationCurve value, bool overrideState = false)
			: base(value, overrideState)
		{
		}

		public override void Interp(AnimationCurve lhsCurve, AnimationCurve rhsCurve, float t)
		{
			if (WrappersManagerImpl.IsPatched(1809))
			{
				WrappersManagerImpl.GetPatch(1809).__Gen_Wrap_675(this, lhsCurve, rhsCurve, t);
				return;
			}
			m_Value = lhsCurve;
			KeyframeUtility.InterpAnimationCurve(ref m_Value, rhsCurve, t);
		}

		public override void SetValue(VolumeParameter parameter)
		{
			if (WrappersManagerImpl.IsPatched(1810))
			{
				WrappersManagerImpl.GetPatch(1810).__Gen_Wrap_7(this, parameter);
			}
			else
			{
				m_Value.CopyFrom(((AnimationCurveParameter)parameter).m_Value);
			}
		}

		public override object Clone()
		{
			if (WrappersManagerImpl.IsPatched(1811))
			{
				return WrappersManagerImpl.GetPatch(1811).__Gen_Wrap_276(this);
			}
			return new AnimationCurveParameter(new AnimationCurve(GetValue<AnimationCurve>().keys), overrideState);
		}

		public override int GetHashCode()
		{
			if (WrappersManagerImpl.IsPatched(1812))
			{
				return WrappersManagerImpl.GetPatch(1812).__Gen_Wrap_18(this);
			}
			return overrideState.GetHashCode() * 23 + value.GetHashCode();
		}

		public void <>iFixBaseProxy_SetValue(VolumeParameter P0)
		{
			SetValue(P0);
		}

		public object <>iFixBaseProxy_Clone()
		{
			return Clone();
		}

		public int <>iFixBaseProxy_GetHashCode()
		{
			return GetHashCode();
		}
	}
}
