namespace cfg.Phone
{
	[Serializable]
	[Name("文本类型", 0)]
	public sealed class TextMessageData : MessageDataBase
	{
		[fsSerializeAs("Content")]
		[LubanName("Content")]
		private string __Content;

		public const int __ID__ = 437707812;

		public string Content
		{
			get
			{
				return __Content;
			}
			set
			{
				__Content = value;
			}
		}

		public TextMessageData(ByteBuf _buf)
			: base(_buf)
		{
			((TextMessageData)(this)).Content = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((TextMessageData)(this)).Content = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static TextMessageData DeserializeTextMessageData(ByteBuf _buf)
		{
			return new TextMessageData(_buf);
		}

		public override int GetTypeId()
		{
			return 437707812;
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
			return "{ Content:" + ((TextMessageData)(this)).Content + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
