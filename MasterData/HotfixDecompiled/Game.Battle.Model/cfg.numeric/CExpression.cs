namespace cfg.numeric
{
	[Serializable]
	[Name("", 0)]
	public sealed class CExpression : BeanBase
	{
		[fsSerializeAs("ExpressionType")]
		[LubanName("ExpressionType")]
		private EExpression __ExpressionType;

		[fsSerializeAs("RandRange")]
		[LubanName("RandRange")]
		private EExpressionRange __RandRange;

		public const int __ID__ = -693183014;

		public EExpression ExpressionType
		{
			get
			{
				return __ExpressionType;
			}
			set
			{
				__ExpressionType = value;
			}
		}

		public EExpressionRange RandRange
		{
			get
			{
				return __RandRange;
			}
			set
			{
				__RandRange = value;
			}
		}

		public CExpression(ByteBuf _buf)
		{
			((cfg.numeric.CExpression)(this)).ExpressionType = (cfg.numeric.EExpression)(((ByteBuf)(_buf)).ReadInt());
			((cfg.numeric.CExpression)(this)).RandRange = (cfg.numeric.EExpressionRange)(((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.numeric.CExpression)(this)).ExpressionType = (cfg.numeric.EExpression)(((ByteBuf)(_buf)).ReadInt());
			((cfg.numeric.CExpression)(this)).RandRange = (cfg.numeric.EExpressionRange)(((ByteBuf)(_buf)).ReadInt());
		}

		public static CExpression DeserializeCExpression(ByteBuf _buf)
		{
			return new CExpression(_buf);
		}

		public override int GetTypeId()
		{
			return -693183014;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[5];
			array[0] = "{ ExpressionType:";
			array[1] = ((cfg.numeric.CExpression)(this)).ExpressionType.ToString();
			array[2] = ",RandRange:";
			array[3] = ((cfg.numeric.CExpression)(this)).RandRange.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
