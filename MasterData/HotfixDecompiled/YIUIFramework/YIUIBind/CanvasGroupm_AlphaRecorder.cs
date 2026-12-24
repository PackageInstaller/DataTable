namespace YIUIBind
{
	[Serializable]
	[Preserve]
	public class CanvasGroupm_AlphaRecorder : GenericComponentRecorder<CanvasGroup, float>
	{
		public override void SetValue()
		{
			if (WrappersManagerImpl.IsPatched(1422))
			{
				WrappersManagerImpl.GetPatch(1422).__Gen_Wrap_11(this);
			}
			else
			{
				component.alpha = value;
			}
		}

		public override void SaveValue()
		{
			if (WrappersManagerImpl.IsPatched(1423))
			{
				WrappersManagerImpl.GetPatch(1423).__Gen_Wrap_11(this);
			}
			else
			{
				value = component.alpha;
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
