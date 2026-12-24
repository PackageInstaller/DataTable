namespace YIUIBind
{
	[Serializable]
	[Preserve]
	public class TextMeshProUGUIm_fontSizeRecorder : GenericComponentRecorder<TextMeshProUGUI, float>
	{
		public override void SetValue()
		{
			if (WrappersManagerImpl.IsPatched(1456))
			{
				WrappersManagerImpl.GetPatch(1456).__Gen_Wrap_11(this);
			}
			else
			{
				component.fontSize = value;
			}
		}

		public override void SaveValue()
		{
			if (WrappersManagerImpl.IsPatched(1457))
			{
				WrappersManagerImpl.GetPatch(1457).__Gen_Wrap_11(this);
			}
			else
			{
				value = component.fontSize;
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
