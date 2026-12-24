namespace cfg.CommonEffect
{
	[Serializable]
	[Name("同时直播人数", 0)]
	public sealed class LiveMemmerCount : CultivationEffectBase
	{
		[fsSerializeAs("MemberCount")]
		[LubanName("MemberCount")]
		private int __MemberCount;

		public const int __ID__ = 1574610188;

		public int MemberCount
		{
			get
			{
				return __MemberCount;
			}
			set
			{
				__MemberCount = value;
			}
		}

		public LiveMemmerCount(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonEffect.LiveMemmerCount)(this)).MemberCount = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonEffect.LiveMemmerCount)(this)).MemberCount = (((ByteBuf)(_buf)).ReadInt());
		}

		public static LiveMemmerCount DeserializeLiveMemmerCount(ByteBuf _buf)
		{
			return new LiveMemmerCount(_buf);
		}

		public override int GetTypeId()
		{
			return 1574610188;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.CommonEffect.CultivationEffectBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.CommonEffect.CultivationEffectBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			return "{ MemberCount:" + ((cfg.CommonEffect.LiveMemmerCount)(this)).MemberCount + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
