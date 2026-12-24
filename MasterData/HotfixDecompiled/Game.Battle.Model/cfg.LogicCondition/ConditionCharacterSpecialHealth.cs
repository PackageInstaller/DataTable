namespace cfg.LogicCondition
{
	[Serializable]
	[Name("判断是否有特殊疗愈", 0)]
	public sealed class ConditionCharacterSpecialHealth : ConditionBase
	{
		[fsSerializeAs("IpID")]
		[LubanName("IpID")]
		private cfg.ip_character.IPCharacterEnum __IpID;

		[fsSerializeAs("MustSpecialHealth")]
		[LubanName("MustSpecialHealth")]
		private bool __MustSpecialHealth;

		public const int __ID__ = 643839030;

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

		public bool MustSpecialHealth
		{
			get
			{
				return __MustSpecialHealth;
			}
			set
			{
				__MustSpecialHealth = value;
			}
		}

		public ConditionCharacterSpecialHealth(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.LogicCondition.ConditionCharacterSpecialHealth)(this)).IpID = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionCharacterSpecialHealth)(this)).MustSpecialHealth = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.LogicCondition.ConditionCharacterSpecialHealth)(this)).IpID = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionCharacterSpecialHealth)(this)).MustSpecialHealth = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
		}

		public static ConditionCharacterSpecialHealth DeserializeConditionCharacterSpecialHealth(ByteBuf _buf)
		{
			return new ConditionCharacterSpecialHealth(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Add((-1457826487), (2101665517));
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
			string[] array = new string[5];
			array[0] = "{ IpID:";
			array[1] = ((cfg.LogicCondition.ConditionCharacterSpecialHealth)(this)).IpID.ToString();
			array[2] = ",MustSpecialHealth:";
			array[3] = ((cfg.LogicCondition.ConditionCharacterSpecialHealth)(this)).MustSpecialHealth.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
