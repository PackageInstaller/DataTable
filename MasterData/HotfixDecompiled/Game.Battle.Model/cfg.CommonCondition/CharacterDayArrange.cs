namespace cfg.CommonCondition
{
	[Serializable]
	[Name("角色更改白天安排", 0)]
	public sealed class CharacterDayArrange : CultivationStatusConditionBase
	{
		public const int __ID__ = 61096123;

		public CharacterDayArrange(ByteBuf _buf)
			: base(_buf)
		{
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
		}

		public static CharacterDayArrange DeserializeCharacterDayArrange(ByteBuf _buf)
		{
			return new CharacterDayArrange(_buf);
		}

		public override int GetTypeId()
		{
			return 61096123;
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
			return "{ }";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
