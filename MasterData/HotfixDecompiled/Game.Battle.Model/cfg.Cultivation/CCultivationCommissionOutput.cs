namespace cfg.Cultivation
{
	[Serializable]
	[Name("", 0)]
	public sealed class CCultivationCommissionOutput : BeanBase
	{
		[fsSerializeAs("ScriptID")]
		[LubanName("ScriptID")]
		private int __ScriptID;

		[fsSerializeAs("Difficulty")]
		[LubanName("Difficulty")]
		private int __Difficulty;

		[fsSerializeAs("GiveAssistCardExp")]
		[LubanName("GiveAssistCardExp")]
		private int __GiveAssistCardExp;

		[fsSerializeAs("DurabilityGet")]
		[LubanName("DurabilityGet")]
		private int __DurabilityGet;

		public const int __ID__ = 1795558839;

		public int ScriptID
		{
			get
			{
				return __ScriptID;
			}
			set
			{
				__ScriptID = value;
			}
		}

		public int Difficulty
		{
			get
			{
				return __Difficulty;
			}
			set
			{
				__Difficulty = value;
			}
		}

		public int GiveAssistCardExp
		{
			get
			{
				return __GiveAssistCardExp;
			}
			set
			{
				__GiveAssistCardExp = value;
			}
		}

		public int DurabilityGet
		{
			get
			{
				return __DurabilityGet;
			}
			set
			{
				__DurabilityGet = value;
			}
		}

		public CCultivationCommissionOutput(ByteBuf _buf)
		{
			((cfg.Cultivation.CCultivationCommissionOutput)(this)).ScriptID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CCultivationCommissionOutput)(this)).Difficulty = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CCultivationCommissionOutput)(this)).GiveAssistCardExp = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CCultivationCommissionOutput)(this)).DurabilityGet = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.Cultivation.CCultivationCommissionOutput)(this)).ScriptID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CCultivationCommissionOutput)(this)).Difficulty = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CCultivationCommissionOutput)(this)).GiveAssistCardExp = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CCultivationCommissionOutput)(this)).DurabilityGet = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CCultivationCommissionOutput DeserializeCCultivationCommissionOutput(ByteBuf _buf)
		{
			return new CCultivationCommissionOutput(_buf);
		}

		public override int GetTypeId()
		{
			return 1795558839;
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
			array[0] = "{ ScriptID:";
			array[1] = ((cfg.Cultivation.CCultivationCommissionOutput)(this)).ScriptID.ToString();
			array[2] = ",Difficulty:";
			array[3] = ((cfg.Cultivation.CCultivationCommissionOutput)(this)).Difficulty.ToString();
			array[4] = ",GiveAssistCardExp:";
			array[5] = ((cfg.Cultivation.CCultivationCommissionOutput)(this)).GiveAssistCardExp.ToString();
			array[6] = ",DurabilityGet:";
			array[7] = ((cfg.Cultivation.CCultivationCommissionOutput)(this)).DurabilityGet.ToString();
			array[8] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
