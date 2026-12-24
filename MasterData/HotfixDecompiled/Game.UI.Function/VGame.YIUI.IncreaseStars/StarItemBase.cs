namespace VGame.YIUI.IncreaseStars
{
	public abstract class StarItemBase : BaseComponent
	{
		public const string PkgName = "IncreaseStars";

		public const string ResName = "StarItem";

		public const string ResLoadPath = "VGameUI/IncreaseStars/Prefabs/DependentRes/StarItem.prefab";

		public RectTransform u_ComNormalRectTransform { get; private set; }

		public RectTransform u_ComDefaultRectTransform { get; private set; }

		public RectTransform u_ComActiveRectTransform { get; private set; }

		public Animator u_ComStarItemAnimator { get; private set; }

		public Image u_ComDefault_starImage { get; private set; }

		protected sealed override void UIBind()
		{
			((VGame.YIUI.IncreaseStars.StarItemBase)(this)).u_ComNormalRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNormalRectTransform")));
			((VGame.YIUI.IncreaseStars.StarItemBase)(this)).u_ComDefaultRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComDefaultRectTransform")));
			((VGame.YIUI.IncreaseStars.StarItemBase)(this)).u_ComActiveRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComActiveRectTransform")));
			((VGame.YIUI.IncreaseStars.StarItemBase)(this)).u_ComStarItemAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComStarItemAnimator")));
			((VGame.YIUI.IncreaseStars.StarItemBase)(this)).u_ComDefault_starImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComDefault_starImage")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
