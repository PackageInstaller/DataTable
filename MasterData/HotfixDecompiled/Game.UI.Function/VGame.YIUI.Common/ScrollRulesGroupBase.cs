namespace VGame.YIUI.Common
{
	public abstract class ScrollRulesGroupBase : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "ScrollRulesGroup";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/ScrollRulesGroup.prefab";

		public UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRectMulti u_ComScrollViewLoopVerticalScrollRectMulti { get; private set; }

		public RectTransform u_ComContentRectTransform { get; private set; }

		public RectTransform u_ComScrollItemCacheRectTransform { get; private set; }

		protected sealed override void UIBind()
		{
			((ScrollRulesGroupBase)(this)).u_ComScrollViewLoopVerticalScrollRectMulti = (UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRectMulti)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRectMulti>((string)("u_ComScrollViewLoopVerticalScrollRectMulti")));
			((ScrollRulesGroupBase)(this)).u_ComContentRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComContentRectTransform")));
			((ScrollRulesGroupBase)(this)).u_ComScrollItemCacheRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComScrollItemCacheRectTransform")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
