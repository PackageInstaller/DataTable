namespace VGame.ModelView
{
	[Serializable]
	public class VideoWwiseData
	{
		public int WwiseID;

		public bool LoopWithVideo = (byte)(1) != 0;

		public bool StopOnClipEnd = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public bool StopOnTimelineEnd = (byte)(1) != 0;
	}
}
