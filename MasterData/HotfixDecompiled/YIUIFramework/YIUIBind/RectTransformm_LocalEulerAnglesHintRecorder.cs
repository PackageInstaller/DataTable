namespace YIUIBind
{
	[Serializable]
	[Preserve]
	public class RectTransformm_LocalEulerAnglesHintRecorder : GenericComponentRecorder<RectTransform, Vector3>
	{
		public override void SetValue()
		{
			if (WrappersManagerImpl.IsPatched(1446))
			{
				WrappersManagerImpl.GetPatch(1446).__Gen_Wrap_11(this);
			}
			else
			{
				component.localEulerAngles = value;
			}
		}

		public override void SaveValue()
		{
			if (WrappersManagerImpl.IsPatched(1447))
			{
				WrappersManagerImpl.GetPatch(1447).__Gen_Wrap_11(this);
			}
			else
			{
				value = component.localEulerAngles;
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
