namespace cfg.CommonCondition
{
	[Serializable]
	[Name("压力值数值", 0)]
	public sealed class PressureValue : CultivationStatusConditionBase
	{
		[fsSerializeAs("Min")]
		[LubanName("Min")]
		private int __Min;

		[fsSerializeAs("Max")]
		[LubanName("Max")]
		private int __Max;

		public const int __ID__ = -237166610;

		public int Min
		{
			get
			{
				return __Min;
			}
			set
			{
				__Min = value;
			}
		}

		public int Max
		{
			get
			{
				return __Max;
			}
			set
			{
				__Max = value;
			}
		}

		public PressureValue(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonCondition.PressureValue)(this)).Min = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.PressureValue)(this)).Max = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonCondition.PressureValue)(this)).Min = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.PressureValue)(this)).Max = (((ByteBuf)(_buf)).ReadInt());
		}

		public static PressureValue DeserializePressureValue(ByteBuf _buf)
		{
			return new PressureValue(_buf);
		}

		public override int GetTypeId()
		{
			return 0x1BAE98C1 ^ -361527505;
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
			array[0] = "{ Min:";
			array[1] = ((cfg.CommonCondition.PressureValue)(this)).Min.ToString();
			array[2] = ",Max:";
			array[3] = ((cfg.CommonCondition.PressureValue)(this)).Max.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
