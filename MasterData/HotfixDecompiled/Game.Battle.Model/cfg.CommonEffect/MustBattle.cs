namespace cfg.CommonEffect
{
	[Serializable]
	[Name("强制上场", 0)]
	public sealed class MustBattle : CultivationEffectBase
	{
		public const int __ID__ = -1213525517;

		public MustBattle(ByteBuf _buf)
			: base(_buf)
		{
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
		}

		public static MustBattle DeserializeMustBattle(ByteBuf _buf)
		{
			return new MustBattle(_buf);
		}

		public override int GetTypeId()
		{
			return -1213525517;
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
