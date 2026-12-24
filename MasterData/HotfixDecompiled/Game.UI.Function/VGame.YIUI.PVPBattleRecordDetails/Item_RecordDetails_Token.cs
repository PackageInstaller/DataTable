namespace VGame.YIUI.PVPBattleRecordDetails
{
	public sealed class Item_RecordDetails_Token : Item_RecordDetails_TokenBase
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

		public void LoadToken(EType type, EWithFrame frame)
		{
			((Item_RecordDetails_TokenBase)(this)).ApplyStateType((Item_RecordDetails_TokenBase.EType)((int)type));
			((Item_RecordDetails_TokenBase)(this)).ApplyStateWithFrame((Item_RecordDetails_TokenBase.EWithFrame)((int)frame));
		}
	}
}
