namespace YIUIBind
{
	[Serializable]
	[Preserve]
	public class RawImagem_ColorRecorder : GenericComponentRecorder<RawImage, Color>
	{
		public override void SetValue()
		{
			if (WrappersManagerImpl.IsPatched(1440))
			{
				WrappersManagerImpl.GetPatch(1440).__Gen_Wrap_11(this);
			}
			else
			{
				component.color = value;
			}
		}

		public override void SaveValue()
		{
			if (WrappersManagerImpl.IsPatched(1441))
			{
				WrappersManagerImpl.GetPatch(1441).__Gen_Wrap_11(this);
			}
			else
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
