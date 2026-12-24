namespace YIUIBind
{
	[Serializable]
	[Preserve]
	public class RectTransformm_LocalScaleRecorder : GenericComponentRecorder<RectTransform, Vector3>
	{
		public override void SetValue()
		{
			if (WrappersManagerImpl.IsPatched(1450))
			{
				WrappersManagerImpl.GetPatch(1450).__Gen_Wrap_11(this);
			}
			else
			{
				component.localScale = value;
			}
		}

		public override void SaveValue()
		{
			if (WrappersManagerImpl.IsPatched(1451))
			{
				WrappersManagerImpl.GetPatch(1451).__Gen_Wrap_11(this);
			}
			else
			{
				value = component.localScale;
			}
		}

		public void <>iFixBaseProxy_SetValue()
		{
			base.SetValue();
		}

		public void <>iFixBaseProxy_SaveValue()
		{
			base.SaveValue();
		}
	}
}
