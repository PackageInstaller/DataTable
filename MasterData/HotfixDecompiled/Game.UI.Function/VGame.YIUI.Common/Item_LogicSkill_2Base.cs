namespace VGame.YIUI.Common
{
	public abstract class Item_LogicSkill_2Base : BaseComponent
	{
		public enum Estates
		{
			Nomal,
			Locked
		}

		public enum EhasValue
		{
			not,
			has
		}

		public enum EIsBattle
		{
			RightAngle,
			RoundedCorner
		}

		public const string PkgName = "Common";

		public const string ResName = "Item_LogicSkill_2";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_LogicSkill_2.prefab";

		public UIStateBinder u_ComStates { get; private set; }

		public UIStateBinder u_ComHasValue { get; private set; }

		public UIStateBinder u_ComItem_LogicSkill_2UIStateBinder { get; private set; }

		public Image u_ComImg_IconImage { get; private set; }

		public RectTransform u_ComPlus_IconRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_ValueTextMeshProUGUI { get; private set; }

		public UIButton u_ComClickAreaYIUIButton { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_LogicSkill_2Base)(this)).u_ComStates = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComStates")));
			((Item_LogicSkill_2Base)(this)).u_ComHasValue = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComHasValue")));
			((Item_LogicSkill_2Base)(this)).u_ComItem_LogicSkill_2UIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComItem_LogicSkill_2UIStateBinder")));
			((Item_LogicSkill_2Base)(this)).u_ComImg_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconImage")));
			((Item_LogicSkill_2Base)(this)).u_ComPlus_IconRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPlus_IconRectTransform")));
			((Item_LogicSkill_2Base)(this)).u_ComTxt_ValueTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ValueTextMeshProUGUI")));
			((Item_LogicSkill_2Base)(this)).u_ComClickAreaYIUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComClickAreaYIUIButton")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStatestates(Estates stateEnum)
		{
			((UIStateBinder)(((Item_LogicSkill_2Base)(this)).u_ComStates)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStatehasValue(EhasValue stateEnum)
		{
			((UIStateBinder)(((Item_LogicSkill_2Base)(this)).u_ComHasValue)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateIsBattle(EIsBattle stateEnum)
		{
			((UIStateBinder)(((Item_LogicSkill_2Base)(this)).u_ComItem_LogicSkill_2UIStateBinder)).ApplyState(((int)stateEnum));
		}
	}
}
