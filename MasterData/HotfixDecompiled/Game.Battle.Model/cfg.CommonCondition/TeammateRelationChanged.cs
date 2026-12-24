namespace cfg.CommonCondition
{
	[Serializable]
	[Name("队友关系发生变化", 0)]
	public sealed class TeammateRelationChanged : CultivationStatusConditionBase
	{
		[fsSerializeAs("ChangeType")]
		[LubanName("ChangeType")]
		private int __ChangeType;

		public const int __ID__ = 889010456;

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

		public TeammateRelationChanged(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonCondition.TeammateRelationChanged)(this)).ChangeType = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonCondition.TeammateRelationChanged)(this)).ChangeType = (((ByteBuf)(_buf)).ReadInt());
		}

		public static TeammateRelationChanged DeserializeTeammateRelationChanged(ByteBuf _buf)
		{
			return new TeammateRelationChanged(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Multiply((876750747), (77813960));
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
			return "{ ChangeType:" + ((cfg.CommonCondition.TeammateRelationChanged)(this)).ChangeType + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
