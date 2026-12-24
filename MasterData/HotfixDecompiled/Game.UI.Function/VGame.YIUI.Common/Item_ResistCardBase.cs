namespace VGame.YIUI.Common
{
	public abstract class Item_ResistCardBase : BaseComponent
	{
		public enum EColor
		{
			CardBg_Blue,
			CardBg_Green,
			CardBg_Purple,
			CardBg_Yellow
		}

		public enum EIsExtra
		{
			Normal,
			StandOut
		}

		public enum EIsRight
		{
			List_notRight,
			List_Right
		}

		public enum EImageAtt
		{
			Miss,
			Focus,
			Block,
			Break
		}

		public const string PkgName = "Common";

		public const string ResName = "Item_ResistCard";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_ResistCard.prefab";

		public UIStateBinder u_ComColor { get; private set; }

		public UIStateBinder u_ComIsExtra { get; private set; }

		public UIStateBinder u_ComIsRight { get; private set; }

		public UIStateBinder u_ComImageAtt { get; private set; }

		public UIButton u_ComItem_ResistCardYIUIButton { get; private set; }

		public TextMeshProUGUI u_ComTxt_NameTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_Name_BigTextMeshProUGUI { get; private set; }

		public Image u_ComImg_TextImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_ValueTextMeshProUGUI { get; private set; }

		public UIEventP0 u_EventShowTips { get; private set; }

		protected UIEventHandleP0 u_EventShowTipsHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_ResistCardBase)(this)).u_ComColor = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComColor")));
			((Item_ResistCardBase)(this)).u_ComIsExtra = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComIsExtra")));
			((Item_ResistCardBase)(this)).u_ComIsRight = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComIsRight")));
			((Item_ResistCardBase)(this)).u_ComImageAtt = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComImageAtt")));
			((Item_ResistCardBase)(this)).u_ComItem_ResistCardYIUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComItem_ResistCardYIUIButton")));
			((Item_ResistCardBase)(this)).u_ComTxt_NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NameTextMeshProUGUI")));
			((Item_ResistCardBase)(this)).u_ComTxt_Name_BigTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Name_BigTextMeshProUGUI")));
			((Item_ResistCardBase)(this)).u_ComImg_TextImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_TextImage")));
			((Item_ResistCardBase)(this)).u_ComTxt_ValueTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ValueTextMeshProUGUI")));
			((Item_ResistCardBase)(this)).u_EventShowTips = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventShowTips")));
			((Item_ResistCardBase)(this)).u_EventShowTipsHandle = (UIEventHandleP0)(((UIEventP0)(((Item_ResistCardBase)(this)).u_EventShowTips)).Add((UIEventDelegate)(new UIEventDelegate(OnEventShowTipsAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Item_ResistCardBase)(this)).u_EventShowTips)).Remove((UIEventHandleP0)(((Item_ResistCardBase)(this)).u_EventShowTipsHandle));
		}

		protected virtual void OnEventShowTipsAction()
		{
		}

		public virtual void ApplyStateColor(EColor stateEnum)
		{
			((UIStateBinder)(((Item_ResistCardBase)(this)).u_ComColor)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateIsExtra(EIsExtra stateEnum)
		{
			((UIStateBinder)(((Item_ResistCardBase)(this)).u_ComIsExtra)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateIsRight(EIsRight stateEnum)
		{
			((UIStateBinder)(((Item_ResistCardBase)(this)).u_ComIsRight)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateImageAtt(EImageAtt stateEnum)
		{
			((UIStateBinder)(((Item_ResistCardBase)(this)).u_ComImageAtt)).ApplyState(((int)stateEnum));
		}
	}
}
