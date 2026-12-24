namespace cfg.numeric
{
	[Serializable]
	[Name("", 0)]
	public sealed class Numeric : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private ENumericId __id;

		[fsSerializeAs("name")]
		[LubanName("name")]
		private string __name;

		[fsSerializeAs("type")]
		[LubanName("type")]
		private ENumericType __type;

		[fsSerializeAs("owner")]
		[LubanName("owner")]
		private ENumericOwner __owner;

		[fsSerializeAs("default")]
		[LubanName("default")]
		private FP __default;

		[fsSerializeAs("min")]
		[LubanName("min")]
		private FP __min;

		[fsSerializeAs("max")]
		[LubanName("max")]
		private FP __max;

		[fsSerializeAs("showType")]
		[LubanName("showType")]
		private ENumericShowType __showType;

		[fsSerializeAs("valueType")]
		[LubanName("valueType")]
		private ENumericValueType __valueType;

		public const int __ID__ = -630882036;

		public ENumericId Id
		{
			get
			{
				return __id;
			}
			set
			{
				__id = value;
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

		public ENumericType Type
		{
			get
			{
				return __type;
			}
			set
			{
				__type = value;
			}
		}

		public ENumericOwner Owner
		{
			get
			{
				return __owner;
			}
			set
			{
				__owner = value;
			}
		}

		public FP Default
		{
			get
			{
				return __default;
			}
			set
			{
				__default = value;
			}
		}

		public FP Min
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

		public FP Max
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

		public ENumericShowType ShowType
		{
			get
			{
				return __showType;
			}
			set
			{
				__showType = value;
			}
		}

		public ENumericValueType ValueType
		{
			get
			{
				return __valueType;
			}
			set
			{
				__valueType = value;
			}
		}

		public Numeric(ByteBuf _buf)
		{
			((cfg.numeric.Numeric)(this)).Id = (cfg.numeric.ENumericId)(((ByteBuf)(_buf)).ReadInt());
			((cfg.numeric.Numeric)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.numeric.Numeric)(this)).Type = (cfg.numeric.ENumericType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.numeric.Numeric)(this)).Owner = (cfg.numeric.ENumericOwner)(((ByteBuf)(_buf)).ReadInt());
			((cfg.numeric.Numeric)(this)).Default = (((ByteBuf)(_buf)).ReadFP64());
			((cfg.numeric.Numeric)(this)).Min = (((ByteBuf)(_buf)).ReadFP64());
			((cfg.numeric.Numeric)(this)).Max = (((ByteBuf)(_buf)).ReadFP64());
			((cfg.numeric.Numeric)(this)).ShowType = (cfg.numeric.ENumericShowType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.numeric.Numeric)(this)).ValueType = (cfg.numeric.ENumericValueType)(((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.numeric.Numeric)(this)).Id = (cfg.numeric.ENumericId)(((ByteBuf)(_buf)).ReadInt());
			((cfg.numeric.Numeric)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.numeric.Numeric)(this)).Type = (cfg.numeric.ENumericType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.numeric.Numeric)(this)).Owner = (cfg.numeric.ENumericOwner)(((ByteBuf)(_buf)).ReadInt());
			((cfg.numeric.Numeric)(this)).Default = (((ByteBuf)(_buf)).ReadFP64());
			((cfg.numeric.Numeric)(this)).Min = (((ByteBuf)(_buf)).ReadFP64());
			((cfg.numeric.Numeric)(this)).Max = (((ByteBuf)(_buf)).ReadFP64());
			((cfg.numeric.Numeric)(this)).ShowType = (cfg.numeric.ENumericShowType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.numeric.Numeric)(this)).ValueType = (cfg.numeric.ENumericValueType)(((ByteBuf)(_buf)).ReadInt());
		}

		public static Numeric DeserializeNumeric(ByteBuf _buf)
		{
			return new Numeric(_buf);
		}

		public override int GetTypeId()
		{
			return -516950129 ^ 0x3B4A7683;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[ExprUtility.Add((-603827156), (603827175))];
			array[0] = "{ Id:";
			array[1] = ((cfg.numeric.Numeric)(this)).Id.ToString();
			array[2] = ",Name:";
			array[3] = ((cfg.numeric.Numeric)(this)).Name;
			array[4] = ",Type:";
			array[5] = ((cfg.numeric.Numeric)(this)).Type.ToString();
			array[6] = ",Owner:";
			array[7] = ((cfg.numeric.Numeric)(this)).Owner.ToString();
			array[8] = ",Default:";
			array[9] = ((cfg.numeric.Numeric)(this)).Default.ToString();
			array[10] = ",Min:";
			array[11] = ((cfg.numeric.Numeric)(this)).Min.ToString();
			array[12] = ",Max:";
			array[13] = ((cfg.numeric.Numeric)(this)).Max.ToString();
			array[14] = ",ShowType:";
			array[0x7FE0CA88 ^ 2145438343] = ((cfg.numeric.Numeric)(this)).ShowType.ToString();
			array[16] = ",ValueType:";
			array[17] = ((cfg.numeric.Numeric)(this)).ValueType.ToString();
			array[18] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((cfg.numeric.Numeric)(this)).Name.ToString();
		}
	}
}
