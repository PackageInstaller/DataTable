namespace cfg.CommonEffect
{
	[Serializable]
	[Name("夜聊一次性的效果", 0)]
	public sealed class NightChatDisposable : CultivationEffectBase
	{
		public const int __ID__ = -1744067714;

		public NightChatDisposable(ByteBuf _buf)
			: base(_buf)
		{
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
		}

		public static NightChatDisposable DeserializeNightChatDisposable(ByteBuf _buf)
		{
			return new NightChatDisposable(_buf);
		}

		public override int GetTypeId()
		{
			return -1744067714;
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
