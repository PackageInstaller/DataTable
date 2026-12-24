namespace cfg.CommonCondition
{
	[Serializable]
	[Name("拥有心得卡数量", 0)]
	public sealed class ExperienceCard : CultivationConditionBase
	{
		[fsSerializeAs("ChessCardCount")]
		[LubanName("ChessCardCount")]
		private int __ChessCardCount;

		[fsSerializeAs("ChessCardRarity")]
		[LubanName("ChessCardRarity")]
		private int __ChessCardRarity;

		public const int __ID__ = 552618520;

		public int ChessCardCount
		{
			get
			{
				return __ChessCardCount;
			}
			set
			{
				__ChessCardCount = value;
			}
		}

		public int ChessCardRarity
		{
			get
			{
				return __ChessCardRarity;
			}
			set
			{
				__ChessCardRarity = value;
			}
		}

		public ExperienceCard(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonCondition.ExperienceCard)(this)).ChessCardCount = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.ExperienceCard)(this)).ChessCardRarity = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonCondition.ExperienceCard)(this)).ChessCardCount = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.ExperienceCard)(this)).ChessCardRarity = (((ByteBuf)(_buf)).ReadInt());
		}

		public static ExperienceCard DeserializeExperienceCard(ByteBuf _buf)
		{
			return new ExperienceCard(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Multiply((1638723227), (-2127088696));
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.CommonCondition.CultivationConditionBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.CommonCondition.CultivationConditionBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[5];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ ChessCardCount:";
			array[1] = ((cfg.CommonCondition.ExperienceCard)(this)).ChessCardCount.ToString();
			array[2] = ",ChessCardRarity:";
			array[3] = ((cfg.CommonCondition.ExperienceCard)(this)).ChessCardRarity.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
