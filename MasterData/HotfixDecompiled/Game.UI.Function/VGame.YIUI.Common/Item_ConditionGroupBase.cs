namespace VGame.YIUI.Common
{
	public abstract class Item_ConditionGroupBase : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Item_ConditionGroup";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_ConditionGroup.prefab";

		public UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect u_ComLoopScrollVerticalLoopVerticalScrollRect { get; private set; }

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public CanvasGroup u_ComItem_ConditionGroupCanvasGroup { get; private set; }

		public UIDataValueString u_DataTitle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_ConditionGroupBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect>((string)("u_ComLoopScrollVerticalLoopVerticalScrollRect")));
			((Item_ConditionGroupBase)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((Item_ConditionGroupBase)(this)).u_ComItem_ConditionGroupCanvasGroup = (CanvasGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<CanvasGroup>((string)("u_ComItem_ConditionGroupCanvasGroup")));
			((Item_ConditionGroupBase)(this)).u_DataTitle = (UIDataValueString)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueString>((string)("u_DataTitle")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
