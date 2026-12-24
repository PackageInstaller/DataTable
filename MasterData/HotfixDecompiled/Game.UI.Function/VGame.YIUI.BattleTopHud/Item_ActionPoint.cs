namespace VGame.YIUI.BattleTopHud
{
	public sealed class Item_ActionPoint : Item_ActionPointBase
	{
		private const int State_Blue = 0;

		private const int State_Red = 1;

		private const int State_Empty = 2;

		private TweenerCore<float, float, FloatOptions> progressTween;

		protected override void Initialize()
		{
			((TMP_Text)(((Item_ActionPointBase)(this)).u_ComTxt_Num_BlueTextMeshProUGUI)).SetText((string)("0"), (((byte)(1))) != 0);
			((TMP_Text)(((Item_ActionPointBase)(this)).u_ComTxt_Num_RedTextMeshProUGUI)).SetText((string)("0"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
			((TMP_Text)(((Item_ActionPointBase)(this)).u_ComTxt_Num_NorTextMeshProUGUI)).SetText((string)("0"), (((byte)(1))) != 0);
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
			((Item_ActionPoint)(this)).KillProgressTween((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		public void SetData(int ap)
		{
			((TMP_Text)(((Item_ActionPointBase)(this)).u_ComTxt_Num_NorTextMeshProUGUI)).SetText((string)(ap.ToString()), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
		}

		public void SetCount(int count)
		{
			((Item_ActionPoint)(this)).ApplyCount((count));
		}

		public void SetApPp(int ap, int pp, int maxPp, bool bCanGetAttackChance, bool isBlue)
		{
			int num = 7;
			int num4 = default;
			int num7 = default;
			float num2 = default;
			float num3 = default;
			while (true)
			{
				int num5;
				float num6;
				switch (num)
				{
				case 9:
					maxPp = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00ed;
				case 0:
					if (pp <= 0)
					{
						num5 = ap;
						goto IL_0202;
					}
					num = 11;
					break;
				case 11:
					num5 = ap + (1);
					goto IL_0202;
				case 3:
					((Item_ActionPoint)(this)).SetCount((num4));
					goto IL_018d;
				case 12:
					if (pp < ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 4;
						break;
					}
					goto IL_007d;
				case 13:
					if (maxPp < 0)
					{
						num = 9;
						break;
					}
					goto IL_00ed;
				case 10:
					num4 = num7;
					if (maxPp > 0)
					{
						num = 8;
						break;
					}
					num6 = 1913848805;
					goto IL_020e;
				case 8:
					num6 = Mathf.Clamp01((ExprUtility.Divide((pp), (maxPp))));
					goto IL_020e;
				case 4:
					pp = ExprUtility.Multiply((-1691519837), (0));
					goto IL_007d;
				case 6:
					ap = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0145;
				default:
					if (ap < ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 6;
						break;
					}
					goto IL_0145;
				case 1:
					num2 = num3;
					num = (bCanGetAttackChance ? 3 : 5);
					break;
				case 5:
					((Item_ActionPoint)(this)).SetCount((ExprUtility.Multiply((-1691519837), (0))));
					goto IL_018d;
				case 2:
					{
						((Item_ActionPoint)(this)).SetProgress((num2), ((isBlue ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_018d:
					num = 2;
					break;
					IL_0145:
					num = 12;
					break;
					IL_020e:
					num3 = num6;
					num = 1;
					break;
					IL_0202:
					num7 = num5;
					num = 10;
					break;
					IL_00ed:
					num = 0;
					break;
					IL_007d:
					num = 13;
					break;
				}
			}
		}

		public void SetProgress(float progress, bool isBlue)
		{
			int num = 1;
			Item_ActionPoint item_ActionPoint3 = default;
			Item_ActionPoint item_ActionPoint = default;
			int num2 = default;
			while (true)
			{
				Item_ActionPoint item_ActionPoint2;
				int num3;
				switch (num)
				{
				case 3:
					item_ActionPoint2 = item_ActionPoint3;
					num3 = 0;
					goto IL_00b8;
				case 0:
					item_ActionPoint2 = item_ActionPoint3;
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00b8;
				case 4:
					((Item_ActionPoint)(this)).SetState((2));
					return;
				case 2:
					if (!isBlue)
					{
						item_ActionPoint3 = this;
						num = 0;
					}
					else
					{
						item_ActionPoint3 = this;
						num = 3;
					}
					break;
				default:
					((Image)(((Item_ActionPointBase)(this)).u_ComImg_PrgImage)).fillAmount = (progress);
					num = ((progress <= 1913848805) ? 4 : 2);
					break;
				case 5:
					{
						((Item_ActionPoint)(item_ActionPoint)).SetState((num2));
						return;
					}
					IL_00b8:
					num2 = num3;
					item_ActionPoint = item_ActionPoint2;
					num = 5;
					break;
				}
			}
		}

		private void ApplyCount(int count)
		{
			string text = count.ToString();
			((TMP_Text)(((Item_ActionPointBase)(this)).u_ComTxt_Num_BlueTextMeshProUGUI)).SetText((string)(text), (((byte)(1))) != 0);
			((TMP_Text)(((Item_ActionPointBase)(this)).u_ComTxt_Num_RedTextMeshProUGUI)).SetText((string)(text), (((byte)(1))) != 0);
			((TMP_Text)(((Item_ActionPointBase)(this)).u_ComTxt_Num_NorTextMeshProUGUI)).SetText((string)(text), (((byte)(1))) != 0);
		}

		private void KillProgressTween(bool complete = true)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((Tween)(progressTween)).Kill(((complete ? ((byte)1) : ((byte)0))) != 0);
					progressTween = null;
					return;
				}
				if (progressTween != null)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private void SetState(int state)
		{
			((UIStateBinder)(((Item_ActionPointBase)(this)).u_ComItem_ActionPointUIStateBinder)).ApplyState((state));
		}
	}
}
