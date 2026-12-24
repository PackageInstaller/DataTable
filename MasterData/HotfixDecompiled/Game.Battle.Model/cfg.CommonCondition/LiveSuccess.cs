namespace cfg.CommonCondition
{
	[Serializable]
	[Name("直播火爆", 0)]
	public sealed class LiveSuccess : CultivationConditionBase
	{
		[fsSerializeAs("Num")]
		[LubanName("Num")]
		private int __Num;

		public const int __ID__ = -528121927;

		public int Num
		{
			get
			{
				return __Num;
			}
			set
			{
				__Num = value;
			}
		}

		public LiveSuccess(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonCondition.LiveSuccess)(this)).Num = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonCondition.LiveSuccess)(this)).Num = (((ByteBuf)(_buf)).ReadInt());
		}

		public static LiveSuccess DeserializeLiveSuccess(ByteBuf _buf)
		{
			return new LiveSuccess(_buf);
		}

		public override int GetTypeId()
		{
			return -528121927;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.CommonCondition.CultivationConditionBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.CommonCondition.CultivationConditionBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			return "{ Num:" + ((cfg.CommonCondition.LiveSuccess)(this)).Num + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
