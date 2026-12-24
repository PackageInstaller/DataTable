namespace VGame.YIUI.PVECoachAssessment
{
	public sealed class Item_TxtReward : Item_TxtRewardBase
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

		public void SetTxtReward(cfg.Coach.ECoachGrade grade, string rewardTex)
		{
			int num;
			switch (grade)
			{
			case cfg.Coach.ECoachGrade.Middle:
				num = 0;
				goto IL_0008;
			case cfg.Coach.ECoachGrade.High:
				num = 1;
				goto IL_0008;
			case cfg.Coach.ECoachGrade.Low:
				num = 2;
				goto IL_0008;
			default:
				{
					num = 3;
					goto IL_0008;
				}
				IL_0008:
				switch (num)
				{
				case 0:
					((UIStateBinder)(((Item_TxtRewardBase)(this)).u_ComItem_TxtRewardUIStateBinder)).ApplyState((ExprUtility.Xor((-2097817526), (-2097817525))));
					break;
				default:
					((UIStateBinder)(((Item_TxtRewardBase)(this)).u_ComItem_TxtRewardUIStateBinder)).ApplyState((ExprUtility.Multiply((-1691519837), (0))));
					break;
				case 1:
					((UIStateBinder)(((Item_TxtRewardBase)(this)).u_ComItem_TxtRewardUIStateBinder)).ApplyState((2));
					break;
				case 3:
					((TMP_Text)(((Item_TxtRewardBase)(this)).u_ComTxtTextMeshProUGUI)).text = (string)(rewardTex);
					return;
				}
				goto default;
			}
		}
	}
}
