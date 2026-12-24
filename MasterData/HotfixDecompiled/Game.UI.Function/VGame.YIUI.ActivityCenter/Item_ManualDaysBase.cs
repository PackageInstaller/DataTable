namespace VGame.YIUI.ActivityCenter
{
	public abstract class Item_ManualDaysBase : BaseComponent
	{
		public enum EComplete
		{
			Completed,
			Lock,
			UnCompleted
		}

		public enum EOption
		{
			Option,
			UnOption
		}

		public const string PkgName = "ActivityCenter";

		public const string ResName = "Item_ManualDays";

		public const string ResLoadPath = "VGameUI/ActivityCenter/Prefabs/DependentRes/Item_ManualDays.prefab";

		public UIAnimationAdapter u_ComItem_ManualDaysUIAnimationAdapter { get; private set; }

		public UIStateBinder u_ComNodeUIStateBinder { get; private set; }

		public UIStateBinder u_ComNodeUIStateBinder_1 { get; private set; }

		public UIButton u_ComNodeUIButton { get; private set; }

		public RectTransform u_ComDayRedDotRectTransform { get; private set; }

		public RectTransform u_ComTaskRedDotRectTransform { get; private set; }

		public TextMeshProUGUI u_ComActTextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_ManualDaysBase)(this)).u_ComItem_ManualDaysUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_ManualDaysUIAnimationAdapter")));
			((Item_ManualDaysBase)(this)).u_ComNodeUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComNodeUIStateBinder")));
			((Item_ManualDaysBase)(this)).u_ComNodeUIStateBinder_1 = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComNodeUIStateBinder_1")));
			((Item_ManualDaysBase)(this)).u_ComNodeUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComNodeUIButton")));
			((Item_ManualDaysBase)(this)).u_ComDayRedDotRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComDayRedDotRectTransform")));
			((Item_ManualDaysBase)(this)).u_ComTaskRedDotRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTaskRedDotRectTransform")));
			((Item_ManualDaysBase)(this)).u_ComActTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComActTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateComplete(EComplete stateEnum)
		{
			((UIStateBinder)(((Item_ManualDaysBase)(this)).u_ComNodeUIStateBinder)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateOption(EOption stateEnum)
		{
			((UIStateBinder)(((Item_ManualDaysBase)(this)).u_ComNodeUIStateBinder_1)).ApplyState(((int)stateEnum));
		}
	}
}
