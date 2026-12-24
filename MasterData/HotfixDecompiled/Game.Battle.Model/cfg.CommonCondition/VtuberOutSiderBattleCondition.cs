namespace cfg.CommonCondition
{
	[Serializable]
	[Name("出战必选角色", 0)]
	public sealed class VtuberOutSiderBattleCondition : CultivationConditionBase
	{
		[fsSerializeAs("IpId")]
		[LubanName("IpId")]
		private cfg.ip_character.IPCharacterEnum __IpId;

		public const int __ID__ = 471612192;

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

		public VtuberOutSiderBattleCondition(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonCondition.VtuberOutSiderBattleCondition)(this)).IpId = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonCondition.VtuberOutSiderBattleCondition)(this)).IpId = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
		}

		public static VtuberOutSiderBattleCondition DeserializeVtuberOutSiderBattleCondition(ByteBuf _buf)
		{
			return new VtuberOutSiderBattleCondition(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Xor((374336707), (173266915));
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.CommonCondition.CultivationConditionBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.CommonCondition.CultivationConditionBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			return "{ IpId:" + ((cfg.CommonCondition.VtuberOutSiderBattleCondition)(this)).IpId.ToString() + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
