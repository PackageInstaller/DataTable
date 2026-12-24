namespace YIUIBind
{
	[Serializable]
	[Preserve]
	public class RectTransformm_AnchoredPositionRecorder : GenericComponentRecorder<RectTransform, Vector2>
	{
		public override void SetValue()
		{
			if (WrappersManagerImpl.IsPatched(1444))
			{
				WrappersManagerImpl.GetPatch(1444).__Gen_Wrap_11(this);
			}
			else
			{
				component.anchoredPosition = value;
			}
		}

		public override void SaveValue()
		{
			if (WrappersManagerImpl.IsPatched(1445))
			{
				WrappersManagerImpl.GetPatch(1445).__Gen_Wrap_11(this);
			}
			else
			{
				value = component.anchoredPosition;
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
