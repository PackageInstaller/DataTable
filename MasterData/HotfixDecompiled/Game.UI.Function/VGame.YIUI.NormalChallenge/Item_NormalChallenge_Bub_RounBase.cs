namespace VGame.YIUI.NormalChallenge
{
	public abstract class Item_NormalChallenge_Bub_RounBase : BaseComponent
	{
		public enum EDirection
		{
			Left,
			Right
		}

		public const string PkgName = "NormalChallenge";

		public const string ResName = "Item_NormalChallenge_Bub_Roun";

		public const string ResLoadPath = "VGameUI/NormalChallenge/Prefabs/DependentRes/Item_NormalChallenge_Bub_Roun.prefab";

		public UIStateBinder u_ComItem_NormalChallenge_Bub_RounUIStateBinder { get; private set; }

		public TextMeshProUGUI u_ComTxtTextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_NormalChallenge_Bub_RounBase)(this)).u_ComItem_NormalChallenge_Bub_RounUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComItem_NormalChallenge_Bub_RounUIStateBinder")));
			((Item_NormalChallenge_Bub_RounBase)(this)).u_ComTxtTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxtTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateDirection(EDirection stateEnum)
		{
			((UIStateBinder)(((Item_NormalChallenge_Bub_RounBase)(this)).u_ComItem_NormalChallenge_Bub_RounUIStateBinder)).ApplyState(((int)stateEnum));
		}
	}
}
