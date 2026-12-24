namespace StoryFlowSys
{
	[Serializable]
	[ExecuteAlways]
	public class CloneCameraState
	{
		public GameObject cloneCamera;

		public List<GameObject> hangingGarbage;

		public List<GameObject> relevantObject;

		public CameraPerformConfig cameraPerformConfig;

		public string targetTag;

		public GameObject parentCamera;

		public bool hasChild;

		public bool justBorn;

		public bool readyToDestory;

		public bool isAbsTransformCam;
	}
}
