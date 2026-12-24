namespace cfg.item
{
	[Serializable]
	[Name("", 0)]
	public sealed class CItemTypeName : BeanBase
	{
		[fsSerializeAs("show_type")]
		[LubanName("show_type")]
		private EItemShowType __show_type;

		[fsSerializeAs("textid")]
		[LubanName("textid")]
		private int __textid;

		public const int __ID__ = 1993985376;

		public EItemShowType ShowType
		{
			get
			{
				return __show_type;
			}
			set
			{
				__show_type = value;
			}
		}

		public int Textid
		{
			get
			{
				return __textid;
			}
			set
			{
				__textid = value;
			}
		}

		public Text Textid_Ref { get; private set; }

		public CItemTypeName(ByteBuf _buf)
		{
			((CItemTypeName)(this)).ShowType = (cfg.item.EItemShowType)(((ByteBuf)(_buf)).ReadInt());
			((CItemTypeName)(this)).Textid = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CItemTypeName)(this)).ShowType = (cfg.item.EItemShowType)(((ByteBuf)(_buf)).ReadInt());
			((CItemTypeName)(this)).Textid = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CItemTypeName DeserializeCItemTypeName(ByteBuf _buf)
		{
			return new CItemTypeName(_buf);
		}

		public override int GetTypeId()
		{
			return 1993985376;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			((CItemTypeName)(this)).Textid_Ref = (Text)(((TbText)(_tables["common.TbText"] as TbText)).GetOrDefault((((CItemTypeName)(this)).Textid)));
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[5];
			array[0] = "{ ShowType:";
			array[1] = ((CItemTypeName)(this)).ShowType.ToString();
			array[2] = ",Textid:";
			array[3] = ((CItemTypeName)(this)).Textid.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
