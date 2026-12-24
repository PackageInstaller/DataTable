namespace VGame.YIUI.EmailFavorites
{
	public abstract class EmailFavoritesPanelsBase : BaseComponent
	{
		public const string PkgName = "EmailFavorites";

		public const string ResName = "EmailFavoritesPanels";

		public const string ResLoadPath = "VGameUI/EmailFavorites/Prefabs/EmailFavoritesPanels.prefab";

		public RectTransform u_ComBtn_BackRectTransform { get; private set; }

		public RectTransform u_ComTxt_NumRectTransform { get; private set; }

		public RectTransform u_ComClaimedRectTransform { get; private set; }

		public RectTransform u_ComBtn_HomeRectTransform { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect u_ComLoopScrollVerticalLoopVerticalScrollRect { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect u_ComLoopScrollHorizontalLoopHorizontalScrollRect { get; private set; }

		public Panel_Back u_UIPanel_Back { get; private set; }

		protected sealed override void UIBind()
		{
			((EmailFavoritesPanelsBase)(this)).u_ComBtn_BackRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBtn_BackRectTransform")));
			((EmailFavoritesPanelsBase)(this)).u_ComTxt_NumRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTxt_NumRectTransform")));
			((EmailFavoritesPanelsBase)(this)).u_ComClaimedRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComClaimedRectTransform")));
			((EmailFavoritesPanelsBase)(this)).u_ComBtn_HomeRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBtn_HomeRectTransform")));
			((EmailFavoritesPanelsBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect>((string)("u_ComLoopScrollVerticalLoopVerticalScrollRect")));
			((EmailFavoritesPanelsBase)(this)).u_ComLoopScrollHorizontalLoopHorizontalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect>((string)("u_ComLoopScrollHorizontalLoopHorizontalScrollRect")));
			((EmailFavoritesPanelsBase)(this)).u_UIPanel_Back = (Panel_Back)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Panel_Back>((string)("Panel_Back")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
