namespace cfg.Cultivation
{
	[Serializable]
	[Name("", 0)]
	public sealed class SignBoardCharacterInfo : BeanBase
	{
		[fsSerializeAs("ActionStage")]
		[LubanName("ActionStage")]
		private EActionStage __ActionStage;

		[fsSerializeAs("SignBoardChracterId")]
		[LubanName("SignBoardChracterId")]
		private int __SignBoardChracterId;

		public const int __ID__ = 657695182;

		public EActionStage ActionStage
		{
			get
			{
				return __ActionStage;
			}
			set
			{
				__ActionStage = value;
			}
		}

		public int SignBoardChracterId
		{
			get
			{
				return __SignBoardChracterId;
			}
			set
			{
				__SignBoardChracterId = value;
			}
		}

		public SignBoardCharacterInfo(ByteBuf _buf)
		{
			((SignBoardCharacterInfo)(this)).ActionStage = (cfg.Cultivation.EActionStage)(((ByteBuf)(_buf)).ReadInt());
			((SignBoardCharacterInfo)(this)).SignBoardChracterId = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((SignBoardCharacterInfo)(this)).ActionStage = (cfg.Cultivation.EActionStage)(((ByteBuf)(_buf)).ReadInt());
			((SignBoardCharacterInfo)(this)).SignBoardChracterId = (((ByteBuf)(_buf)).ReadInt());
		}

		public static SignBoardCharacterInfo DeserializeSignBoardCharacterInfo(ByteBuf _buf)
		{
			return new SignBoardCharacterInfo(_buf);
		}

		public override int GetTypeId()
		{
			return 657695182;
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
			array[0] = "{ ActionStage:";
			array[1] = ((SignBoardCharacterInfo)(this)).ActionStage.ToString();
			array[2] = ",SignBoardChracterId:";
			array[3] = ((SignBoardCharacterInfo)(this)).SignBoardChracterId.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
