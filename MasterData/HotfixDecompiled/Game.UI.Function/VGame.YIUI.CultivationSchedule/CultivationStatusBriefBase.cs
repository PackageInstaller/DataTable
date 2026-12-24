namespace VGame.YIUI.CultivationSchedule
{
	public abstract class CultivationStatusBriefBase : BaseComponent
	{
		public const string PkgName = "CultivationSchedule";

		public const string ResName = "CultivationStatusBrief";

		public const string ResLoadPath = "VGameUI/CultivationSchedule/Prefabs/Items/CultivationStatusBrief.prefab";

		public UIButton u_ComCultivationStatusBriefUIButton { get; private set; }

		public Image u_ComImg_IconImage { get; private set; }

		public TextMeshProUGUI u_ComText_DurationTextMeshProUGUI { get; private set; }

		public RectTransform u_ComImg_UpRectTransform { get; private set; }

		public RectTransform u_ComImg_DownRectTransform { get; private set; }

		public RectTransform u_ComImg_BalanceRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_LvTextMeshProUGUI { get; private set; }

		public UIEventP0 u_EventShowDetail { get; private set; }

		protected UIEventHandleP0 u_EventShowDetailHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((CultivationStatusBriefBase)(this)).u_ComCultivationStatusBriefUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComCultivationStatusBriefUIButton")));
			((CultivationStatusBriefBase)(this)).u_ComImg_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconImage")));
			((CultivationStatusBriefBase)(this)).u_ComText_DurationTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_DurationTextMeshProUGUI")));
			((CultivationStatusBriefBase)(this)).u_ComImg_UpRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_UpRectTransform")));
			((CultivationStatusBriefBase)(this)).u_ComImg_DownRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_DownRectTransform")));
			((CultivationStatusBriefBase)(this)).u_ComImg_BalanceRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_BalanceRectTransform")));
			((CultivationStatusBriefBase)(this)).u_ComTxt_LvTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_LvTextMeshProUGUI")));
			((CultivationStatusBriefBase)(this)).u_EventShowDetail = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventShowDetail")));
			((CultivationStatusBriefBase)(this)).u_EventShowDetailHandle = (UIEventHandleP0)(((UIEventP0)(((CultivationStatusBriefBase)(this)).u_EventShowDetail)).Add((UIEventDelegate)(new UIEventDelegate(OnEventShowDetailAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((CultivationStatusBriefBase)(this)).u_EventShowDetail)).Remove((UIEventHandleP0)(((CultivationStatusBriefBase)(this)).u_EventShowDetailHandle));
		}

		protected virtual void OnEventShowDetailAction()
		{
		}
	}
}
