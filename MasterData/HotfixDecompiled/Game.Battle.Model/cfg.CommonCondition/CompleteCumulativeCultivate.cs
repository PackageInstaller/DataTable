namespace cfg.CommonCondition
{
	[Serializable]
	[Name("累计完成养成", 0)]
	public sealed class CompleteCumulativeCultivate : CultivationConditionBase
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

		[fsSerializeAs("FinishNum")]
		[LubanName("FinishNum")]
		private int __FinishNum;

		public const int __ID__ = 71203233;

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

		public CompleteCumulativeCultivate(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonCondition.CompleteCumulativeCultivate)(this)).ScriptID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.CompleteCumulativeCultivate)(this)).ScheduleType = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.CompleteCumulativeCultivate)(this)).ScheduleSubID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.CompleteCumulativeCultivate)(this)).FinishNum = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonCondition.CompleteCumulativeCultivate)(this)).ScriptID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.CompleteCumulativeCultivate)(this)).ScheduleType = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.CompleteCumulativeCultivate)(this)).ScheduleSubID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.CompleteCumulativeCultivate)(this)).FinishNum = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CompleteCumulativeCultivate DeserializeCompleteCumulativeCultivate(ByteBuf _buf)
		{
			return new CompleteCumulativeCultivate(_buf);
		}

		public override int GetTypeId()
		{
			return 71203233;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.CommonCondition.CultivationConditionBase)(this)).Resolve((Dictionary<string, object>)(_tables));
			((cfg.CommonCondition.CompleteCumulativeCultivate)(this)).ScriptID_Ref = (cfg.Cultivation.CCultivationScript)(((cfg.Cultivation.TbCultivationScript)(_tables["Cultivation.TbCultivationScript"] as cfg.Cultivation.TbCultivationScript)).GetOrDefault((((cfg.CommonCondition.CompleteCumulativeCultivate)(this)).ScriptID)));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.CommonCondition.CultivationConditionBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[9];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ ScriptID:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.CommonCondition.CompleteCumulativeCultivate)(this)).ScriptID.ToString();
			array[2] = ",ScheduleType:";
			array[3] = ((cfg.CommonCondition.CompleteCumulativeCultivate)(this)).ScheduleType.ToString();
			array[4] = ",ScheduleSubID:";
			array[5] = ((cfg.CommonCondition.CompleteCumulativeCultivate)(this)).ScheduleSubID.ToString();
			array[6] = ",FinishNum:";
			array[7] = ((cfg.CommonCondition.CompleteCumulativeCultivate)(this)).FinishNum.ToString();
			array[8] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
