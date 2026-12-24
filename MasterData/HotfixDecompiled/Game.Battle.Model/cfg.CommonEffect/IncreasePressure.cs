namespace cfg.CommonEffect
{
	[Serializable]
	[Name("每日压力增加", 0)]
	public sealed class IncreasePressure : CultivationEffectBase
	{
		public const int __ID__ = 78405369;

		public IncreasePressure(ByteBuf _buf)
			: base(_buf)
		{
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
		}

		public static IncreasePressure DeserializeIncreasePressure(ByteBuf _buf)
		{
			return new IncreasePressure(_buf);
		}

		public override int GetTypeId()
		{
			return 78405369;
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
