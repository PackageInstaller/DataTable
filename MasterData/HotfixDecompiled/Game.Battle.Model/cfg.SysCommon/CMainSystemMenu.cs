namespace cfg.SysCommon
{
	[Serializable]
	[Name("", 0)]
	public sealed class CMainSystemMenu : BeanBase
	{
		[fsSerializeAs("Type")]
		[LubanName("Type")]
		private ESystemType __Type;

		[fsSerializeAs("Sequence")]
		[LubanName("Sequence")]
		private int __Sequence;

		public const int __ID__ = 686918388;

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

		public CMainSystemMenu(ByteBuf _buf)
		{
			((CMainSystemMenu)(this)).Type = (cfg.SysCommon.ESystemType)(((ByteBuf)(_buf)).ReadInt());
			((CMainSystemMenu)(this)).Sequence = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CMainSystemMenu)(this)).Type = (cfg.SysCommon.ESystemType)(((ByteBuf)(_buf)).ReadInt());
			((CMainSystemMenu)(this)).Sequence = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CMainSystemMenu DeserializeCMainSystemMenu(ByteBuf _buf)
		{
			return new CMainSystemMenu(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Add((-1301689897), (1988608285));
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
			array[0] = "{ Type:";
			array[1] = ((CMainSystemMenu)(this)).Type.ToString();
			array[2] = ",Sequence:";
			array[3] = ((CMainSystemMenu)(this)).Sequence.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
