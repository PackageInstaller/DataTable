namespace cfg.item
{
	[Serializable]
	[Name("", 0)]
	public sealed class CItemConst : BeanBase
	{
		[fsSerializeAs("default_star")]
		[LubanName("default_star")]
		private int __default_star;

		public const int __ID__ = 979993800;

		public int DefaultStar
		{
			get
			{
				return __default_star;
			}
			set
			{
				__default_star = value;
			}
		}

		public CItemConst(ByteBuf _buf)
		{
			((CItemConst)(this)).DefaultStar = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CItemConst)(this)).DefaultStar = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CItemConst DeserializeCItemConst(ByteBuf _buf)
		{
			return new CItemConst(_buf);
		}

		public override int GetTypeId()
		{
			return 979993800;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			return "{ DefaultStar:" + ((CItemConst)(this)).DefaultStar + ",}";
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
