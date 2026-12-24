namespace VGame.YIUI.CultivationSettlement
{
	public abstract class CultivationSettlement_CharacterFavorImproveViewBase : BaseView
	{
		public const string PkgName = "CultivationSettlement";

		public const string ResName = "CultivationSettlement_CharacterFavorImproveView";

		public const string ResLoadPath = "VGameUI/CultivationSettlement/Prefabs/CultivationSettlement_CharacterFavorImproveView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EViewWindowType ViewWindowType => (EViewWindowType)(0);

		public override EViewStackOption StackOption => (EViewStackOption)2;

		public override EUICategory Category => (EUICategory)ExprUtility.Multiply((-1691519837), (0));

		public UIAnimationAdapter u_ComCultivationSettlement_CharacterFavorImproveViewUIAnimationAdapter { get; private set; }

		public RectTransform u_ComHorizontalLayoutGroupRectTransform { get; private set; }

		public UIDataValueString u_DataPanelNameText { get; private set; }

		public UIDataValueString u_DataConfirmBtnText { get; private set; }

		public CultivationSettlement_CharacterFavorItem u_UICultivationSettlement_CharacterFavorItem { get; private set; }

		public CultivationSettlement_CharacterFavorItem u_UICultivationSettlement_CharacterFavorItem_1 { get; private set; }

		public CultivationSettlement_CharacterFavorItem u_UICultivationSettlement_CharacterFavorItem_2 { get; private set; }

		public CultivationSettlement_CharacterFavorItem u_UICultivationSettlement_CharacterFavorItem_3 { get; private set; }

		public List<CultivationSettlement_CharacterFavorItem> CultivationSettlement_CharacterFavorItemList { get; private set; }

		public UIEventP0 u_EventClickConfirmBtn { get; private set; }

		protected UIEventHandleP0 u_EventClickConfirmBtnHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((CultivationSettlement_CharacterFavorImproveViewBase)(this)).u_ComCultivationSettlement_CharacterFavorImproveViewUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComCultivationSettlement_CharacterFavorImproveViewUIAnimationAdapter")));
			((CultivationSettlement_CharacterFavorImproveViewBase)(this)).u_ComHorizontalLayoutGroupRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComHorizontalLayoutGroupRectTransform")));
			((CultivationSettlement_CharacterFavorImproveViewBase)(this)).u_DataPanelNameText = (UIDataValueString)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueString>((string)("u_DataPanelNameText")));
			((CultivationSettlement_CharacterFavorImproveViewBase)(this)).u_DataConfirmBtnText = (UIDataValueString)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueString>((string)("u_DataConfirmBtnText")));
			((CultivationSettlement_CharacterFavorImproveViewBase)(this)).u_EventClickConfirmBtn = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickConfirmBtn")));
			((CultivationSettlement_CharacterFavorImproveViewBase)(this)).u_EventClickConfirmBtnHandle = (UIEventHandleP0)(((UIEventP0)(((CultivationSettlement_CharacterFavorImproveViewBase)(this)).u_EventClickConfirmBtn)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickConfirmBtnAction))));
			((CultivationSettlement_CharacterFavorImproveViewBase)(this)).u_UICultivationSettlement_CharacterFavorItem = (CultivationSettlement_CharacterFavorItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<CultivationSettlement_CharacterFavorItem>((string)("CultivationSettlement_CharacterFavorItem")));
			((CultivationSettlement_CharacterFavorImproveViewBase)(this)).u_UICultivationSettlement_CharacterFavorItem_1 = (CultivationSettlement_CharacterFavorItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<CultivationSettlement_CharacterFavorItem>((string)("CultivationSettlement_CharacterFavorItem_1")));
			((CultivationSettlement_CharacterFavorImproveViewBase)(this)).u_UICultivationSettlement_CharacterFavorItem_2 = (CultivationSettlement_CharacterFavorItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<CultivationSettlement_CharacterFavorItem>((string)("CultivationSettlement_CharacterFavorItem_2")));
			((CultivationSettlement_CharacterFavorImproveViewBase)(this)).u_UICultivationSettlement_CharacterFavorItem_3 = (CultivationSettlement_CharacterFavorItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<CultivationSettlement_CharacterFavorItem>((string)("CultivationSettlement_CharacterFavorItem_3")));
			((CultivationSettlement_CharacterFavorImproveViewBase)(this)).CultivationSettlement_CharacterFavorItemList = (List<CultivationSettlement_CharacterFavorItem>)(new List<CultivationSettlement_CharacterFavorItem>(4)
			{
				((CultivationSettlement_CharacterFavorImproveViewBase)(this)).u_UICultivationSettlement_CharacterFavorItem,
				((CultivationSettlement_CharacterFavorImproveViewBase)(this)).u_UICultivationSettlement_CharacterFavorItem_1,
				((CultivationSettlement_CharacterFavorImproveViewBase)(this)).u_UICultivationSettlement_CharacterFavorItem_2,
				((CultivationSettlement_CharacterFavorImproveViewBase)(this)).u_UICultivationSettlement_CharacterFavorItem_3
			});
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((CultivationSettlement_CharacterFavorImproveViewBase)(this)).u_EventClickConfirmBtn)).Remove((UIEventHandleP0)(((CultivationSettlement_CharacterFavorImproveViewBase)(this)).u_EventClickConfirmBtnHandle));
		}

		protected virtual void OnEventClickConfirmBtnAction()
		{
		}
	}
}
