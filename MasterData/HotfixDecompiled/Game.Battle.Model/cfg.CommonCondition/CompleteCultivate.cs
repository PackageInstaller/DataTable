namespace cfg.CommonCondition
{
	[Serializable]
	[Name("完成养成剧本", 0)]
	public sealed class CompleteCultivate : CultivationConditionBase
	{
		[fsSerializeAs("ScriptID")]
		[LubanName("ScriptID")]
		private int __ScriptID;

		[fsSerializeAs("ScheduleType")]
		[LubanName("ScheduleType")]
		private int __ScheduleType;

		[fsSerializeAs("ScheduleSubID")]
		[LubanName("ScheduleSubID")]
		private int __ScheduleSubID;

		[fsSerializeAs("FinishType")]
		[LubanName("FinishType")]
		private int __FinishType;

		[fsSerializeAs("FinishNum")]
		[LubanName("FinishNum")]
		private int __FinishNum;

		[fsSerializeAs("Difficulty")]
		[LubanName("Difficulty")]
		private int __Difficulty;

		public const int __ID__ = 764631188;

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

		public int ScheduleType
		{
			get
			{
				return __ScheduleType;
			}
			set
			{
				__ScheduleType = value;
			}
		}

		public int ScheduleSubID
		{
			get
			{
				return __ScheduleSubID;
			}
			set
			{
				__ScheduleSubID = value;
			}
		}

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

		public CompleteCultivate(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonCondition.CompleteCultivate)(this)).ScriptID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.CompleteCultivate)(this)).ScheduleType = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.CompleteCultivate)(this)).ScheduleSubID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.CompleteCultivate)(this)).FinishType = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.CompleteCultivate)(this)).FinishNum = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.CompleteCultivate)(this)).Difficulty = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonCondition.CompleteCultivate)(this)).ScriptID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.CompleteCultivate)(this)).ScheduleType = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.CompleteCultivate)(this)).ScheduleSubID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.CompleteCultivate)(this)).FinishType = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.CompleteCultivate)(this)).FinishNum = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.CompleteCultivate)(this)).Difficulty = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CompleteCultivate DeserializeCompleteCultivate(ByteBuf _buf)
		{
			return new CompleteCultivate(_buf);
		}

		public override int GetTypeId()
		{
			return 764631188;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.CommonCondition.CultivationConditionBase)(this)).Resolve((Dictionary<string, object>)(_tables));
			((cfg.CommonCondition.CompleteCultivate)(this)).ScriptID_Ref = (cfg.Cultivation.CCultivationScript)(((cfg.Cultivation.TbCultivationScript)(_tables["Cultivation.TbCultivationScript"] as cfg.Cultivation.TbCultivationScript)).GetOrDefault((((cfg.CommonCondition.CompleteCultivate)(this)).ScriptID)));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.CommonCondition.CultivationConditionBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[13];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ ScriptID:";
			array[1] = ((cfg.CommonCondition.CompleteCultivate)(this)).ScriptID.ToString();
			array[2] = ",ScheduleType:";
			array[3] = ((cfg.CommonCondition.CompleteCultivate)(this)).ScheduleType.ToString();
			array[4] = ",ScheduleSubID:";
			array[5] = ((cfg.CommonCondition.CompleteCultivate)(this)).ScheduleSubID.ToString();
			array[6] = ",FinishType:";
			array[7] = ((cfg.CommonCondition.CompleteCultivate)(this)).FinishType.ToString();
			array[8] = ",FinishNum:";
			array[9] = ((cfg.CommonCondition.CompleteCultivate)(this)).FinishNum.ToString();
			array[ExprUtility.Add((-201418147), (201418157))] = ",Difficulty:";
			array[ExprUtility.Multiply((-1698596379), (-1555418321))] = ((cfg.CommonCondition.CompleteCultivate)(this)).Difficulty.ToString();
			array[12] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
