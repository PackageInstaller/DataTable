namespace cfg.CommonCondition
{
	[Serializable]
	[Name("队长属性数值", 0)]
	public sealed class LeaderAttributeValue : CultivationConditionBase
	{
		[fsSerializeAs("AttrType")]
		[LubanName("AttrType")]
		private int __AttrType;

		[fsSerializeAs("AttrValue")]
		[LubanName("AttrValue")]
		private int __AttrValue;

		public const int __ID__ = 356955548;

		public int AttrType
		{
			get
			{
				return __AttrType;
			}
			set
			{
				__AttrType = value;
			}
		}

		public int AttrValue
		{
			get
			{
				return __AttrValue;
			}
			set
			{
				__AttrValue = value;
			}
		}

		public LeaderAttributeValue(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonCondition.LeaderAttributeValue)(this)).AttrType = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.LeaderAttributeValue)(this)).AttrValue = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonCondition.LeaderAttributeValue)(this)).AttrType = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.LeaderAttributeValue)(this)).AttrValue = (((ByteBuf)(_buf)).ReadInt());
		}

		public static LeaderAttributeValue DeserializeLeaderAttributeValue(ByteBuf _buf)
		{
			return new LeaderAttributeValue(_buf);
		}

		public override int GetTypeId()
		{
			return 356955548;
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
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ AttrType:";
			array[1] = ((cfg.CommonCondition.LeaderAttributeValue)(this)).AttrType.ToString();
			array[2] = ",AttrValue:";
			array[3] = ((cfg.CommonCondition.LeaderAttributeValue)(this)).AttrValue.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
