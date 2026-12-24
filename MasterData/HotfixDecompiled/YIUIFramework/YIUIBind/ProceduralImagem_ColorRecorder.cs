namespace YIUIBind
{
	[Serializable]
	[Preserve]
	public class ProceduralImagem_ColorRecorder : GenericComponentRecorder<ProceduralImage, Color>
	{
		public override void SetValue()
		{
			if (WrappersManagerImpl.IsPatched(1438))
			{
				WrappersManagerImpl.GetPatch(1438).__Gen_Wrap_11(this);
			}
			else
			{
				component.color = value;
			}
		}

		public override void SaveValue()
		{
			if (WrappersManagerImpl.IsPatched(1439))
			{
				WrappersManagerImpl.GetPatch(1439).__Gen_Wrap_11(this);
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
