namespace cfg.CommonCondition
{
	[Serializable]
	[Name("是否为疗愈对象", 0)]
	public sealed class IsHealTarget : CultivationStatusConditionBase
	{
		public const int __ID__ = -1118082975;

		public IsHealTarget(ByteBuf _buf)
			: base(_buf)
		{
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
		}

		public static IsHealTarget DeserializeIsHealTarget(ByteBuf _buf)
		{
			return new IsHealTarget(_buf);
		}

		public override int GetTypeId()
		{
			return -1118082975;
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
