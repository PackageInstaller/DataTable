namespace cfg.CommonCondition
{
	[Serializable]
	[Name("压力是否最高", 0)]
	public sealed class CharacterPressureHighest : CultivationStatusConditionBase
	{
		public const int __ID__ = 1959227700;

		public CharacterPressureHighest(ByteBuf _buf)
			: base(_buf)
		{
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
		}

		public static CharacterPressureHighest DeserializeCharacterPressureHighest(ByteBuf _buf)
		{
			return new CharacterPressureHighest(_buf);
		}

		public override int GetTypeId()
		{
			return 1959227700;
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
