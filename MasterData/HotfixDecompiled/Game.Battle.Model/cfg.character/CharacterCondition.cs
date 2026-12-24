namespace cfg.character
{
	[Serializable]
	[Name("角色ID", 0)]
	public sealed class CharacterCondition : CharacterConditionBase
	{
		[fsSerializeAs("CharacterId")]
		[LubanName("CharacterId")]
		private int __CharacterId;

		public const int __ID__ = -59877641;

		public int CharacterId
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

		public CharacterCondition(ByteBuf _buf)
			: base(_buf)
		{
			((CharacterCondition)(this)).CharacterId = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((CharacterCondition)(this)).CharacterId = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CharacterCondition DeserializeCharacterCondition(ByteBuf _buf)
		{
			return new CharacterCondition(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Add((369953744), (-429831385));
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
			return "{ CharacterId:" + ((CharacterCondition)(this)).CharacterId + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
