namespace cfg.CommonEffect
{
	[Serializable]
	[Name("回溯次数增加", 0)]
	public sealed class RemainTimesIncreasement : CultivationEffectBase
	{
		[fsSerializeAs("Count")]
		[LubanName("Count")]
		private int __Count;

		public const int __ID__ = -2003370136;

		public int Count
		{
			get
			{
				return __Count;
			}
			set
			{
				__Count = value;
			}
		}

		public RemainTimesIncreasement(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonEffect.RemainTimesIncreasement)(this)).Count = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonEffect.RemainTimesIncreasement)(this)).Count = (((ByteBuf)(_buf)).ReadInt());
		}

		public static RemainTimesIncreasement DeserializeRemainTimesIncreasement(ByteBuf _buf)
		{
			return new RemainTimesIncreasement(_buf);
		}

		public override int GetTypeId()
		{
			return -2003370136;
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
			return "{ Count:" + ((cfg.CommonEffect.RemainTimesIncreasement)(this)).Count + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
