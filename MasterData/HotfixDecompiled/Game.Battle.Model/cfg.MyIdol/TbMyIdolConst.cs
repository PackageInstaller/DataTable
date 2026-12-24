namespace cfg.MyIdol
{
	public class TbMyIdolConst : TableBase<CMyIdolConst>
	{
		private readonly CMyIdolConst _data;

		public override string NameSpace => "MyIdol";

		public int ExpPerLetter => ((cfg.MyIdol.CMyIdolConst)(_data)).ExpPerLetter;

		public int ExpPerLevel => ((cfg.MyIdol.CMyIdolConst)(_data)).ExpPerLevel;

		public int RedPointThreshold => ((cfg.MyIdol.CMyIdolConst)(_data)).RedPointThreshold;

		public int RedPointHourThreshold => ((cfg.MyIdol.CMyIdolConst)(_data)).RedPointHourThreshold;

		public List<int> OptLetterNum => ((cfg.MyIdol.CMyIdolConst)(_data)).OptLetterNum;

		public TbMyIdolConst(ByteBuf _buf)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					base..ctor();
					num = ((((ByteBuf)(_buf)).ReadSize() == ExprUtility.Xor((-2097817526), (-2097817525))) ? 1 : 0);
					break;
				case 0:
					throw new Bright.Serialization.SerializationException("table mode=one, but size != 1");
				case 1:
					_data = cfg.MyIdol.CMyIdolConst.DeserializeCMyIdolConst((ByteBuf)(_buf));
					return;
				}
			}
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.MyIdol.CMyIdolConst)(_data)).Resolve((Dictionary<string, object>)(_tables));
		}

		public void TranslateText(Func<string, string, string> translator)
		{
			((cfg.MyIdol.CMyIdolConst)(_data)).TranslateText((Func<string, string, string>)(translator));
		}
	}
}
