namespace YIUIBind
{
	[Serializable]
	[Preserve]
	public class GameObjectm_IsActiveRecorder : GenericComponentRecorder<GameObject, bool>
	{
		public override void SetValue()
		{
			if (WrappersManagerImpl.IsPatched(1418))
			{
				WrappersManagerImpl.GetPatch(1418).__Gen_Wrap_11(this);
			}
			else if (!(component == null))
			{
				component.SetActive(value);
			}
		}

		public override void SaveValue()
		{
			if (WrappersManagerImpl.IsPatched(1419))
			{
				WrappersManagerImpl.GetPatch(1419).__Gen_Wrap_11(this);
			}
			else if (component != null)
			{
				value = component.activeSelf;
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
