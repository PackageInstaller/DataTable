namespace cfg.CommonEffect
{
	[Serializable]
	[Name("夜聊天回复压力值变更", 0)]
	public sealed class NightChatPressureDecreaseModification : CultivationEffectBase
	{
		public const int __ID__ = 362078685;

		public NightChatPressureDecreaseModification(ByteBuf _buf)
			: base(_buf)
		{
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
		}

		public static NightChatPressureDecreaseModification DeserializeNightChatPressureDecreaseModification(ByteBuf _buf)
		{
			return new NightChatPressureDecreaseModification(_buf);
		}

		public override int GetTypeId()
		{
			return 362078685;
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
