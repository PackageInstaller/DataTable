namespace YIUIBind
{
	[Serializable]
	[Preserve]
	public class CanvasGroupm_InteractableRecorder : GenericComponentRecorder<CanvasGroup, bool>
	{
		public override void SetValue()
		{
			if (WrappersManagerImpl.IsPatched(1428))
			{
				WrappersManagerImpl.GetPatch(1428).__Gen_Wrap_11(this);
			}
			else
			{
				component.interactable = value;
			}
		}

		public override void SaveValue()
		{
			if (WrappersManagerImpl.IsPatched(1429))
			{
				WrappersManagerImpl.GetPatch(1429).__Gen_Wrap_11(this);
			}
			else
			{
				value = component.interactable;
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
