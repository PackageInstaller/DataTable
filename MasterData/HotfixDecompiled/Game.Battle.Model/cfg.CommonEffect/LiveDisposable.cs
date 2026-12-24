namespace cfg.CommonEffect
{
	[Serializable]
	[Name("直播一次性的效果", 0)]
	public sealed class LiveDisposable : CultivationEffectBase
	{
		public const int __ID__ = -1978341314;

		public LiveDisposable(ByteBuf _buf)
			: base(_buf)
		{
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
		}

		public static LiveDisposable DeserializeLiveDisposable(ByteBuf _buf)
		{
			return new LiveDisposable(_buf);
		}

		public override int GetTypeId()
		{
			return -1978341314;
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
