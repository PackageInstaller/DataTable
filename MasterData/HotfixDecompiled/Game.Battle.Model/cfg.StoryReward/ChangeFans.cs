namespace cfg.StoryReward
{
	[Serializable]
	[Name("修改粉丝", 0)]
	public sealed class ChangeFans : RewardBase
	{
		[fsSerializeAs("ChangeValue")]
		[LubanName("ChangeValue")]
		private int __ChangeValue;

		public const int __ID__ = 1614154618;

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

		public ChangeFans(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.StoryReward.ChangeFans)(this)).ChangeValue = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.StoryReward.ChangeFans)(this)).ChangeValue = (((ByteBuf)(_buf)).ReadInt());
		}

		public static ChangeFans DeserializeChangeFans(ByteBuf _buf)
		{
			return new ChangeFans(_buf);
		}

		public override int GetTypeId()
		{
			return 1614154618;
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
			return "{ ChangeValue:" + ((cfg.StoryReward.ChangeFans)(this)).ChangeValue + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
