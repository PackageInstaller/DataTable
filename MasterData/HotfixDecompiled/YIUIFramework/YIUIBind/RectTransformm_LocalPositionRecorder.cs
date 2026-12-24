namespace YIUIBind
{
	[Serializable]
	[Preserve]
	public class RectTransformm_LocalPositionRecorder : GenericComponentRecorder<RectTransform, Vector3>
	{
		public override void SetValue()
		{
			if (WrappersManagerImpl.IsPatched(1448))
			{
				WrappersManagerImpl.GetPatch(1448).__Gen_Wrap_11(this);
			}
			else
			{
				component.localPosition = value;
			}
		}

		public override void SaveValue()
		{
			if (WrappersManagerImpl.IsPatched(1449))
			{
				WrappersManagerImpl.GetPatch(1449).__Gen_Wrap_11(this);
			}
			else
			{
				value = component.localPosition;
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
