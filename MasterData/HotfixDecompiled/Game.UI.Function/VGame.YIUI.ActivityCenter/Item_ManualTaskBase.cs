namespace VGame.YIUI.ActivityCenter
{
	public abstract class Item_ManualTaskBase : BaseComponent
	{
		public enum EComplete
		{
			UnComplete,
			Complete
		}

		public const string PkgName = "ActivityCenter";

		public const string ResName = "Item_ManualTask";

		public const string ResLoadPath = "VGameUI/ActivityCenter/Prefabs/DependentRes/Item_ManualTask.prefab";

		public UIStateBinder u_ComNodeUIStateBinder { get; private set; }

		public TextMeshProUGUI u_ComTxt_NumTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_ContentTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_ProgressTextMeshProUGUI { get; private set; }

		public Btn_Common_Small u_UIBtn_Common_Small { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_ManualTaskBase)(this)).u_ComNodeUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComNodeUIStateBinder")));
			((Item_ManualTaskBase)(this)).u_ComTxt_NumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumTextMeshProUGUI")));
			((Item_ManualTaskBase)(this)).u_ComTxt_ContentTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ContentTextMeshProUGUI")));
			((Item_ManualTaskBase)(this)).u_ComTxt_ProgressTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ProgressTextMeshProUGUI")));
			((Item_ManualTaskBase)(this)).u_UIBtn_Common_Small = (Btn_Common_Small)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Common_Small>((string)("Btn_Common_Small")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateComplete(EComplete stateEnum)
		{
			((UIStateBinder)(((Item_ManualTaskBase)(this)).u_ComNodeUIStateBinder)).ApplyState(((int)stateEnum));
		}
	}
}
