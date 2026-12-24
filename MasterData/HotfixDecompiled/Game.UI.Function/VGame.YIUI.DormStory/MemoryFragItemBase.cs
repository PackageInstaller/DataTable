namespace VGame.YIUI.DormStory
{
	public abstract class MemoryFragItemBase : BaseComponent
	{
		public enum Estatue
		{
			unlock,
			locked
		}

		public const string PkgName = "DormStory";

		public const string ResName = "MemoryFragItem";

		public const string ResLoadPath = "VGameUI/DormStory/Prefabs/DependentRes/Items/MemoryFragItem.prefab";

		public UIButton u_ComStoryItemUIButton { get; private set; }

		public UIStateBinder u_ComStatue { get; private set; }

		public TextMeshProUGUI u_ComTxt_NextTextMeshProUGUI { get; private set; }

		public UIEventP0 u_EventClick { get; private set; }

		protected UIEventHandleP0 u_EventClickHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((MemoryFragItemBase)(this)).u_ComStoryItemUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComStoryItemUIButton")));
			((MemoryFragItemBase)(this)).u_ComStatue = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComStatue")));
			((MemoryFragItemBase)(this)).u_ComTxt_NextTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NextTextMeshProUGUI")));
			((MemoryFragItemBase)(this)).u_EventClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClick")));
			((MemoryFragItemBase)(this)).u_EventClickHandle = (UIEventHandleP0)(((UIEventP0)(((MemoryFragItemBase)(this)).u_EventClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((MemoryFragItemBase)(this)).u_EventClick)).Remove((UIEventHandleP0)(((MemoryFragItemBase)(this)).u_EventClickHandle));
		}

		protected virtual void OnEventClickAction()
		{
		}

		public virtual void ApplyStatestatue(Estatue stateEnum)
		{
			((UIStateBinder)(((MemoryFragItemBase)(this)).u_ComStatue)).ApplyState(((int)stateEnum));
		}
	}
}
