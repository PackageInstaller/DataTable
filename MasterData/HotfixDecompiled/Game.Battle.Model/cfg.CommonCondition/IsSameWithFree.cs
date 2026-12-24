namespace cfg.CommonCondition
{
	[Serializable]
	[Name("今天的日程安排是否和我free的安排一致", 0)]
	public sealed class IsSameWithFree : CultivationStatusConditionBase
	{
		public const int __ID__ = 486768544;

		public IsSameWithFree(ByteBuf _buf)
			: base(_buf)
		{
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
		}

		public static IsSameWithFree DeserializeIsSameWithFree(ByteBuf _buf)
		{
			return new IsSameWithFree(_buf);
		}

		public override int GetTypeId()
		{
			return 486768544;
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
