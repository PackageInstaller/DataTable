namespace VGame.YIUI.PVPBattleRecordDetails
{
	public abstract class Group_RecordDetails_Token_2Base : BaseComponent
	{
		public enum EType
		{
			Normal,
			PoZhao,
			GeDang,
			HuiXin,
			ShanBi
		}

		public const string PkgName = "PVPBattleRecordDetails";

		public const string ResName = "Group_RecordDetails_Token_2";

		public const string ResLoadPath = "VGameUI/PVPBattleRecordDetails/Prefabs/DependentRes/Group_RecordDetails_Token_2.prefab";

		public UIStateBinder u_ComType { get; private set; }

		public YIUIPrefabSlot u_ComSlot_TokenYIUIPrefabSlot { get; private set; }

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_ValueTextMeshProUGUI { get; private set; }

		public Item_RecordDetails_Token u_UIItem_RecordDetails_Token { get; private set; }

		protected sealed override void UIBind()
		{
			((Group_RecordDetails_Token_2Base)(this)).u_ComType = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComType")));
			((Group_RecordDetails_Token_2Base)(this)).u_ComSlot_TokenYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_TokenYIUIPrefabSlot")));
			((Group_RecordDetails_Token_2Base)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((Group_RecordDetails_Token_2Base)(this)).u_ComTxt_ValueTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ValueTextMeshProUGUI")));
			((Group_RecordDetails_Token_2Base)(this)).u_UIItem_RecordDetails_Token = (Item_RecordDetails_Token)(YIUIFactory.InstantiateResetToFullScreen<Item_RecordDetails_Token>((RectTransform)(((Group_RecordDetails_Token_2Base)(this)).u_ComSlot_TokenYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_RecordDetails_Token"), (UIBase)(((Group_RecordDetails_Token_2Base)(this)).u_UIItem_RecordDetails_Token));
			((Group_RecordDetails_Token_2Base)(this)).u_ComSlot_TokenYIUIPrefabSlot.rumTimeChildUIBase = ((Group_RecordDetails_Token_2Base)(this)).u_UIItem_RecordDetails_Token;
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateType(EType stateEnum)
		{
			((UIStateBinder)(((Group_RecordDetails_Token_2Base)(this)).u_ComType)).ApplyState(((int)stateEnum));
		}
	}
}
