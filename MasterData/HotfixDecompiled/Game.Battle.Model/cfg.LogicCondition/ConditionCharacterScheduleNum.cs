namespace cfg.LogicCondition
{
	[Serializable]
	[Name("两个角色的行程数量比较", 0)]
	public sealed class ConditionCharacterScheduleNum : ConditionBase
	{
		[fsSerializeAs("ScheduleBegin")]
		[LubanName("ScheduleBegin")]
		private int __ScheduleBegin;

		[fsSerializeAs("ScheduleEnd")]
		[LubanName("ScheduleEnd")]
		private int __ScheduleEnd;

		[fsSerializeAs("IpID")]
		[LubanName("IpID")]
		private cfg.ip_character.IPCharacterEnum __IpID;

		[fsSerializeAs("IpIDSecond")]
		[LubanName("IpIDSecond")]
		private cfg.ip_character.IPCharacterEnum __IpIDSecond;

		[fsSerializeAs("ScheduleType")]
		[LubanName("ScheduleType")]
		private int __ScheduleType;

		[fsSerializeAs("ScheduleSubType")]
		[LubanName("ScheduleSubType")]
		private int __ScheduleSubType;

		[fsSerializeAs("Compare")]
		[LubanName("Compare")]
		private int __Compare;

		public const int __ID__ = 785790320;

		public int ScheduleBegin
		{
			get
			{
				return __ScheduleBegin;
			}
			set
			{
				__ScheduleBegin = value;
			}
		}

		public int ScheduleEnd
		{
			get
			{
				return __ScheduleEnd;
			}
			set
			{
				__ScheduleEnd = value;
			}
		}

		public cfg.ip_character.IPCharacterEnum IpID
		{
			get
			{
				return __IpID;
			}
			set
			{
				__IpID = value;
			}
		}

		public cfg.ip_character.IPCharacterEnum IpIDSecond
		{
			get
			{
				return __IpIDSecond;
			}
			set
			{
				__IpIDSecond = value;
			}
		}

		public int ScheduleType
		{
			get
			{
				return __ScheduleType;
			}
			set
			{
				__ScheduleType = value;
			}
		}

		public int ScheduleSubType
		{
			get
			{
				return __ScheduleSubType;
			}
			set
			{
				__ScheduleSubType = value;
			}
		}

		public int Compare
		{
			get
			{
				return __Compare;
			}
			set
			{
				__Compare = value;
			}
		}

		public ConditionCharacterScheduleNum(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.LogicCondition.ConditionCharacterScheduleNum)(this)).ScheduleBegin = (((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionCharacterScheduleNum)(this)).ScheduleEnd = (((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionCharacterScheduleNum)(this)).IpID = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionCharacterScheduleNum)(this)).IpIDSecond = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionCharacterScheduleNum)(this)).ScheduleType = (((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionCharacterScheduleNum)(this)).ScheduleSubType = (((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionCharacterScheduleNum)(this)).Compare = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.LogicCondition.ConditionCharacterScheduleNum)(this)).ScheduleBegin = (((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionCharacterScheduleNum)(this)).ScheduleEnd = (((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionCharacterScheduleNum)(this)).IpID = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionCharacterScheduleNum)(this)).IpIDSecond = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionCharacterScheduleNum)(this)).ScheduleType = (((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionCharacterScheduleNum)(this)).ScheduleSubType = (((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionCharacterScheduleNum)(this)).Compare = (((ByteBuf)(_buf)).ReadInt());
		}

		public static ConditionCharacterScheduleNum DeserializeConditionCharacterScheduleNum(ByteBuf _buf)
		{
			return new ConditionCharacterScheduleNum(_buf);
		}

		public override int GetTypeId()
		{
			return 785790320;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.LogicCondition.ConditionBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.LogicCondition.ConditionBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[0x7FE0CA88 ^ 2145438343];
			array[0] = "{ ScheduleBegin:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.LogicCondition.ConditionCharacterScheduleNum)(this)).ScheduleBegin.ToString();
			array[2] = ",ScheduleEnd:";
			array[3] = ((cfg.LogicCondition.ConditionCharacterScheduleNum)(this)).ScheduleEnd.ToString();
			array[4] = ",IpID:";
			array[5] = ((cfg.LogicCondition.ConditionCharacterScheduleNum)(this)).IpID.ToString();
			array[6] = ",IpIDSecond:";
			array[7] = ((cfg.LogicCondition.ConditionCharacterScheduleNum)(this)).IpIDSecond.ToString();
			array[8] = ",ScheduleType:";
			array[9] = ((cfg.LogicCondition.ConditionCharacterScheduleNum)(this)).ScheduleType.ToString();
			array[10] = ",ScheduleSubType:";
			array[11] = ((cfg.LogicCondition.ConditionCharacterScheduleNum)(this)).ScheduleSubType.ToString();
			array[12] = ",Compare:";
			array[13] = ((cfg.LogicCondition.ConditionCharacterScheduleNum)(this)).Compare.ToString();
			array[ExprUtility.Add((1343776737), (-1343776723))] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
