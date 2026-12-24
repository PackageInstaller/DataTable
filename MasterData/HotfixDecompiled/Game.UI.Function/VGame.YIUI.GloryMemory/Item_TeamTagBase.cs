namespace VGame.YIUI.GloryMemory
{
	public abstract class Item_TeamTagBase : BaseComponent
	{
		public enum EIsEmpty
		{
			Empty,
			NotEmpty
		}

		public const string PkgName = "GloryMemory";

		public const string ResName = "Item_TeamTag";

		public const string ResLoadPath = "VGameUI/GloryMemory/Prefabs/DependentRes/Item_TeamTag.prefab";

		public UIStateBinder u_ComIsEmpty { get; private set; }

		public TextMeshProUGUI u_ComTxt_TagTextMeshProUGUI { get; private set; }

		public UIEventP0 u_EventClick { get; private set; }

		protected UIEventHandleP0 u_EventClickHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_TeamTagBase)(this)).u_ComIsEmpty = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComIsEmpty")));
			((Item_TeamTagBase)(this)).u_ComTxt_TagTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TagTextMeshProUGUI")));
			((Item_TeamTagBase)(this)).u_EventClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClick")));
			((Item_TeamTagBase)(this)).u_EventClickHandle = (UIEventHandleP0)(((UIEventP0)(((Item_TeamTagBase)(this)).u_EventClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Item_TeamTagBase)(this)).u_EventClick)).Remove((UIEventHandleP0)(((Item_TeamTagBase)(this)).u_EventClickHandle));
		}

		protected virtual void OnEventClickAction()
		{
		}

		public virtual void ApplyStateIsEmpty(EIsEmpty stateEnum)
		{
			((UIStateBinder)(((Item_TeamTagBase)(this)).u_ComIsEmpty)).ApplyState(((int)stateEnum));
		}
	}
}
