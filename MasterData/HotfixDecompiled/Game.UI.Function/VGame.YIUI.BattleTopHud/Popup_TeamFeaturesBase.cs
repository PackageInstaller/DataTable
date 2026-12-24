namespace VGame.YIUI.BattleTopHud
{
	public abstract class Popup_TeamFeaturesBase : BaseComponent
	{
		public enum EWidth
		{
			Wide,
			Narrow
		}

		public enum EHyaline
		{
			Percent_100,
			Percent_90
		}

		public const string PkgName = "BattleTopHud";

		public const string ResName = "Popup_TeamFeatures";

		public const string ResLoadPath = "VGameUI/BattleTopHud/Prefabs/Popup_TeamFeatures.prefab";

		public UIStateBinder u_ComWidth { get; private set; }

		public UIAnimationAdapter u_ComPopup_TeamFeaturesUIAnimationAdapter { get; private set; }

		public UIStateBinder u_ComHyaline { get; private set; }

		public RectTransform u_ComAgainstWinLegendRectTransform { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect u_ComLoopScrollVerticalLoopVerticalScrollRect { get; private set; }

		protected sealed override void UIBind()
		{
			((Popup_TeamFeaturesBase)(this)).u_ComWidth = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComWidth")));
			((Popup_TeamFeaturesBase)(this)).u_ComPopup_TeamFeaturesUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComPopup_TeamFeaturesUIAnimationAdapter")));
			((Popup_TeamFeaturesBase)(this)).u_ComHyaline = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComHyaline")));
			((Popup_TeamFeaturesBase)(this)).u_ComAgainstWinLegendRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComAgainstWinLegendRectTransform")));
			((Popup_TeamFeaturesBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect>((string)("u_ComLoopScrollVerticalLoopVerticalScrollRect")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateWidth(EWidth stateEnum)
		{
			((UIStateBinder)(((Popup_TeamFeaturesBase)(this)).u_ComWidth)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateHyaline(EHyaline stateEnum)
		{
			((UIStateBinder)(((Popup_TeamFeaturesBase)(this)).u_ComHyaline)).ApplyState(((int)stateEnum));
		}
	}
}
