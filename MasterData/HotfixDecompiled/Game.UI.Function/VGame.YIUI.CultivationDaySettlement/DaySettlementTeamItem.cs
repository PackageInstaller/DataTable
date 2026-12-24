namespace VGame.YIUI.CultivationDaySettlement
{
	public sealed class DaySettlementTeamItem : DaySettlementTeamItemBase
	{
		private const string NegativeColor = "<color=#FF7587>{0}</color>";

		private const int UnitTextSize = 36;

		private const int FansNameTextID = 330010;

		private const int PointsNameTextID = 330011;

		private const int CoreboxNameTextID = 330012;

		private const int StarsNameTextID = 300900;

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

		public void UpdateData(DaySettlementTeamItemData data)
		{
			int num = ((data == null) ? 13 : 5);
			DaySettlementTeamItem daySettlementTeamItem3 = default;
			DaySettlementTeamItem daySettlementTeamItem2 = default;
			DaySettlementTeamItem daySettlementTeamItem4 = default;
			int num3 = default;
			while (true)
			{
				DaySettlementTeamItem daySettlementTeamItem;
				int num2;
				switch (num)
				{
				case 12:
					num = ((data.type != (EIconAndName)(1)) ? 7 : 0);
					break;
				case 8:
				{
					DaySettlementTeamItem daySettlementTeamItem5 = daySettlementTeamItem3;
					if (data.growthValue >= 0)
					{
						daySettlementTeamItem2 = daySettlementTeamItem5;
						num = 10;
					}
					else
					{
						daySettlementTeamItem2 = daySettlementTeamItem5;
						num = 9;
					}
					break;
				}
				case 1:
					((UIDataValueBase<string>)(((DaySettlementTeamItemBase)(this)).u_DataOriginNum)).SetValue((string)(((DaySettlementTeamItem)(this)).FormatFansText((data.originValue), (((byte)(0))) != 0)), (((byte)(0))) != 0, (((byte)(1))) != 0);
					((UIDataValueBase<string>)(((DaySettlementTeamItemBase)(this)).u_DataGrowthNum)).SetValue((string)(((DaySettlementTeamItem)(this)).FormatFansText((data.growthValue), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0)), (((byte)(0))) != 0, (((byte)(1))) != 0);
					((TMP_Text)(((DaySettlementTeamItemBase)(this)).u_ComFinalTextMeshProUGUI)).text = (string)(((DaySettlementTeamItem)(this)).FormatFansText((data.finalValue), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
					return;
				default:
					Log.Error((string)("[CultivationDaySettlement][TeamItem] 团队结算条目数据为空"));
					return;
				case 4:
					((DaySettlementTeamItemBase)(daySettlementTeamItem4)).ApplyStateGrowth((DaySettlementTeamItemBase.EGrowth)(num3));
					((DaySettlementTeamItem)(this)).ApplyNameText((DaySettlementTeamItemBase.EIconAndName)((int)data.type));
					num = ((data.type == EIconAndName.Fans) ? 1 : 12);
					break;
				case 7:
					if (data.type != (EIconAndName)2)
					{
						num = 6;
						break;
					}
					goto IL_015e;
				case 5:
					((DaySettlementTeamItemBase)(this)).ApplyStateIconAndName((DaySettlementTeamItemBase.EIconAndName)((int)data.type));
					if (data.growthValue <= 0)
					{
						daySettlementTeamItem3 = this;
						num = 8;
					}
					else
					{
						daySettlementTeamItem3 = this;
						num = 2;
					}
					break;
				case 0:
					((UIDataValueBase<string>)(((DaySettlementTeamItemBase)(this)).u_DataOriginNum)).SetValue((string)(data.originValue.ToString()), (((byte)(0))) != 0, (((byte)(1))) != 0);
					((UIDataValueBase<string>)(((DaySettlementTeamItemBase)(this)).u_DataGrowthNum)).SetValue((string)(((DaySettlementTeamItem)(this)).FormatPointsGrowthText((data.growthValue))), (((byte)(0))) != 0, (((byte)(1))) != 0);
					((TMP_Text)(((DaySettlementTeamItemBase)(this)).u_ComFinalTextMeshProUGUI)).text = (string)(((DaySettlementTeamItem)(this)).FormatPointsFinalText((data.finalValue)));
					return;
				case 6:
					if (data.type == (EIconAndName)3)
					{
						goto IL_015e;
					}
					num = 3;
					break;
				case 9:
					daySettlementTeamItem = daySettlementTeamItem2;
					num2 = 1;
					goto IL_03ec;
				case 11:
					((UIDataValueBase<string>)(((DaySettlementTeamItemBase)(this)).u_DataOriginNum)).SetValue((string)(data.originValue.ToString()), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((UIDataValueBase<string>)(((DaySettlementTeamItemBase)(this)).u_DataGrowthNum)).SetValue((string)(((DaySettlementTeamItem)(this)).FormatSignedText((data.growthValue))), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((TMP_Text)(((DaySettlementTeamItemBase)(this)).u_ComFinalTextMeshProUGUI)).text = (string)(data.finalValue.ToString());
					return;
				case 2:
					daySettlementTeamItem = daySettlementTeamItem3;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_03ec;
				case 10:
					daySettlementTeamItem = daySettlementTeamItem2;
					num2 = 2;
					goto IL_03ec;
				case 3:
					{
						Log.Error((string)(ZString.Format((string)("[CultivationDaySettlement][TeamItem] 未支持的团队结算条目类型 {0}"), (DaySettlementTeamItemBase.EIconAndName)((int)data.type))));
						return;
					}
					IL_03ec:
					num3 = num2;
					daySettlementTeamItem4 = daySettlementTeamItem;
					num = 4;
					break;
					IL_015e:
					num = 11;
					break;
				}
			}
		}

		private void ApplyNameText(EIconAndName type)
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((type != (EIconAndName)2) ? 7 : 1);
					continue;
				case 6:
					((TMP_Text)(((DaySettlementTeamItemBase)(this)).u_ComNameTextMeshProUGUI)).text = (string)(YIUIL10N.GetText((300900)));
					return;
				case 1:
					((TMP_Text)(((DaySettlementTeamItemBase)(this)).u_ComNameTextMeshProUGUI)).text = (string)(YIUIL10N.GetText((330012)));
					return;
				case 4:
					((TMP_Text)(((DaySettlementTeamItemBase)(this)).u_ComNameTextMeshProUGUI)).text = (string)(YIUIL10N.GetText((330011)));
					return;
				case 7:
					num = ((type != (EIconAndName)3) ? 9 : 6);
					continue;
				case 2:
					num = ((type == (EIconAndName)ExprUtility.Xor((-2097817526), (-2097817525))) ? 4 : 0);
					continue;
				case 8:
					Log.Error((string)("[CultivationDaySettlement][TeamItem] 名称文本组件未绑定"));
					return;
				case 3:
					((TMP_Text)(((DaySettlementTeamItemBase)(this)).u_ComNameTextMeshProUGUI)).text = (string)(YIUIL10N.GetText((330010)));
					return;
				case 9:
					Log.Error((string)(ZString.Format((string)("[CultivationDaySettlement][TeamItem] 未支持的名称文本类型 {0}"), (DaySettlementTeamItemBase.EIconAndName)((int)type))));
					return;
				}
				if ((UnityEngine.Object)(((DaySettlementTeamItemBase)(this)).u_ComNameTextMeshProUGUI) == (UnityEngine.Object)(null))
				{
					num = 8;
				}
				else
				{
					num = ((type != EIconAndName.Fans) ? 2 : 3);
				}
			}
		}

		private string FormatFansText(int fans, bool prependPlusSign)
		{
			switch (0)
			{
			default:
			{
				using PooledStringBuilder pooledStringBuilder = VGame.YIUI.StringBuilderPool.Get((256));
				int num = 1;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						num2 = Math.Abs(fans);
						num = ((num2 >= 10000) ? 4 : 0);
						break;
					case 0:
						((PooledStringBuilder)(pooledStringBuilder)).AddText((string)(num2.ToString()));
						goto IL_0120;
					case 3:
						if (fans >= 0)
						{
							if (prependPlusSign)
							{
								num = 6;
								break;
							}
							goto IL_00f7;
						}
						num = 2;
						break;
					case 4:
						((PooledStringBuilder)((num2).ToThousandFloor((PooledStringBuilder)(pooledStringBuilder)))).AddSizedText((string)("K"), (36));
						goto IL_0120;
					case 2:
						((PooledStringBuilder)(pooledStringBuilder)).PrependText((string)("-"));
						goto IL_00f7;
					case 6:
						((PooledStringBuilder)(pooledStringBuilder)).PrependText((string)("+"));
						goto IL_00f7;
					case 5:
						{
							return ((PooledStringBuilder)(pooledStringBuilder)).Sb.ToString();
						}
						IL_0120:
						num = 3;
						break;
						IL_00f7:
						num = 5;
						break;
					}
				}
			}
			}
		}

		private string FormatSignedText(int growth)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ZString.Concat((string)("+"), (growth));
				case 0:
					return growth.ToString();
				}
				num = ((growth >= ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
			}
		}

		private string FormatPointsGrowthText(int growth)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ZString.Concat((string)("+"), (growth));
				case 0:
					return ZString.Format((string)("<color=#FF7587>{0}</color>"), (growth));
				}
				num = ((growth >= 0) ? 1 : 0);
			}
		}

		private string FormatPointsFinalText(int final)
		{
			switch (0)
			{
			default:
			{
				using PooledStringBuilder pooledStringBuilder = VGame.YIUI.StringBuilderPool.Get((ExprUtility.Multiply((-1546547293), (589040384))));
				int num = 1;
				string text = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						return ZString.Format((string)("<color=#FF7587>{0}</color>"), (string)(text));
					case 0:
						return text;
					}
					((PooledStringBuilder)(((PooledStringBuilder)(pooledStringBuilder)).AddText((string)(final.ToString())))).AddSizedText((string)("PT"), (36));
					text = ((PooledStringBuilder)(pooledStringBuilder)).Sb.ToString();
					num = ((final < ExprUtility.Multiply((-1691519837), (0))) ? 2 : 0);
				}
			}
			}
		}
	}
}
