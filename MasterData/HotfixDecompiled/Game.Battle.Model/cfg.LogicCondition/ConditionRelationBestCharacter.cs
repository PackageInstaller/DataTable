namespace cfg.LogicCondition
{
	[Serializable]
	[Name("指定角色好感度最高", 0)]
	public sealed class ConditionRelationBestCharacter : ConditionBase
	{
		[fsSerializeAs("IpID")]
		[LubanName("IpID")]
		private cfg.ip_character.IPCharacterEnum __IpID;

		public const int __ID__ = 1515563871;

		public cfg.ip_character.IPCharacterEnum IpID
		{
			get
			{
				return __IpID;
			}
			set
			{
				__IpID = value;
			}
		}

		public ConditionRelationBestCharacter(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.LogicCondition.ConditionRelationBestCharacter)(this)).IpID = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.LogicCondition.ConditionRelationBestCharacter)(this)).IpID = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
		}

		public static ConditionRelationBestCharacter DeserializeConditionRelationBestCharacter(ByteBuf _buf)
		{
			return new ConditionRelationBestCharacter(_buf);
		}

		public override int GetTypeId()
		{
			return 1515563871;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.LogicCondition.ConditionBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.LogicCondition.ConditionBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			return "{ IpID:" + ((cfg.LogicCondition.ConditionRelationBestCharacter)(this)).IpID.ToString() + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
