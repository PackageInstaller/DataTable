namespace cfg.CommonCondition
{
	[Serializable]
	[Name("指定角色在队伍中", 0)]
	public sealed class CharacterInTeam : CultivationStatusConditionBase
	{
		[fsSerializeAs("IpId")]
		[LubanName("IpId")]
		private cfg.ip_character.IPCharacterEnum __IpId;

		public const int __ID__ = -300247315;

		public cfg.ip_character.IPCharacterEnum IpId
		{
			get
			{
				return __IpId;
			}
			set
			{
				__IpId = value;
			}
		}

		public CharacterInTeam(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonCondition.CharacterInTeam)(this)).IpId = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonCondition.CharacterInTeam)(this)).IpId = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
		}

		public static CharacterInTeam DeserializeCharacterInTeam(ByteBuf _buf)
		{
			return new CharacterInTeam(_buf);
		}

		public override int GetTypeId()
		{
			return -300247315;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.CommonCondition.CultivationStatusConditionBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.CommonCondition.CultivationStatusConditionBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			return "{ IpId:" + ((cfg.CommonCondition.CharacterInTeam)(this)).IpId.ToString() + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
