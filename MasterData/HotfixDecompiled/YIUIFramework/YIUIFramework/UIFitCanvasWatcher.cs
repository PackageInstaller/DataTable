namespace YIUIFramework
{
	public class UIFitCanvasWatcher : UIBehaviour
	{
		protected override void OnRectTransformDimensionsChange()
		{
			if (WrappersManagerImpl.IsPatched(1645))
			{
				WrappersManagerImpl.GetPatch(1645).__Gen_Wrap_11(this);
				return;
			}
			base.OnRectTransformDimensionsChange();
			RectTransform rectTransform = (RectTransform)transform;
			Log.LogInfo("[FitWatcher] " + gameObject.name + " rect=" + rectTransform.rect.size.ToString() + " screen=" + Screen.width + "x" + Screen.height);
			if (Singleton<PanelMgr>.Exist)
			{
				Singleton<PanelMgr>.Inst.RequestRefit();
			}
		}

		public void <>iFixBaseProxy_OnRectTransformDimensionsChange()
		{
			base.OnRectTransformDimensionsChange();
		}
	}
}
