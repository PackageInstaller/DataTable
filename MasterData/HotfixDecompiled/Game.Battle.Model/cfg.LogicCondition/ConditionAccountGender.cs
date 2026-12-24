namespace cfg.LogicCondition
{
	[Serializable]
	[Name("账号性别", 0)]
	public sealed class ConditionAccountGender : ConditionBase
	{
		[fsSerializeAs("gender")]
		[LubanName("gender")]
		private int __gender;

		public const int __ID__ = 302071716;

		public int Gender
		{
			get
			{
				return __gender;
			}
			set
			{
				__gender = value;
			}
		}

		public ConditionAccountGender(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.LogicCondition.ConditionAccountGender)(this)).Gender = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.LogicCondition.ConditionAccountGender)(this)).Gender = (((ByteBuf)(_buf)).ReadInt());
		}

		public static ConditionAccountGender DeserializeConditionAccountGender(ByteBuf _buf)
		{
			return new ConditionAccountGender(_buf);
		}

		public override int GetTypeId()
		{
			return 302071716;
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
			return "{ Gender:" + ((cfg.LogicCondition.ConditionAccountGender)(this)).Gender + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
