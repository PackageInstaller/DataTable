namespace VGame.YIUI.CultivationSchedule
{
	public abstract class Item_PressureBarBase : BaseComponent
	{
		public enum Ecolor
		{
			State0_green,
			State1_yellow,
			State2_red
		}

		public const string PkgName = "CultivationSchedule";

		public const string ResName = "Item_PressureBar";

		public const string ResLoadPath = "VGameUI/CultivationSchedule/Prefabs/New/Item_PressureBar.prefab";

		public UIStateBinder u_ComItem_PressureBarUIStateBinder { get; private set; }

		public TextMeshProUGUI u_ComTxt_BeforeTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_SymbolTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_AfterTextMeshProUGUI { get; private set; }

		public RectTransform u_ComImg_BarRectTransform { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_PressureBarBase)(this)).u_ComItem_PressureBarUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComItem_PressureBarUIStateBinder")));
			((Item_PressureBarBase)(this)).u_ComTxt_BeforeTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_BeforeTextMeshProUGUI")));
			((Item_PressureBarBase)(this)).u_ComTxt_SymbolTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_SymbolTextMeshProUGUI")));
			((Item_PressureBarBase)(this)).u_ComTxt_AfterTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_AfterTextMeshProUGUI")));
			((Item_PressureBarBase)(this)).u_ComImg_BarRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_BarRectTransform")));
		}

		protected sealed override void UnUIBind()
		{
		}

		protected virtual void ApplyStatecolor(Ecolor stateEnum)
		{
			((UIStateBinder)(((Item_PressureBarBase)(this)).u_ComItem_PressureBarUIStateBinder)).ApplyState(((int)stateEnum));
		}
	}
}
