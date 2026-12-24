namespace VGame.YIUI.CultivationSurvey
{
	public sealed class Item_UnlockList : Item_UnlockListBase
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<int, string> <>9__1_0;

			internal string <GetUnlockText>b__1_0(int id)
			{
				return ZString.Format((string)("[{0}]"), (string)(ItemHelper.GetChessNameByItemId((id))));
			}
		}

		public void SetData(List<Cfg.Cultivation.InquiryRewardBase> rewards)
		{
						goto __obf_state_724_default;
			__obf_state_724_3:
				if (rewards.Count > (1))
				{
					goto __obf_state_724_2;
				}
				return;
			__obf_state_724_2:
				((Item_UnlockDetails)(((Item_UnlockListBase)(this)).u_UIItem_UnlockDetails_1)).SetText((string)(((Item_UnlockList)(this)).GetUnlockText((Cfg.Cultivation.InquiryRewardBase)(rewards[1]))));
				return;
			__obf_state_724_0:
				((Item_UnlockDetails)(((Item_UnlockListBase)(this)).u_UIItem_UnlockDetails)).SetText((string)(((Item_UnlockList)(this)).GetUnlockText((Cfg.Cultivation.InquiryRewardBase)(rewards[ExprUtility.Multiply((-1691519837), (0))]))));
				goto IL_0049;
			__obf_state_724_default:
				{
					((UIBase)(((Item_UnlockListBase)(this)).u_UIItem_UnlockDetails)).SetActive((((rewards.Count > ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
					((UIBase)(((Item_UnlockListBase)(this)).u_UIItem_UnlockDetails_1)).SetActive((((rewards.Count > ExprUtility.Xor((-2097817526), (-2097817525))) ? ((byte)1) : ((byte)0))) != 0);
					if (rewards.Count > ExprUtility.Multiply((-1691519837), (0)))
					{
						goto __obf_state_724_0;
					}
					goto IL_0049;
				}
			IL_0049:
				goto __obf_state_724_3;


		}

		private string GetUnlockText(Cfg.Cultivation.InquiryRewardBase reward)
		{
			int num = 0;
			Cfg.Cultivation.InquiryRewardBase.ValueOneofCase valueOneofCase = default;
			Func<int, string> func2 = default;
			RepeatedField<int> repeatedField2 = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				RepeatedField<int> repeatedField;
				Func<int, string> func;
				switch (num)
				{
				default:
					valueOneofCase = ((Cfg.Cultivation.InquiryRewardBase)(reward)).ValueCase;
					num = ((valueOneofCase == (Cfg.Cultivation.InquiryRewardBase.ValueOneofCase)3) ? 5 : 2);
					break;
				case 3:
					return ZString.Format((string)(Lang.GetText((ExprUtility.Xor((1287869974), (1288159707))), (((byte)(0))) != 0)), (string)(ZString.Format((string)("[{0}]"), (string)(ItemHelper.GetBoardNameById((((Cfg.Cultivation.UnlockBoard)(((Cfg.Cultivation.InquiryRewardBase)(reward)).UnlockBoard)).BoardID))))));
				case 5:
					obj = ",";
					repeatedField = ((Cfg.Cultivation.StoreNewCard)(((Cfg.Cultivation.InquiryRewardBase)(reward)).StoreNewCard)).CardID;
					func = <>c.<>9__1_0;
					if (func == null)
					{
						func2 = func;
						repeatedField2 = repeatedField;
						obj2 = obj;
						num = 1;
						break;
					}
					goto IL_017f;
				case 2:
					if (valueOneofCase == (Cfg.Cultivation.InquiryRewardBase.ValueOneofCase)(4))
					{
						num = 3;
						break;
					}
					return "";
				case 4:
				{
					string text = string.Join((string)obj2, ((IEnumerable<int>)(repeatedField2)).Select((Func<int, string>)(func2)));
					return ZString.Format((string)(Lang.GetText((ExprUtility.Multiply((-1510411441), (-1020385164))), (((byte)(0))) != 0)), (string)(text));
				}
				case 1:
					{
						obj = obj2;
						repeatedField = repeatedField2;
						func = (<>c.<>9__1_0 = (int id) => ZString.Format((string)("[{0}]"), (string)(ItemHelper.GetChessNameByItemId((id)))));
						goto IL_017f;
					}
					IL_017f:
					func2 = func;
					repeatedField2 = repeatedField;
					obj2 = obj;
					num = 4;
					break;
				}
			}
		}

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
	}
}
