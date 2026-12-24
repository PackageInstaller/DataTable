namespace cfg.Cultivation
{
	[Serializable]
	[Name("通用状态", 0)]
	public sealed class CultivateStatusTypeNormal : CultivateStatusTypeBase
	{
		public const int __ID__ = 390132350;

		public CultivateStatusTypeNormal(ByteBuf _buf)
			: base(_buf)
		{
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
		}

		public static CultivateStatusTypeNormal DeserializeCultivateStatusTypeNormal(ByteBuf _buf)
		{
			return new CultivateStatusTypeNormal(_buf);
		}

		public override int GetTypeId()
		{
			return 390132350;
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
