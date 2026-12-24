namespace VGame.YIUI.NpcTalk
{
	public abstract class NpcTalkPanelBase : BasePanel
	{
		public const string PkgName = "NpcTalk";

		public const string ResName = "NpcTalkPanel";

		public const string ResLoadPath = "VGameUI/NpcTalk/Prefabs/NpcTalkPanel.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(1);

		public override EPanelLayer Layer => (EPanelLayer)2;

		public override EPanelOption PanelOption => (EPanelOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelStackOption StackOption => (EPanelStackOption)(0);

		public override int Priority => 0;

		public TextMeshProUGUI u_ComW_ContentTextMeshProUGUI { get; private set; }

		public RectTransform u_ComRT_EventRectTransform { get; private set; }

		public RectTransform u_ComRT_SelectRectTransform { get; private set; }

		public RectTransform u_ComRT_NormalRectTransform { get; private set; }

		public UIButton u_ComW_ConfirmBtnButton { get; private set; }

		public TextMeshProUGUI u_ComW_NameTextMeshProUGUI { get; private set; }

		public RectTransform u_ComRT_ChoicesRectTransform { get; private set; }

		public RectTransform u_ComUI_NpcTalkRectTransform { get; private set; }

		public UIButton u_ComBgUIButton { get; private set; }

		protected sealed override void UIBind()
		{
			((NpcTalkPanelBase)(this)).u_ComW_ContentTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComW_ContentTextMeshProUGUI")));
			((NpcTalkPanelBase)(this)).u_ComRT_EventRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComRT_EventRectTransform")));
			((NpcTalkPanelBase)(this)).u_ComRT_SelectRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComRT_SelectRectTransform")));
			((NpcTalkPanelBase)(this)).u_ComRT_NormalRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComRT_NormalRectTransform")));
			((NpcTalkPanelBase)(this)).u_ComW_ConfirmBtnButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComW_ConfirmBtnButton")));
			((NpcTalkPanelBase)(this)).u_ComW_NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComW_NameTextMeshProUGUI")));
			((NpcTalkPanelBase)(this)).u_ComRT_ChoicesRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComRT_ChoicesRectTransform")));
			((NpcTalkPanelBase)(this)).u_ComUI_NpcTalkRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComUI_NpcTalkRectTransform")));
			((NpcTalkPanelBase)(this)).u_ComBgUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBgUIButton")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
