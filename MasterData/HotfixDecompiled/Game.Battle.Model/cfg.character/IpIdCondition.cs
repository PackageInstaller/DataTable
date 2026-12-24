namespace cfg.character
{
	[Serializable]
	[Name("角色枚举", 0)]
	public sealed class IpIdCondition : CharacterConditionBase
	{
		[fsSerializeAs("IpId")]
		[LubanName("IpId")]
		private cfg.ip_character.IPCharacterEnum __IpId;

		public const int __ID__ = -508648332;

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

		public IpIdCondition(ByteBuf _buf)
			: base(_buf)
		{
			((IpIdCondition)(this)).IpId = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((IpIdCondition)(this)).IpId = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
		}

		public static IpIdCondition DeserializeIpIdCondition(ByteBuf _buf)
		{
			return new IpIdCondition(_buf);
		}

		public override int GetTypeId()
		{
			return -508648332;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((CharacterConditionBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((CharacterConditionBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			return "{ IpId:" + ((IpIdCondition)(this)).IpId.ToString() + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
