namespace VGame.YIUI.CultivationDaySettlement
{
	public sealed class DaySettlementStatusItem : DaySettlementStatusItemBase
	{
		private const int NewStatePrefixTextID = 300241;

		private CultivationCharacterStatusData itemData;

		private string _name = "";

		private string _desc = "";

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

		protected override void OnEventU_StateClickAction()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<Panel_CommonStatusTipsPanel, Panel_CommonStatusTipsPanelData>((Panel_CommonStatusTipsPanelData)(new Panel_CommonStatusTipsPanelData
					{
						target = ((DaySettlementStatusItemBase)(this)).u_ComStateIconRectTransform,
						characterStatus = itemData
					}), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
					return;
				}
				if (itemData != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public void UpdateData(CultivationCharacterStatusData data)
		{
			int num = 0;
			cfg.Cultivation.CCultivationStatus cCultivationStatus = default;
			while (true)
			{
				switch (num)
				{
				default:
					itemData = data;
					cCultivationStatus = ((cfg.Cultivation.TbCultivationStatus)(((Tables)(CfgManager.tables)).TbCultivationStatus)).GetOrDefault((data.ID));
					if (cCultivationStatus == null)
					{
						return;
					}
					break;
				case 1:
					_name = YIUIL10N.GetText((((cfg.Cultivation.CCultivationStatus)(cCultivationStatus)).NameTextID));
					_desc = YIUIL10N.GetText((((cfg.Cultivation.CCultivationStatus)(cCultivationStatus)).DescriptionTextID));
					((TMP_Text)(((DaySettlementStatusItemBase)(this)).u_ComStateNameTextMeshProUGUI)).text = (string)(ZString.Format((string)(YIUIL10N.GetText((ExprUtility.Xor((-1728782662), (-1729082773))))), (string)(_name)));
					((ETTask)(((Image)(((DaySettlementStatusItemBase)(this)).u_ComStateIconImage)).SetImageSpriteByIconStr((string)(((cfg.Cultivation.CCultivationStatus)(cCultivationStatus)).Icon), (((byte)(0))) != 0, (((byte)(1))) != 0))).Coroutine();
					return;
				}
				num = 1;
			}
		}
	}
}
