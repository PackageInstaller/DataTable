namespace VGame.YIUI.CultivationSettlement
{
	public abstract class CultivationSettlement_TeamDataViewBase : BaseView
	{
		public const string PkgName = "CultivationSettlement";

		public const string ResName = "CultivationSettlement_TeamDataView";

		public const string ResLoadPath = "VGameUI/CultivationSettlement/Prefabs/CultivationSettlement_TeamDataView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EViewWindowType ViewWindowType => (EViewWindowType)ExprUtility.Multiply((-1691519837), (0));

		public override EViewStackOption StackOption => (EViewStackOption)2;

		public RectTransform u_ComItem_ParentRectTransform { get; private set; }

		public CultivationSettlement_TeamDataItem u_UICultivationSettlement_TeamDataItem_3 { get; private set; }

		public CultivationSettlement_TeamDataItem u_UICultivationSettlement_TeamDataItem_2 { get; private set; }

		public CultivationSettlement_TeamDataItem u_UICultivationSettlement_TeamDataItem_1 { get; private set; }

		public CultivationSettlement_TeamDataItem u_UICultivationSettlement_TeamDataItem { get; private set; }

		public List<CultivationSettlement_TeamDataItem> CultivationSettlement_TeamDataItemList { get; private set; }

		protected sealed override void UIBind()
		{
			((CultivationSettlement_TeamDataViewBase)(this)).u_ComItem_ParentRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComItem_ParentRectTransform")));
			((CultivationSettlement_TeamDataViewBase)(this)).u_UICultivationSettlement_TeamDataItem_3 = (CultivationSettlement_TeamDataItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<CultivationSettlement_TeamDataItem>((string)("CultivationSettlement_TeamDataItem_3")));
			((CultivationSettlement_TeamDataViewBase)(this)).u_UICultivationSettlement_TeamDataItem_2 = (CultivationSettlement_TeamDataItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<CultivationSettlement_TeamDataItem>((string)("CultivationSettlement_TeamDataItem_2")));
			((CultivationSettlement_TeamDataViewBase)(this)).u_UICultivationSettlement_TeamDataItem_1 = (CultivationSettlement_TeamDataItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<CultivationSettlement_TeamDataItem>((string)("CultivationSettlement_TeamDataItem_1")));
			((CultivationSettlement_TeamDataViewBase)(this)).u_UICultivationSettlement_TeamDataItem = (CultivationSettlement_TeamDataItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<CultivationSettlement_TeamDataItem>((string)("CultivationSettlement_TeamDataItem")));
			((CultivationSettlement_TeamDataViewBase)(this)).CultivationSettlement_TeamDataItemList = (List<CultivationSettlement_TeamDataItem>)(new List<CultivationSettlement_TeamDataItem>(4)
			{
				((CultivationSettlement_TeamDataViewBase)(this)).u_UICultivationSettlement_TeamDataItem,
				((CultivationSettlement_TeamDataViewBase)(this)).u_UICultivationSettlement_TeamDataItem_1,
				((CultivationSettlement_TeamDataViewBase)(this)).u_UICultivationSettlement_TeamDataItem_2,
				((CultivationSettlement_TeamDataViewBase)(this)).u_UICultivationSettlement_TeamDataItem_3
			});
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
