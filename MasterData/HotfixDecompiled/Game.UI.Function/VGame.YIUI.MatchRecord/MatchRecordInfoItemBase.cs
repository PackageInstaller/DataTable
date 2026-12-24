namespace VGame.YIUI.MatchRecord
{
	public abstract class MatchRecordInfoItemBase : BaseComponent
	{
		public enum EIconshow
		{
			show,
			none
		}

		public enum ECollect
		{
			Nocollect,
			Collected
		}

		public enum ESelect
		{
			Normal,
			Select
		}

		public const string PkgName = "MatchRecord";

		public const string ResName = "MatchRecordInfoItem";

		public const string ResLoadPath = "VGameUI/MatchRecord/Prefabs/DependentRes/MatchRecordInfoItem.prefab";

		public UIStateBinder u_ComIconshow { get; private set; }

		public UIStateBinder u_ComCollect { get; private set; }

		public UIStateBinder u_ComSelect { get; private set; }

		public UIAnimationAdapter u_ComMatchRecordInfoItemUIAnimationAdapter { get; private set; }

		public RectTransform u_ComImg_SelectRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_NameTextMeshProUGUI { get; private set; }

		public RectTransform u_ComMask_PictureRectTransform { get; private set; }

		public RawImage u_ComImg_PictureRawImage { get; private set; }

		public Image u_ComIcon_TeamImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_TeamNameTextMeshProUGUI { get; private set; }

		public Image u_ComImageImage { get; private set; }

		public RectTransform u_ComNode_StaminaRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_NumTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_NameTextMeshProUGUI_1 { get; private set; }

		public RectTransform u_ComSlot_IconGroupRectTransform { get; private set; }

		public YIUIMatchUIElementSlot u_ComNode_IconGroupYIUIMatchUIElementSlot { get; private set; }

		public RectTransform u_ComNode_DetailRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_DetailTextMeshProUGUI { get; private set; }

		public RectTransform u_ComNode_CommissionRectTransform { get; private set; }

		public Item_CultivationScore u_UIItem_CultivationScore { get; private set; }

		public UIEventP0 u_EventClickItem { get; private set; }

		protected UIEventHandleP0 u_EventClickItemHandle { get; private set; }

		public UIEventP0 u_EventOpenDetail { get; private set; }

		protected UIEventHandleP0 u_EventOpenDetailHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((MatchRecordInfoItemBase)(this)).u_ComIconshow = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComIconshow")));
			((MatchRecordInfoItemBase)(this)).u_ComCollect = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComCollect")));
			((MatchRecordInfoItemBase)(this)).u_ComSelect = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComSelect")));
			((MatchRecordInfoItemBase)(this)).u_ComMatchRecordInfoItemUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComMatchRecordInfoItemUIAnimationAdapter")));
			((MatchRecordInfoItemBase)(this)).u_ComImg_SelectRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_SelectRectTransform")));
			((MatchRecordInfoItemBase)(this)).u_ComTxt_NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NameTextMeshProUGUI")));
			((MatchRecordInfoItemBase)(this)).u_ComMask_PictureRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComMask_PictureRectTransform")));
			((MatchRecordInfoItemBase)(this)).u_ComImg_PictureRawImage = (RawImage)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RawImage>((string)("u_ComImg_PictureRawImage")));
			((MatchRecordInfoItemBase)(this)).u_ComIcon_TeamImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComIcon_TeamImage")));
			((MatchRecordInfoItemBase)(this)).u_ComTxt_TeamNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TeamNameTextMeshProUGUI")));
			((MatchRecordInfoItemBase)(this)).u_ComImageImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImageImage")));
			((MatchRecordInfoItemBase)(this)).u_ComNode_StaminaRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNode_StaminaRectTransform")));
			((MatchRecordInfoItemBase)(this)).u_ComTxt_NumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumTextMeshProUGUI")));
			((MatchRecordInfoItemBase)(this)).u_ComTxt_NameTextMeshProUGUI_1 = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NameTextMeshProUGUI_1")));
			((MatchRecordInfoItemBase)(this)).u_ComSlot_IconGroupRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComSlot_IconGroupRectTransform")));
			((MatchRecordInfoItemBase)(this)).u_ComNode_IconGroupYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComNode_IconGroupYIUIMatchUIElementSlot")));
			((MatchRecordInfoItemBase)(this)).u_ComNode_DetailRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNode_DetailRectTransform")));
			((MatchRecordInfoItemBase)(this)).u_ComTxt_DetailTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_DetailTextMeshProUGUI")));
			((MatchRecordInfoItemBase)(this)).u_ComNode_CommissionRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNode_CommissionRectTransform")));
			((MatchRecordInfoItemBase)(this)).u_EventClickItem = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickItem")));
			((MatchRecordInfoItemBase)(this)).u_EventClickItemHandle = (UIEventHandleP0)(((UIEventP0)(((MatchRecordInfoItemBase)(this)).u_EventClickItem)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickItemAction))));
			((MatchRecordInfoItemBase)(this)).u_EventOpenDetail = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventOpenDetail")));
			((MatchRecordInfoItemBase)(this)).u_EventOpenDetailHandle = (UIEventHandleP0)(((UIEventP0)(((MatchRecordInfoItemBase)(this)).u_EventOpenDetail)).Add((UIEventDelegate)(new UIEventDelegate(OnEventOpenDetailAction))));
			((MatchRecordInfoItemBase)(this)).u_UIItem_CultivationScore = (Item_CultivationScore)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_CultivationScore>((string)("Item_CultivationScore")));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((MatchRecordInfoItemBase)(this)).u_EventClickItem)).Remove((UIEventHandleP0)(((MatchRecordInfoItemBase)(this)).u_EventClickItemHandle));
			((UIEventP0)(((MatchRecordInfoItemBase)(this)).u_EventOpenDetail)).Remove((UIEventHandleP0)(((MatchRecordInfoItemBase)(this)).u_EventOpenDetailHandle));
		}

		protected virtual void OnEventClickItemAction()
		{
		}

		protected virtual void OnEventOpenDetailAction()
		{
		}

		public virtual void ApplyStateIconshow(EIconshow stateEnum)
		{
			((UIStateBinder)(((MatchRecordInfoItemBase)(this)).u_ComIconshow)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateCollect(ECollect stateEnum)
		{
			((UIStateBinder)(((MatchRecordInfoItemBase)(this)).u_ComCollect)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateSelect(ESelect stateEnum)
		{
			((UIStateBinder)(((MatchRecordInfoItemBase)(this)).u_ComSelect)).ApplyState(((int)stateEnum));
		}
	}
}
