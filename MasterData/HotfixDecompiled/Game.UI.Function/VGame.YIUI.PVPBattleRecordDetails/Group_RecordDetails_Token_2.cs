namespace VGame.YIUI.PVPBattleRecordDetails
{
	public sealed class Group_RecordDetails_Token_2 : Group_RecordDetails_Token_2Base
	{
		protected override void Initialize()
		{
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
		}

		public void LoadRecordDetails(string name, int value, Item_RecordDetails_TokenBase.EType type, Item_RecordDetails_TokenBase.EWithFrame frame)
		{
			((TMP_Text)(((Group_RecordDetails_Token_2Base)(this)).u_ComTxt_TitleTextMeshProUGUI)).text = (string)(name);
			((TMP_Text)(((Group_RecordDetails_Token_2Base)(this)).u_ComTxt_ValueTextMeshProUGUI)).text = (string)(value.ToString());
			((UIStateBinder)(((Group_RecordDetails_Token_2Base)(this)).u_ComType)).ApplyState(((int)type));
			((Item_RecordDetails_Token)(((Group_RecordDetails_Token_2Base)(this)).u_UIItem_RecordDetails_Token)).LoadToken((Item_RecordDetails_TokenBase.EType)((int)type), (Item_RecordDetails_TokenBase.EWithFrame)((int)frame));
		}
	}
}
