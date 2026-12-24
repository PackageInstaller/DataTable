namespace cfg.Energy
{
	[Serializable]
	[Name("", 0)]
	public sealed class CEnergyConst : BeanBase
	{
		[fsSerializeAs("UpperLimit")]
		[LubanName("UpperLimit")]
		private int __UpperLimit;

		[fsSerializeAs("CycleMinutes")]
		[LubanName("CycleMinutes")]
		private int __CycleMinutes;

		[fsSerializeAs("CompensateItem")]
		[LubanName("CompensateItem")]
		private int __CompensateItem;

		[fsSerializeAs("CompensateItemCnt")]
		[LubanName("CompensateItemCnt")]
		private int __CompensateItemCnt;

		public const int __ID__ = -382503170;

		public int UpperLimit
		{
			get
			{
				return __UpperLimit;
			}
			set
			{
				__UpperLimit = value;
			}
		}

		public int CycleMinutes
		{
			get
			{
				return __CycleMinutes;
			}
			set
			{
				__CycleMinutes = value;
			}
		}

		public int CompensateItem
		{
			get
			{
				return __CompensateItem;
			}
			set
			{
				__CompensateItem = value;
			}
		}

		public int CompensateItemCnt
		{
			get
			{
				return __CompensateItemCnt;
			}
			set
			{
				__CompensateItemCnt = value;
			}
		}

		public CEnergyConst(ByteBuf _buf)
		{
			((cfg.Energy.CEnergyConst)(this)).UpperLimit = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Energy.CEnergyConst)(this)).CycleMinutes = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Energy.CEnergyConst)(this)).CompensateItem = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Energy.CEnergyConst)(this)).CompensateItemCnt = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.Energy.CEnergyConst)(this)).UpperLimit = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Energy.CEnergyConst)(this)).CycleMinutes = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Energy.CEnergyConst)(this)).CompensateItem = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Energy.CEnergyConst)(this)).CompensateItemCnt = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CEnergyConst DeserializeCEnergyConst(ByteBuf _buf)
		{
			return new CEnergyConst(_buf);
		}

		public override int GetTypeId()
		{
			return -382503170;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[9];
			array[0] = "{ UpperLimit:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.Energy.CEnergyConst)(this)).UpperLimit.ToString();
			array[2] = ",CycleMinutes:";
			array[3] = ((cfg.Energy.CEnergyConst)(this)).CycleMinutes.ToString();
			array[4] = ",CompensateItem:";
			array[5] = ((cfg.Energy.CEnergyConst)(this)).CompensateItem.ToString();
			array[6] = ",CompensateItemCnt:";
			array[7] = ((cfg.Energy.CEnergyConst)(this)).CompensateItemCnt.ToString();
			array[8] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
