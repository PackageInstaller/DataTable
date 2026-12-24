namespace cfg.CommonEffect
{
	[Serializable]
	[Name("多人参加同一种训练", 0)]
	public sealed class TeamMateProbModifyReward : CultivationEffectBase
	{
		[fsSerializeAs("TeamProbPermyriadList")]
		[LubanName("TeamProbPermyriadList")]
		private List<int> __TeamProbPermyriadList;

		[fsSerializeAs("TriggerUnifiedMode")]
		[LubanName("TriggerUnifiedMode")]
		private bool __TriggerUnifiedMode;

		[fsSerializeAs("RewardType")]
		[LubanName("RewardType")]
		private cfg.Cultivation.ERewardType __RewardType;

		[fsSerializeAs("RewardMode")]
		[LubanName("RewardMode")]
		private int __RewardMode;

		[fsSerializeAs("ModifierType")]
		[LubanName("ModifierType")]
		private cfg.Cultivation.EValueModifierType __ModifierType;

		[fsSerializeAs("Value")]
		[LubanName("Value")]
		private int __Value;

		public const int __ID__ = 792067570;

		public List<int> TeamProbPermyriadList
		{
			get
			{
				return __TeamProbPermyriadList;
			}
			set
			{
				__TeamProbPermyriadList = value;
			}
		}

		public bool TriggerUnifiedMode
		{
			get
			{
				return __TriggerUnifiedMode;
			}
			set
			{
				__TriggerUnifiedMode = value;
			}
		}

		public cfg.Cultivation.ERewardType RewardType
		{
			get
			{
				return __RewardType;
			}
			set
			{
				__RewardType = value;
			}
		}

		public int RewardMode
		{
			get
			{
				return __RewardMode;
			}
			set
			{
				__RewardMode = value;
			}
		}

		public cfg.Cultivation.EValueModifierType ModifierType
		{
			get
			{
				return __ModifierType;
			}
			set
			{
				__ModifierType = value;
			}
		}

		public int Value
		{
			get
			{
				return __Value;
			}
			set
			{
				__Value = value;
			}
		}

		public TeamMateProbModifyReward(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((num2 >= num3) ? 3 : 0);
					break;
				default:
					base..ctor(_buf);
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.CommonEffect.TeamMateProbModifyReward)(this)).TeamProbPermyriadList = (List<int>)(new List<int>(num3));
					num2 = 0;
					goto IL_00af;
				case 0:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.CommonEffect.TeamMateProbModifyReward)(this)).TeamProbPermyriadList.Add(item);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00af;
				}
				case 3:
					{
						((cfg.CommonEffect.TeamMateProbModifyReward)(this)).TriggerUnifiedMode = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						((cfg.CommonEffect.TeamMateProbModifyReward)(this)).RewardType = (cfg.Cultivation.ERewardType)(((ByteBuf)(_buf)).ReadInt());
						((cfg.CommonEffect.TeamMateProbModifyReward)(this)).RewardMode = (((ByteBuf)(_buf)).ReadInt());
						((cfg.CommonEffect.TeamMateProbModifyReward)(this)).ModifierType = (cfg.Cultivation.EValueModifierType)(((ByteBuf)(_buf)).ReadInt());
						((cfg.CommonEffect.TeamMateProbModifyReward)(this)).Value = (((ByteBuf)(_buf)).ReadInt());
						return;
					}
					IL_00af:
					num = 1;
					break;
				}
			}
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			int num = 1;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.CommonEffect.TeamMateProbModifyReward)(this)).TeamProbPermyriadList.Add(item);
					num3 += 1;
					goto IL_0061;
				}
				case 2:
					num = ((num3 < num2) ? 0 : 3);
					break;
				default:
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.CommonEffect.TeamMateProbModifyReward)(this)).TeamProbPermyriadList = (List<int>)(new List<int>(num2));
					num3 = 0;
					goto IL_0061;
				case 3:
					{
						((cfg.CommonEffect.TeamMateProbModifyReward)(this)).TriggerUnifiedMode = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						((cfg.CommonEffect.TeamMateProbModifyReward)(this)).RewardType = (cfg.Cultivation.ERewardType)(((ByteBuf)(_buf)).ReadInt());
						((cfg.CommonEffect.TeamMateProbModifyReward)(this)).RewardMode = (((ByteBuf)(_buf)).ReadInt());
						((cfg.CommonEffect.TeamMateProbModifyReward)(this)).ModifierType = (cfg.Cultivation.EValueModifierType)(((ByteBuf)(_buf)).ReadInt());
						((cfg.CommonEffect.TeamMateProbModifyReward)(this)).Value = (((ByteBuf)(_buf)).ReadInt());
						return;
					}
					IL_0061:
					num = 2;
					break;
				}
			}
		}

		public static TeamMateProbModifyReward DeserializeTeamMateProbModifyReward(ByteBuf _buf)
		{
			return new TeamMateProbModifyReward(_buf);
		}

		public override int GetTypeId()
		{
			return 792067570;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.CommonEffect.CultivationEffectBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.CommonEffect.CultivationEffectBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[13];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ TeamProbPermyriadList:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = StringUtil.CollectionToString((IEnumerable<int>)(((cfg.CommonEffect.TeamMateProbModifyReward)(this)).TeamProbPermyriadList));
			array[2] = ",TriggerUnifiedMode:";
			array[3] = ((cfg.CommonEffect.TeamMateProbModifyReward)(this)).TriggerUnifiedMode.ToString();
			array[4] = ",RewardType:";
			array[5] = ((cfg.CommonEffect.TeamMateProbModifyReward)(this)).RewardType.ToString();
			array[6] = ",RewardMode:";
			array[7] = ((cfg.CommonEffect.TeamMateProbModifyReward)(this)).RewardMode.ToString();
			array[8] = ",ModifierType:";
			array[9] = ((cfg.CommonEffect.TeamMateProbModifyReward)(this)).ModifierType.ToString();
			array[10] = ",Value:";
			array[11] = ((cfg.CommonEffect.TeamMateProbModifyReward)(this)).Value.ToString();
			array[12] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
