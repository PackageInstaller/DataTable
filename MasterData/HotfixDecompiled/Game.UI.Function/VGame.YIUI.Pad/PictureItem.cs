namespace VGame.YIUI.Pad
{
	public sealed class PictureItem : PictureItemBase
	{
		protected override void Initialize()
		{
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
		}

		public void ShowNews(NewsData data)
		{
			((CNews)(data.NewsCfg)).Pic;
			VGame.YIUI.TextureLoader.SetTextureSync((Image)(((PictureItemBase)(this)).u_ComIconImage), (string)(((CNews)(data.NewsCfg)).Pic), (string)("PictureItem"), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((Node_Bottom)(((PictureItemBase)(this)).u_UINode_Bottom)).SetData((NewsData)(data));
		}
	}
}
