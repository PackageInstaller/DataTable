namespace StoryFlowSys
{
	[Serializable]
	[ExecuteAlways]
	public class LogicCameraGroupInfo
	{
		public int templateID;

		public List<int> targetSlotIndex;

		public string targetSlotsTag;

		public int subGroupIndex;

		public GameObject groupGameObject;

		public Transform cameraSource;
	}
}
