namespace YIUIBind
{
	[Serializable]
	[Preserve]
	public class RawImagem_TextureRecorder : GenericComponentRecorder<RawImage, Texture>
	{
		public override void SetValue()
		{
			if (WrappersManagerImpl.IsPatched(1442))
			{
				WrappersManagerImpl.GetPatch(1442).__Gen_Wrap_11(this);
			}
			else if (component != null)
			{
				component.texture = value;
			}
		}

		public override void SaveValue()
		{
			if (WrappersManagerImpl.IsPatched(1443))
			{
				WrappersManagerImpl.GetPatch(1443).__Gen_Wrap_11(this);
			}
			else if (component != null)
			{
				value = component.texture;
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
