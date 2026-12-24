namespace cfg.Phone
{
	[Serializable]
	[Name("系统消息", 0)]
	public sealed class SystemMessageData : MessageDataBase
	{
		[fsSerializeAs("SystemMessageID")]
		[LubanName("SystemMessageID")]
		private int __SystemMessageID;

		public const int __ID__ = 1424036322;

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

		public SystemMessageData(ByteBuf _buf)
			: base(_buf)
		{
			((SystemMessageData)(this)).SystemMessageID = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((SystemMessageData)(this)).SystemMessageID = (((ByteBuf)(_buf)).ReadInt());
		}

		public static SystemMessageData DeserializeSystemMessageData(ByteBuf _buf)
		{
			return new SystemMessageData(_buf);
		}

		public override int GetTypeId()
		{
			return 1424036322;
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
			return "{ SystemMessageID:" + ((SystemMessageData)(this)).SystemMessageID + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
