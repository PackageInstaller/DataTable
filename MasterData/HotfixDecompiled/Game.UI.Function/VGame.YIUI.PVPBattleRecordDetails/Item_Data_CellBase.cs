namespace VGame.YIUI.PVPBattleRecordDetails
{
	public abstract class Item_Data_CellBase : BaseComponent
	{
		public enum EDataType
		{
			Damage,
			DamageTaken,
			Treat
		}

		public const string PkgName = "PVPBattleRecordDetails";

		public const string ResName = "Item_Data_Cell";

		public const string ResLoadPath = "VGameUI/PVPBattleRecordDetails/Prefabs/DependentRes/Item_Data_Cell.prefab";

		public UIStateBinder u_ComItem_Data_CellUIStateBinder { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_ValueTextMeshProUGUI { get; private set; }

		public RectTransform u_ComImg_PrgRectTransform { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_Data_CellBase)(this)).u_ComItem_Data_CellUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComItem_Data_CellUIStateBinder")));
			((Item_Data_CellBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((Item_Data_CellBase)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((Item_Data_CellBase)(this)).u_ComTxt_ValueTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ValueTextMeshProUGUI")));
			((Item_Data_CellBase)(this)).u_ComImg_PrgRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_PrgRectTransform")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateDataType(EDataType stateEnum)
		{
			((UIStateBinder)(((Item_Data_CellBase)(this)).u_ComItem_Data_CellUIStateBinder)).ApplyState(((int)stateEnum));
		}
	}
}
