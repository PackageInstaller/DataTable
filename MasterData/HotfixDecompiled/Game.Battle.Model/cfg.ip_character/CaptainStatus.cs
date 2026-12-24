namespace cfg.ip_character
{
	[Serializable]
	[Name("队长状态", 0)]
	public sealed class CaptainStatus : RewardBase
	{
		[fsSerializeAs("StateID")]
		[LubanName("StateID")]
		private int __StateID;

		public const int __ID__ = -1161231623;

		public int StateID
		{
			get
			{
				return __StateID;
			}
			set
			{
				__StateID = value;
			}
		}

		public CaptainStatus(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.ip_character.CaptainStatus)(this)).StateID = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.ip_character.CaptainStatus)(this)).StateID = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CaptainStatus DeserializeCaptainStatus(ByteBuf _buf)
		{
			return new CaptainStatus(_buf);
		}

		public override int GetTypeId()
		{
			return -1161231623;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.ip_character.RewardBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.ip_character.RewardBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			return "{ StateID:" + ((cfg.ip_character.CaptainStatus)(this)).StateID + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
