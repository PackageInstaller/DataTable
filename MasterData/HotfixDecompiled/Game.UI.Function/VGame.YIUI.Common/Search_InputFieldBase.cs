namespace VGame.YIUI.Common
{
	public abstract class Search_InputFieldBase : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Search_InputField";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Search_InputField.prefab";

		public TMP_InputField u_ComSearch_InputFieldTMP_InputField { get; private set; }

		public UIButton u_ComSearchBtnUIButton { get; private set; }

		public UIEventP0 u_EventClickSearch { get; private set; }

		protected UIEventHandleP0 u_EventClickSearchHandle { get; private set; }

		public UIEventP1<string> u_EventInputFieldChanged { get; private set; }

		protected UIEventHandleP1<string> u_EventInputFieldChangedHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Search_InputFieldBase)(this)).u_ComSearch_InputFieldTMP_InputField = (TMP_InputField)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_InputField>((string)("u_ComSearch_InputFieldTMP_InputField")));
			((Search_InputFieldBase)(this)).u_ComSearchBtnUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComSearchBtnUIButton")));
			((Search_InputFieldBase)(this)).u_EventClickSearch = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickSearch")));
			((Search_InputFieldBase)(this)).u_EventClickSearchHandle = (UIEventHandleP0)(((UIEventP0)(((Search_InputFieldBase)(this)).u_EventClickSearch)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickSearchAction))));
			((Search_InputFieldBase)(this)).u_EventInputFieldChanged = (UIEventP1<string>)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP1<string>>((string)("u_EventInputFieldChanged")));
			((Search_InputFieldBase)(this)).u_EventInputFieldChangedHandle = (UIEventHandleP1<string>)(((UIEventP1<string>)(((Search_InputFieldBase)(this)).u_EventInputFieldChanged)).Add((UIEventDelegate<string>)(new UIEventDelegate<string>(OnEventInputFieldChangedAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Search_InputFieldBase)(this)).u_EventClickSearch)).Remove((UIEventHandleP0)(((Search_InputFieldBase)(this)).u_EventClickSearchHandle));
			((UIEventP1<string>)(((Search_InputFieldBase)(this)).u_EventInputFieldChanged)).Remove((UIEventHandleP1<string>)(((Search_InputFieldBase)(this)).u_EventInputFieldChangedHandle));
		}

		protected virtual void OnEventClickSearchAction()
		{
		}

		protected virtual void OnEventInputFieldChangedAction(string p1)
		{
		}
	}
}
