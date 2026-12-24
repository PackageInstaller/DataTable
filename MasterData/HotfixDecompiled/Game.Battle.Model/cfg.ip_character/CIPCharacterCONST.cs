namespace cfg.ip_character
{
	[Serializable]
	[Name("", 0)]
	public sealed class CIPCharacterCONST : BeanBase
	{
		[fsSerializeAs("DormStoryID")]
		[LubanName("DormStoryID")]
		private int __DormStoryID;

		[fsSerializeAs("CycleWholeCount")]
		[LubanName("CycleWholeCount")]
		private int __CycleWholeCount;

		public const int __ID__ = 1867371111;

		public int DormStoryID
		{
			get
			{
				return __DormStoryID;
			}
			set
			{
				__DormStoryID = value;
			}
		}

		public int CycleWholeCount
		{
			get
			{
				return __CycleWholeCount;
			}
			set
			{
				__CycleWholeCount = value;
			}
		}

		public CIPCharacterCONST(ByteBuf _buf)
		{
			((cfg.ip_character.CIPCharacterCONST)(this)).DormStoryID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.ip_character.CIPCharacterCONST)(this)).CycleWholeCount = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.ip_character.CIPCharacterCONST)(this)).DormStoryID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.ip_character.CIPCharacterCONST)(this)).CycleWholeCount = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CIPCharacterCONST DeserializeCIPCharacterCONST(ByteBuf _buf)
		{
			return new CIPCharacterCONST(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Xor((-592949600), (-1276797753));
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[5];
			array[0] = "{ DormStoryID:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.ip_character.CIPCharacterCONST)(this)).DormStoryID.ToString();
			array[2] = ",CycleWholeCount:";
			array[3] = ((cfg.ip_character.CIPCharacterCONST)(this)).CycleWholeCount.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
