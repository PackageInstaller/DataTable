namespace VGame.YIUI.RubbingAssist
{
	public abstract class Itme_RubbAssistBase : BaseComponent
	{
		public enum EcardRarity
		{
			N,
			R,
			SR,
			SSR
		}

		public enum ESelect
		{
			未选中,
			选中
		}

		public enum EIsOn
		{
			NOEquip,
			Equip,
			Overload
		}

		public enum EIsNew
		{
			Old,
			New
		}

		public enum EEmpty
		{
			Default,
			N,
			R,
			SR,
			SSR
		}

		public enum ENum
		{
			One,
			Two,
			Three,
			Four,
			Five
		}

		public const string PkgName = "RubbingAssist";

		public const string ResName = "Itme_RubbAssist";

		public const string ResLoadPath = "VGameUI/RubbingAssist/Prefabs/DependentRes/Itme_RubbAssist.prefab";

		public UIStateBinder u_ComCardRarity { get; private set; }

		public UIStateBinder u_ComSelect { get; private set; }

		public UIStateBinder u_ComIsOn { get; private set; }

		public UIButton u_ComItme_RubbAssistButton { get; private set; }

		public UIAnimationAdapter u_ComItme_RubbAssistUIAnimationAdapter { get; private set; }

		public UIStateBinder u_ComIsNew { get; private set; }

		public UIStateBinder u_ComEmpty { get; private set; }

		public RawImage u_ComImg_CardImage { get; private set; }

		public TextMeshProUGUI u_ComRubbNameTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComLevelTextMeshProUGUI { get; private set; }

		public RectTransform u_ComBg_2RectTransform { get; private set; }

		public UIStateBinder u_ComNum { get; private set; }

		public UIAnimationAdapter u_ComItem_RedPointNewUIAnimationAdapter { get; private set; }

		public Item_LayoutStar u_UIItem_LayoutStar { get; private set; }

		public UIEventP0 u_EventSelect { get; private set; }

		protected UIEventHandleP0 u_EventSelectHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Itme_RubbAssistBase)(this)).u_ComCardRarity = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComCardRarity")));
			((Itme_RubbAssistBase)(this)).u_ComSelect = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComSelect")));
			((Itme_RubbAssistBase)(this)).u_ComIsOn = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComIsOn")));
			((Itme_RubbAssistBase)(this)).u_ComItme_RubbAssistButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComItme_RubbAssistButton")));
			((Itme_RubbAssistBase)(this)).u_ComItme_RubbAssistUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItme_RubbAssistUIAnimationAdapter")));
			((Itme_RubbAssistBase)(this)).u_ComIsNew = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComIsNew")));
			((Itme_RubbAssistBase)(this)).u_ComEmpty = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComEmpty")));
			((Itme_RubbAssistBase)(this)).u_ComImg_CardImage = (RawImage)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RawImage>((string)("u_ComImg_CardImage")));
			((Itme_RubbAssistBase)(this)).u_ComRubbNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComRubbNameTextMeshProUGUI")));
			((Itme_RubbAssistBase)(this)).u_ComLevelTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComLevelTextMeshProUGUI")));
			((Itme_RubbAssistBase)(this)).u_ComBg_2RectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBg_2RectTransform")));
			((Itme_RubbAssistBase)(this)).u_ComNum = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComNum")));
			((Itme_RubbAssistBase)(this)).u_ComItem_RedPointNewUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_RedPointNewUIAnimationAdapter")));
			UIAnimationAdapter[] array = new UIAnimationAdapter[1];
			array[0] = ((Itme_RubbAssistBase)(this)).u_ComItem_RedPointNewUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array));
			((Itme_RubbAssistBase)(this)).u_EventSelect = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventSelect")));
			((Itme_RubbAssistBase)(this)).u_EventSelectHandle = (UIEventHandleP0)(((UIEventP0)(((Itme_RubbAssistBase)(this)).u_EventSelect)).Add((UIEventDelegate)(new UIEventDelegate(OnEventSelectAction))));
			((Itme_RubbAssistBase)(this)).u_UIItem_LayoutStar = (Item_LayoutStar)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_LayoutStar>((string)("Item_LayoutStar")));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Itme_RubbAssistBase)(this)).u_EventSelect)).Remove((UIEventHandleP0)(((Itme_RubbAssistBase)(this)).u_EventSelectHandle));
		}

		protected virtual void OnEventSelectAction()
		{
		}

		public virtual void ApplyStatecardRarity(EcardRarity stateEnum)
		{
			((UIStateBinder)(((Itme_RubbAssistBase)(this)).u_ComCardRarity)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateSelect(ESelect stateEnum)
		{
			((UIStateBinder)(((Itme_RubbAssistBase)(this)).u_ComSelect)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateIsOn(EIsOn stateEnum)
		{
			((UIStateBinder)(((Itme_RubbAssistBase)(this)).u_ComIsOn)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateIsNew(EIsNew stateEnum)
		{
			((UIStateBinder)(((Itme_RubbAssistBase)(this)).u_ComIsNew)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateEmpty(EEmpty stateEnum)
		{
			((UIStateBinder)(((Itme_RubbAssistBase)(this)).u_ComEmpty)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateNum(ENum stateEnum)
		{
			((UIStateBinder)(((Itme_RubbAssistBase)(this)).u_ComNum)).ApplyState(((int)stateEnum));
		}
	}
}
