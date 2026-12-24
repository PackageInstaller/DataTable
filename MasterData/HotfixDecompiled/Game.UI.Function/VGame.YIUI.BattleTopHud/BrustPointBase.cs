namespace VGame.YIUI.BattleTopHud
{
	public abstract class BrustPointBase : BaseComponent
	{
		public const string PkgName = "BattleTopHud";

		public const string ResName = "BrustPoint";

		public const string ResLoadPath = "VGameUI/BattleTopHud/Prefabs/BrustPoint.prefab";

		public TextMeshProUGUI u_ComTxt_RoundTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_Num_BlueTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_Num_RedTextMeshProUGUI { get; private set; }

		public RectTransform u_ComBlanceRectTransform { get; private set; }

		public Animator u_ComBrustPointAnimator { get; private set; }

		public Image u_ComImg_IconImage { get; private set; }

		public Image u_ComImg_IconImage_1 { get; private set; }

		public Image u_ComImg_IconImage_2 { get; private set; }

		public UIStateBinder u_ComBrustPoint { get; private set; }

		public UIEventP0 u_EventOnClickRoundVS { get; private set; }

		protected UIEventHandleP0 u_EventOnClickRoundVSHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((BrustPointBase)(this)).u_ComTxt_RoundTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_RoundTextMeshProUGUI")));
			((BrustPointBase)(this)).u_ComTxt_Num_BlueTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Num_BlueTextMeshProUGUI")));
			((BrustPointBase)(this)).u_ComTxt_Num_RedTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Num_RedTextMeshProUGUI")));
			((BrustPointBase)(this)).u_ComBlanceRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBlanceRectTransform")));
			((BrustPointBase)(this)).u_ComBrustPointAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComBrustPointAnimator")));
			((BrustPointBase)(this)).u_ComImg_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconImage")));
			((BrustPointBase)(this)).u_ComImg_IconImage_1 = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconImage_1")));
			((BrustPointBase)(this)).u_ComImg_IconImage_2 = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconImage_2")));
			((BrustPointBase)(this)).u_ComBrustPoint = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComBrustPoint")));
			((BrustPointBase)(this)).u_EventOnClickRoundVS = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventOnClickRoundVS")));
			((BrustPointBase)(this)).u_EventOnClickRoundVSHandle = (UIEventHandleP0)(((UIEventP0)(((BrustPointBase)(this)).u_EventOnClickRoundVS)).Add((UIEventDelegate)(new UIEventDelegate(OnEventOnClickRoundVSAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((BrustPointBase)(this)).u_EventOnClickRoundVS)).Remove((UIEventHandleP0)(((BrustPointBase)(this)).u_EventOnClickRoundVSHandle));
		}

		protected virtual void OnEventOnClickRoundVSAction()
		{
		}
	}
}
