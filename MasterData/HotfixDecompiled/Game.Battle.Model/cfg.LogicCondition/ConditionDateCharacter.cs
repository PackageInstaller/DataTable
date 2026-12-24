namespace cfg.LogicCondition
{
	[Serializable]
	[Name("当前约会角色", 0)]
	public sealed class ConditionDateCharacter : ConditionBase
	{
		[fsSerializeAs("IpID")]
		[LubanName("IpID")]
		private cfg.ip_character.IPCharacterEnum __IpID;

		public const int __ID__ = 501259121;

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

		public ConditionDateCharacter(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.LogicCondition.ConditionDateCharacter)(this)).IpID = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.LogicCondition.ConditionDateCharacter)(this)).IpID = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
		}

		public static ConditionDateCharacter DeserializeConditionDateCharacter(ByteBuf _buf)
		{
			return new ConditionDateCharacter(_buf);
		}

		public override int GetTypeId()
		{
			return 501259121;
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
			return "{ IpID:" + ((cfg.LogicCondition.ConditionDateCharacter)(this)).IpID.ToString() + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
