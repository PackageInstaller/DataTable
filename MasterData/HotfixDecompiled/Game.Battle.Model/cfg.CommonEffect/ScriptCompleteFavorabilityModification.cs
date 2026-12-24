namespace cfg.CommonEffect
{
	[Serializable]
	[Name("大结算好感度修改", 0)]
	public sealed class ScriptCompleteFavorabilityModification : CultivationEffectBase
	{
		public const int __ID__ = 398826238;

		public ScriptCompleteFavorabilityModification(ByteBuf _buf)
			: base(_buf)
		{
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
		}

		public static ScriptCompleteFavorabilityModification DeserializeScriptCompleteFavorabilityModification(ByteBuf _buf)
		{
			return new ScriptCompleteFavorabilityModification(_buf);
		}

		public override int GetTypeId()
		{
			return 398826238;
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
