namespace YIUIBind
{
	[Serializable]
	[Preserve]
	public class CanvasGroupm_IgnoreParentGroupsRecorder : GenericComponentRecorder<CanvasGroup, bool>
	{
		public override void SetValue()
		{
			if (WrappersManagerImpl.IsPatched(1426))
			{
				WrappersManagerImpl.GetPatch(1426).__Gen_Wrap_11(this);
			}
			else
			{
				component.ignoreParentGroups = value;
			}
		}

		public override void SaveValue()
		{
			if (WrappersManagerImpl.IsPatched(1427))
			{
				WrappersManagerImpl.GetPatch(1427).__Gen_Wrap_11(this);
			}
			else
			{
				value = component.ignoreParentGroups;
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
