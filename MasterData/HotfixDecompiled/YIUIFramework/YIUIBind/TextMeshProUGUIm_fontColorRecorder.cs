namespace YIUIBind
{
	[Serializable]
	[Preserve]
	public class TextMeshProUGUIm_fontColorRecorder : GenericComponentRecorder<TextMeshProUGUI, Color>
	{
		public override void SetValue()
		{
			if (WrappersManagerImpl.IsPatched(1454))
			{
				WrappersManagerImpl.GetPatch(1454).__Gen_Wrap_11(this);
			}
			else
			{
				component.color = value;
			}
		}

		public override void SaveValue()
		{
			if (WrappersManagerImpl.IsPatched(1455))
			{
				WrappersManagerImpl.GetPatch(1455).__Gen_Wrap_11(this);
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
