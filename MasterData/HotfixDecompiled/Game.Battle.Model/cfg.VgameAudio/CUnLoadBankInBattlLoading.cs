namespace cfg.VgameAudio
{
	[Serializable]
	[Name("", 0)]
	public sealed class CUnLoadBankInBattlLoading : BeanBase
	{
		[fsSerializeAs("Id")]
		[LubanName("Id")]
		private int __Id;

		[fsSerializeAs("bankName")]
		[LubanName("bankName")]
		private string __bankName;

		public const int __ID__ = 1943397554;

		public int Id
		{
			get
			{
				return __Id;
			}
			set
			{
				__Id = value;
			}
		}

		public string BankName
		{
			get
			{
				return __bankName;
			}
			set
			{
				__bankName = value;
			}
		}

		public CUnLoadBankInBattlLoading(ByteBuf _buf)
		{
			((CUnLoadBankInBattlLoading)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
			((CUnLoadBankInBattlLoading)(this)).BankName = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CUnLoadBankInBattlLoading)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
			((CUnLoadBankInBattlLoading)(this)).BankName = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static CUnLoadBankInBattlLoading DeserializeCUnLoadBankInBattlLoading(ByteBuf _buf)
		{
			return new CUnLoadBankInBattlLoading(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Multiply((2128168741), (-89930678));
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
			array[0] = "{ Id:";
			array[1] = ((CUnLoadBankInBattlLoading)(this)).Id.ToString();
			array[2] = ",BankName:";
			array[3] = ((CUnLoadBankInBattlLoading)(this)).BankName;
			array[4] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((CUnLoadBankInBattlLoading)(this)).BankName.ToString();
		}
	}
}
