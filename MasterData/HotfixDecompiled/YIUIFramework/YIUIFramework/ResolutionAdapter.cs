namespace YIUIFramework
{
	[RequireComponent(typeof(CanvasScaler))]
	[ExecuteInEditMode]
	public class ResolutionAdapter : MonoBehaviour
	{
		private Canvas canvas;

		private CanvasScaler scaler;

		private void Awake()
		{
			if (WrappersManagerImpl.IsPatched(2717))
			{
				WrappersManagerImpl.GetPatch(2717).__Gen_Wrap_11(this);
				return;
			}
			canvas = GetComponent<Canvas>();
			if (!(null == canvas) && canvas.isRootCanvas)
			{
				AdaptResolution();
			}
		}

		private void AdaptResolution()
		{
			if (WrappersManagerImpl.IsPatched(2718))
			{
				WrappersManagerImpl.GetPatch(2718).__Gen_Wrap_11(this);
				return;
			}
			if (null == scaler)
			{
				scaler = GetComponent<CanvasScaler>();
			}
			float num = (float)Screen.width / (float)Screen.height;
			float num2 = scaler.referenceResolution.x / scaler.referenceResolution.y;
			if (num >= num2)
			{
				scaler.matchWidthOrHeight = 1f;
			}
			else
			{
				scaler.matchWidthOrHeight = 0f;
			}
		}
	}
}
