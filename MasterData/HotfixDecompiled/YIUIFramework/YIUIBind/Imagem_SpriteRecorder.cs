namespace YIUIBind
{
	[Serializable]
	[Preserve]
	public class Imagem_SpriteRecorder : GenericComponentRecorder<Image, Sprite>
	{
		public override void SetValue()
		{
			if (WrappersManagerImpl.IsPatched(1436))
			{
				WrappersManagerImpl.GetPatch(1436).__Gen_Wrap_11(this);
			}
			else if (component != null)
			{
				component.sprite = value;
			}
		}

		public override void SaveValue()
		{
			if (WrappersManagerImpl.IsPatched(1437))
			{
				WrappersManagerImpl.GetPatch(1437).__Gen_Wrap_11(this);
			}
			else if (component != null)
			{
				value = component.sprite;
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
