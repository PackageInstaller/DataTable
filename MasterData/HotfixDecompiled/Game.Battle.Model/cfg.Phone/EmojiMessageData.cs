namespace cfg.Phone
{
	[Serializable]
	[Name("表情包类型", 0)]
	public sealed class EmojiMessageData : MessageDataBase
	{
		[fsSerializeAs("EmojiID")]
		[LubanName("EmojiID")]
		private int __EmojiID;

		public const int __ID__ = 432064747;

		public int EmojiID
		{
			get
			{
				return __EmojiID;
			}
			set
			{
				__EmojiID = value;
			}
		}

		public EmojiMessageData(ByteBuf _buf)
			: base(_buf)
		{
			((EmojiMessageData)(this)).EmojiID = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((EmojiMessageData)(this)).EmojiID = (((ByteBuf)(_buf)).ReadInt());
		}

		public static EmojiMessageData DeserializeEmojiMessageData(ByteBuf _buf)
		{
			return new EmojiMessageData(_buf);
		}

		public override int GetTypeId()
		{
			return 432064747;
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
			return "{ EmojiID:" + ((EmojiMessageData)(this)).EmojiID + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
