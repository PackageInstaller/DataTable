namespace cfg.WwiseLogReport
{
	[Serializable]
	[Name("", 0)]
	public sealed class CWwiseBank : BeanBase
	{
		[fsSerializeAs("Bank")]
		[LubanName("Bank")]
		private string __Bank;

		public const int __ID__ = -1911279195;

		public string Bank
		{
			get
			{
				return __Bank;
			}
			set
			{
				__Bank = value;
			}
		}

		public CWwiseBank(ByteBuf _buf)
		{
			((CWwiseBank)(this)).Bank = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CWwiseBank)(this)).Bank = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static CWwiseBank DeserializeCWwiseBank(ByteBuf _buf)
		{
			return new CWwiseBank(_buf);
		}

		public override int GetTypeId()
		{
			return -1911279195;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			return "{ Bank:" + ((CWwiseBank)(this)).Bank + ",}";
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
