namespace cfg.func
{
	[Serializable]
	[Name("", 0)]
	public sealed class CFunc : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private EFuncId __id;

		[fsSerializeAs("name")]
		[LubanName("name")]
		private string __name;

		[fsSerializeAs("is_open")]
		[LubanName("is_open")]
		private bool __is_open;

		[fsSerializeAs("tips")]
		[LubanName("tips")]
		private string __tips;

		public const int __ID__ = -2103137795;

		public EFuncId Id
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

		public bool IsOpen
		{
			get
			{
				return __is_open;
			}
			set
			{
				__is_open = value;
			}
		}

		public string Tips
		{
			get
			{
				return __tips;
			}
			set
			{
				__tips = value;
			}
		}

		public CFunc(ByteBuf _buf)
		{
			((CFunc)(this)).Id = (EFuncId)(((ByteBuf)(_buf)).ReadInt());
			((CFunc)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
			((CFunc)(this)).IsOpen = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((CFunc)(this)).Tips = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CFunc)(this)).Id = (EFuncId)(((ByteBuf)(_buf)).ReadInt());
			((CFunc)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
			((CFunc)(this)).IsOpen = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((CFunc)(this)).Tips = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static CFunc DeserializeCFunc(ByteBuf _buf)
		{
			return new CFunc(_buf);
		}

		public override int GetTypeId()
		{
			return -2103137795;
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
			array[0] = "{ Id:";
			array[1] = ((CFunc)(this)).Id.ToString();
			array[2] = ",Name:";
			array[3] = ((CFunc)(this)).Name;
			array[4] = ",IsOpen:";
			array[5] = ((CFunc)(this)).IsOpen.ToString();
			array[6] = ",Tips:";
			array[7] = ((CFunc)(this)).Tips;
			array[8] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((CFunc)(this)).Name.ToString();
		}
	}
}
