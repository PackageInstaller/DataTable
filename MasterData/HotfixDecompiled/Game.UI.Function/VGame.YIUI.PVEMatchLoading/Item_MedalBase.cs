namespace VGame.YIUI.PVEMatchLoading
{
	public abstract class Item_MedalBase : BaseComponent
	{
		public const string PkgName = "PVEMatchLoading";

		public const string ResName = "Item_Medal";

		public const string ResLoadPath = "VGameUI/PVEMatchLoading/Prefabs/DependentRes/Item_Medal.prefab";

		public Image u_ComImg_Medal { get; private set; }

		public UIEventP0 u_EventClick { get; private set; }

		protected UIEventHandleP0 u_EventClickHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_MedalBase)(this)).u_ComImg_Medal = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_Medal")));
			((Item_MedalBase)(this)).u_EventClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClick")));
			((Item_MedalBase)(this)).u_EventClickHandle = (UIEventHandleP0)(((UIEventP0)(((Item_MedalBase)(this)).u_EventClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Item_MedalBase)(this)).u_EventClick)).Remove((UIEventHandleP0)(((Item_MedalBase)(this)).u_EventClickHandle));
		}

		protected virtual void OnEventClickAction()
		{
		}
	}
}
