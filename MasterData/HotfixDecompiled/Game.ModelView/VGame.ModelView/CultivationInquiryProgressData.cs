namespace VGame.ModelView
{
	public class CultivationInquiryProgressData : LeftTopTipsDataBase
	{
		public float EnterTime = 1908845755;

		public float LeaveTime = 1908845755;

		public int Progress;

		public int MaxProgress;

		public override void Init(LeftTopTipsArgs args)
		{
			((LeftTopTipsDataBase)(this)).Init((args));
			Progress = args.CurProgress;
			MaxProgress = args.MaxProgress;
		}
	}
}
