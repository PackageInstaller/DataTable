namespace YIUIBind
{
	[Serializable]
	[Preserve]
	public class TextMeshProUGUIm_fontStyleRecorder : GenericComponentRecorder<TextMeshProUGUI, FontStyles>
	{
		public override void SetValue()
		{
			if (WrappersManagerImpl.IsPatched(1458))
			{
				WrappersManagerImpl.GetPatch(1458).__Gen_Wrap_11(this);
			}
			else
			{
				component.fontStyle = value;
			}
		}

		public override void SaveValue()
		{
			if (WrappersManagerImpl.IsPatched(1459))
			{
				WrappersManagerImpl.GetPatch(1459).__Gen_Wrap_11(this);
			}
			else
			{
				value = component.fontStyle;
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
