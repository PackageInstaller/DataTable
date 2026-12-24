namespace cfg.SysCommon
{
	[Serializable]
	[Name("", 0)]
	public sealed class CNavigationMenu : BeanBase
	{
		[fsSerializeAs("Type")]
		[LubanName("Type")]
		private ESystemType __Type;

		[fsSerializeAs("Sequence")]
		[LubanName("Sequence")]
		private int __Sequence;

		public const int __ID__ = -389359168;

		public ESystemType Type
		{
			get
			{
				return __Type;
			}
			set
			{
				__Type = value;
			}
		}

		public int Sequence
		{
			get
			{
				return __Sequence;
			}
			set
			{
				__Sequence = value;
			}
		}

		public CNavigationMenu(ByteBuf _buf)
		{
			((cfg.SysCommon.CNavigationMenu)(this)).Type = (cfg.SysCommon.ESystemType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.SysCommon.CNavigationMenu)(this)).Sequence = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.SysCommon.CNavigationMenu)(this)).Type = (cfg.SysCommon.ESystemType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.SysCommon.CNavigationMenu)(this)).Sequence = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CNavigationMenu DeserializeCNavigationMenu(ByteBuf _buf)
		{
			return new CNavigationMenu(_buf);
		}

		public override int GetTypeId()
		{
			return -389359168;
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
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ Type:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.SysCommon.CNavigationMenu)(this)).Type.ToString();
			array[2] = ",Sequence:";
			array[3] = ((cfg.SysCommon.CNavigationMenu)(this)).Sequence.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
