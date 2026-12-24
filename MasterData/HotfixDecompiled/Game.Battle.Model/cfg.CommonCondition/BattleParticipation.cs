namespace cfg.CommonCondition
{
	[Serializable]
	[Name("参与战斗", 0)]
	public sealed class BattleParticipation : CultivationStatusConditionBase
	{
		[fsSerializeAs("Count")]
		[LubanName("Count")]
		private int __Count;

		[fsSerializeAs("CountType")]
		[LubanName("CountType")]
		private int __CountType;

		[fsSerializeAs("WinType")]
		[LubanName("WinType")]
		private int __WinType;

		[fsSerializeAs("IsVip")]
		[LubanName("IsVip")]
		private int __IsVip;

		public const int __ID__ = 1323888555;

		public int Count
		{
			get
			{
				return __Count;
			}
			set
			{
				__Count = value;
			}
		}

		public int CountType
		{
			get
			{
				return __CountType;
			}
			set
			{
				__CountType = value;
			}
		}

		public int WinType
		{
			get
			{
				return __WinType;
			}
			set
			{
				__WinType = value;
			}
		}

		public int IsVip
		{
			get
			{
				return __IsVip;
			}
			set
			{
				__IsVip = value;
			}
		}

		public BattleParticipation(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonCondition.BattleParticipation)(this)).Count = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.BattleParticipation)(this)).CountType = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.BattleParticipation)(this)).WinType = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.BattleParticipation)(this)).IsVip = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonCondition.BattleParticipation)(this)).Count = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.BattleParticipation)(this)).CountType = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.BattleParticipation)(this)).WinType = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.BattleParticipation)(this)).IsVip = (((ByteBuf)(_buf)).ReadInt());
		}

		public static BattleParticipation DeserializeBattleParticipation(ByteBuf _buf)
		{
			return new BattleParticipation(_buf);
		}

		public override int GetTypeId()
		{
			return 1323888555;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.CommonCondition.CultivationStatusConditionBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.CommonCondition.CultivationStatusConditionBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[9];
			array[0] = "{ Count:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.CommonCondition.BattleParticipation)(this)).Count.ToString();
			array[2] = ",CountType:";
			array[3] = ((cfg.CommonCondition.BattleParticipation)(this)).CountType.ToString();
			array[4] = ",WinType:";
			array[5] = ((cfg.CommonCondition.BattleParticipation)(this)).WinType.ToString();
			array[6] = ",IsVip:";
			array[7] = ((cfg.CommonCondition.BattleParticipation)(this)).IsVip.ToString();
			array[8] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
