namespace cfg.banner
{
	public class TbBannerCONST : TableBase<CBannerCONST>
	{
		private readonly CBannerCONST _data;

		public override string NameSpace => "banner";

		public int MaxShowCount => ((cfg.banner.CBannerCONST)(_data)).MaxShowCount;

		public TbBannerCONST(ByteBuf _buf)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					throw new Bright.Serialization.SerializationException("table mode=one, but size != 1");
				default:
					base..ctor();
					num = ((((ByteBuf)(_buf)).ReadSize() == (1)) ? 1 : 0);
					break;
				case 1:
					_data = cfg.banner.CBannerCONST.DeserializeCBannerCONST((ByteBuf)(_buf));
					return;
				}
			}
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.banner.CBannerCONST)(_data)).Resolve((Dictionary<string, object>)(_tables));
		}

		public void TranslateText(Func<string, string, string> translator)
		{
			((cfg.banner.CBannerCONST)(_data)).TranslateText((Func<string, string, string>)(translator));
		}
	}
}
