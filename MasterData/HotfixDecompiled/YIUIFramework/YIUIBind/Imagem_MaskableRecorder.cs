namespace YIUIBind
{
	[Serializable]
	[Preserve]
	public class Imagem_MaskableRecorder : GenericComponentRecorder<Image, bool>
	{
		public override void SetValue()
		{
			if (WrappersManagerImpl.IsPatched(1432))
			{
				WrappersManagerImpl.GetPatch(1432).__Gen_Wrap_11(this);
			}
			else
			{
				component.maskable = value;
			}
		}

		public override void SaveValue()
		{
			if (WrappersManagerImpl.IsPatched(1433))
			{
				WrappersManagerImpl.GetPatch(1433).__Gen_Wrap_11(this);
			}
			else
			{
				value = component.maskable;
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
