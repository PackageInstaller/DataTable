namespace cfg.CommonEffect
{
	[Serializable]
	[Name("情报额外数量", 0)]
	public sealed class IntelExtraCountInfo : CultivationEffectBase
	{
		public const int __ID__ = 895789329;

		public IntelExtraCountInfo(ByteBuf _buf)
			: base(_buf)
		{
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
		}

		public static IntelExtraCountInfo DeserializeIntelExtraCountInfo(ByteBuf _buf)
		{
			return new IntelExtraCountInfo(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Xor((-364856070), (-551283221));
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
