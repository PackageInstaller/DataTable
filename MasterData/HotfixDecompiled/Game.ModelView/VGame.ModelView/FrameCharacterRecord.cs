namespace VGame.ModelView
{
	[Serializable]
	public struct FrameCharacterRecord
	{
		[SerializeField]
		public long id;

		[SerializeField]
		public int configID;

		[SerializeField]
		public bool bActive;

		[SerializeField]
		public Vector3 pos;

		[SerializeField]
		public Quaternion rot;

		[SerializeField]
		public string clip;

		[SerializeField]
		public float time;
	}
}
