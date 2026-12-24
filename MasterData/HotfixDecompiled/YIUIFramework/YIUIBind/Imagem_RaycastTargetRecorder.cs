namespace YIUIBind
{
	[Serializable]
	[Preserve]
	public class Imagem_RaycastTargetRecorder : GenericComponentRecorder<Image, bool>
	{
		public override void SetValue()
		{
			if (WrappersManagerImpl.IsPatched(1434))
			{
				WrappersManagerImpl.GetPatch(1434).__Gen_Wrap_11(this);
			}
			else
			{
				component.raycastTarget = value;
			}
		}

		public override void SaveValue()
		{
			if (WrappersManagerImpl.IsPatched(1435))
			{
				WrappersManagerImpl.GetPatch(1435).__Gen_Wrap_11(this);
			}
			else
			{
				value = component.raycastTarget;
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
