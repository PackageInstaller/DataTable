namespace VGame.YIUI.CharacterIPDetails
{
	public abstract class CharacterIPDetailsPanelBase : BasePanel
	{
		public const string PkgName = "CharacterIPDetails";

		public const string ResName = "CharacterIPDetailsPanel";

		public const string ResLoadPath = "VGameUI/CharacterIPDetails/Prefabs/CharacterIPDetailsPanel.prefab";

		public static string ItemTap = "VGameUI/CharacterIPDetails/Prefabs/DependentRes/ItemTap.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)(20);

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)(1);

		protected override float CachePanelTime => -649406715;

		public Animator u_ComPop_CharacterDetailsAnimator { get; private set; }

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_simpleTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_detailTextMeshProUGUI { get; private set; }

		public RawImage u_ComRawImageImage { get; private set; }

		public ItemTap u_UIItemTap_0 { get; private set; }

		public ItemTap u_UIItemTap_1 { get; private set; }

		public ItemTap u_UIItemTap_2 { get; private set; }

		public List<ItemTap> ItemTapList { get; private set; }

		public UIEventP0 u_EventClose { get; private set; }

		protected UIEventHandleP0 u_EventCloseHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(ItemTap);
		}

		protected sealed override void UIBind()
		{
			((CharacterIPDetailsPanelBase)(this)).u_ComPop_CharacterDetailsAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComPop_CharacterDetailsAnimator")));
			((CharacterIPDetailsPanelBase)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((CharacterIPDetailsPanelBase)(this)).u_ComTxt_simpleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_simpleTextMeshProUGUI")));
			((CharacterIPDetailsPanelBase)(this)).u_ComTxt_detailTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_detailTextMeshProUGUI")));
			((CharacterIPDetailsPanelBase)(this)).u_ComRawImageImage = (RawImage)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RawImage>((string)("u_ComRawImageImage")));
			((CharacterIPDetailsPanelBase)(this)).u_EventClose = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClose")));
			((CharacterIPDetailsPanelBase)(this)).u_EventCloseHandle = (UIEventHandleP0)(((UIEventP0)(((CharacterIPDetailsPanelBase)(this)).u_EventClose)).Add((UIEventDelegate)(new UIEventDelegate(OnEventCloseAction))));
			((CharacterIPDetailsPanelBase)(this)).u_UIItemTap_0 = (ItemTap)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<ItemTap>((string)("ItemTap_0")));
			((CharacterIPDetailsPanelBase)(this)).u_UIItemTap_1 = (ItemTap)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<ItemTap>((string)("ItemTap_1")));
			((CharacterIPDetailsPanelBase)(this)).u_UIItemTap_2 = (ItemTap)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<ItemTap>((string)("ItemTap_2")));
			((CharacterIPDetailsPanelBase)(this)).ItemTapList = (List<ItemTap>)(new List<ItemTap>(3)
			{
				((CharacterIPDetailsPanelBase)(this)).u_UIItemTap_0,
				((CharacterIPDetailsPanelBase)(this)).u_UIItemTap_1,
				((CharacterIPDetailsPanelBase)(this)).u_UIItemTap_2
			});
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((CharacterIPDetailsPanelBase)(this)).u_EventClose)).Remove((UIEventHandleP0)(((CharacterIPDetailsPanelBase)(this)).u_EventCloseHandle));
		}

		protected virtual void OnEventCloseAction()
		{
		}
	}
}
