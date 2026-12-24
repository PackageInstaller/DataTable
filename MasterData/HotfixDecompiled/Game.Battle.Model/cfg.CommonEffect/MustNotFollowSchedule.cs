namespace cfg.CommonEffect
{
	[Serializable]
	[Name("日程禁止跟随", 0)]
	public sealed class MustNotFollowSchedule : CultivationEffectBase
	{
		public const int __ID__ = -2064697600;

		public MustNotFollowSchedule(ByteBuf _buf)
			: base(_buf)
		{
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
		}

		public static MustNotFollowSchedule DeserializeMustNotFollowSchedule(ByteBuf _buf)
		{
			return new MustNotFollowSchedule(_buf);
		}

		public override int GetTypeId()
		{
			return -2064697600;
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
