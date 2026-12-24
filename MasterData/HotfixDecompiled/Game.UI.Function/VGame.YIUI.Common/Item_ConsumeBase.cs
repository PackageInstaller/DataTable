namespace VGame.YIUI.Common
{
	public abstract class Item_ConsumeBase : BaseComponent
	{
		public enum EValueStates
		{
			Normal,
			Strike
		}

		public const string PkgName = "Common";

		public const string ResName = "Item_Consume";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_Consume.prefab";

		public UIStateBinder u_ComValueStates { get; private set; }

		public RectTransform u_ComTxt_TitleRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_ValueTextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_ConsumeBase)(this)).u_ComValueStates = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComValueStates")));
			((Item_ConsumeBase)(this)).u_ComTxt_TitleRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTxt_TitleRectTransform")));
			((Item_ConsumeBase)(this)).u_ComTxt_ValueTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ValueTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateValueStates(EValueStates stateEnum)
		{
			((UIStateBinder)(((Item_ConsumeBase)(this)).u_ComValueStates)).ApplyState(((int)stateEnum));
		}
	}
}
