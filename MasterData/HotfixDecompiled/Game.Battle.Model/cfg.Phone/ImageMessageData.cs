namespace cfg.Phone
{
	[Serializable]
	[Name("图片类型", 0)]
	public sealed class ImageMessageData : MessageDataBase
	{
		[fsSerializeAs("Image")]
		[LubanName("Image")]
		private string __Image;

		public const int __ID__ = 1536659638;

		public string Image
		{
			get
			{
				return __Image;
			}
			set
			{
				__Image = value;
			}
		}

		public ImageMessageData(ByteBuf _buf)
			: base(_buf)
		{
			((ImageMessageData)(this)).Image = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((ImageMessageData)(this)).Image = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static ImageMessageData DeserializeImageMessageData(ByteBuf _buf)
		{
			return new ImageMessageData(_buf);
		}

		public override int GetTypeId()
		{
			return 1536659638;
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
			return "{ Image:" + ((ImageMessageData)(this)).Image + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
