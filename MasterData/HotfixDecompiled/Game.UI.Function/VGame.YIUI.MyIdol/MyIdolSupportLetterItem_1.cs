namespace VGame.YIUI.MyIdol
{
	public sealed class MyIdolSupportLetterItem_1 : MyIdolSupportLetterItem_1Base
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

		public void SetSupportLetterData(SupportLetterData data, int topIndex)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 0:
					((MyIdolSupportLetterItem_1Base)(this)).ApplyStateQuantityStatistics((MyIdolSupportLetterItem_1Base.EQuantityStatistics)(2));
					goto IL_00a4;
				case 6:
					((MyIdolSupportLetterItem_1Base)(this)).ApplyStateQuantityStatistics((MyIdolSupportLetterItem_1Base.EQuantityStatistics)(1));
					goto IL_00a4;
				default:
					if (topIndex <= 3)
					{
						num = 1;
						break;
					}
					goto IL_00d6;
				case 1:
					switch (ExprUtility.Subtract((topIndex), (1)))
					{
					case 0:
						num = 5;
						goto end_IL_0007;
					case 1:
						num = 6;
						goto end_IL_0007;
					case 2:
						num = 0;
						goto end_IL_0007;
					}
					goto IL_00a4;
				case 2:
					((TMP_Text)(((MyIdolSupportLetterItem_1Base)(this)).u_ComTopTextMeshProUGUI)).text = (string)(ZString.Format((string)("TOP.{0}"), (topIndex)));
					goto IL_00d6;
				case 5:
					((MyIdolSupportLetterItem_1Base)(this)).ApplyStateQuantityStatistics((MyIdolSupportLetterItem_1Base.EQuantityStatistics)(0));
					goto IL_00a4;
				case 4:
					{
						((TMP_Text)(((MyIdolSupportLetterItem_1Base)(this)).u_ComNumTexTextMeshProUGUI)).text = (string)(data.Num.ToString());
						CStreamerLetterTagID cStreamerLetterTagID = ((TbStreamerLetterTagID)(((Tables)(CfgManager.tables)).TbStreamerLetterTagID)).GetOrDefault((data.ID));
						((TMP_Text)(((MyIdolSupportLetterItem_1Base)(this)).u_ComNameTexTextMeshProUGUI)).text = (string)(Lang.GetText((((CStreamerLetterTagID)(cStreamerLetterTagID)).LetterTextID), (((byte)(0))) != 0));
						return;
					}
					IL_00a4:
					num = 2;
					break;
					IL_00d6:
					num = 4;
					break;
					end_IL_0007:
					break;
				}
			}
		}
	}
}
