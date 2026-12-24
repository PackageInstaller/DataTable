namespace cfg.LogicCondition
{
	[Serializable]
	[Name("角色压力值按IpId", 0)]
	public sealed class ConditionCharacterPressureByIpId : ConditionBase
	{
		[fsSerializeAs("IpID")]
		[LubanName("IpID")]
		private cfg.ip_character.IPCharacterEnum __IpID;

		[fsSerializeAs("MinValue")]
		[LubanName("MinValue")]
		private int __MinValue;

		[fsSerializeAs("MaxValue")]
		[LubanName("MaxValue")]
		private int __MaxValue;

		public const int __ID__ = 2121901213;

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

		public int MinValue
		{
			get
			{
				return __MinValue;
			}
			set
			{
				__MinValue = value;
			}
		}

		public int MaxValue
		{
			get
			{
				return __MaxValue;
			}
			set
			{
				__MaxValue = value;
			}
		}

		public ConditionCharacterPressureByIpId(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.LogicCondition.ConditionCharacterPressureByIpId)(this)).IpID = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionCharacterPressureByIpId)(this)).MinValue = (((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionCharacterPressureByIpId)(this)).MaxValue = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.LogicCondition.ConditionCharacterPressureByIpId)(this)).IpID = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionCharacterPressureByIpId)(this)).MinValue = (((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionCharacterPressureByIpId)(this)).MaxValue = (((ByteBuf)(_buf)).ReadInt());
		}

		public static ConditionCharacterPressureByIpId DeserializeConditionCharacterPressureByIpId(ByteBuf _buf)
		{
			return new ConditionCharacterPressureByIpId(_buf);
		}

		public override int GetTypeId()
		{
			return 2121901213;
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
			string[] array = new string[7];
			array[0] = "{ IpID:";
			array[1] = ((cfg.LogicCondition.ConditionCharacterPressureByIpId)(this)).IpID.ToString();
			array[2] = ",MinValue:";
			array[3] = ((cfg.LogicCondition.ConditionCharacterPressureByIpId)(this)).MinValue.ToString();
			array[4] = ",MaxValue:";
			array[5] = ((cfg.LogicCondition.ConditionCharacterPressureByIpId)(this)).MaxValue.ToString();
			array[6] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
