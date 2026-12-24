namespace VGame.YIUI.GloryMemory
{
	public abstract class Item_SwitchListCellBase : BaseComponent
	{
		public enum EIsSelect
		{
			Yes,
			No
		}

		public const string PkgName = "GloryMemory";

		public const string ResName = "Item_SwitchListCell";

		public const string ResLoadPath = "VGameUI/GloryMemory/Prefabs/DependentRes/Item_SwitchListCell.prefab";

		public UIStateBinder u_ComIsSelect { get; private set; }

		public RectTransform u_ComItem_RedPointRectTransform { get; private set; }

		public Image u_ComImg_IconImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_NameTextMeshProUGUI { get; private set; }

		public UIEventP0 u_EventClick { get; private set; }

		protected UIEventHandleP0 u_EventClickHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_SwitchListCellBase)(this)).u_ComIsSelect = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComIsSelect")));
			((Item_SwitchListCellBase)(this)).u_ComItem_RedPointRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComItem_RedPointRectTransform")));
			((Item_SwitchListCellBase)(this)).u_ComImg_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconImage")));
			((Item_SwitchListCellBase)(this)).u_ComTxt_NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NameTextMeshProUGUI")));
			((Item_SwitchListCellBase)(this)).u_EventClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClick")));
			((Item_SwitchListCellBase)(this)).u_EventClickHandle = (UIEventHandleP0)(((UIEventP0)(((Item_SwitchListCellBase)(this)).u_EventClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Item_SwitchListCellBase)(this)).u_EventClick)).Remove((UIEventHandleP0)(((Item_SwitchListCellBase)(this)).u_EventClickHandle));
		}

		protected virtual void OnEventClickAction()
		{
		}

		public virtual void ApplyStateIsSelect(EIsSelect stateEnum)
		{
			((UIStateBinder)(((Item_SwitchListCellBase)(this)).u_ComIsSelect)).ApplyState(((int)stateEnum));
		}
	}
}
