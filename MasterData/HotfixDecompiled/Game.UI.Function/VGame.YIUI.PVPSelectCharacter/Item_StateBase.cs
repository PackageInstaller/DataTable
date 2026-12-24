namespace VGame.YIUI.PVPSelectCharacter
{
	public abstract class Item_StateBase : BaseComponent
	{
		public const string PkgName = "PVPSelectCharacter";

		public const string ResName = "Item_State";

		public const string ResLoadPath = "VGameUI/PVPSelectCharacter/Prefabs/DependentRes/Item_State.prefab";

		public UIAnimationAdapter u_ComItem_StateUIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComStatNameTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComValueTextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_StateBase)(this)).u_ComItem_StateUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_StateUIAnimationAdapter")));
			((Item_StateBase)(this)).u_ComStatNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComStatNameTextMeshProUGUI")));
			((Item_StateBase)(this)).u_ComValueTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComValueTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
