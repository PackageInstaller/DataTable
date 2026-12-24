namespace cfg.CommonEffect
{
	[Serializable]
	[Name("额外直播", 0)]
	public sealed class ExtraLiveId : CultivationEffectBase
	{
		public const int __ID__ = 2069966789;

		public ExtraLiveId(ByteBuf _buf)
			: base(_buf)
		{
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
		}

		public static ExtraLiveId DeserializeExtraLiveId(ByteBuf _buf)
		{
			return new ExtraLiveId(_buf);
		}

		public override int GetTypeId()
		{
			return 2069966789;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.CommonEffect.CultivationEffectBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.CommonEffect.CultivationEffectBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			return "{ }";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
