namespace cfg.CommonCondition
{
	[Serializable]
	[Name("使用心得卡", 0)]
	public sealed class UsedCardCommonBattle : CultivationConditionBase
	{
		[fsSerializeAs("ScriptID")]
		[LubanName("ScriptID")]
		private int __ScriptID;

		[fsSerializeAs("ChessID")]
		[LubanName("ChessID")]
		private int __ChessID;

		[fsSerializeAs("FinishNum")]
		[LubanName("FinishNum")]
		private int __FinishNum;

		public const int __ID__ = 42420110;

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

		public cfg.Cultivation.CCultivationScript ScriptID_Ref { get; private set; }

		public int ChessID
		{
			get
			{
				return __ChessID;
			}
			set
			{
				__ChessID = value;
			}
		}

		public int FinishNum
		{
			get
			{
				return __FinishNum;
			}
			set
			{
				__FinishNum = value;
			}
		}

		public UsedCardCommonBattle(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonCondition.UsedCardCommonBattle)(this)).ScriptID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.UsedCardCommonBattle)(this)).ChessID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.UsedCardCommonBattle)(this)).FinishNum = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonCondition.UsedCardCommonBattle)(this)).ScriptID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.UsedCardCommonBattle)(this)).ChessID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.UsedCardCommonBattle)(this)).FinishNum = (((ByteBuf)(_buf)).ReadInt());
		}

		public static UsedCardCommonBattle DeserializeUsedCardCommonBattle(ByteBuf _buf)
		{
			return new UsedCardCommonBattle(_buf);
		}

		public override int GetTypeId()
		{
			return 42420110;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.CommonCondition.CultivationConditionBase)(this)).Resolve((Dictionary<string, object>)(_tables));
			((cfg.CommonCondition.UsedCardCommonBattle)(this)).ScriptID_Ref = (cfg.Cultivation.CCultivationScript)(((cfg.Cultivation.TbCultivationScript)(_tables["Cultivation.TbCultivationScript"] as cfg.Cultivation.TbCultivationScript)).GetOrDefault((((cfg.CommonCondition.UsedCardCommonBattle)(this)).ScriptID)));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.CommonCondition.CultivationConditionBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[7];
			array[0] = "{ ScriptID:";
			array[1] = ((cfg.CommonCondition.UsedCardCommonBattle)(this)).ScriptID.ToString();
			array[2] = ",ChessID:";
			array[3] = ((cfg.CommonCondition.UsedCardCommonBattle)(this)).ChessID.ToString();
			array[4] = ",FinishNum:";
			array[5] = ((cfg.CommonCondition.UsedCardCommonBattle)(this)).FinishNum.ToString();
			array[6] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
