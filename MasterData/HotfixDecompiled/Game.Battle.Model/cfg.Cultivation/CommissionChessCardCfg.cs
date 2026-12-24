namespace cfg.Cultivation
{
	[Serializable]
	public sealed class CommissionChessCardCfg : BeanBase
	{
		[fsSerializeAs("num")]
		[LubanName("num")]
		private int __num;

		[fsSerializeAs("level")]
		[LubanName("level")]
		private int __level;

		[fsSerializeAs("min")]
		[LubanName("min")]
		private int __min;

		[fsSerializeAs("max")]
		[LubanName("max")]
		private int __max;

		public const int __ID__ = -1452889185;

		public int Num
		{
			get
			{
				return __num;
			}
			set
			{
				__num = value;
			}
		}

		public int Level
		{
			get
			{
				return __level;
			}
			set
			{
				__level = value;
			}
		}

		public int Min
		{
			get
			{
				return __min;
			}
			set
			{
				__min = value;
			}
		}

		public int Max
		{
			get
			{
				return __max;
			}
			set
			{
				__max = value;
			}
		}

		public CommissionChessCardCfg(ByteBuf _buf)
		{
			((cfg.Cultivation.CommissionChessCardCfg)(this)).Num = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CommissionChessCardCfg)(this)).Level = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CommissionChessCardCfg)(this)).Min = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CommissionChessCardCfg)(this)).Max = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.Cultivation.CommissionChessCardCfg)(this)).Num = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CommissionChessCardCfg)(this)).Level = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CommissionChessCardCfg)(this)).Min = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CommissionChessCardCfg)(this)).Max = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CommissionChessCardCfg DeserializeCommissionChessCardCfg(ByteBuf _buf)
		{
			return new CommissionChessCardCfg(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Xor((166839480), (-1600688345));
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[9];
			array[0] = "{ Num:";
			array[1] = ((cfg.Cultivation.CommissionChessCardCfg)(this)).Num.ToString();
			array[2] = ",Level:";
			array[3] = ((cfg.Cultivation.CommissionChessCardCfg)(this)).Level.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",Min:";
			array[5] = ((cfg.Cultivation.CommissionChessCardCfg)(this)).Min.ToString();
			array[6] = ",Max:";
			array[7] = ((cfg.Cultivation.CommissionChessCardCfg)(this)).Max.ToString();
			array[8] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
