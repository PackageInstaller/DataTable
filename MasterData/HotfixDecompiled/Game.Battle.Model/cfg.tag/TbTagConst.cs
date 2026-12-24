namespace cfg.tag
{
	public class TbTagConst : TableBase<CTagConst>
	{
		private readonly CTagConst _data;

		public override string NameSpace => "tag";

		public IntMinMax PctTagRange => ((CTagConst)(_data)).PctTagRange;

		public IntMinMax InterestTagRange => ((CTagConst)(_data)).InterestTagRange;

		public TbTagConst(ByteBuf _buf)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					throw new Bright.Serialization.SerializationException("table mode=one, but size != 1");
				default:
					base..ctor();
					num = ((((ByteBuf)(_buf)).ReadSize() != ExprUtility.Xor((-2097817526), (-2097817525))) ? 0 : 2);
					break;
				case 2:
					_data = CTagConst.DeserializeCTagConst((ByteBuf)(_buf));
					return;
				}
			}
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			((CTagConst)(_data)).Resolve((Dictionary<string, object>)(_tables));
		}

		public void TranslateText(Func<string, string, string> translator)
		{
			((CTagConst)(_data)).TranslateText((Func<string, string, string>)(translator));
		}
	}
}
