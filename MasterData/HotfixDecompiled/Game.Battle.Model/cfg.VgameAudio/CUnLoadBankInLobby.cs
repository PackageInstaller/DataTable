namespace cfg.VgameAudio
{
	[Serializable]
	[Name("", 0)]
	public sealed class CUnLoadBankInLobby : BeanBase
	{
		[fsSerializeAs("Id")]
		[LubanName("Id")]
		private int __Id;

		[fsSerializeAs("bankName")]
		[LubanName("bankName")]
		private string __bankName;

		public const int __ID__ = 2059064243;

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

		public CUnLoadBankInLobby(ByteBuf _buf)
		{
			((CUnLoadBankInLobby)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
			((CUnLoadBankInLobby)(this)).BankName = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CUnLoadBankInLobby)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
			((CUnLoadBankInLobby)(this)).BankName = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static CUnLoadBankInLobby DeserializeCUnLoadBankInLobby(ByteBuf _buf)
		{
			return new CUnLoadBankInLobby(_buf);
		}

		public override int GetTypeId()
		{
			return 0x89F63CC ^ 1915072639;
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
			array[1] = ((CUnLoadBankInLobby)(this)).Id.ToString();
			array[2] = ",BankName:";
			array[3] = ((CUnLoadBankInLobby)(this)).BankName;
			array[4] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((CUnLoadBankInLobby)(this)).BankName.ToString();
		}
	}
}
