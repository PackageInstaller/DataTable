namespace VGame.YIUI.FinalChallenge
{
	public abstract class FinalChallengePanel_DesignLayerBase : BaseComponent
	{
		public const string PkgName = "FinalChallenge";

		public const string ResName = "FinalChallengePanel_DesignLayer";

		public const string ResLoadPath = "VGameUI/FinalChallenge/Design/FinalChallengePanel_DesignLayer.prefab";

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI_1 { get; private set; }

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public RectTransform u_ComPrgRectTransform { get; private set; }

		public RectTransform u_ComImg_PrgRectTransform { get; private set; }

		public RectTransform u_ComEffect_PrgRectTransform { get; private set; }

		public Panel_Back u_UIPanel_Back { get; private set; }

		public Item_Final_Bubble u_UIItem_Final_Bubble_1 { get; private set; }

		public Item_Final_Bubble u_UIItem_Final_Bubble_2 { get; private set; }

		public Item_Final_Bubble u_UIItem_Final_Bubble_3 { get; private set; }

		public Btn_Common_Big u_UIBtn_Challenge { get; private set; }

		public List<Item_Final_Bubble> Item_Final_BubbleList { get; private set; }

		protected sealed override void UIBind()
		{
			((FinalChallengePanel_DesignLayerBase)(this)).u_ComTxt_TitleTextMeshProUGUI_1 = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI_1")));
			((FinalChallengePanel_DesignLayerBase)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((FinalChallengePanel_DesignLayerBase)(this)).u_ComPrgRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPrgRectTransform")));
			((FinalChallengePanel_DesignLayerBase)(this)).u_ComImg_PrgRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_PrgRectTransform")));
			((FinalChallengePanel_DesignLayerBase)(this)).u_ComEffect_PrgRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComEffect_PrgRectTransform")));
			((FinalChallengePanel_DesignLayerBase)(this)).u_UIPanel_Back = (Panel_Back)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Panel_Back>((string)("Panel_Back")));
			((FinalChallengePanel_DesignLayerBase)(this)).u_UIItem_Final_Bubble_1 = (Item_Final_Bubble)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Final_Bubble>((string)("Item_Final_Bubble_1")));
			((FinalChallengePanel_DesignLayerBase)(this)).u_UIItem_Final_Bubble_2 = (Item_Final_Bubble)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Final_Bubble>((string)("Item_Final_Bubble_2")));
			((FinalChallengePanel_DesignLayerBase)(this)).u_UIItem_Final_Bubble_3 = (Item_Final_Bubble)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Final_Bubble>((string)("Item_Final_Bubble_3")));
			((FinalChallengePanel_DesignLayerBase)(this)).u_UIBtn_Challenge = (Btn_Common_Big)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Common_Big>((string)("Btn_Challenge")));
			((FinalChallengePanel_DesignLayerBase)(this)).Item_Final_BubbleList = (List<Item_Final_Bubble>)(new List<Item_Final_Bubble>(3)
			{
				((FinalChallengePanel_DesignLayerBase)(this)).u_UIItem_Final_Bubble_1,
				((FinalChallengePanel_DesignLayerBase)(this)).u_UIItem_Final_Bubble_2,
				((FinalChallengePanel_DesignLayerBase)(this)).u_UIItem_Final_Bubble_3
			});
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
