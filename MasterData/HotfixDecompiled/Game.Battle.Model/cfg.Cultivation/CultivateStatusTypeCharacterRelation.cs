namespace cfg.Cultivation
{
	[Serializable]
	[Name("角色关系状态", 0)]
	public sealed class CultivateStatusTypeCharacterRelation : CultivateStatusTypeBase
	{
		public const int __ID__ = -459270578;

		public CultivateStatusTypeCharacterRelation(ByteBuf _buf)
			: base(_buf)
		{
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
		}

		public static CultivateStatusTypeCharacterRelation DeserializeCultivateStatusTypeCharacterRelation(ByteBuf _buf)
		{
			return new CultivateStatusTypeCharacterRelation(_buf);
		}

		public override int GetTypeId()
		{
			return -459270578;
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
