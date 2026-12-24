namespace VGame.YIUI.PVPBattleRecord
{
	public sealed class Item_RecordList_Cell : Item_RecordList_CellBase
	{
		private const int TextIdDetail = 302111;

		private RecordCellData _data;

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

		public void SetData(RecordCellData data)
		{
			_data = data;
			((UIStateBinder)(((Item_RecordList_CellBase)(this)).u_ComRecordResult)).ApplyState((data.Result));
			((TMP_Text)(((Item_RecordList_CellBase)(this)).u_ComTxt_DateTextMeshProUGUI)).text = (string)(data.TimeDes);
			Item_RecordList_Cell.LoadHead((Item_PVPPeak_Head)(((Item_RecordList_CellBase)(this)).u_UIItem_PVPPeak_Head_3), (List<cfg.ip_character.IPCharacterEnum>)(data.MyTeam), (ExprUtility.Multiply((-1691519837), (0))));
			Item_RecordList_Cell.LoadHead((Item_PVPPeak_Head)(((Item_RecordList_CellBase)(this)).u_UIItem_PVPPeak_Head_1), (List<cfg.ip_character.IPCharacterEnum>)(data.MyTeam), (ExprUtility.Xor((-2097817526), (-2097817525))));
			Item_RecordList_Cell.LoadHead((Item_PVPPeak_Head)(((Item_RecordList_CellBase)(this)).u_UIItem_PVPPeak_Head_6), (List<cfg.ip_character.IPCharacterEnum>)(data.MyTeam), (2));
			Item_RecordList_Cell.LoadHead((Item_PVPPeak_Head)(((Item_RecordList_CellBase)(this)).u_UIItem_PVPPeak_Head_2), (List<cfg.ip_character.IPCharacterEnum>)(data.EnemyTeam), (0));
			Item_RecordList_Cell.LoadHead((Item_PVPPeak_Head)(((Item_RecordList_CellBase)(this)).u_UIItem_PVPPeak_Head_4), (List<cfg.ip_character.IPCharacterEnum>)(data.EnemyTeam), (1));
			Item_RecordList_Cell.LoadHead((Item_PVPPeak_Head)(((Item_RecordList_CellBase)(this)).u_UIItem_PVPPeak_Head_5), (List<cfg.ip_character.IPCharacterEnum>)(data.EnemyTeam), (2));
			((Btn_Common_Small)(((Item_RecordList_CellBase)(this)).u_UIBtn_Common_Small)).SetBtnName((string)(Lang.GetText((ExprUtility.Multiply((1044578361), (-698462441))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)));
			((Btn_Common_Small)(((Item_RecordList_CellBase)(this)).u_UIBtn_Common_Small)).SetBtnState((Btn_Common_Small.EBtn_Cultivation_BigState)(3));
			((Btn_Common_Small)(((Item_RecordList_CellBase)(this)).u_UIBtn_Common_Small)).SetBtnAction((UnityAction)(new UnityAction(OnBattleRecordDetail)));
		}

		private static void LoadHead(Item_PVPPeak_Head head, List<cfg.ip_character.IPCharacterEnum> team, int index)
		{
			if (head == null)
			{
				return;
			}
			int num;
			if (team != null)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0008:
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 0:
					num3 = (int)team[index];
					goto IL_006d;
				case 1:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_006d;
				case 2:
					{
						cfg.ip_character.IPCharacterEnum iPCharacterEnum = (cfg.ip_character.IPCharacterEnum)num2;
						((Item_PVPPeak_Head)(head)).LoadHeadImg((cfg.ip_character.IPCharacterEnum)((int)iPCharacterEnum));
						return;
					}
					IL_006d:
					num2 = num3;
					num = 2;
					continue;
				}
				if (index < team.Count)
				{
					num = 0;
					continue;
				}
				break;
			}
			goto IL_0020;
			IL_0020:
			num = 1;
			goto IL_0008;
		}

		private void OnBattleRecordDetail()
		{
			int num = 2;
			PVPBattleRecordPanel pVPBattleRecordPanel = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((PVPBattleRecordPanel)(pVPBattleRecordPanel)).MarkSwitchToDetail();
					goto case 1;
				case 1:
					num = 3;
					continue;
				case 3:
					((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<PVPBattleRecordDetailsPanel, long>((_data.Id), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
					return;
				}
				PVPBattleRecordPanel pVPBattleRecordPanel2 = ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).GetPanel<PVPBattleRecordPanel>();
				if (pVPBattleRecordPanel2 == null)
				{
					pVPBattleRecordPanel = pVPBattleRecordPanel2;
					num = 1;
				}
				else
				{
					pVPBattleRecordPanel = pVPBattleRecordPanel2;
					num = 0;
				}
			}
		}
	}
}
