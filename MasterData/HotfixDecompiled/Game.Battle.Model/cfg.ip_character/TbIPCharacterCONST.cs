namespace cfg.ip_character
{
	public class TbIPCharacterCONST : TableBase<CIPCharacterCONST>
	{
		private readonly CIPCharacterCONST _data;

		public override string NameSpace => "ip_character";

		public int DormStoryID => ((cfg.ip_character.CIPCharacterCONST)(_data)).DormStoryID;

		public int CycleWholeCount => ((cfg.ip_character.CIPCharacterCONST)(_data)).CycleWholeCount;

		public TbIPCharacterCONST(ByteBuf _buf)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					base..ctor();
					num = ((((ByteBuf)(_buf)).ReadSize() == ExprUtility.Xor((-2097817526), (-2097817525))) ? 0 : 1);
					break;
				case 1:
					throw new Bright.Serialization.SerializationException("table mode=one, but size != 1");
				case 0:
					_data = cfg.ip_character.CIPCharacterCONST.DeserializeCIPCharacterCONST((ByteBuf)(_buf));
					return;
				}
			}
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.ip_character.CIPCharacterCONST)(_data)).Resolve((Dictionary<string, object>)(_tables));
		}

		public void TranslateText(Func<string, string, string> translator)
		{
			((cfg.ip_character.CIPCharacterCONST)(_data)).TranslateText((Func<string, string, string>)(translator));
		}
	}
}
