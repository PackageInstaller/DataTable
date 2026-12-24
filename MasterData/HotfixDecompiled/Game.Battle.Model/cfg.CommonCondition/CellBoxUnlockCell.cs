namespace cfg.CommonCondition
{
	[Serializable]
	[Name("解锁芯盒格子", 0)]
	public sealed class CellBoxUnlockCell : CultivationConditionBase
	{
		[fsSerializeAs("Num")]
		[LubanName("Num")]
		private int __Num;

		public const int __ID__ = 2034542961;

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

		public CellBoxUnlockCell(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonCondition.CellBoxUnlockCell)(this)).Num = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonCondition.CellBoxUnlockCell)(this)).Num = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CellBoxUnlockCell DeserializeCellBoxUnlockCell(ByteBuf _buf)
		{
			return new CellBoxUnlockCell(_buf);
		}

		public override int GetTypeId()
		{
			return 2034542961;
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
			return "{ Num:" + ((cfg.CommonCondition.CellBoxUnlockCell)(this)).Num + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
