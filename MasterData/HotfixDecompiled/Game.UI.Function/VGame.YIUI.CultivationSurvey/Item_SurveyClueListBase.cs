namespace VGame.YIUI.CultivationSurvey
{
	public abstract class Item_SurveyClueListBase : BaseComponent
	{
		public const string PkgName = "CultivationSurvey";

		public const string ResName = "Item_SurveyClueList";

		public const string ResLoadPath = "VGameUI/CultivationSurvey/Prefabs/DependentRes/Item_SurveyClueList.prefab";

		public UIAnimationAdapter u_ComItem_SurveyClueListUIAnimationAdapter { get; private set; }

		public RectTransform u_ComImg_LineRectTransform { get; private set; }

		public TargetTaskItem u_UITargetTaskItem { get; private set; }

		public TargetTaskItem u_UITargetTaskItem_1 { get; private set; }

		public TargetTaskItem u_UITargetTaskItem_2 { get; private set; }

		public TargetTaskItem u_UITargetTaskItem_3 { get; private set; }

		public List<TargetTaskItem> TargetTaskItemList { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_SurveyClueListBase)(this)).u_ComItem_SurveyClueListUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_SurveyClueListUIAnimationAdapter")));
			((Item_SurveyClueListBase)(this)).u_ComImg_LineRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_LineRectTransform")));
			((Item_SurveyClueListBase)(this)).u_UITargetTaskItem = (TargetTaskItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<TargetTaskItem>((string)("TargetTaskItem")));
			((Item_SurveyClueListBase)(this)).u_UITargetTaskItem_1 = (TargetTaskItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<TargetTaskItem>((string)("TargetTaskItem_1")));
			((Item_SurveyClueListBase)(this)).u_UITargetTaskItem_2 = (TargetTaskItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<TargetTaskItem>((string)("TargetTaskItem_2")));
			((Item_SurveyClueListBase)(this)).u_UITargetTaskItem_3 = (TargetTaskItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<TargetTaskItem>((string)("TargetTaskItem_3")));
			((Item_SurveyClueListBase)(this)).TargetTaskItemList = (List<TargetTaskItem>)(new List<TargetTaskItem>(4)
			{
				((Item_SurveyClueListBase)(this)).u_UITargetTaskItem,
				((Item_SurveyClueListBase)(this)).u_UITargetTaskItem_1,
				((Item_SurveyClueListBase)(this)).u_UITargetTaskItem_2,
				((Item_SurveyClueListBase)(this)).u_UITargetTaskItem_3
			});
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
