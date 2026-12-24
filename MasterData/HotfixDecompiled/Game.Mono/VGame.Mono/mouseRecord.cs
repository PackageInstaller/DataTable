namespace VGame.Mono
{
	[Serializable]
	public class mouseRecord
	{
		[SerializeField]
		public Vector2 pos;

		[SerializeField]
		public List<mouseRecordInPause> pauseRecord = new List<mouseRecordInPause>();

		[SerializeField]
		public bool bPause;

		[SerializeField]
		public bool bPointDown;

		[SerializeField]
		public double deltaTime;

		[SerializeField]
		public bool bClickZ;

		[SerializeField]
		public bool bClickX;

		[SerializeField]
		public bool bClickN;
	}
}
