namespace cfg.CommonCondition
{
	[Serializable]
	[Name("领队关系发生变化", 0)]
	public sealed class LeaderRelationChanged : CultivationStatusConditionBase
	{
		[fsSerializeAs("ChangeType")]
		[LubanName("ChangeType")]
		private int __ChangeType;

		public const int __ID__ = -1688781679;

		public int ChangeType
		{
			get
			{
				return __ChangeType;
			}
			set
			{
				__ChangeType = value;
			}
		}

		public LeaderRelationChanged(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonCondition.LeaderRelationChanged)(this)).ChangeType = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonCondition.LeaderRelationChanged)(this)).ChangeType = (((ByteBuf)(_buf)).ReadInt());
		}

		public static LeaderRelationChanged DeserializeLeaderRelationChanged(ByteBuf _buf)
		{
			return new LeaderRelationChanged(_buf);
		}

		public override int GetTypeId()
		{
			return -1688781679;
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
			return "{ ChangeType:" + ((cfg.CommonCondition.LeaderRelationChanged)(this)).ChangeType + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
