namespace VGame.YIUI.Common
{
	public abstract class Node_PhysicalExertionItemBase : BaseComponent
	{
		public enum EEnough
		{
			Enough,
			NotEnough
		}

		public const string PkgName = "Common";

		public const string ResName = "Node_PhysicalExertionItem";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Node_PhysicalExertionItem.prefab";

		public UIStateBinder u_ComEnough { get; private set; }

		public Image u_ComImg_ItemImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_NumTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_CountTextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((Node_PhysicalExertionItemBase)(this)).u_ComEnough = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComEnough")));
			((Node_PhysicalExertionItemBase)(this)).u_ComImg_ItemImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_ItemImage")));
			((Node_PhysicalExertionItemBase)(this)).u_ComTxt_NumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumTextMeshProUGUI")));
			((Node_PhysicalExertionItemBase)(this)).u_ComTxt_CountTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_CountTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateEnough(EEnough stateEnum)
		{
			((UIStateBinder)(((Node_PhysicalExertionItemBase)(this)).u_ComEnough)).ApplyState(((int)stateEnum));
		}
	}
}
