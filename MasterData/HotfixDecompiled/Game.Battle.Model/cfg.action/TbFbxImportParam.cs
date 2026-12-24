namespace cfg.action
{
	public class TbFbxImportParam : TableBase<CFbxImportParam>
	{
		private readonly CFbxImportParam _data;

		public override string NameSpace => "action";

		public List<string> ScaleNotDel => ((CFbxImportParam)(_data)).ScaleNotDel;

		public List<string> RotNotDel => ((CFbxImportParam)(_data)).RotNotDel;

		public TbFbxImportParam(ByteBuf _buf)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					throw new Bright.Serialization.SerializationException("table mode=one, but size != 1");
				default:
					base..ctor();
					num = ((((ByteBuf)(_buf)).ReadSize() != ExprUtility.Xor((-2097817526), (-2097817525))) ? 1 : 0);
					break;
				case 0:
					_data = CFbxImportParam.DeserializeCFbxImportParam((ByteBuf)(_buf));
					return;
				}
			}
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			((CFbxImportParam)(_data)).Resolve((Dictionary<string, object>)(_tables));
		}

		public void TranslateText(Func<string, string, string> translator)
		{
			((CFbxImportParam)(_data)).TranslateText((Func<string, string, string>)(translator));
		}
	}
}
