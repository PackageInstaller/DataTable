namespace VGame.YIUI.PVPBattleRecordDetails
{
	public sealed class Group_RecordDetails_Token_1 : Group_RecordDetails_Token_1Base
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

		public void LoadRecordDetails(int value, Item_RecordDetails_TokenBase.EType type, Item_RecordDetails_TokenBase.EWithFrame frame)
		{
			((TMP_Text)(((Group_RecordDetails_Token_1Base)(this)).u_ComTxt_NumTextMeshProUGUI)).text = (string)(ZString.Format((string)("X{0}"), (value)));
			((Item_RecordDetails_Token)(((Group_RecordDetails_Token_1Base)(this)).u_UIItem_RecordDetails_Token)).LoadToken((Item_RecordDetails_TokenBase.EType)((int)type), (Item_RecordDetails_TokenBase.EWithFrame)((int)frame));
		}
	}
}
