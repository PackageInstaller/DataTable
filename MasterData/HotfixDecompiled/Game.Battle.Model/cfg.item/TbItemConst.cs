namespace cfg.item
{
	public class TbItemConst : TableBase<CItemConst>
	{
		private readonly CItemConst _data;

		public override string NameSpace => "item";

		public int DefaultStar => ((CItemConst)(_data)).DefaultStar;

		public TbItemConst(ByteBuf _buf)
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
					_data = CItemConst.DeserializeCItemConst((ByteBuf)(_buf));
					return;
				}
			}
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			((CItemConst)(_data)).Resolve((Dictionary<string, object>)(_tables));
		}

		public void TranslateText(Func<string, string, string> translator)
		{
			((CItemConst)(_data)).TranslateText((Func<string, string, string>)(translator));
		}
	}
}
