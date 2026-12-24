namespace cfg.Assist
{
	[Serializable]
	[Name("", 0)]
	public sealed class CAssistItemExp : BeanBase
	{
		[fsSerializeAs("ItemId")]
		[LubanName("ItemId")]
		private int __ItemId;

		[fsSerializeAs("Exp")]
		[LubanName("Exp")]
		private int __Exp;

		public const int __ID__ = -1613221405;

		public int ItemId
		{
			get
			{
				return __ItemId;
			}
			set
			{
				__ItemId = value;
			}
		}

		public int Exp
		{
			get
			{
				return __Exp;
			}
			set
			{
				__Exp = value;
			}
		}

		public CAssistItemExp(ByteBuf _buf)
		{
			((cfg.Assist.CAssistItemExp)(this)).ItemId = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Assist.CAssistItemExp)(this)).Exp = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.Assist.CAssistItemExp)(this)).ItemId = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Assist.CAssistItemExp)(this)).Exp = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CAssistItemExp DeserializeCAssistItemExp(ByteBuf _buf)
		{
			return new CAssistItemExp(_buf);
		}

		public override int GetTypeId()
		{
			return -1613221405;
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
			array[0] = "{ ItemId:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.Assist.CAssistItemExp)(this)).ItemId.ToString();
			array[2] = ",Exp:";
			array[3] = ((cfg.Assist.CAssistItemExp)(this)).Exp.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
