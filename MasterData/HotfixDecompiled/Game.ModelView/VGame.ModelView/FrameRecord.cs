namespace VGame.ModelView
{
	[Serializable]
	public struct FrameRecord
	{
		[SerializeField]
		public float deltaTime;

		[SerializeField]
		public Vector3 cameraPos;

		[SerializeField]
		public Quaternion cameraRot;

		[SerializeField]
		public float cameraFov;

		[SerializeField]
		public List<FrameCharacterRecord> characterData;
	}
}
