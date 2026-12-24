namespace YIUIBind
{
	[Serializable]
	[Preserve]
	public class RectTransformm_SizeDeltaRecorder : GenericComponentRecorder<RectTransform, Vector2>
	{
		public override void SetValue()
		{
			if (WrappersManagerImpl.IsPatched(1452))
			{
				WrappersManagerImpl.GetPatch(1452).__Gen_Wrap_11(this);
			}
			else
			{
				component.sizeDelta = value;
			}
		}

		public override void SaveValue()
		{
			if (WrappersManagerImpl.IsPatched(1453))
			{
				WrappersManagerImpl.GetPatch(1453).__Gen_Wrap_11(this);
			}
			else
			{
				value = component.sizeDelta;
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
