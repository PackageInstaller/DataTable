namespace Slate.ActionClips
{
	[Serializable]
	[MovedFrom(false, null, null, "Slate.ActionClips.StoryFlowBodyAdditiveEditClip/BoneDelta")]
	public class StoryFlowAdditiveBoneDelta
	{
		public string path;

		public Vector3 localPositionDelta;

		public Quaternion localRotationDelta;

		public StoryFlowAdditiveBoneDelta()
		{
		}

		public StoryFlowAdditiveBoneDelta(string path, Vector3 localPositionDelta, Quaternion localRotationDelta)
		{
			this.path = path;
			this.localPositionDelta = localPositionDelta;
			this.localRotationDelta = localRotationDelta;
		}
	}
}
