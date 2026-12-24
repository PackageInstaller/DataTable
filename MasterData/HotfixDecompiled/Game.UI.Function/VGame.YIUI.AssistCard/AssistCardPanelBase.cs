namespace VGame.YIUI.AssistCard
{
	public abstract class AssistCardPanelBase : BasePanel
	{
		public enum EisEmpty
		{
			Empty,
			Has
		}

		public const string PkgName = "AssistCard";

		public const string ResName = "AssistCardPanel";

		public const string ResLoadPath = "VGameUI/AssistCard/Prefabs/AssistCardPanel.prefab";

		public static string Item_AssCardSkill = "VGameUI/AssistCard/Prefabs/DependentRes/Item_AssCardSkill.prefab";

		public static string Item_AssistCardSelect = "VGameUI/AssistCard/Prefabs/DependentRes/Item_AssistCardSelect.prefab";

		public static string Btn_MenuPath = "VGameUI/Common/Prefabs/Item/Btn_Menu.prefab";

		public static string Item_CountdownTimePath = "VGameUI/Common/Prefabs/Item_CountdownTime.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)(0);

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => ExprUtility.Multiply((-1691519837), (0));

		public override EUICategory Category => (EUICategory)(0);

		public override bool PanelUseNewTransition => (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public override EPanelCoverType PanelCoverType => (EPanelCoverType)(0);

		public UIAnimationAdapter u_ComAssistCardPanelUIAnimationAdapter { get; private set; }

		public UIAnimationAdapter u_ComCommonCopyProcessBgUIAnimationAdapter { get; private set; }

		public UIStateBinder u_ComIsEmpty { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect u_ComPanel_CardLoopVerticalScrollRect { get; private set; }

		public GridLayoutGroup u_ComContentGridLayoutGroup { get; private set; }

		public RectTransform u_ComPanel_BtmBarRectTransform { get; private set; }

		public RectTransform u_ComCommissionTipsRectTransform { get; private set; }

		public Panel_Back u_UIPanel_Back { get; private set; }

		public Panel_Filter u_UIPanel_Filter { get; private set; }

		public Item_Currency u_UIItem_Currency_1 { get; private set; }

		public Item_Currency u_UIItem_Currency_2 { get; private set; }

		public Btn_Common_Mid u_UIBtn_Common_Mid { get; private set; }

		public Btn_Common_Big u_UIBtn_Common_Big_1 { get; private set; }

		public Btn_Common_Big u_UIBtn_Common_Big { get; private set; }

		public List<Item_Currency> Item_CurrencyList { get; private set; }

		public List<Btn_Common_Big> Btn_Common_BigList { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(Item_AssCardSkill);
			lstRes.Add(Item_AssistCardSelect);
			lstRes.Add(Btn_MenuPath);
			lstRes.Add(Item_CountdownTimePath);
		}

		protected sealed override void UIBind()
		{
			((AssistCardPanelBase)(this)).u_ComAssistCardPanelUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComAssistCardPanelUIAnimationAdapter")));
			((AssistCardPanelBase)(this)).u_ComCommonCopyProcessBgUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComCommonCopyProcessBgUIAnimationAdapter")));
			UIAnimationAdapter[] array = new UIAnimationAdapter[ExprUtility.Xor((-2097817526), (-2097817525))];
			array[ExprUtility.Multiply((-1691519837), (0))] = ((AssistCardPanelBase)(this)).u_ComCommonCopyProcessBgUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array));
			((AssistCardPanelBase)(this)).u_ComIsEmpty = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComIsEmpty")));
			((AssistCardPanelBase)(this)).u_ComPanel_CardLoopVerticalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect>((string)("u_ComPanel_CardLoopVerticalScrollRect")));
			((AssistCardPanelBase)(this)).u_ComContentGridLayoutGroup = (GridLayoutGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<GridLayoutGroup>((string)("u_ComContentGridLayoutGroup")));
			((AssistCardPanelBase)(this)).u_ComPanel_BtmBarRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPanel_BtmBarRectTransform")));
			((AssistCardPanelBase)(this)).u_ComCommissionTipsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComCommissionTipsRectTransform")));
			((AssistCardPanelBase)(this)).u_UIPanel_Back = (Panel_Back)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Panel_Back>((string)("Panel_Back")));
			((AssistCardPanelBase)(this)).u_UIPanel_Filter = (Panel_Filter)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Panel_Filter>((string)("Panel_Filter")));
			((AssistCardPanelBase)(this)).u_UIItem_Currency_1 = (Item_Currency)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Currency>((string)("u_UIItem_Currency_1")));
			((AssistCardPanelBase)(this)).u_UIItem_Currency_2 = (Item_Currency)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Currency>((string)("u_UIItem_Currency_2")));
			((AssistCardPanelBase)(this)).u_UIBtn_Common_Mid = (Btn_Common_Mid)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Common_Mid>((string)("Btn_Common_Mid")));
			((AssistCardPanelBase)(this)).u_UIBtn_Common_Big_1 = (Btn_Common_Big)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Common_Big>((string)("Btn_Common_Big_1")));
			((AssistCardPanelBase)(this)).u_UIBtn_Common_Big = (Btn_Common_Big)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Common_Big>((string)("Btn_Common_Big")));
			((AssistCardPanelBase)(this)).Item_CurrencyList = (List<Item_Currency>)(new List<Item_Currency>(2)
			{
				((AssistCardPanelBase)(this)).u_UIItem_Currency_1,
				((AssistCardPanelBase)(this)).u_UIItem_Currency_2
			});
			((AssistCardPanelBase)(this)).Btn_Common_BigList = (List<Btn_Common_Big>)(new List<Btn_Common_Big>(2)
			{
				((AssistCardPanelBase)(this)).u_UIBtn_Common_Big_1,
				((AssistCardPanelBase)(this)).u_UIBtn_Common_Big
			});
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateisEmpty(EisEmpty stateEnum)
		{
			((UIStateBinder)(((AssistCardPanelBase)(this)).u_ComIsEmpty)).ApplyState(((int)stateEnum));
		}
	}
}
