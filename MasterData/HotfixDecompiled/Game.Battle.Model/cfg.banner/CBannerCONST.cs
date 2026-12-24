namespace cfg.banner
{
	[Serializable]
	[Name("", 0)]
	public sealed class CBannerCONST : BeanBase
	{
		[fsSerializeAs("max_show_count")]
		[LubanName("max_show_count")]
		private int __max_show_count;

		public const int __ID__ = -1548812586;

		public int MaxShowCount
		{
			get
			{
				return __max_show_count;
			}
			set
			{
				__max_show_count = value;
			}
		}

		public CBannerCONST(ByteBuf _buf)
		{
			((cfg.banner.CBannerCONST)(this)).MaxShowCount = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.banner.CBannerCONST)(this)).MaxShowCount = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CBannerCONST DeserializeCBannerCONST(ByteBuf _buf)
		{
			return new CBannerCONST(_buf);
		}

		public override int GetTypeId()
		{
			return -1548812586;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			return "{ MaxShowCount:" + ((cfg.banner.CBannerCONST)(this)).MaxShowCount + ",}";
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
