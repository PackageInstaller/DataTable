namespace VGame.YIUI.Common
{
	public abstract class Item_ExpCard_4Base : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Item_ExpCard_4";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_ExpCard_4.prefab";

		public Image u_ComImg_IconImage { get; private set; }

		public Image u_ComPic_state_1Image { get; private set; }

		public Image u_ComPic_state_2Image { get; private set; }

		public Image u_ComPic_state_3Image { get; private set; }

		public Image u_ComImg_DecoImage { get; private set; }

		public UIEventP0 u_EventOpenTips { get; private set; }

		protected UIEventHandleP0 u_EventOpenTipsHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_ExpCard_4Base)(this)).u_ComImg_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconImage")));
			((Item_ExpCard_4Base)(this)).u_ComPic_state_1Image = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComPic_state_1Image")));
			((Item_ExpCard_4Base)(this)).u_ComPic_state_2Image = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComPic_state_2Image")));
			((Item_ExpCard_4Base)(this)).u_ComPic_state_3Image = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComPic_state_3Image")));
			((Item_ExpCard_4Base)(this)).u_ComImg_DecoImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_DecoImage")));
			((Item_ExpCard_4Base)(this)).u_EventOpenTips = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventOpenTips")));
			((Item_ExpCard_4Base)(this)).u_EventOpenTipsHandle = (UIEventHandleP0)(((UIEventP0)(((Item_ExpCard_4Base)(this)).u_EventOpenTips)).Add((UIEventDelegate)(new UIEventDelegate(OnEventOpenTipsAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Item_ExpCard_4Base)(this)).u_EventOpenTips)).Remove((UIEventHandleP0)(((Item_ExpCard_4Base)(this)).u_EventOpenTipsHandle));
		}

		protected virtual void OnEventOpenTipsAction()
		{
		}
	}
}
