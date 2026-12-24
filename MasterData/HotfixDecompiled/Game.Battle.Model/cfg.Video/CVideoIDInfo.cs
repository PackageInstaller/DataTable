namespace cfg.Video
{
	[Serializable]
	[Name("", 0)]
	public sealed class CVideoIDInfo : BeanBase
	{
		[fsSerializeAs("url")]
		[LubanName("url")]
		private string __url;

		[fsSerializeAs("ID")]
		[LubanName("ID")]
		private int __ID;

		[fsSerializeAs("keytype")]
		[LubanName("keytype")]
		private int __keytype;

		public const int __ID__ = 188320532;

		public string Url
		{
			get
			{
				return __url;
			}
			set
			{
				__url = value;
			}
		}

		public int ID
		{
			get
			{
				return __ID;
			}
			set
			{
				__ID = value;
			}
		}

		public int Keytype
		{
			get
			{
				return __keytype;
			}
			set
			{
				__keytype = value;
			}
		}

		public CVideoIDInfo(ByteBuf _buf)
		{
			((CVideoIDInfo)(this)).Url = (string)(((ByteBuf)(_buf)).ReadString());
			((CVideoIDInfo)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((CVideoIDInfo)(this)).Keytype = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CVideoIDInfo)(this)).Url = (string)(((ByteBuf)(_buf)).ReadString());
			((CVideoIDInfo)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((CVideoIDInfo)(this)).Keytype = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CVideoIDInfo DeserializeCVideoIDInfo(ByteBuf _buf)
		{
			return new CVideoIDInfo(_buf);
		}

		public override int GetTypeId()
		{
			return 1255503095 ^ 0x41ECFFE3;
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
			array[0] = "{ Url:";
			array[1] = ((CVideoIDInfo)(this)).Url;
			array[2] = ",ID:";
			array[3] = ((CVideoIDInfo)(this)).ID.ToString();
			array[4] = ",Keytype:";
			array[5] = ((CVideoIDInfo)(this)).Keytype.ToString();
			array[6] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
