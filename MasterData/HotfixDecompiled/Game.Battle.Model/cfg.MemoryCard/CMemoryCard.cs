namespace cfg.MemoryCard
{
	[Serializable]
	[Name("", 0)]
	public sealed class CMemoryCard : BeanBase
	{
		[fsSerializeAs("ID")]
		[LubanName("ID")]
		private int __ID;

		[fsSerializeAs("Evaluation")]
		[LubanName("Evaluation")]
		private cfg.Cultivation.EMemoryCardGradeType __Evaluation;

		[fsSerializeAs("MaxDurability")]
		[LubanName("MaxDurability")]
		private int __MaxDurability;

		[fsSerializeAs("ConsumePerPlay")]
		[LubanName("ConsumePerPlay")]
		private int __ConsumePerPlay;

		[fsSerializeAs("RepairCostPerUnit")]
		[LubanName("RepairCostPerUnit")]
		private int __RepairCostPerUnit;

		[fsSerializeAs("GrouptID")]
		[LubanName("GrouptID")]
		private int __GrouptID;

		[fsSerializeAs("RecycleReward")]
		[LubanName("RecycleReward")]
		private int __RecycleReward;

		public const int __ID__ = 12619191;

		public int ID
		{
			get
			{
				return __ID;
			}
			set
			{
				__ID = value;
			}
		}

		public cfg.Cultivation.EMemoryCardGradeType Evaluation
		{
			get
			{
				return __Evaluation;
			}
			set
			{
				__Evaluation = value;
			}
		}

		public int MaxDurability
		{
			get
			{
				return __MaxDurability;
			}
			set
			{
				__MaxDurability = value;
			}
		}

		public int ConsumePerPlay
		{
			get
			{
				return __ConsumePerPlay;
			}
			set
			{
				__ConsumePerPlay = value;
			}
		}

		public int RepairCostPerUnit
		{
			get
			{
				return __RepairCostPerUnit;
			}
			set
			{
				__RepairCostPerUnit = value;
			}
		}

		public int GrouptID
		{
			get
			{
				return __GrouptID;
			}
			set
			{
				__GrouptID = value;
			}
		}

		public int RecycleReward
		{
			get
			{
				return __RecycleReward;
			}
			set
			{
				__RecycleReward = value;
			}
		}

		public CMemoryCard(ByteBuf _buf)
		{
			((cfg.MemoryCard.CMemoryCard)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.MemoryCard.CMemoryCard)(this)).Evaluation = (cfg.Cultivation.EMemoryCardGradeType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.MemoryCard.CMemoryCard)(this)).MaxDurability = (((ByteBuf)(_buf)).ReadInt());
			((cfg.MemoryCard.CMemoryCard)(this)).ConsumePerPlay = (((ByteBuf)(_buf)).ReadInt());
			((cfg.MemoryCard.CMemoryCard)(this)).RepairCostPerUnit = (((ByteBuf)(_buf)).ReadInt());
			((cfg.MemoryCard.CMemoryCard)(this)).GrouptID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.MemoryCard.CMemoryCard)(this)).RecycleReward = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.MemoryCard.CMemoryCard)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.MemoryCard.CMemoryCard)(this)).Evaluation = (cfg.Cultivation.EMemoryCardGradeType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.MemoryCard.CMemoryCard)(this)).MaxDurability = (((ByteBuf)(_buf)).ReadInt());
			((cfg.MemoryCard.CMemoryCard)(this)).ConsumePerPlay = (((ByteBuf)(_buf)).ReadInt());
			((cfg.MemoryCard.CMemoryCard)(this)).RepairCostPerUnit = (((ByteBuf)(_buf)).ReadInt());
			((cfg.MemoryCard.CMemoryCard)(this)).GrouptID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.MemoryCard.CMemoryCard)(this)).RecycleReward = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CMemoryCard DeserializeCMemoryCard(ByteBuf _buf)
		{
			return new CMemoryCard(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Multiply((-1239538031), (-1673600057));
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[0x7FE0CA88 ^ 2145438343];
			array[0] = "{ ID:";
			array[1] = ((cfg.MemoryCard.CMemoryCard)(this)).ID.ToString();
			array[2] = ",Evaluation:";
			array[3] = ((cfg.MemoryCard.CMemoryCard)(this)).Evaluation.ToString();
			array[4] = ",MaxDurability:";
			array[5] = ((cfg.MemoryCard.CMemoryCard)(this)).MaxDurability.ToString();
			array[6] = ",ConsumePerPlay:";
			array[7] = ((cfg.MemoryCard.CMemoryCard)(this)).ConsumePerPlay.ToString();
			array[8] = ",RepairCostPerUnit:";
			array[9] = ((cfg.MemoryCard.CMemoryCard)(this)).RepairCostPerUnit.ToString();
			array[10] = ",GrouptID:";
			array[11] = ((cfg.MemoryCard.CMemoryCard)(this)).GrouptID.ToString();
			array[12] = ",RecycleReward:";
			array[13] = ((cfg.MemoryCard.CMemoryCard)(this)).RecycleReward.ToString();
			array[14] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
