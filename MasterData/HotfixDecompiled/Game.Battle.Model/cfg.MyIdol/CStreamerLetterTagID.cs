namespace cfg.MyIdol
{
	[Serializable]
	[Name("主播应援信标签ID", 0)]
	public sealed class CStreamerLetterTagID : BeanBase
	{
		[fsSerializeAs("ID")]
		[LubanName("ID")]
		private int __ID;

		[fsSerializeAs("Desc")]
		[LubanName("Desc")]
		private string __Desc;

		[fsSerializeAs("LetterTextID")]
		[LubanName("LetterTextID")]
		private int __LetterTextID;

		public const int __ID__ = -214113911;

		public int ID
		{
			get
			{
				return __ID;
			}
			set
			{
				__ID = value;
			}
		}

		public string Desc
		{
			get
			{
				return __Desc;
			}
			set
			{
				__Desc = value;
			}
		}

		public int LetterTextID
		{
			get
			{
				return __LetterTextID;
			}
			set
			{
				__LetterTextID = value;
			}
		}

		public Text LetterTextID_Ref { get; private set; }

		public CStreamerLetterTagID(ByteBuf _buf)
		{
			((cfg.MyIdol.CStreamerLetterTagID)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.MyIdol.CStreamerLetterTagID)(this)).Desc = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.MyIdol.CStreamerLetterTagID)(this)).LetterTextID = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.MyIdol.CStreamerLetterTagID)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.MyIdol.CStreamerLetterTagID)(this)).Desc = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.MyIdol.CStreamerLetterTagID)(this)).LetterTextID = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CStreamerLetterTagID DeserializeCStreamerLetterTagID(ByteBuf _buf)
		{
			return new CStreamerLetterTagID(_buf);
		}

		public override int GetTypeId()
		{
			return -214113911;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.MyIdol.CStreamerLetterTagID)(this)).LetterTextID_Ref = (Text)(((TbText)(_tables["common.TbText"] as TbText)).GetOrDefault((((cfg.MyIdol.CStreamerLetterTagID)(this)).LetterTextID)));
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[7];
			array[0] = "{ ID:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.MyIdol.CStreamerLetterTagID)(this)).ID.ToString();
			array[2] = ",Desc:";
			array[3] = ((cfg.MyIdol.CStreamerLetterTagID)(this)).Desc;
			array[4] = ",LetterTextID:";
			array[5] = ((cfg.MyIdol.CStreamerLetterTagID)(this)).LetterTextID.ToString();
			array[6] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((cfg.MyIdol.CStreamerLetterTagID)(this)).Desc.ToString();
		}
	}
}
