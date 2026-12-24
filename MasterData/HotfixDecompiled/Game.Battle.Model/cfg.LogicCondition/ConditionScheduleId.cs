namespace cfg.LogicCondition
{
	[Serializable]
	[Name("当前日期是否在区间内", 0)]
	public sealed class ConditionScheduleId : ConditionBase
	{
		[fsSerializeAs("MinScheduleId")]
		[LubanName("MinScheduleId")]
		private int __MinScheduleId;

		[fsSerializeAs("MaxScheduleId")]
		[LubanName("MaxScheduleId")]
		private int __MaxScheduleId;

		public const int __ID__ = -1715227268;

		public int MinScheduleId
		{
			get
			{
				return __MinScheduleId;
			}
			set
			{
				__MinScheduleId = value;
			}
		}

		public int MaxScheduleId
		{
			get
			{
				return __MaxScheduleId;
			}
			set
			{
				__MaxScheduleId = value;
			}
		}

		public ConditionScheduleId(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.LogicCondition.ConditionScheduleId)(this)).MinScheduleId = (((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionScheduleId)(this)).MaxScheduleId = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.LogicCondition.ConditionScheduleId)(this)).MinScheduleId = (((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionScheduleId)(this)).MaxScheduleId = (((ByteBuf)(_buf)).ReadInt());
		}

		public static ConditionScheduleId DeserializeConditionScheduleId(ByteBuf _buf)
		{
			return new ConditionScheduleId(_buf);
		}

		public override int GetTypeId()
		{
			return -1715227268;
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
			array[0] = "{ MinScheduleId:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.LogicCondition.ConditionScheduleId)(this)).MinScheduleId.ToString();
			array[2] = ",MaxScheduleId:";
			array[3] = ((cfg.LogicCondition.ConditionScheduleId)(this)).MaxScheduleId.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
