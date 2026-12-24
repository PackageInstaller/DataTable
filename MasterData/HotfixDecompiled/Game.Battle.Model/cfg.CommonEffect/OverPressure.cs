namespace cfg.CommonEffect
{
	[Serializable]
	[Name("通用爆压", 0)]
	public sealed class OverPressure : CultivationEffectBase
	{
		public const int __ID__ = -1327471477;

		public OverPressure(ByteBuf _buf)
			: base(_buf)
		{
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
		}

		public static OverPressure DeserializeOverPressure(ByteBuf _buf)
		{
			return new OverPressure(_buf);
		}

		public override int GetTypeId()
		{
			return -1327471477;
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
