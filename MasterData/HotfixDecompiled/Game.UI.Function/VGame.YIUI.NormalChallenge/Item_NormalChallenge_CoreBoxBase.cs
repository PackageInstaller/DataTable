namespace VGame.YIUI.NormalChallenge
{
	public abstract class Item_NormalChallenge_CoreBoxBase : BaseComponent
	{
		public const string PkgName = "NormalChallenge";

		public const string ResName = "Item_NormalChallenge_CoreBox";

		public const string ResLoadPath = "VGameUI/NormalChallenge/Prefabs/DependentRes/Item_NormalChallenge_CoreBox.prefab";

		public Image u_ComBtn_AdjustImage { get; private set; }

		public TextMeshProUGUI u_ComTxtTextMeshProUGUI { get; private set; }

		public UIEventP0 u_EventClickCoreBox { get; private set; }

		protected UIEventHandleP0 u_EventClickCoreBoxHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_NormalChallenge_CoreBoxBase)(this)).u_ComBtn_AdjustImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComBtn_AdjustImage")));
			((Item_NormalChallenge_CoreBoxBase)(this)).u_ComTxtTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxtTextMeshProUGUI")));
			((Item_NormalChallenge_CoreBoxBase)(this)).u_EventClickCoreBox = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickCoreBox")));
			((Item_NormalChallenge_CoreBoxBase)(this)).u_EventClickCoreBoxHandle = (UIEventHandleP0)(((UIEventP0)(((Item_NormalChallenge_CoreBoxBase)(this)).u_EventClickCoreBox)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickCoreBoxAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Item_NormalChallenge_CoreBoxBase)(this)).u_EventClickCoreBox)).Remove((UIEventHandleP0)(((Item_NormalChallenge_CoreBoxBase)(this)).u_EventClickCoreBoxHandle));
		}

		protected virtual void OnEventClickCoreBoxAction()
		{
		}
	}
}
