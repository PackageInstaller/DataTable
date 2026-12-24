namespace VGame.YIUI.Common
{
	public abstract class Item_PhysicalExertionContentBase : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Item_PhysicalExertionContent";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item_PhysicalExertionContent.prefab";

		public TextMeshProUGUI u_ComTxt_Text01TextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_Text02TextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_Text03TextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_TipsTextMeshProUGUI { get; private set; }

		public Node_PhysicalExertionItem u_UINode_Item { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_PhysicalExertionContentBase)(this)).u_ComTxt_Text01TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Text01TextMeshProUGUI")));
			((Item_PhysicalExertionContentBase)(this)).u_ComTxt_Text02TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Text02TextMeshProUGUI")));
			((Item_PhysicalExertionContentBase)(this)).u_ComTxt_Text03TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Text03TextMeshProUGUI")));
			((Item_PhysicalExertionContentBase)(this)).u_ComTxt_TipsTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TipsTextMeshProUGUI")));
			((Item_PhysicalExertionContentBase)(this)).u_UINode_Item = (Node_PhysicalExertionItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Node_PhysicalExertionItem>((string)("Node_Item")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
