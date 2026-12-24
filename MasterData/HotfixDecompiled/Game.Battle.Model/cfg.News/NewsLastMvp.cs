namespace cfg.News
{
	[Serializable]
	[Name("上一场MVP", 0)]
	public sealed class NewsLastMvp : NewsConditionBase
	{
		[fsSerializeAs("Id")]
		[LubanName("Id")]
		private int __Id;

		public const int __ID__ = 1743511683;

		public int Id
		{
			get
			{
				return __Id;
			}
			set
			{
				__Id = value;
			}
		}

		public NewsLastMvp(ByteBuf _buf)
			: base(_buf)
		{
			((NewsLastMvp)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((NewsLastMvp)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
		}

		public static NewsLastMvp DeserializeNewsLastMvp(ByteBuf _buf)
		{
			return new NewsLastMvp(_buf);
		}

		public override int GetTypeId()
		{
			return 1743511683;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((NewsConditionBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((NewsConditionBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			return "{ Id:" + ((NewsLastMvp)(this)).Id + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
