namespace cfg.CommonCondition
{
	[Serializable]
	[Name("芯盒激活共振", 0)]
	public sealed class CellBoxActivation : CultivationConditionBase
	{
		[fsSerializeAs("Num")]
		[LubanName("Num")]
		private int __Num;

		public const int __ID__ = 640716737;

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

		public CellBoxActivation(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonCondition.CellBoxActivation)(this)).Num = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonCondition.CellBoxActivation)(this)).Num = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CellBoxActivation DeserializeCellBoxActivation(ByteBuf _buf)
		{
			return new CellBoxActivation(_buf);
		}

		public override int GetTypeId()
		{
			return 640716737;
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
			return "{ Num:" + ((cfg.CommonCondition.CellBoxActivation)(this)).Num + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
