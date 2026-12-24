namespace cfg.ip_character
{
	[Serializable]
	[Name("详情演出附属演员", 0)]
	public sealed class CStageAttachment : BeanBase
	{
		[fsSerializeAs("CharacterID")]
		[LubanName("CharacterID")]
		private int __CharacterID;

		[fsSerializeAs("Controller")]
		[LubanName("Controller")]
		private string __Controller;

		public const int __ID__ = 947160635;

		public int CharacterID
		{
			get
			{
				return __CharacterID;
			}
			set
			{
				__CharacterID = value;
			}
		}

		public string Controller
		{
			get
			{
				return __Controller;
			}
			set
			{
				__Controller = value;
			}
		}

		public CStageAttachment(ByteBuf _buf)
		{
			((CStageAttachment)(this)).CharacterID = (((ByteBuf)(_buf)).ReadInt());
			((CStageAttachment)(this)).Controller = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CStageAttachment)(this)).CharacterID = (((ByteBuf)(_buf)).ReadInt());
			((CStageAttachment)(this)).Controller = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static CStageAttachment DeserializeCStageAttachment(ByteBuf _buf)
		{
			return new CStageAttachment(_buf);
		}

		public override int GetTypeId()
		{
			return 947160635;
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
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ CharacterID:";
			array[1] = ((CStageAttachment)(this)).CharacterID.ToString();
			array[2] = ",Controller:";
			array[3] = ((CStageAttachment)(this)).Controller;
			array[4] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
