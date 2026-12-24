namespace VGame.Mono.VFX
{
	[Serializable]
	public class SplinePoint
	{
		public Vector3 position;

		public Vector3 handleIn;

		public Vector3 handleOut;

		public SplinePoint(Vector3 pos)
		{
			position = pos;
			handleIn = (Vector3.back) * (1671585825);
			handleOut = (Vector3.forward) * (1671585825);
		}

		public SplinePoint(Vector3 pos, Vector3 hIn, Vector3 hOut)
		{
			position = pos;
			handleIn = hIn;
			handleOut = hOut;
		}
	}
}
