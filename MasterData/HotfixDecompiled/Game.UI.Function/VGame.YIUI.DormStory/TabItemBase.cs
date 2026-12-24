namespace VGame.YIUI.DormStory
{
	public abstract class TabItemBase : BaseComponent
	{
		public enum Estatue
		{
			select,
			normal
		}

		public const string PkgName = "DormStory";

		public const string ResName = "TabItem";

		public const string ResLoadPath = "VGameUI/DormStory/Prefabs/DependentRes/Items/TabItem.prefab";

		public Toggle u_ComTabItemToggle { get; private set; }

		public UIStateBinder u_ComTabItemUIStateBinder { get; private set; }

		public TextMeshProUGUI u_ComTitleTextMeshProUGUI { get; private set; }

		public UIEventP1<bool> u_EventToggle { get; private set; }

		protected UIEventHandleP1<bool> u_EventToggleHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((TabItemBase)(this)).u_ComTabItemToggle = (Toggle)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Toggle>((string)("u_ComTabItemToggle")));
			((TabItemBase)(this)).u_ComTabItemUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComTabItemUIStateBinder")));
			((TabItemBase)(this)).u_ComTitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTitleTextMeshProUGUI")));
			((TabItemBase)(this)).u_EventToggle = (UIEventP1<bool>)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP1<bool>>((string)("u_EventToggle")));
			((TabItemBase)(this)).u_EventToggleHandle = (UIEventHandleP1<bool>)(((UIEventP1<bool>)(((TabItemBase)(this)).u_EventToggle)).Add((UIEventDelegate<bool>)(new UIEventDelegate<bool>(OnEventToggleAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP1<bool>)(((TabItemBase)(this)).u_EventToggle)).Remove((UIEventHandleP1<bool>)(((TabItemBase)(this)).u_EventToggleHandle));
		}

		protected virtual void OnEventToggleAction(bool p1)
		{
		}

		public virtual void ApplyStatestatue(Estatue stateEnum)
		{
			((UIStateBinder)(((TabItemBase)(this)).u_ComTabItemUIStateBinder)).ApplyState(((int)stateEnum));
		}
	}
}
