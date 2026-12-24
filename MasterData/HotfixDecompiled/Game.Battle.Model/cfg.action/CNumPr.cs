namespace cfg.action
{
	[Serializable]
	public sealed class CNumPr : BeanBase
	{
		[fsSerializeAs("DodgePr")]
		[LubanName("DodgePr")]
		private int __DodgePr;

		[fsSerializeAs("ChangeDefPr")]
		[LubanName("ChangeDefPr")]
		private int __ChangeDefPr;

		[fsSerializeAs("BlockPr")]
		[LubanName("BlockPr")]
		private int __BlockPr;

		public const int __ID__ = -407139235;

		public int DodgePr
		{
			get
			{
				return __DodgePr;
			}
			set
			{
				__DodgePr = value;
			}
		}

		public int ChangeDefPr
		{
			get
			{
				return __ChangeDefPr;
			}
			set
			{
				__ChangeDefPr = value;
			}
		}

		public int BlockPr
		{
			get
			{
				return __BlockPr;
			}
			set
			{
				__BlockPr = value;
			}
		}

		public CNumPr(ByteBuf _buf)
		{
			((CNumPr)(this)).DodgePr = (((ByteBuf)(_buf)).ReadInt());
			((CNumPr)(this)).ChangeDefPr = (((ByteBuf)(_buf)).ReadInt());
			((CNumPr)(this)).BlockPr = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CNumPr)(this)).DodgePr = (((ByteBuf)(_buf)).ReadInt());
			((CNumPr)(this)).ChangeDefPr = (((ByteBuf)(_buf)).ReadInt());
			((CNumPr)(this)).BlockPr = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CNumPr DeserializeCNumPr(ByteBuf _buf)
		{
			return new CNumPr(_buf);
		}

		public override int GetTypeId()
		{
			return -407139235;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[7];
			array[0] = "{ DodgePr:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((CNumPr)(this)).DodgePr.ToString();
			array[2] = ",ChangeDefPr:";
			array[3] = ((CNumPr)(this)).ChangeDefPr.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",BlockPr:";
			array[5] = ((CNumPr)(this)).BlockPr.ToString();
			array[6] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
