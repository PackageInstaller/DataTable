namespace cfg.talks
{
	[Serializable]
	[Name("", 0)]
	public sealed class CBuffTalk : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private int __id;

		[fsSerializeAs("talk_id")]
		[LubanName("talk_id")]
		private int __talk_id;

		public const int __ID__ = 1642991899;

		public int Id
		{
			get
			{
				return __id;
			}
			set
			{
				__id = value;
			}
		}

		public Buff Id_Ref { get; private set; }

		public int TalkId
		{
			get
			{
				return __talk_id;
			}
			set
			{
				__talk_id = value;
			}
		}

		public CBuffTalk(ByteBuf _buf)
		{
			((CBuffTalk)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
			((CBuffTalk)(this)).TalkId = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CBuffTalk)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
			((CBuffTalk)(this)).TalkId = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CBuffTalk DeserializeCBuffTalk(ByteBuf _buf)
		{
			return new CBuffTalk(_buf);
		}

		public override int GetTypeId()
		{
			return 0x7AFA7594 ^ 454321295;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			((CBuffTalk)(this)).Id_Ref = (Buff)(((TbBuff)(_tables["buff.TbBuff"] as TbBuff)).GetOrDefault((((CBuffTalk)(this)).Id)));
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[5];
			array[0] = "{ Id:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((CBuffTalk)(this)).Id.ToString();
			array[2] = ",TalkId:";
			array[3] = ((CBuffTalk)(this)).TalkId.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
