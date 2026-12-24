namespace cfg.character
{
	[Serializable]
	[Name("NPC枚举", 0)]
	public sealed class NpcCondition : CharacterConditionBase
	{
		[fsSerializeAs("NpcId")]
		[LubanName("NpcId")]
		private cfg.ip_character.NpcCharacterEnum __NpcId;

		public const int __ID__ = 2108521983;

		public cfg.ip_character.NpcCharacterEnum NpcId
		{
			get
			{
				return __NpcId;
			}
			set
			{
				__NpcId = value;
			}
		}

		public NpcCondition(ByteBuf _buf)
			: base(_buf)
		{
			((NpcCondition)(this)).NpcId = (cfg.ip_character.NpcCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((NpcCondition)(this)).NpcId = (cfg.ip_character.NpcCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
		}

		public static NpcCondition DeserializeNpcCondition(ByteBuf _buf)
		{
			return new NpcCondition(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Xor((-862279912), (-1321739545));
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
			return "{ NpcId:" + ((NpcCondition)(this)).NpcId.ToString() + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
