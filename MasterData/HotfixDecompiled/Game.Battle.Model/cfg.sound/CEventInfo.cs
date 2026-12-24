namespace cfg.sound
{
	[Serializable]
	[Name("", 0)]
	public sealed class CEventInfo : BeanBase
	{
		[fsSerializeAs("event")]
		[LubanName("event")]
		private string __event;

		[fsSerializeAs("replace")]
		[LubanName("replace")]
		private string __replace;

		[fsSerializeAs("bank")]
		[LubanName("bank")]
		private string __bank;

		[fsSerializeAs("id")]
		[LubanName("id")]
		private int __id;

		public const int __ID__ = 743804836;

		public string Event
		{
			get
			{
				return __event;
			}
			set
			{
				__event = value;
			}
		}

		public string Replace
		{
			get
			{
				return __replace;
			}
			set
			{
				__replace = value;
			}
		}

		public string Bank
		{
			get
			{
				return __bank;
			}
			set
			{
				__bank = value;
			}
		}

		public int Id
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

		public CEventInfo(ByteBuf _buf)
		{
			((CEventInfo)(this)).Event = (string)(((ByteBuf)(_buf)).ReadString());
			((CEventInfo)(this)).Replace = (string)(((ByteBuf)(_buf)).ReadString());
			((CEventInfo)(this)).Bank = (string)(((ByteBuf)(_buf)).ReadString());
			((CEventInfo)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CEventInfo)(this)).Event = (string)(((ByteBuf)(_buf)).ReadString());
			((CEventInfo)(this)).Replace = (string)(((ByteBuf)(_buf)).ReadString());
			((CEventInfo)(this)).Bank = (string)(((ByteBuf)(_buf)).ReadString());
			((CEventInfo)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CEventInfo DeserializeCEventInfo(ByteBuf _buf)
		{
			return new CEventInfo(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Multiply((-1355304473), (2066777788));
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
			array[0] = "{ Event:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((CEventInfo)(this)).Event;
			array[2] = ",Replace:";
			array[3] = ((CEventInfo)(this)).Replace;
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",Bank:";
			array[5] = ((CEventInfo)(this)).Bank;
			array[6] = ",Id:";
			array[7] = ((CEventInfo)(this)).Id.ToString();
			array[8] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
