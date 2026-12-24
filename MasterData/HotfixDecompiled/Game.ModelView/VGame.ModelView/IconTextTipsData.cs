namespace VGame.ModelView
{
	public class IconTextTipsData : LeftTopTipsDataBase
	{
		public string IconPath;

		public ELeftTopTipsIcon IconType;

		public ELeftTopTipsRightTopIcon RightTopIconType;

		public override void OnRelease()
		{
			((LeftTopTipsDataBase)(this)).OnRelease();
			IconType = (ELeftTopTipsIcon)(0);
			RightTopIconType = (ELeftTopTipsRightTopIcon)ExprUtility.Multiply((-1691519837), (0));
			IconPath = null;
		}

		public override void Init(LeftTopTipsArgs args)
		{
			((LeftTopTipsDataBase)(this)).Init((args));
			IconPath = args.IconPath;
			IconType = args.EIcon;
			RightTopIconType = args.EFrontIcon;
		}
	}
}
