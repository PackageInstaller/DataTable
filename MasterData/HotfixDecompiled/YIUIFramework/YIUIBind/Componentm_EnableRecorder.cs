namespace YIUIBind
{
	[Serializable]
	[Preserve]
	public class Componentm_EnableRecorder : GenericComponentRecorder<Behaviour, bool>
	{
		public override void SetValue()
		{
			if (WrappersManagerImpl.IsPatched(1416))
			{
				WrappersManagerImpl.GetPatch(1416).__Gen_Wrap_11(this);
			}
			else
			{
				component.enabled = value;
			}
		}

		public override void SaveValue()
		{
			if (WrappersManagerImpl.IsPatched(1417))
			{
				WrappersManagerImpl.GetPatch(1417).__Gen_Wrap_11(this);
			}
			else
			{
				value = component.enabled;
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
