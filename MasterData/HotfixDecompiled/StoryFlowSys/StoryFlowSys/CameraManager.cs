namespace StoryFlowSys
{
	[ExecuteAlways]
	public class CameraManager : MonoBehaviour
	{
		public CameraSwitchSystem cameraSwitchSystem { get; set; }

		private void Start()
		{
			((CameraManager)(this)).cameraSwitchSystem = (CameraSwitchSystem)(((GameObject)(((UnityEngine.Component)(this)).gameObject)).GetComponent<CameraSwitchSystem>());
		}

		private void Update()
		{
		}

		private void OnDrawGizmos()
		{
		}
	}
}
