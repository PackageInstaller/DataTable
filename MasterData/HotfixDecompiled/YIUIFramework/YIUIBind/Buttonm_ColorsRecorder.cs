namespace YIUIBind
{
	[Serializable]
	[Preserve]
	public class Buttonm_ColorsRecorder : GenericComponentRecorder<Button, ColorBlock>
	{
		public override void SetValue()
		{
			if (WrappersManagerImpl.IsPatched(1420))
			{
				WrappersManagerImpl.GetPatch(1420).__Gen_Wrap_11(this);
			}
			else
			{
				component.colors = value;
			}
		}

		public override void SaveValue()
		{
			if (WrappersManagerImpl.IsPatched(1421))
			{
				WrappersManagerImpl.GetPatch(1421).__Gen_Wrap_11(this);
			}
			else
			{
				value = component.colors;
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
