namespace VGame.YIUI.ActivityCenter
{
	public abstract class Item_VtuberChallenge_Btn_2Base : BaseComponent
	{
		public enum EIsLocked
		{
			Yes,
			No
		}

		public enum EStyle
		{
			Style_1,
			Style_2
		}

		public const string PkgName = "ActivityCenter";

		public const string ResName = "Item_VtuberChallenge_Btn_2";

		public const string ResLoadPath = "VGameUI/ActivityCenter/Prefabs/DependentRes/Item_VtuberChallenge_Btn_2.prefab";

		public UIStateBinder u_ComDesign_VtuberChallenge_Btn_2UIStateBinder { get; private set; }

		public UIStateBinder u_ComDesign_VtuberChallenge_Btn_2UIStateBinder_1 { get; private set; }

		public TextMeshProUGUI u_ComTxt_NameTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_TimeTextMeshProUGUI { get; private set; }

		public VGameRedDotBindSingle u_ComVGameRedDotBindSingleVGameRedDotBindSingle { get; private set; }

		public UIEventP0 u_EventClick { get; private set; }

		protected UIEventHandleP0 u_EventClickHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_VtuberChallenge_Btn_2Base)(this)).u_ComDesign_VtuberChallenge_Btn_2UIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComDesign_VtuberChallenge_Btn_2UIStateBinder")));
			((Item_VtuberChallenge_Btn_2Base)(this)).u_ComDesign_VtuberChallenge_Btn_2UIStateBinder_1 = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComDesign_VtuberChallenge_Btn_2UIStateBinder_1")));
			((Item_VtuberChallenge_Btn_2Base)(this)).u_ComTxt_NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NameTextMeshProUGUI")));
			((Item_VtuberChallenge_Btn_2Base)(this)).u_ComTxt_TimeTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TimeTextMeshProUGUI")));
			((Item_VtuberChallenge_Btn_2Base)(this)).u_ComVGameRedDotBindSingleVGameRedDotBindSingle = (VGameRedDotBindSingle)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<VGameRedDotBindSingle>((string)("u_ComVGameRedDotBindSingleVGameRedDotBindSingle")));
			((Item_VtuberChallenge_Btn_2Base)(this)).u_EventClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClick")));
			((Item_VtuberChallenge_Btn_2Base)(this)).u_EventClickHandle = (UIEventHandleP0)(((UIEventP0)(((Item_VtuberChallenge_Btn_2Base)(this)).u_EventClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Item_VtuberChallenge_Btn_2Base)(this)).u_EventClick)).Remove((UIEventHandleP0)(((Item_VtuberChallenge_Btn_2Base)(this)).u_EventClickHandle));
		}

		protected virtual void OnEventClickAction()
		{
		}

		public virtual void ApplyStateIsLocked(EIsLocked stateEnum)
		{
			((UIStateBinder)(((Item_VtuberChallenge_Btn_2Base)(this)).u_ComDesign_VtuberChallenge_Btn_2UIStateBinder)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateStyle(EStyle stateEnum)
		{
			((UIStateBinder)(((Item_VtuberChallenge_Btn_2Base)(this)).u_ComDesign_VtuberChallenge_Btn_2UIStateBinder_1)).ApplyState(((int)stateEnum));
		}
	}
}
