namespace cfg.Cultivation
{
	[Serializable]
	[Name("角色初始状态", 0)]
	public sealed class CultivateStatusTypeCharacterInit : CultivateStatusTypeBase
	{
		[fsSerializeAs("CharacterId")]
		[LubanName("CharacterId")]
		private cfg.ip_character.IPCharacterEnum __CharacterId;

		public const int __ID__ = -1360233886;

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

		public CultivateStatusTypeCharacterInit(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.Cultivation.CultivateStatusTypeCharacterInit)(this)).CharacterId = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.Cultivation.CultivateStatusTypeCharacterInit)(this)).CharacterId = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
		}

		public static CultivateStatusTypeCharacterInit DeserializeCultivateStatusTypeCharacterInit(ByteBuf _buf)
		{
			return new CultivateStatusTypeCharacterInit(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Multiply((-1935313291), (547313818));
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
			return "{ CharacterId:" + ((cfg.Cultivation.CultivateStatusTypeCharacterInit)(this)).CharacterId.ToString() + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
