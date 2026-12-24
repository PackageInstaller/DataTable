namespace cfg.CommonEffect
{
	[Serializable]
	[Name("概率提升多人直播和训练奖励", 0)]
	public sealed class TeamLiveTrainProbModifyReward : CultivationEffectBase
	{
		[fsSerializeAs("LiveProbability")]
		[LubanName("LiveProbability")]
		private int __LiveProbability;

		[fsSerializeAs("LiveRewardType")]
		[LubanName("LiveRewardType")]
		private cfg.Cultivation.ERewardType __LiveRewardType;

		[fsSerializeAs("LiveRewardMode")]
		[LubanName("LiveRewardMode")]
		private int __LiveRewardMode;

		[fsSerializeAs("LiveModifierType")]
		[LubanName("LiveModifierType")]
		private cfg.Cultivation.EValueModifierType __LiveModifierType;

		[fsSerializeAs("LiveValue")]
		[LubanName("LiveValue")]
		private int __LiveValue;

		[fsSerializeAs("TrainProbability")]
		[LubanName("TrainProbability")]
		private int __TrainProbability;

		[fsSerializeAs("TrainRewardType")]
		[LubanName("TrainRewardType")]
		private cfg.Cultivation.ERewardType __TrainRewardType;

		[fsSerializeAs("TrainRewardMode")]
		[LubanName("TrainRewardMode")]
		private int __TrainRewardMode;

		[fsSerializeAs("TrainModifierType")]
		[LubanName("TrainModifierType")]
		private cfg.Cultivation.EValueModifierType __TrainModifierType;

		[fsSerializeAs("TrainValue")]
		[LubanName("TrainValue")]
		private int __TrainValue;

		public const int __ID__ = 280989227;

		public int LiveProbability
		{
			get
			{
				return __LiveProbability;
			}
			set
			{
				__LiveProbability = value;
			}
		}

		public cfg.Cultivation.ERewardType LiveRewardType
		{
			get
			{
				return __LiveRewardType;
			}
			set
			{
				__LiveRewardType = value;
			}
		}

		public int LiveRewardMode
		{
			get
			{
				return __LiveRewardMode;
			}
			set
			{
				__LiveRewardMode = value;
			}
		}

		public cfg.Cultivation.EValueModifierType LiveModifierType
		{
			get
			{
				return __LiveModifierType;
			}
			set
			{
				__LiveModifierType = value;
			}
		}

		public int LiveValue
		{
			get
			{
				return __LiveValue;
			}
			set
			{
				__LiveValue = value;
			}
		}

		public int TrainProbability
		{
			get
			{
				return __TrainProbability;
			}
			set
			{
				__TrainProbability = value;
			}
		}

		public cfg.Cultivation.ERewardType TrainRewardType
		{
			get
			{
				return __TrainRewardType;
			}
			set
			{
				__TrainRewardType = value;
			}
		}

		public int TrainRewardMode
		{
			get
			{
				return __TrainRewardMode;
			}
			set
			{
				__TrainRewardMode = value;
			}
		}

		public cfg.Cultivation.EValueModifierType TrainModifierType
		{
			get
			{
				return __TrainModifierType;
			}
			set
			{
				__TrainModifierType = value;
			}
		}

		public int TrainValue
		{
			get
			{
				return __TrainValue;
			}
			set
			{
				__TrainValue = value;
			}
		}

		public TeamLiveTrainProbModifyReward(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonEffect.TeamLiveTrainProbModifyReward)(this)).LiveProbability = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.TeamLiveTrainProbModifyReward)(this)).LiveRewardType = (cfg.Cultivation.ERewardType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.TeamLiveTrainProbModifyReward)(this)).LiveRewardMode = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.TeamLiveTrainProbModifyReward)(this)).LiveModifierType = (cfg.Cultivation.EValueModifierType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.TeamLiveTrainProbModifyReward)(this)).LiveValue = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.TeamLiveTrainProbModifyReward)(this)).TrainProbability = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.TeamLiveTrainProbModifyReward)(this)).TrainRewardType = (cfg.Cultivation.ERewardType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.TeamLiveTrainProbModifyReward)(this)).TrainRewardMode = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.TeamLiveTrainProbModifyReward)(this)).TrainModifierType = (cfg.Cultivation.EValueModifierType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.TeamLiveTrainProbModifyReward)(this)).TrainValue = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonEffect.TeamLiveTrainProbModifyReward)(this)).LiveProbability = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.TeamLiveTrainProbModifyReward)(this)).LiveRewardType = (cfg.Cultivation.ERewardType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.TeamLiveTrainProbModifyReward)(this)).LiveRewardMode = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.TeamLiveTrainProbModifyReward)(this)).LiveModifierType = (cfg.Cultivation.EValueModifierType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.TeamLiveTrainProbModifyReward)(this)).LiveValue = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.TeamLiveTrainProbModifyReward)(this)).TrainProbability = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.TeamLiveTrainProbModifyReward)(this)).TrainRewardType = (cfg.Cultivation.ERewardType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.TeamLiveTrainProbModifyReward)(this)).TrainRewardMode = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.TeamLiveTrainProbModifyReward)(this)).TrainModifierType = (cfg.Cultivation.EValueModifierType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.TeamLiveTrainProbModifyReward)(this)).TrainValue = (((ByteBuf)(_buf)).ReadInt());
		}

		public static TeamLiveTrainProbModifyReward DeserializeTeamLiveTrainProbModifyReward(ByteBuf _buf)
		{
			return new TeamLiveTrainProbModifyReward(_buf);
		}

		public override int GetTypeId()
		{
			return 280989227;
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
			string[] array = new string[ExprUtility.Add((-225272162), (225272183))];
			array[0] = "{ LiveProbability:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.CommonEffect.TeamLiveTrainProbModifyReward)(this)).LiveProbability.ToString();
			array[2] = ",LiveRewardType:";
			array[3] = ((cfg.CommonEffect.TeamLiveTrainProbModifyReward)(this)).LiveRewardType.ToString();
			array[4] = ",LiveRewardMode:";
			array[5] = ((cfg.CommonEffect.TeamLiveTrainProbModifyReward)(this)).LiveRewardMode.ToString();
			array[6] = ",LiveModifierType:";
			array[7] = ((cfg.CommonEffect.TeamLiveTrainProbModifyReward)(this)).LiveModifierType.ToString();
			array[8] = ",LiveValue:";
			array[9] = ((cfg.CommonEffect.TeamLiveTrainProbModifyReward)(this)).LiveValue.ToString();
			array[10] = ",TrainProbability:";
			array[11] = ((cfg.CommonEffect.TeamLiveTrainProbModifyReward)(this)).TrainProbability.ToString();
			array[12] = ",TrainRewardType:";
			array[13] = ((cfg.CommonEffect.TeamLiveTrainProbModifyReward)(this)).TrainRewardType.ToString();
			array[ExprUtility.Add((1343776737), (-1343776723))] = ",TrainRewardMode:";
			array[0x7FE0CA88 ^ 2145438343] = ((cfg.CommonEffect.TeamLiveTrainProbModifyReward)(this)).TrainRewardMode.ToString();
			array[16] = ",TrainModifierType:";
			array[17] = ((cfg.CommonEffect.TeamLiveTrainProbModifyReward)(this)).TrainModifierType.ToString();
			array[18] = ",TrainValue:";
			array[19] = ((cfg.CommonEffect.TeamLiveTrainProbModifyReward)(this)).TrainValue.ToString();
			array[20] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
