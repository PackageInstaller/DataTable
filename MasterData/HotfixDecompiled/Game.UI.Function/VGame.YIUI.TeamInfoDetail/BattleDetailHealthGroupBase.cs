namespace VGame.YIUI.TeamInfoDetail
{
	public abstract class BattleDetailHealthGroupBase : BaseComponent
	{
		public const string PkgName = "TeamInfoDetail";

		public const string ResName = "BattleDetailHealthGroup";

		public const string ResLoadPath = "VGameUI/TeamInfoDetail/Prefabs/BattleDetailsPopup/BattleDetailHealthGroup.prefab";

		public TextMeshProUGUI u_ComTxt_Value_1TextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_Value_2TextMeshProUGUI { get; private set; }

		public UIDataValueFloat u_DataHP { get; private set; }

		public UIDataValueFloat u_DataMP { get; private set; }

		protected sealed override void UIBind()
		{
			((BattleDetailHealthGroupBase)(this)).u_ComTxt_Value_1TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Value_1TextMeshProUGUI")));
			((BattleDetailHealthGroupBase)(this)).u_ComTxt_Value_2TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Value_2TextMeshProUGUI")));
			((BattleDetailHealthGroupBase)(this)).u_DataHP = (UIDataValueFloat)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueFloat>((string)("u_DataHP")));
			((BattleDetailHealthGroupBase)(this)).u_DataMP = (UIDataValueFloat)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueFloat>((string)("u_DataMP")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
