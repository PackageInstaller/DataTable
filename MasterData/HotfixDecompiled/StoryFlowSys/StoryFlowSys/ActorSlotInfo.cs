namespace StoryFlowSys
{
	[Serializable]
	[ExecuteAlways]
	public class ActorSlotInfo
	{
		public GameObject slot;

		public GameObject actor;

		public int characterID;

		public GameObject initBoneTree;

		public List<string> relativeLogicCameraGroupSlogTag = new List<string>();

		public Dictionary<string, Transform> boneCacheMap = new Dictionary<string, Transform>();

		public Dictionary<string, Transform> initBoneCacheMap = new Dictionary<string, Transform>();

		public List<Transform> initPoseHanging = new List<Transform>();
	}
}
