namespace URPGrabPass.Runtime
{
	[ExecuteInEditMode]
	[DisallowMultipleComponent]
	public class GrabPassItem : MonoBehaviour
	{
		private void OnEnable()
		{
			((GrabPassManager)(GrabPassManager.Instance)).AddGrabPassItem((GrabPassItem)(this));
		}

		private void OnDisable()
		{
			((GrabPassManager)(GrabPassManager.Instance)).RemoveGrabPassItem((GrabPassItem)(this));
		}
	}
}
