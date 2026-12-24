namespace cfg.Cultivation
{
	[Serializable]
	[Name("回忆卡继承状态", 0)]
	public sealed class CultivateStatusTypeMemoryCardEffect : CultivateStatusTypeBase
	{
		public const int __ID__ = 665322873;

		public CultivateStatusTypeMemoryCardEffect(ByteBuf _buf)
			: base(_buf)
		{
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
		}

		public static CultivateStatusTypeMemoryCardEffect DeserializeCultivateStatusTypeMemoryCardEffect(ByteBuf _buf)
		{
			return new CultivateStatusTypeMemoryCardEffect(_buf);
		}

		public override int GetTypeId()
		{
			return 665322873;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.Cultivation.CultivateStatusTypeBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.Cultivation.CultivateStatusTypeBase)(this)).TranslateText((Func<string, string, string>)(translator));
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
