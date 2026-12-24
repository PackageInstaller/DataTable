namespace YIUIBind
{
	[Serializable]
	[Preserve]
	public class CanvasGroupm_BlocksRaycastsRecorder : GenericComponentRecorder<CanvasGroup, bool>
	{
		public override void SetValue()
		{
			if (WrappersManagerImpl.IsPatched(1424))
			{
				WrappersManagerImpl.GetPatch(1424).__Gen_Wrap_11(this);
			}
			else
			{
				component.blocksRaycasts = value;
			}
		}

		public override void SaveValue()
		{
			if (WrappersManagerImpl.IsPatched(1425))
			{
				WrappersManagerImpl.GetPatch(1425).__Gen_Wrap_11(this);
			}
			else
			{
				value = component.blocksRaycasts;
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
