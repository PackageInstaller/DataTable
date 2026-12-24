namespace VGame.YIUI.DungeonPrep
{
	public abstract class Item_Reward_TextBase : BaseComponent
	{
		public enum ETextColot
		{
			Normal,
			Up,
			Down
		}

		public const string PkgName = "DungeonPrep";

		public const string ResName = "Item_Reward_Text";

		public const string ResLoadPath = "VGameUI/DungeonPrep/Prefabs/DependentRes/Item_Reward_Text.prefab";

		public UIStateBinder u_ComTextColor { get; private set; }

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_ValueTextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_Reward_TextBase)(this)).u_ComTextColor = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComTextColor")));
			((Item_Reward_TextBase)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((Item_Reward_TextBase)(this)).u_ComTxt_ValueTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ValueTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateTextColot(ETextColot stateEnum)
		{
			((UIStateBinder)(((Item_Reward_TextBase)(this)).u_ComTextColor)).ApplyState(((int)stateEnum));
		}
	}
}
