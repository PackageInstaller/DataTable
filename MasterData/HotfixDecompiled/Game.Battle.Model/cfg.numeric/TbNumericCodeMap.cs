namespace cfg.numeric
{
	public class TbNumericCodeMap : TableBase<CNumericCodeMap>
	{
		private readonly CNumericCodeMap _data;

		public override string NameSpace => "numeric";

		public ENumericId SwordPlayProb => ((cfg.numeric.CNumericCodeMap)(_data)).SwordPlayProb;

		public TbNumericCodeMap(ByteBuf _buf)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					base..ctor();
					num = ((((ByteBuf)(_buf)).ReadSize() == (1)) ? 2 : 0);
					break;
				case 0:
					throw new Bright.Serialization.SerializationException("table mode=one, but size != 1");
				case 2:
					_data = cfg.numeric.CNumericCodeMap.DeserializeCNumericCodeMap((ByteBuf)(_buf));
					return;
				}
			}
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.numeric.CNumericCodeMap)(_data)).Resolve((Dictionary<string, object>)(_tables));
		}

		public void TranslateText(Func<string, string, string> translator)
		{
			((cfg.numeric.CNumericCodeMap)(_data)).TranslateText((Func<string, string, string>)(translator));
		}
	}
}
