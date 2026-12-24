namespace cfg.LogicCondition
{
	[Serializable]
	[Name("队伍人数区间", 0)]
	public sealed class ConditionTeamIpidNum : ConditionBase
	{
		[fsSerializeAs("MinValue")]
		[LubanName("MinValue")]
		private int __MinValue;

		[fsSerializeAs("MaxValue")]
		[LubanName("MaxValue")]
		private int __MaxValue;

		public const int __ID__ = -1336292259;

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

		public ConditionTeamIpidNum(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.LogicCondition.ConditionTeamIpidNum)(this)).MinValue = (((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionTeamIpidNum)(this)).MaxValue = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.LogicCondition.ConditionTeamIpidNum)(this)).MinValue = (((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionTeamIpidNum)(this)).MaxValue = (((ByteBuf)(_buf)).ReadInt());
		}

		public static ConditionTeamIpidNum DeserializeConditionTeamIpidNum(ByteBuf _buf)
		{
			return new ConditionTeamIpidNum(_buf);
		}

		public override int GetTypeId()
		{
			return -1336292259;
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
			array[0] = "{ MinValue:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.LogicCondition.ConditionTeamIpidNum)(this)).MinValue.ToString();
			array[2] = ",MaxValue:";
			array[3] = ((cfg.LogicCondition.ConditionTeamIpidNum)(this)).MaxValue.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
