namespace cfg.talks
{
	[Serializable]
	[Name("", 0)]
	public sealed class CBehaviourTalk : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private EBehaviourType __id;

		[fsSerializeAs("talk_id")]
		[LubanName("talk_id")]
		private int __talk_id;

		public const int __ID__ = 1658367757;

		public EBehaviourType Id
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

		public CBehaviourTalk(ByteBuf _buf)
		{
			((CBehaviourTalk)(this)).Id = (EBehaviourType)(((ByteBuf)(_buf)).ReadInt());
			((CBehaviourTalk)(this)).TalkId = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CBehaviourTalk)(this)).Id = (EBehaviourType)(((ByteBuf)(_buf)).ReadInt());
			((CBehaviourTalk)(this)).TalkId = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CBehaviourTalk DeserializeCBehaviourTalk(ByteBuf _buf)
		{
			return new CBehaviourTalk(_buf);
		}

		public override int GetTypeId()
		{
			return 23148886 ^ 0x63B9965B;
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
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ Id:";
			array[1] = ((CBehaviourTalk)(this)).Id.ToString();
			array[2] = ",TalkId:";
			array[3] = ((CBehaviourTalk)(this)).TalkId.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
