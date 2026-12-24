namespace VGame.YIUI.PreBattleSystemProgress
{
	public abstract class LoadItemBase : BaseComponent
	{
		public const string PkgName = "PreBattleSystemProgress";

		public const string ResName = "LoadItem";

		public const string ResLoadPath = "VGameUI/PreBattleSystemProgress/Prefabs/LoadItem.prefab";

		public RectTransform u_ComBgRectTransform { get; private set; }

		public RectTransform u_ComErrorRectTransform { get; private set; }

		public TextMeshProUGUI u_ComNameTextMeshProUGUI { get; private set; }

		public RectTransform u_ComLoadFinishRectTransform { get; private set; }

		public RectTransform u_ComCheckmarkRectTransform { get; private set; }

		public RectTransform u_ComError_checkRectTransform { get; private set; }

		public CanvasGroup u_ComLoadFinishCanvasGroup { get; private set; }

		public Animator u_ComLoadItemAnimator { get; private set; }

		protected sealed override void UIBind()
		{
			((LoadItemBase)(this)).u_ComBgRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBgRectTransform")));
			((LoadItemBase)(this)).u_ComErrorRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComErrorRectTransform")));
			((LoadItemBase)(this)).u_ComNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComNameTextMeshProUGUI")));
			((LoadItemBase)(this)).u_ComLoadFinishRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComLoadFinishRectTransform")));
			((LoadItemBase)(this)).u_ComCheckmarkRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComCheckmarkRectTransform")));
			((LoadItemBase)(this)).u_ComError_checkRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComError_checkRectTransform")));
			((LoadItemBase)(this)).u_ComLoadFinishCanvasGroup = (CanvasGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<CanvasGroup>((string)("u_ComLoadFinishCanvasGroup")));
			((LoadItemBase)(this)).u_ComLoadItemAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComLoadItemAnimator")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
