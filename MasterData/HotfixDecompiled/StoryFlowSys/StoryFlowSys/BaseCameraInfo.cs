namespace StoryFlowSys
{
	[Serializable]
	[ExecuteAlways]
	public class BaseCameraInfo
	{
		public string lensID;

		public CameraAngleType camAngle;

		public CameraShootingScale camShootingScale;

		public float FOV;

		public HangingInfoStringOffsetByName lookAtHanging;

		public HangingInfoStringOffsetByName followHanging;

		public string slotOffset;
	}
}
