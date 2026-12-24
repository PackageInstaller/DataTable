namespace cfg.CommonCondition
{
	[Serializable]
	[Name("压力值在区间内", 0)]
	public sealed class PressureInRange : CultivationStatusConditionBase
	{
		[fsSerializeAs("Min")]
		[LubanName("Min")]
		private int __Min;

		[fsSerializeAs("Max")]
		[LubanName("Max")]
		private int __Max;

		public const int __ID__ = 1411092053;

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

		public PressureInRange(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonCondition.PressureInRange)(this)).Min = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.PressureInRange)(this)).Max = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonCondition.PressureInRange)(this)).Min = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.PressureInRange)(this)).Max = (((ByteBuf)(_buf)).ReadInt());
		}

		public static PressureInRange DeserializePressureInRange(ByteBuf _buf)
		{
			return new PressureInRange(_buf);
		}

		public override int GetTypeId()
		{
			return 1411092053;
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
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ Min:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.CommonCondition.PressureInRange)(this)).Min.ToString();
			array[2] = ",Max:";
			array[3] = ((cfg.CommonCondition.PressureInRange)(this)).Max.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
