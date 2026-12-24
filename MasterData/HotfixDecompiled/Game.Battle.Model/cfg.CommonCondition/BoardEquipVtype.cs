namespace cfg.CommonCondition
{
	[Serializable]
	[Name("出战Vtype数量", 0)]
	public sealed class BoardEquipVtype : CultivationConditionBase
	{
		[fsSerializeAs("Num")]
		[LubanName("Num")]
		private int __Num;

		public const int __ID__ = 98146088;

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

		public BoardEquipVtype(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonCondition.BoardEquipVtype)(this)).Num = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonCondition.BoardEquipVtype)(this)).Num = (((ByteBuf)(_buf)).ReadInt());
		}

		public static BoardEquipVtype DeserializeBoardEquipVtype(ByteBuf _buf)
		{
			return new BoardEquipVtype(_buf);
		}

		public override int GetTypeId()
		{
			return 98146088;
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
			return "{ Num:" + ((cfg.CommonCondition.BoardEquipVtype)(this)).Num + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
