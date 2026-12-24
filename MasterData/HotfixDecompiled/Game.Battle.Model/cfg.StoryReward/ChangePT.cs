namespace cfg.StoryReward
{
	[Serializable]
	[Name("修改PT", 0)]
	public sealed class ChangePT : RewardBase
	{
		[fsSerializeAs("ChangeValue")]
		[LubanName("ChangeValue")]
		private int __ChangeValue;

		public const int __ID__ = 1972627486;

		public int ChangeValue
		{
			get
			{
				return __ChangeValue;
			}
			set
			{
				__ChangeValue = value;
			}
		}

		public ChangePT(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.StoryReward.ChangePT)(this)).ChangeValue = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.StoryReward.ChangePT)(this)).ChangeValue = (((ByteBuf)(_buf)).ReadInt());
		}

		public static ChangePT DeserializeChangePT(ByteBuf _buf)
		{
			return new ChangePT(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Add((1502769297), (469858189));
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.StoryReward.RewardBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.StoryReward.RewardBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			return "{ ChangeValue:" + ((cfg.StoryReward.ChangePT)(this)).ChangeValue + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
