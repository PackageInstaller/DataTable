namespace VGame.YIUI.Common
{
	public abstract class Btn_Battle_FunctionBase : BaseComponent
	{
		public enum EBtnType
		{
			EditCore,
			EditQueue,
			AdjustTactics
		}

		public enum EIsSelect
		{
			Yes,
			No
		}

		public const string PkgName = "Common";

		public const string ResName = "Btn_Battle_Function";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Battle/Btn_Battle_Function.prefab";

		public UIStateBinder u_ComBtnType { get; private set; }

		public UIStateBinder u_ComIsSelect { get; private set; }

		public UIButton u_ComClickUIButton { get; private set; }

		protected sealed override void UIBind()
		{
			((Btn_Battle_FunctionBase)(this)).u_ComBtnType = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComBtnType")));
			((Btn_Battle_FunctionBase)(this)).u_ComIsSelect = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComIsSelect")));
			((Btn_Battle_FunctionBase)(this)).u_ComClickUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComClickUIButton")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateBtnType(EBtnType stateEnum)
		{
			((UIStateBinder)(((Btn_Battle_FunctionBase)(this)).u_ComBtnType)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateIsSelect(EIsSelect stateEnum)
		{
			((UIStateBinder)(((Btn_Battle_FunctionBase)(this)).u_ComIsSelect)).ApplyState(((int)stateEnum));
		}
	}
}
