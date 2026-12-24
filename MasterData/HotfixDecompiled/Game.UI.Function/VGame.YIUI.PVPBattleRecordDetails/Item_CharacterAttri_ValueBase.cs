namespace VGame.YIUI.PVPBattleRecordDetails
{
	public abstract class Item_CharacterAttri_ValueBase : BaseComponent
	{
		public enum EValueColor
		{
			CharacterAttri,
			BonusAttri
		}

		public const string PkgName = "PVPBattleRecordDetails";

		public const string ResName = "Item_CharacterAttri_Value";

		public const string ResLoadPath = "VGameUI/PVPBattleRecordDetails/Prefabs/DependentRes/Item_CharacterAttri_Value.prefab";

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_ValueTextMeshProUGUI { get; private set; }

		public UIStateBinder u_ComItem_CharacterAttri_ValueUIStateBinder { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_CharacterAttri_ValueBase)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((Item_CharacterAttri_ValueBase)(this)).u_ComTxt_ValueTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ValueTextMeshProUGUI")));
			((Item_CharacterAttri_ValueBase)(this)).u_ComItem_CharacterAttri_ValueUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComItem_CharacterAttri_ValueUIStateBinder")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateValueColor(EValueColor stateEnum)
		{
			((UIStateBinder)(((Item_CharacterAttri_ValueBase)(this)).u_ComItem_CharacterAttri_ValueUIStateBinder)).ApplyState(((int)stateEnum));
		}
	}
}
