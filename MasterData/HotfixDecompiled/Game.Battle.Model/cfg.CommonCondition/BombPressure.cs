namespace cfg.CommonCondition
{
	[Serializable]
	[Name("爆压次数", 0)]
	public sealed class BombPressure : CultivationConditionBase
	{
		[fsSerializeAs("ScriptID")]
		[LubanName("ScriptID")]
		private int __ScriptID;

		[fsSerializeAs("FinishType")]
		[LubanName("FinishType")]
		private int __FinishType;

		[fsSerializeAs("FinishNum")]
		[LubanName("FinishNum")]
		private int __FinishNum;

		public const int __ID__ = 992952581;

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

		public int FinishType
		{
			get
			{
				return __FinishType;
			}
			set
			{
				__FinishType = value;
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

		public BombPressure(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonCondition.BombPressure)(this)).ScriptID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.BombPressure)(this)).FinishType = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.BombPressure)(this)).FinishNum = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonCondition.BombPressure)(this)).ScriptID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.BombPressure)(this)).FinishType = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.BombPressure)(this)).FinishNum = (((ByteBuf)(_buf)).ReadInt());
		}

		public static BombPressure DeserializeBombPressure(ByteBuf _buf)
		{
			return new BombPressure(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Add((-594887442), (1587840023));
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.CommonCondition.CultivationConditionBase)(this)).Resolve((Dictionary<string, object>)(_tables));
			((cfg.CommonCondition.BombPressure)(this)).ScriptID_Ref = (cfg.Cultivation.CCultivationScript)(((cfg.Cultivation.TbCultivationScript)(_tables["Cultivation.TbCultivationScript"] as cfg.Cultivation.TbCultivationScript)).GetOrDefault((((cfg.CommonCondition.BombPressure)(this)).ScriptID)));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.CommonCondition.CultivationConditionBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[7];
			array[0] = "{ ScriptID:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.CommonCondition.BombPressure)(this)).ScriptID.ToString();
			array[2] = ",FinishType:";
			array[3] = ((cfg.CommonCondition.BombPressure)(this)).FinishType.ToString();
			array[4] = ",FinishNum:";
			array[5] = ((cfg.CommonCondition.BombPressure)(this)).FinishNum.ToString();
			array[6] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
