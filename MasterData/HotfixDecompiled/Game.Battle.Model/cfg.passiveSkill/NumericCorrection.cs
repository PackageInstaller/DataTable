namespace cfg.passiveSkill
{
	[Serializable]
	[Name("数值补正", 0)]
	public sealed class NumericCorrection : BeanBase
	{
		[fsSerializeAs("nid")]
		[LubanName("nid")]
		private cfg.numeric.ENumericId __nid;

		[fsSerializeAs("part")]
		[LubanName("part")]
		private cfg.numeric.ENumericPart __part;

		[fsSerializeAs("value")]
		[LubanName("value")]
		private FP __value;

		public const int __ID__ = -152186713;

		public cfg.numeric.ENumericId Nid
		{
			get
			{
				return __nid;
			}
			set
			{
				__nid = value;
			}
		}

		public cfg.numeric.ENumericPart Part
		{
			get
			{
				return __part;
			}
			set
			{
				__part = value;
			}
		}

		public FP Value
		{
			get
			{
				return __value;
			}
			set
			{
				__value = value;
			}
		}

		public NumericCorrection(ByteBuf _buf)
		{
			((NumericCorrection)(this)).Nid = (cfg.numeric.ENumericId)(((ByteBuf)(_buf)).ReadInt());
			((NumericCorrection)(this)).Part = (cfg.numeric.ENumericPart)(((ByteBuf)(_buf)).ReadInt());
			((NumericCorrection)(this)).Value = (((ByteBuf)(_buf)).ReadFP64());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((NumericCorrection)(this)).Nid = (cfg.numeric.ENumericId)(((ByteBuf)(_buf)).ReadInt());
			((NumericCorrection)(this)).Part = (cfg.numeric.ENumericPart)(((ByteBuf)(_buf)).ReadInt());
			((NumericCorrection)(this)).Value = (((ByteBuf)(_buf)).ReadFP64());
		}

		public static NumericCorrection DeserializeNumericCorrection(ByteBuf _buf)
		{
			return new NumericCorrection(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Add((-1162889504), (1010702791));
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[7];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ Nid:";
			array[1] = ((NumericCorrection)(this)).Nid.ToString();
			array[2] = ",Part:";
			array[3] = ((NumericCorrection)(this)).Part.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",Value:";
			array[5] = ((NumericCorrection)(this)).Value.ToString();
			array[6] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
