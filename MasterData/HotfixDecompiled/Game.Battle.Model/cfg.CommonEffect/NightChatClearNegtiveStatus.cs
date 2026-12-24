namespace cfg.CommonEffect
{
	[Serializable]
	[Name("疗愈消除负面状态", 0)]
	public sealed class NightChatClearNegtiveStatus : CultivationEffectBase
	{
		public const int __ID__ = -116051625;

		public NightChatClearNegtiveStatus(ByteBuf _buf)
			: base(_buf)
		{
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
		}

		public static NightChatClearNegtiveStatus DeserializeNightChatClearNegtiveStatus(ByteBuf _buf)
		{
			return new NightChatClearNegtiveStatus(_buf);
		}

		public override int GetTypeId()
		{
			return -116051625;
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
