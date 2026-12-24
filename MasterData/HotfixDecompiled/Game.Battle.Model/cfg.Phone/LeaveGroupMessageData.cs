namespace cfg.Phone
{
	[Serializable]
	[Name("退出群聊消息", 0)]
	public sealed class LeaveGroupMessageData : MessageDataBase
	{
		[fsSerializeAs("SystemMessageID")]
		[LubanName("SystemMessageID")]
		private int __SystemMessageID;

		public const int __ID__ = 1110401129;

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

		public LeaveGroupMessageData(ByteBuf _buf)
			: base(_buf)
		{
			((LeaveGroupMessageData)(this)).SystemMessageID = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((LeaveGroupMessageData)(this)).SystemMessageID = (((ByteBuf)(_buf)).ReadInt());
		}

		public static LeaveGroupMessageData DeserializeLeaveGroupMessageData(ByteBuf _buf)
		{
			return new LeaveGroupMessageData(_buf);
		}

		public override int GetTypeId()
		{
			return 1110401129;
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
			return "{ SystemMessageID:" + ((LeaveGroupMessageData)(this)).SystemMessageID + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
