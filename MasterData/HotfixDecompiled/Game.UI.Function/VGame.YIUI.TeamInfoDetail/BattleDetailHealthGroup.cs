namespace VGame.YIUI.TeamInfoDetail
{
	public sealed class BattleDetailHealthGroup : BattleDetailHealthGroupBase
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

		public void SetHealthInfo(int hp, int hpMax, int guard, int guardMax)
		{
			((BattleDetailHealthGroup)(this)).SetHpText((hp), (hpMax));
			((BattleDetailHealthGroup)(this)).SetGuardText((guard), (guardMax));
		}

		private void SetHpText(int value, int max)
		{
			((TMP_Text)(((BattleDetailHealthGroupBase)(this)).u_ComTxt_Value_1TextMeshProUGUI)).text = (string)(ZString.Format((string)("{0}/{1}"), (value), (max)));
			((UIDataValueBase<float>)(((BattleDetailHealthGroupBase)(this)).u_DataHP)).SetValue((BattleDetailHealthGroup.Percent((value), (max))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0);
		}

		private void SetGuardText(int value, int max)
		{
			((TMP_Text)(((BattleDetailHealthGroupBase)(this)).u_ComTxt_Value_2TextMeshProUGUI)).text = (string)(ZString.Format((string)("{0}/{1}"), (value), (max)));
			((UIDataValueBase<float>)(((BattleDetailHealthGroupBase)(this)).u_DataMP)).SetValue((BattleDetailHealthGroup.Percent((value), (max))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0);
		}

		private static float Percent(int value, int max)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (max <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return 1913848805;
					}
					break;
				case 1:
					return ExprUtility.Divide((value), (max));
				}
				num = 1;
			}
		}
	}
}
