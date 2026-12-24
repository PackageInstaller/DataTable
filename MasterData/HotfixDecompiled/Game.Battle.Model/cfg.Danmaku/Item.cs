namespace cfg.Danmaku
{
	[Serializable]
	public sealed class Item : BeanBase
	{
		[fsSerializeAs("Type")]
		[LubanName("Type")]
		private EType __Type;

		[fsSerializeAs("Time")]
		[LubanName("Time")]
		private int __Time;

		[fsSerializeAs("Text")]
		[LubanName("Text")]
		private string __Text;

		public const int __ID__ = -781683502;

		public EType Type
		{
			get
			{
				return __Type;
			}
			set
			{
				__Type = value;
			}
		}

		public int Time
		{
			get
			{
				return __Time;
			}
			set
			{
				__Time = value;
			}
		}

		public string Text
		{
			get
			{
				return __Text;
			}
			set
			{
				__Text = value;
			}
		}

		public Item(ByteBuf _buf)
		{
			((cfg.Danmaku.Item)(this)).Type = (EType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.Danmaku.Item)(this)).Time = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Danmaku.Item)(this)).Text = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.Danmaku.Item)(this)).Type = (EType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.Danmaku.Item)(this)).Time = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Danmaku.Item)(this)).Text = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static Item DeserializeItem(ByteBuf _buf)
		{
			return new Item(_buf);
		}

		public override int GetTypeId()
		{
			return -781683502;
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
			array[0] = "{ Type:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.Danmaku.Item)(this)).Type.ToString();
			array[2] = ",Time:";
			array[3] = ((cfg.Danmaku.Item)(this)).Time.ToString();
			array[4] = ",Text:";
			array[5] = ((cfg.Danmaku.Item)(this)).Text;
			array[6] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
