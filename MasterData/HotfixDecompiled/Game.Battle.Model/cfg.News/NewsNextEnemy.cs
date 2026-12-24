namespace cfg.News
{
	[Serializable]
	[Name("下一场对手", 0)]
	public sealed class NewsNextEnemy : NewsConditionBase
	{
		[fsSerializeAs("Id")]
		[LubanName("Id")]
		private int __Id;

		public const int __ID__ = -326235417;

		public int Id
		{
			get
			{
				return __Id;
			}
			set
			{
				__Id = value;
			}
		}

		public NewsNextEnemy(ByteBuf _buf)
			: base(_buf)
		{
			((NewsNextEnemy)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((NewsNextEnemy)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
		}

		public static NewsNextEnemy DeserializeNewsNextEnemy(ByteBuf _buf)
		{
			return new NewsNextEnemy(_buf);
		}

		public override int GetTypeId()
		{
			return -326235417;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((NewsConditionBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((NewsConditionBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			return "{ Id:" + ((NewsNextEnemy)(this)).Id + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
