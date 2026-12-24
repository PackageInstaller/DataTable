namespace cfg.CommonCondition
{
	[Serializable]
	[Name("日程节日加成", 0)]
	public sealed class ScheduleFestivalBonus : CultivationStatusConditionBase
	{
		[fsSerializeAs("FestivalID")]
		[LubanName("FestivalID")]
		private int __FestivalID;

		public const int __ID__ = -1678705678;

		public int FestivalID
		{
			get
			{
				return __FestivalID;
			}
			set
			{
				__FestivalID = value;
			}
		}

		public ScheduleFestivalBonus(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonCondition.ScheduleFestivalBonus)(this)).FestivalID = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonCondition.ScheduleFestivalBonus)(this)).FestivalID = (((ByteBuf)(_buf)).ReadInt());
		}

		public static ScheduleFestivalBonus DeserializeScheduleFestivalBonus(ByteBuf _buf)
		{
			return new ScheduleFestivalBonus(_buf);
		}

		public override int GetTypeId()
		{
			return -1678705678;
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
			return "{ FestivalID:" + ((cfg.CommonCondition.ScheduleFestivalBonus)(this)).FestivalID + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
