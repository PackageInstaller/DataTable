namespace cfg.CommonEffect
{
	[Serializable]
	[Name("强制不能上场", 0)]
	public sealed class MustNoBattle : CultivationEffectBase
	{
		public const int __ID__ = -436628396;

		public MustNoBattle(ByteBuf _buf)
			: base(_buf)
		{
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
		}

		public static MustNoBattle DeserializeMustNoBattle(ByteBuf _buf)
		{
			return new MustNoBattle(_buf);
		}

		public override int GetTypeId()
		{
			return 0x14BC1937 ^ -247100061;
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
