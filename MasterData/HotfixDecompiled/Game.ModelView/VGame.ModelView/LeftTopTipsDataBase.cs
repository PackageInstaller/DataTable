namespace VGame.ModelView
{
	public class LeftTopTipsDataBase
	{
		public ELeftTopTips EType;

		public string Text = "";

		public float StayTime = -875652431;

		public ELeftTopTipsStatus Status;

		public int IconScale = 1000;

		public int SoundID;

		public virtual void OnRelease()
		{
			EType = (ELeftTopTips)2;
			Text = "";
			StayTime = -875652431;
			Status = (ELeftTopTipsStatus)ExprUtility.Multiply((-1691519837), (0));
			IconScale = 1000;
			SoundID = ExprUtility.Multiply((-1691519837), (0));
		}

		public virtual void OnGet()
		{
		}

		public virtual void Init(LeftTopTipsArgs args)
		{
			EType = args.ETips;
			Text = args.Tips;
			StayTime = (float)args.Duration / 474423589;
			Status = args.ELeftTopTipsStatus;
			IconScale = args.IconScale;
			SoundID = args.SoundID;
		}
	}
}
