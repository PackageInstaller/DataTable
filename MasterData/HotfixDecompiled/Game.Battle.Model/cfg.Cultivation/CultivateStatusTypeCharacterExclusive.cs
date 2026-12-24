namespace cfg.Cultivation
{
	[Serializable]
	[Name("角色专属状态", 0)]
	public sealed class CultivateStatusTypeCharacterExclusive : CultivateStatusTypeBase
	{
		[fsSerializeAs("CharacterId")]
		[LubanName("CharacterId")]
		private cfg.ip_character.IPCharacterEnum __CharacterId;

		public const int __ID__ = 341781644;

		public cfg.ip_character.IPCharacterEnum CharacterId
		{
			get
			{
				return __CharacterId;
			}
			set
			{
				__CharacterId = value;
			}
		}

		public CultivateStatusTypeCharacterExclusive(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.Cultivation.CultivateStatusTypeCharacterExclusive)(this)).CharacterId = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.Cultivation.CultivateStatusTypeCharacterExclusive)(this)).CharacterId = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
		}

		public static CultivateStatusTypeCharacterExclusive DeserializeCultivateStatusTypeCharacterExclusive(ByteBuf _buf)
		{
			return new CultivateStatusTypeCharacterExclusive(_buf);
		}

		public override int GetTypeId()
		{
			return 341781644;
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
			return "{ CharacterId:" + ((cfg.Cultivation.CultivateStatusTypeCharacterExclusive)(this)).CharacterId.ToString() + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
