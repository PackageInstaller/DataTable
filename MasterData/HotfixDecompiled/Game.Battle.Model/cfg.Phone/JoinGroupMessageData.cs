namespace cfg.Phone
{
	[Serializable]
	[Name("加入群聊消息", 0)]
	public sealed class JoinGroupMessageData : MessageDataBase
	{
		[fsSerializeAs("SystemMessageID")]
		[LubanName("SystemMessageID")]
		private int __SystemMessageID;

		[fsSerializeAs("JoinMessageID")]
		[LubanName("JoinMessageID")]
		private int __JoinMessageID;

		public const int __ID__ = 1065783900;

		public int SystemMessageID
		{
			get
			{
				return __SystemMessageID;
			}
			set
			{
				__SystemMessageID = value;
			}
		}

		public int JoinMessageID
		{
			get
			{
				return __JoinMessageID;
			}
			set
			{
				__JoinMessageID = value;
			}
		}

		public JoinGroupMessageData(ByteBuf _buf)
			: base(_buf)
		{
			((JoinGroupMessageData)(this)).SystemMessageID = (((ByteBuf)(_buf)).ReadInt());
			((JoinGroupMessageData)(this)).JoinMessageID = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((JoinGroupMessageData)(this)).SystemMessageID = (((ByteBuf)(_buf)).ReadInt());
			((JoinGroupMessageData)(this)).JoinMessageID = (((ByteBuf)(_buf)).ReadInt());
		}

		public static JoinGroupMessageData DeserializeJoinGroupMessageData(ByteBuf _buf)
		{
			return new JoinGroupMessageData(_buf);
		}

		public override int GetTypeId()
		{
			return 1065783900;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((MessageDataBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((MessageDataBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[5];
			array[0] = "{ SystemMessageID:";
			array[1] = ((JoinGroupMessageData)(this)).SystemMessageID.ToString();
			array[2] = ",JoinMessageID:";
			array[3] = ((JoinGroupMessageData)(this)).JoinMessageID.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
