namespace cfg.News
{
	[Serializable]
	[Name("本地事件", 0)]
	public sealed class NewsLocalEvent : NewsConditionBase
	{
		[fsSerializeAs("Id")]
		[LubanName("Id")]
		private cfg.ip_character.IPCharacterEnum __Id;

		public const int __ID__ = 1427147165;

		public cfg.ip_character.IPCharacterEnum Id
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

		public NewsLocalEvent(ByteBuf _buf)
			: base(_buf)
		{
			((NewsLocalEvent)(this)).Id = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((NewsLocalEvent)(this)).Id = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
		}

		public static NewsLocalEvent DeserializeNewsLocalEvent(ByteBuf _buf)
		{
			return new NewsLocalEvent(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Xor((1249521734), (527088091));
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
			return "{ Id:" + ((NewsLocalEvent)(this)).Id.ToString() + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
