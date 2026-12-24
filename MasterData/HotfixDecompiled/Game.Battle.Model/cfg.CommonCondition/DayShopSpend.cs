namespace cfg.CommonCondition
{
	[Serializable]
	[Name("当日商店消耗积分", 0)]
	public sealed class DayShopSpend : CultivationStatusConditionBase
	{
		[fsSerializeAs("CompareType")]
		[LubanName("CompareType")]
		private int __CompareType;

		[fsSerializeAs("Count")]
		[LubanName("Count")]
		private int __Count;

		public const int __ID__ = 417978826;

		public int CompareType
		{
			get
			{
				return __CompareType;
			}
			set
			{
				__CompareType = value;
			}
		}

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

		public DayShopSpend(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonCondition.DayShopSpend)(this)).CompareType = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.DayShopSpend)(this)).Count = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonCondition.DayShopSpend)(this)).CompareType = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.DayShopSpend)(this)).Count = (((ByteBuf)(_buf)).ReadInt());
		}

		public static DayShopSpend DeserializeDayShopSpend(ByteBuf _buf)
		{
			return new DayShopSpend(_buf);
		}

		public override int GetTypeId()
		{
			return 417978826;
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
			string[] array = new string[5];
			array[0] = "{ CompareType:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.CommonCondition.DayShopSpend)(this)).CompareType.ToString();
			array[2] = ",Count:";
			array[3] = ((cfg.CommonCondition.DayShopSpend)(this)).Count.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
