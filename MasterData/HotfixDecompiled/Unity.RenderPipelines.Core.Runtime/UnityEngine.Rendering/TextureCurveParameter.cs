namespace UnityEngine.Rendering
{
	[Serializable]
	public class TextureCurveParameter : VolumeParameter<TextureCurve>
	{
		public TextureCurveParameter(TextureCurve value, bool overrideState = false)
			: base(value, overrideState)
		{
		}

		public override void Release()
		{
			if (WrappersManagerImpl.IsPatched(1687))
			{
				WrappersManagerImpl.GetPatch(1687).__Gen_Wrap_12(this);
			}
			else
			{
				m_Value.Release();
			}
		}

		public void <>iFixBaseProxy_Release()
		{
			base.Release();
		}
	}
}
