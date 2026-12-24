namespace cfg.CommonCondition
{
	[Serializable]
	[Name("装备特定心得卡数量", 0)]
	public sealed class BoardEquipCard : CultivationConditionBase
	{
		[fsSerializeAs("Num")]
		[LubanName("Num")]
		private int __Num;

		[fsSerializeAs("MinLevel")]
		[LubanName("MinLevel")]
		private int __MinLevel;

		[fsSerializeAs("Rarity")]
		[LubanName("Rarity")]
		private int __Rarity;

		public const int __ID__ = 1526602136;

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

		public int MinLevel
		{
			get
			{
				return __MinLevel;
			}
			set
			{
				__MinLevel = value;
			}
		}

		public int Rarity
		{
			get
			{
				return __Rarity;
			}
			set
			{
				__Rarity = value;
			}
		}

		public BoardEquipCard(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonCondition.BoardEquipCard)(this)).Num = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.BoardEquipCard)(this)).MinLevel = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.BoardEquipCard)(this)).Rarity = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonCondition.BoardEquipCard)(this)).Num = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.BoardEquipCard)(this)).MinLevel = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.BoardEquipCard)(this)).Rarity = (((ByteBuf)(_buf)).ReadInt());
		}

		public static BoardEquipCard DeserializeBoardEquipCard(ByteBuf _buf)
		{
			return new BoardEquipCard(_buf);
		}

		public override int GetTypeId()
		{
			return 1526602136;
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
			string[] array = new string[7];
			array[0] = "{ Num:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.CommonCondition.BoardEquipCard)(this)).Num.ToString();
			array[2] = ",MinLevel:";
			array[3] = ((cfg.CommonCondition.BoardEquipCard)(this)).MinLevel.ToString();
			array[4] = ",Rarity:";
			array[5] = ((cfg.CommonCondition.BoardEquipCard)(this)).Rarity.ToString();
			array[6] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
