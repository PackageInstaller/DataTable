namespace VGame.YIUI.GloryMemory
{
	public abstract class Item_TeamStoryChapterTabBase : BaseComponent
	{
		public enum EIsSelected
		{
			Yes,
			No
		}

		public enum EIsLock
		{
			Yes,
			No
		}

		public const string PkgName = "GloryMemory";

		public const string ResName = "Item_TeamStoryChapterTab";

		public const string ResLoadPath = "VGameUI/GloryMemory/Prefabs/DependentRes/Item_TeamStoryChapterTab.prefab";

		public UIStateBinder u_ComIsSelected { get; private set; }

		public UIStateBinder u_ComIsLock { get; private set; }

		public TextMeshProUGUI u_ComTxt_LabelTextMeshProUGUI { get; private set; }

		public RectTransform u_ComItem_RedPointRectTransform { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_TeamStoryChapterTabBase)(this)).u_ComIsSelected = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComIsSelected")));
			((Item_TeamStoryChapterTabBase)(this)).u_ComIsLock = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComIsLock")));
			((Item_TeamStoryChapterTabBase)(this)).u_ComTxt_LabelTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_LabelTextMeshProUGUI")));
			((Item_TeamStoryChapterTabBase)(this)).u_ComItem_RedPointRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComItem_RedPointRectTransform")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateIsSelected(EIsSelected stateEnum)
		{
			((UIStateBinder)(((Item_TeamStoryChapterTabBase)(this)).u_ComIsSelected)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateIsLock(EIsLock stateEnum)
		{
			((UIStateBinder)(((Item_TeamStoryChapterTabBase)(this)).u_ComIsLock)).ApplyState(((int)stateEnum));
		}
	}
}
