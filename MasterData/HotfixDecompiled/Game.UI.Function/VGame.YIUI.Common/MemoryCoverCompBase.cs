namespace VGame.YIUI.Common
{
	public abstract class MemoryCoverCompBase : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "MemoryCoverComp";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/MemoryCoverComp.prefab";

		public UIAnimationAdapter u_ComMemoryCoverCompUIAnimationAdapter { get; private set; }

		public RectTransform u_ComMaskRectTransform { get; private set; }

		public RawImage u_ComImg_MemoryCardRawImage { get; private set; }

		public RectTransform u_ComWinRectTransform { get; private set; }

		public Image u_ComTeamImgImage { get; private set; }

		public RectTransform u_ComButton_StatusDetailMaskRectTransform { get; private set; }

		public UIButton u_ComButton_StatusDetailMaskUIButton { get; private set; }

		public RectTransform u_ComContainer_StatusesRectTransform { get; private set; }

		public RectTransform u_ComNode_NoneRectTransform { get; private set; }

		public UIDataValueString u_DataRankingText { get; private set; }

		public UIDataValueString u_DataTeamNameText { get; private set; }

		public UIDataValueBool u_DataWin { get; private set; }

		public Item_CultivationScore u_UIItem_CultivationScore { get; private set; }

		public CommonStatusTips u_UICommonStatusTips { get; private set; }

		public UIEventP0 u_EventClickStatusMask { get; private set; }

		protected UIEventHandleP0 u_EventClickStatusMaskHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((MemoryCoverCompBase)(this)).u_ComMemoryCoverCompUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComMemoryCoverCompUIAnimationAdapter")));
			((MemoryCoverCompBase)(this)).u_ComMaskRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComMaskRectTransform")));
			((MemoryCoverCompBase)(this)).u_ComImg_MemoryCardRawImage = (RawImage)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RawImage>((string)("u_ComImg_MemoryCardRawImage")));
			((MemoryCoverCompBase)(this)).u_ComWinRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComWinRectTransform")));
			((MemoryCoverCompBase)(this)).u_ComTeamImgImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComTeamImgImage")));
			((MemoryCoverCompBase)(this)).u_ComButton_StatusDetailMaskRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComButton_StatusDetailMaskRectTransform")));
			((MemoryCoverCompBase)(this)).u_ComButton_StatusDetailMaskUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComButton_StatusDetailMaskUIButton")));
			((MemoryCoverCompBase)(this)).u_ComContainer_StatusesRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComContainer_StatusesRectTransform")));
			((MemoryCoverCompBase)(this)).u_ComNode_NoneRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNode_NoneRectTransform")));
			((MemoryCoverCompBase)(this)).u_DataRankingText = (UIDataValueString)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueString>((string)("u_DataRankingText")));
			((MemoryCoverCompBase)(this)).u_DataTeamNameText = (UIDataValueString)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueString>((string)("u_DataTeamNameText")));
			((MemoryCoverCompBase)(this)).u_DataWin = (UIDataValueBool)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueBool>((string)("u_DataWin")));
			((MemoryCoverCompBase)(this)).u_EventClickStatusMask = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickStatusMask")));
			((MemoryCoverCompBase)(this)).u_EventClickStatusMaskHandle = (UIEventHandleP0)(((UIEventP0)(((MemoryCoverCompBase)(this)).u_EventClickStatusMask)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickStatusMaskAction))));
			((MemoryCoverCompBase)(this)).u_UIItem_CultivationScore = (Item_CultivationScore)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_CultivationScore>((string)("Item_CultivationScore")));
			((MemoryCoverCompBase)(this)).u_UICommonStatusTips = (CommonStatusTips)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<CommonStatusTips>((string)("CommonStatusTips")));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((MemoryCoverCompBase)(this)).u_EventClickStatusMask)).Remove((UIEventHandleP0)(((MemoryCoverCompBase)(this)).u_EventClickStatusMaskHandle));
		}

		protected virtual void OnEventClickStatusMaskAction()
		{
		}
	}
}
