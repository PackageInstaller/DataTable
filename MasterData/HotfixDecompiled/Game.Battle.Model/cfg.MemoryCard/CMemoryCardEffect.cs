namespace cfg.MemoryCard
{
	[Serializable]
	[Name("", 0)]
	public sealed class CMemoryCardEffect : BeanBase
	{
		[fsSerializeAs("ID")]
		[LubanName("ID")]
		private int __ID;

		[fsSerializeAs("IncreaseState")]
		[LubanName("IncreaseState")]
		private StateEffectType __IncreaseState;

		[fsSerializeAs("DecreaseState")]
		[LubanName("DecreaseState")]
		private StateEffectType __DecreaseState;

		[fsSerializeAs("Icon")]
		[LubanName("Icon")]
		private string __Icon;

		[fsSerializeAs("NameTextID")]
		[LubanName("NameTextID")]
		private int __NameTextID;

		public const int __ID__ = -1954361816;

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

		public StateEffectType IncreaseState
		{
			get
			{
				return __IncreaseState;
			}
			set
			{
				__IncreaseState = value;
			}
		}

		public StateEffectType DecreaseState
		{
			get
			{
				return __DecreaseState;
			}
			set
			{
				__DecreaseState = value;
			}
		}

		public string Icon
		{
			get
			{
				return __Icon;
			}
			set
			{
				__Icon = value;
			}
		}

		public int NameTextID
		{
			get
			{
				return __NameTextID;
			}
			set
			{
				__NameTextID = value;
			}
		}

		public CMemoryCardEffect(ByteBuf _buf)
		{
			((cfg.MemoryCard.CMemoryCardEffect)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.MemoryCard.CMemoryCardEffect)(this)).IncreaseState = (cfg.MemoryCard.StateEffectType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.MemoryCard.CMemoryCardEffect)(this)).DecreaseState = (cfg.MemoryCard.StateEffectType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.MemoryCard.CMemoryCardEffect)(this)).Icon = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.MemoryCard.CMemoryCardEffect)(this)).NameTextID = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.MemoryCard.CMemoryCardEffect)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.MemoryCard.CMemoryCardEffect)(this)).IncreaseState = (cfg.MemoryCard.StateEffectType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.MemoryCard.CMemoryCardEffect)(this)).DecreaseState = (cfg.MemoryCard.StateEffectType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.MemoryCard.CMemoryCardEffect)(this)).Icon = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.MemoryCard.CMemoryCardEffect)(this)).NameTextID = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CMemoryCardEffect DeserializeCMemoryCardEffect(ByteBuf _buf)
		{
			return new CMemoryCardEffect(_buf);
		}

		public override int GetTypeId()
		{
			return -1954361816;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[11];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ ID:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.MemoryCard.CMemoryCardEffect)(this)).ID.ToString();
			array[2] = ",IncreaseState:";
			array[3] = ((cfg.MemoryCard.CMemoryCardEffect)(this)).IncreaseState.ToString();
			array[4] = ",DecreaseState:";
			array[5] = ((cfg.MemoryCard.CMemoryCardEffect)(this)).DecreaseState.ToString();
			array[6] = ",Icon:";
			array[7] = ((cfg.MemoryCard.CMemoryCardEffect)(this)).Icon;
			array[8] = ",NameTextID:";
			array[9] = ((cfg.MemoryCard.CMemoryCardEffect)(this)).NameTextID.ToString();
			array[10] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((cfg.MemoryCard.CMemoryCardEffect)(this)).NameTextID.ToString();
		}
	}
}
