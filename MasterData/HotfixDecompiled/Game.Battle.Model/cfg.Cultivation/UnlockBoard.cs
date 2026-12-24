namespace cfg.Cultivation
{
	[Serializable]
	[Name("解锁芯盒", 0)]
	public sealed class UnlockBoard : InquiryRewardBase
	{
		[fsSerializeAs("BoardID")]
		[LubanName("BoardID")]
		private int __BoardID;

		public const int __ID__ = -1084077310;

		public int BoardID
		{
			get
			{
				return __BoardID;
			}
			set
			{
				__BoardID = value;
			}
		}

		public UnlockBoard(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.Cultivation.UnlockBoard)(this)).BoardID = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.Cultivation.UnlockBoard)(this)).BoardID = (((ByteBuf)(_buf)).ReadInt());
		}

		public static UnlockBoard DeserializeUnlockBoard(ByteBuf _buf)
		{
			return new UnlockBoard(_buf);
		}

		public override int GetTypeId()
		{
			return -1084077310;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.Cultivation.InquiryRewardBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.Cultivation.InquiryRewardBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			return "{ BoardID:" + ((cfg.Cultivation.UnlockBoard)(this)).BoardID + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
