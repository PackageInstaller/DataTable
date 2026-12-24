namespace cfg.Assist
{
	[Serializable]
	public sealed class CAssistUpgrad : BeanBase
	{
		[fsSerializeAs("Level")]
		[LubanName("Level")]
		private int __Level;

		[fsSerializeAs("Exp")]
		[LubanName("Exp")]
		private int __Exp;

		public const int __ID__ = 1119165552;

		public int Level
		{
			get
			{
				return __Level;
			}
			set
			{
				__Level = value;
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

		public CAssistUpgrad(ByteBuf _buf)
		{
			((cfg.Assist.CAssistUpgrad)(this)).Level = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Assist.CAssistUpgrad)(this)).Exp = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.Assist.CAssistUpgrad)(this)).Level = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Assist.CAssistUpgrad)(this)).Exp = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CAssistUpgrad DeserializeCAssistUpgrad(ByteBuf _buf)
		{
			return new CAssistUpgrad(_buf);
		}

		public override int GetTypeId()
		{
			return 1119165552;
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
			array[0] = "{ Level:";
			array[1] = ((cfg.Assist.CAssistUpgrad)(this)).Level.ToString();
			array[2] = ",Exp:";
			array[3] = ((cfg.Assist.CAssistUpgrad)(this)).Exp.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
