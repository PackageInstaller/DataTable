namespace VGame.YIUI.Common
{
	public abstract class Pnl_StyleListBase : BaseComponent
	{
		public enum EColor
		{
			Blue,
			Purple,
			Green
		}

		public const string PkgName = "Common";

		public const string ResName = "Pnl_StyleList";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Pnl_StyleList.prefab";

		public Animator u_ComPnl_StyleListAnimator { get; private set; }

		public UIStateBinder u_ComColor { get; private set; }

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public ScrollRect u_ComLoopScrollVerticalScrollRect { get; private set; }

		protected sealed override void UIBind()
		{
			((Pnl_StyleListBase)(this)).u_ComPnl_StyleListAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComPnl_StyleListAnimator")));
			((Pnl_StyleListBase)(this)).u_ComColor = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComColor")));
			((Pnl_StyleListBase)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((Pnl_StyleListBase)(this)).u_ComLoopScrollVerticalScrollRect = (ScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<ScrollRect>((string)("u_ComLoopScrollVerticalScrollRect")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateColor(EColor stateEnum)
		{
			((UIStateBinder)(((Pnl_StyleListBase)(this)).u_ComColor)).ApplyState(((int)stateEnum));
		}
	}
}
