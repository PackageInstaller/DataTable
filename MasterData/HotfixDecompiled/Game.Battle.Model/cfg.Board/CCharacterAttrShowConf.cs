namespace cfg.Board
{
	[Serializable]
	[Name("", 0)]
	public sealed class CCharacterAttrShowConf : BeanBase
	{
		public static readonly Dictionary<cfg.Cultivation.EAttributeGradeType, string> RankMap = new Dictionary<cfg.Cultivation.EAttributeGradeType, string>
		{
			[(cfg.Cultivation.EAttributeGradeType)6] = "D",
			[(cfg.Cultivation.EAttributeGradeType)7] = "D+",
			[(cfg.Cultivation.EAttributeGradeType)9] = "C",
			[(cfg.Cultivation.EAttributeGradeType)(10)] = "C+",
			[(cfg.Cultivation.EAttributeGradeType)(12)] = "B",
			[(cfg.Cultivation.EAttributeGradeType)13] = "B+",
			[(cfg.Cultivation.EAttributeGradeType)ExprUtility.Xor((2145438344), (2145438343))] = "A",
			[(cfg.Cultivation.EAttributeGradeType)16] = "A+",
			[(cfg.Cultivation.EAttributeGradeType)17] = "S",
			[(cfg.Cultivation.EAttributeGradeType)ExprUtility.Add((-603827156), (603827175))] = "S+"
		};

		[fsSerializeAs("idx")]
		[LubanName("idx")]
		private int __idx;

		[fsSerializeAs("name")]
		[LubanName("name")]
		private string __name;

		[fsSerializeAs("Numeric")]
		[LubanName("Numeric")]
		private cfg.numeric.ENumericId __Numeric;

		[fsSerializeAs("bPercent")]
		[LubanName("bPercent")]
		private bool __bPercent;

		[fsSerializeAs("ShowType")]
		[LubanName("ShowType")]
		private EAttrShowType __ShowType;

		[fsSerializeAs("DPluslimit")]
		[LubanName("DPluslimit")]
		private FP __DPluslimit;

		[fsSerializeAs("Climit")]
		[LubanName("Climit")]
		private FP __Climit;

		[fsSerializeAs("CPluslimit")]
		[LubanName("CPluslimit")]
		private FP __CPluslimit;

		[fsSerializeAs("Blimit")]
		[LubanName("Blimit")]
		private FP __Blimit;

		[fsSerializeAs("BPluslimit")]
		[LubanName("BPluslimit")]
		private FP __BPluslimit;

		[fsSerializeAs("Alimit")]
		[LubanName("Alimit")]
		private FP __Alimit;

		[fsSerializeAs("APluslimit")]
		[LubanName("APluslimit")]
		private FP __APluslimit;

		[fsSerializeAs("Slimit")]
		[LubanName("Slimit")]
		private FP __Slimit;

		[fsSerializeAs("SPluslimit")]
		[LubanName("SPluslimit")]
		private FP __SPluslimit;

		public const int __ID__ = 1088422464;

		public int Idx
		{
			get
			{
				return __idx;
			}
			set
			{
				__idx = value;
			}
		}

		public string Name
		{
			get
			{
				return __name;
			}
			set
			{
				__name = value;
			}
		}

		public cfg.numeric.ENumericId Numeric
		{
			get
			{
				return __Numeric;
			}
			set
			{
				__Numeric = value;
			}
		}

		public bool BPercent
		{
			get
			{
				return __bPercent;
			}
			set
			{
				__bPercent = value;
			}
		}

		public EAttrShowType ShowType
		{
			get
			{
				return __ShowType;
			}
			set
			{
				__ShowType = value;
			}
		}

		public FP DPluslimit
		{
			get
			{
				return __DPluslimit;
			}
			set
			{
				__DPluslimit = value;
			}
		}

		public FP Climit
		{
			get
			{
				return __Climit;
			}
			set
			{
				__Climit = value;
			}
		}

		public FP CPluslimit
		{
			get
			{
				return __CPluslimit;
			}
			set
			{
				__CPluslimit = value;
			}
		}

		public FP Blimit
		{
			get
			{
				return __Blimit;
			}
			set
			{
				__Blimit = value;
			}
		}

		public FP BPluslimit
		{
			get
			{
				return __BPluslimit;
			}
			set
			{
				__BPluslimit = value;
			}
		}

		public FP Alimit
		{
			get
			{
				return __Alimit;
			}
			set
			{
				__Alimit = value;
			}
		}

		public FP APluslimit
		{
			get
			{
				return __APluslimit;
			}
			set
			{
				__APluslimit = value;
			}
		}

		public FP Slimit
		{
			get
			{
				return __Slimit;
			}
			set
			{
				__Slimit = value;
			}
		}

		public FP SPluslimit
		{
			get
			{
				return __SPluslimit;
			}
			set
			{
				__SPluslimit = value;
			}
		}

		public cfg.Cultivation.EAttributeGradeType GetRankLevel(FP rankValue)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 12:
					if (!(rankValue) < (((CCharacterAttrShowConf)(this)).CPluslimit))
					{
						num = 7;
						break;
					}
					return (cfg.Cultivation.EAttributeGradeType)9;
				case 11:
					if ((rankValue) < (((CCharacterAttrShowConf)(this)).Slimit))
					{
						return (cfg.Cultivation.EAttributeGradeType)16;
					}
					num = 6;
					break;
				case 9:
					if (!(rankValue) < (((CCharacterAttrShowConf)(this)).Alimit))
					{
						num = 4;
						break;
					}
					return (cfg.Cultivation.EAttributeGradeType)13;
				case 1:
					if (!(rankValue) < (((CCharacterAttrShowConf)(this)).Climit))
					{
						num = 12;
						break;
					}
					return (cfg.Cultivation.EAttributeGradeType)7;
				case 7:
					num = ((rankValue) < (((CCharacterAttrShowConf)(this)).Blimit) ? 10 : 3);
					break;
				case 10:
					return (cfg.Cultivation.EAttributeGradeType)ExprUtility.Add((-201418147), (201418157));
				case 4:
					num = ((!(rankValue) < (((CCharacterAttrShowConf)(this)).APluslimit)) ? 11 : 2);
					break;
				case 5:
					return (cfg.Cultivation.EAttributeGradeType)(12);
				case 6:
					if (!(rankValue) < (((CCharacterAttrShowConf)(this)).SPluslimit))
					{
						num = 8;
						break;
					}
					return (cfg.Cultivation.EAttributeGradeType)17;
				default:
					if ((rankValue) < (((CCharacterAttrShowConf)(this)).DPluslimit))
					{
						return (cfg.Cultivation.EAttributeGradeType)6;
					}
					num = 1;
					break;
				case 2:
					return (cfg.Cultivation.EAttributeGradeType)(0x7FE0CA88 ^ 2145438343);
				case 3:
					num = ((!(rankValue) < (((CCharacterAttrShowConf)(this)).BPluslimit)) ? 9 : 5);
					break;
				case 8:
					return (cfg.Cultivation.EAttributeGradeType)ExprUtility.Add((-603827156), (603827175));
				}
			}
		}

		public string GetRankName(FP current)
		{
			return RankMap[((CCharacterAttrShowConf)(this)).GetRankLevel((current))];
		}

		public CCharacterAttrShowConf(ByteBuf _buf)
		{
			((CCharacterAttrShowConf)(this)).Idx = (((ByteBuf)(_buf)).ReadInt());
			((CCharacterAttrShowConf)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
			((CCharacterAttrShowConf)(this)).Numeric = (cfg.numeric.ENumericId)(((ByteBuf)(_buf)).ReadInt());
			((CCharacterAttrShowConf)(this)).BPercent = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((CCharacterAttrShowConf)(this)).ShowType = (cfg.Board.EAttrShowType)(((ByteBuf)(_buf)).ReadInt());
			((CCharacterAttrShowConf)(this)).DPluslimit = (((ByteBuf)(_buf)).ReadFP64());
			((CCharacterAttrShowConf)(this)).Climit = (((ByteBuf)(_buf)).ReadFP64());
			((CCharacterAttrShowConf)(this)).CPluslimit = (((ByteBuf)(_buf)).ReadFP64());
			((CCharacterAttrShowConf)(this)).Blimit = (((ByteBuf)(_buf)).ReadFP64());
			((CCharacterAttrShowConf)(this)).BPluslimit = (((ByteBuf)(_buf)).ReadFP64());
			((CCharacterAttrShowConf)(this)).Alimit = (((ByteBuf)(_buf)).ReadFP64());
			((CCharacterAttrShowConf)(this)).APluslimit = (((ByteBuf)(_buf)).ReadFP64());
			((CCharacterAttrShowConf)(this)).Slimit = (((ByteBuf)(_buf)).ReadFP64());
			((CCharacterAttrShowConf)(this)).SPluslimit = (((ByteBuf)(_buf)).ReadFP64());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CCharacterAttrShowConf)(this)).Idx = (((ByteBuf)(_buf)).ReadInt());
			((CCharacterAttrShowConf)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
			((CCharacterAttrShowConf)(this)).Numeric = (cfg.numeric.ENumericId)(((ByteBuf)(_buf)).ReadInt());
			((CCharacterAttrShowConf)(this)).BPercent = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((CCharacterAttrShowConf)(this)).ShowType = (cfg.Board.EAttrShowType)(((ByteBuf)(_buf)).ReadInt());
			((CCharacterAttrShowConf)(this)).DPluslimit = (((ByteBuf)(_buf)).ReadFP64());
			((CCharacterAttrShowConf)(this)).Climit = (((ByteBuf)(_buf)).ReadFP64());
			((CCharacterAttrShowConf)(this)).CPluslimit = (((ByteBuf)(_buf)).ReadFP64());
			((CCharacterAttrShowConf)(this)).Blimit = (((ByteBuf)(_buf)).ReadFP64());
			((CCharacterAttrShowConf)(this)).BPluslimit = (((ByteBuf)(_buf)).ReadFP64());
			((CCharacterAttrShowConf)(this)).Alimit = (((ByteBuf)(_buf)).ReadFP64());
			((CCharacterAttrShowConf)(this)).APluslimit = (((ByteBuf)(_buf)).ReadFP64());
			((CCharacterAttrShowConf)(this)).Slimit = (((ByteBuf)(_buf)).ReadFP64());
			((CCharacterAttrShowConf)(this)).SPluslimit = (((ByteBuf)(_buf)).ReadFP64());
		}

		public static CCharacterAttrShowConf DeserializeCCharacterAttrShowConf(ByteBuf _buf)
		{
			return new CCharacterAttrShowConf(_buf);
		}

		public override int GetTypeId()
		{
			return 1088422464;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[29];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ Idx:";
			array[1] = ((CCharacterAttrShowConf)(this)).Idx.ToString();
			array[2] = ",Name:";
			array[3] = ((CCharacterAttrShowConf)(this)).Name;
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",Numeric:";
			array[5] = ((CCharacterAttrShowConf)(this)).Numeric.ToString();
			array[6] = ",BPercent:";
			array[7] = ((CCharacterAttrShowConf)(this)).BPercent.ToString();
			array[8] = ",ShowType:";
			array[9] = ((CCharacterAttrShowConf)(this)).ShowType.ToString();
			array[10] = ",DPluslimit:";
			array[ExprUtility.Multiply((-1698596379), (-1555418321))] = ((CCharacterAttrShowConf)(this)).DPluslimit.ToString();
			array[12] = ",Climit:";
			array[13] = ((CCharacterAttrShowConf)(this)).Climit.ToString();
			array[14] = ",CPluslimit:";
			array[0x7FE0CA88 ^ 2145438343] = ((CCharacterAttrShowConf)(this)).CPluslimit.ToString();
			array[16] = ",Blimit:";
			array[17] = ((CCharacterAttrShowConf)(this)).Blimit.ToString();
			array[18] = ",BPluslimit:";
			array[19] = ((CCharacterAttrShowConf)(this)).BPluslimit.ToString();
			array[20] = ",Alimit:";
			array[ExprUtility.Add((-225272162), (225272183))] = ((CCharacterAttrShowConf)(this)).Alimit.ToString();
			array[22] = ",APluslimit:";
			array[23] = ((CCharacterAttrShowConf)(this)).APluslimit.ToString();
			array[24] = ",Slimit:";
			array[25] = ((CCharacterAttrShowConf)(this)).Slimit.ToString();
			array[26] = ",SPluslimit:";
			array[0x663CB294 ^ 1715253903] = ((CCharacterAttrShowConf)(this)).SPluslimit.ToString();
			array[28] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((CCharacterAttrShowConf)(this)).Name.ToString();
		}
	}
}
