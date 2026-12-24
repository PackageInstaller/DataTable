namespace YIUIBind
{
	[Serializable]
	[Preserve]
	public class TextMeshProUGUIm_textRecorder : GenericComponentRecorder<TextMeshProUGUI, string>
	{
		public override void SetValue()
		{
			if (WrappersManagerImpl.IsPatched(1460))
			{
				WrappersManagerImpl.GetPatch(1460).__Gen_Wrap_11(this);
			}
			else if (component != null)
			{
				component.text = value;
			}
		}

		public override void SaveValue()
		{
			if (WrappersManagerImpl.IsPatched(1461))
			{
				WrappersManagerImpl.GetPatch(1461).__Gen_Wrap_11(this);
			}
			else if (component != null)
			{
				value = component.text;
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
