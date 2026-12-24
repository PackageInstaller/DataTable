namespace YIUIBind
{
	[Serializable]
	[Preserve]
	public class Imagem_ColorRecorder : GenericComponentRecorder<Image, Color>
	{
		public override void SetValue()
		{
			if (WrappersManagerImpl.IsPatched(1430))
			{
				WrappersManagerImpl.GetPatch(1430).__Gen_Wrap_11(this);
			}
			else if (component != null)
			{
				component.color = value;
			}
		}

		public override void SaveValue()
		{
			if (WrappersManagerImpl.IsPatched(1431))
			{
				WrappersManagerImpl.GetPatch(1431).__Gen_Wrap_11(this);
			}
			else if (component != null)
			{
				value = component.color;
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
