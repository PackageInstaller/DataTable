namespace cfg.VoiceBattle
{
	[Serializable]
	[Name("战斗音效", 0)]
	public sealed class VVoiceBattle : BeanBase
	{
		[fsSerializeAs("NodeID")]
		[LubanName("NodeID")]
		private int __NodeID;

		[fsSerializeAs("TriggerPoint")]
		[LubanName("TriggerPoint")]
		private int __TriggerPoint;

		[fsSerializeAs("Duration")]
		[LubanName("Duration")]
		private int __Duration;

		[fsSerializeAs("Count")]
		[LubanName("Count")]
		private int __Count;

		[fsSerializeAs("ReviseCount")]
		[LubanName("ReviseCount")]
		private int __ReviseCount;

		[fsSerializeAs("Probability")]
		[LubanName("Probability")]
		private int __Probability;

		[fsSerializeAs("ProbabilityRevise")]
		[LubanName("ProbabilityRevise")]
		private int __ProbabilityRevise;

		[fsSerializeAs("QueueUp")]
		[LubanName("QueueUp")]
		private int __QueueUp;

		[fsSerializeAs("QueueRevise")]
		[LubanName("QueueRevise")]
		private string __QueueRevise;

		[fsSerializeAs("ForcedInsert")]
		[LubanName("ForcedInsert")]
		private int __ForcedInsert;

		[fsSerializeAs("Priority")]
		[LubanName("Priority")]
		private int __Priority;

		[fsSerializeAs("PriorityRevise")]
		[LubanName("PriorityRevise")]
		private int __PriorityRevise;

		[fsSerializeAs("PriorityReviseLevel")]
		[LubanName("PriorityReviseLevel")]
		private int __PriorityReviseLevel;

		[fsSerializeAs("TriggerCooling")]
		[LubanName("TriggerCooling")]
		private int __TriggerCooling;

		[fsSerializeAs("SoundType")]
		[LubanName("SoundType")]
		private ESoundType __SoundType;

		[fsSerializeAs("SoundFollowType")]
		[LubanName("SoundFollowType")]
		private ESoundFollowType __SoundFollowType;

		[fsSerializeAs("FadeOutTime")]
		[LubanName("FadeOutTime")]
		private int __FadeOutTime;

		[fsSerializeAs("FadeOutCurve")]
		[LubanName("FadeOutCurve")]
		private int __FadeOutCurve;

		[fsSerializeAs("WwiseEventName")]
		[LubanName("WwiseEventName")]
		private string __WwiseEventName;

		[fsSerializeAs("WwiseBank")]
		[LubanName("WwiseBank")]
		private string __WwiseBank;

		public const int __ID__ = 1061500248;

		public int NodeID
		{
			get
			{
				return __NodeID;
			}
			set
			{
				__NodeID = value;
			}
		}

		public int TriggerPoint
		{
			get
			{
				return __TriggerPoint;
			}
			set
			{
				__TriggerPoint = value;
			}
		}

		public int Duration
		{
			get
			{
				return __Duration;
			}
			set
			{
				__Duration = value;
			}
		}

		public int Count
		{
			get
			{
				return __Count;
			}
			set
			{
				__Count = value;
			}
		}

		public int ReviseCount
		{
			get
			{
				return __ReviseCount;
			}
			set
			{
				__ReviseCount = value;
			}
		}

		public int Probability
		{
			get
			{
				return __Probability;
			}
			set
			{
				__Probability = value;
			}
		}

		public int ProbabilityRevise
		{
			get
			{
				return __ProbabilityRevise;
			}
			set
			{
				__ProbabilityRevise = value;
			}
		}

		public int QueueUp
		{
			get
			{
				return __QueueUp;
			}
			set
			{
				__QueueUp = value;
			}
		}

		public string QueueRevise
		{
			get
			{
				return __QueueRevise;
			}
			set
			{
				__QueueRevise = value;
			}
		}

		public int ForcedInsert
		{
			get
			{
				return __ForcedInsert;
			}
			set
			{
				__ForcedInsert = value;
			}
		}

		public int Priority
		{
			get
			{
				return __Priority;
			}
			set
			{
				__Priority = value;
			}
		}

		public int PriorityRevise
		{
			get
			{
				return __PriorityRevise;
			}
			set
			{
				__PriorityRevise = value;
			}
		}

		public int PriorityReviseLevel
		{
			get
			{
				return __PriorityReviseLevel;
			}
			set
			{
				__PriorityReviseLevel = value;
			}
		}

		public int TriggerCooling
		{
			get
			{
				return __TriggerCooling;
			}
			set
			{
				__TriggerCooling = value;
			}
		}

		public ESoundType SoundType
		{
			get
			{
				return __SoundType;
			}
			set
			{
				__SoundType = value;
			}
		}

		public ESoundFollowType SoundFollowType
		{
			get
			{
				return __SoundFollowType;
			}
			set
			{
				__SoundFollowType = value;
			}
		}

		public int FadeOutTime
		{
			get
			{
				return __FadeOutTime;
			}
			set
			{
				__FadeOutTime = value;
			}
		}

		public int FadeOutCurve
		{
			get
			{
				return __FadeOutCurve;
			}
			set
			{
				__FadeOutCurve = value;
			}
		}

		public string WwiseEventName
		{
			get
			{
				return __WwiseEventName;
			}
			set
			{
				__WwiseEventName = value;
			}
		}

		public string WwiseBank
		{
			get
			{
				return __WwiseBank;
			}
			set
			{
				__WwiseBank = value;
			}
		}

		public VVoiceBattle(ByteBuf _buf)
		{
			((VVoiceBattle)(this)).NodeID = (((ByteBuf)(_buf)).ReadInt());
			((VVoiceBattle)(this)).TriggerPoint = (((ByteBuf)(_buf)).ReadInt());
			((VVoiceBattle)(this)).Duration = (((ByteBuf)(_buf)).ReadInt());
			((VVoiceBattle)(this)).Count = (((ByteBuf)(_buf)).ReadInt());
			((VVoiceBattle)(this)).ReviseCount = (((ByteBuf)(_buf)).ReadInt());
			((VVoiceBattle)(this)).Probability = (((ByteBuf)(_buf)).ReadInt());
			((VVoiceBattle)(this)).ProbabilityRevise = (((ByteBuf)(_buf)).ReadInt());
			((VVoiceBattle)(this)).QueueUp = (((ByteBuf)(_buf)).ReadInt());
			((VVoiceBattle)(this)).QueueRevise = (string)(((ByteBuf)(_buf)).ReadString());
			((VVoiceBattle)(this)).ForcedInsert = (((ByteBuf)(_buf)).ReadInt());
			((VVoiceBattle)(this)).Priority = (((ByteBuf)(_buf)).ReadInt());
			((VVoiceBattle)(this)).PriorityRevise = (((ByteBuf)(_buf)).ReadInt());
			((VVoiceBattle)(this)).PriorityReviseLevel = (((ByteBuf)(_buf)).ReadInt());
			((VVoiceBattle)(this)).TriggerCooling = (((ByteBuf)(_buf)).ReadInt());
			((VVoiceBattle)(this)).SoundType = (cfg.VoiceBattle.ESoundType)(((ByteBuf)(_buf)).ReadInt());
			((VVoiceBattle)(this)).SoundFollowType = (cfg.VoiceBattle.ESoundFollowType)(((ByteBuf)(_buf)).ReadInt());
			((VVoiceBattle)(this)).FadeOutTime = (((ByteBuf)(_buf)).ReadInt());
			((VVoiceBattle)(this)).FadeOutCurve = (((ByteBuf)(_buf)).ReadInt());
			((VVoiceBattle)(this)).WwiseEventName = (string)(((ByteBuf)(_buf)).ReadString());
			((VVoiceBattle)(this)).WwiseBank = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((VVoiceBattle)(this)).NodeID = (((ByteBuf)(_buf)).ReadInt());
			((VVoiceBattle)(this)).TriggerPoint = (((ByteBuf)(_buf)).ReadInt());
			((VVoiceBattle)(this)).Duration = (((ByteBuf)(_buf)).ReadInt());
			((VVoiceBattle)(this)).Count = (((ByteBuf)(_buf)).ReadInt());
			((VVoiceBattle)(this)).ReviseCount = (((ByteBuf)(_buf)).ReadInt());
			((VVoiceBattle)(this)).Probability = (((ByteBuf)(_buf)).ReadInt());
			((VVoiceBattle)(this)).ProbabilityRevise = (((ByteBuf)(_buf)).ReadInt());
			((VVoiceBattle)(this)).QueueUp = (((ByteBuf)(_buf)).ReadInt());
			((VVoiceBattle)(this)).QueueRevise = (string)(((ByteBuf)(_buf)).ReadString());
			((VVoiceBattle)(this)).ForcedInsert = (((ByteBuf)(_buf)).ReadInt());
			((VVoiceBattle)(this)).Priority = (((ByteBuf)(_buf)).ReadInt());
			((VVoiceBattle)(this)).PriorityRevise = (((ByteBuf)(_buf)).ReadInt());
			((VVoiceBattle)(this)).PriorityReviseLevel = (((ByteBuf)(_buf)).ReadInt());
			((VVoiceBattle)(this)).TriggerCooling = (((ByteBuf)(_buf)).ReadInt());
			((VVoiceBattle)(this)).SoundType = (cfg.VoiceBattle.ESoundType)(((ByteBuf)(_buf)).ReadInt());
			((VVoiceBattle)(this)).SoundFollowType = (cfg.VoiceBattle.ESoundFollowType)(((ByteBuf)(_buf)).ReadInt());
			((VVoiceBattle)(this)).FadeOutTime = (((ByteBuf)(_buf)).ReadInt());
			((VVoiceBattle)(this)).FadeOutCurve = (((ByteBuf)(_buf)).ReadInt());
			((VVoiceBattle)(this)).WwiseEventName = (string)(((ByteBuf)(_buf)).ReadString());
			((VVoiceBattle)(this)).WwiseBank = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static VVoiceBattle DeserializeVVoiceBattle(ByteBuf _buf)
		{
			return new VVoiceBattle(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Add((-1575920165), (-1657546883));
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[ExprUtility.Add((589979090), (-589979049))];
			array[0] = "{ NodeID:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((VVoiceBattle)(this)).NodeID.ToString();
			array[2] = ",TriggerPoint:";
			array[3] = ((VVoiceBattle)(this)).TriggerPoint.ToString();
			array[4] = ",Duration:";
			array[5] = ((VVoiceBattle)(this)).Duration.ToString();
			array[6] = ",Count:";
			array[7] = ((VVoiceBattle)(this)).Count.ToString();
			array[8] = ",ReviseCount:";
			array[9] = ((VVoiceBattle)(this)).ReviseCount.ToString();
			array[ExprUtility.Add((-201418147), (201418157))] = ",Probability:";
			array[11] = ((VVoiceBattle)(this)).Probability.ToString();
			array[12] = ",ProbabilityRevise:";
			array[13] = ((VVoiceBattle)(this)).ProbabilityRevise.ToString();
			array[ExprUtility.Add((1343776737), (-1343776723))] = ",QueueUp:";
			array[0x7FE0CA88 ^ 2145438343] = ((VVoiceBattle)(this)).QueueUp.ToString();
			array[16] = ",QueueRevise:";
			array[17] = ((VVoiceBattle)(this)).QueueRevise;
			array[18] = ",ForcedInsert:";
			array[19] = ((VVoiceBattle)(this)).ForcedInsert.ToString();
			array[20] = ",Priority:";
			array[21] = ((VVoiceBattle)(this)).Priority.ToString();
			array[22] = ",PriorityRevise:";
			array[23] = ((VVoiceBattle)(this)).PriorityRevise.ToString();
			array[24] = ",PriorityReviseLevel:";
			array[25] = ((VVoiceBattle)(this)).PriorityReviseLevel.ToString();
			array[ExprUtility.Add((2138361805), (-2138361779))] = ",TriggerCooling:";
			array[0x663CB294 ^ 1715253903] = ((VVoiceBattle)(this)).TriggerCooling.ToString();
			array[28] = ",SoundType:";
			array[ExprUtility.Xor((886044102), (886044123))] = ((VVoiceBattle)(this)).SoundType.ToString();
			array[ExprUtility.Xor((597055633), (597055631))] = ",SoundFollowType:";
			array[31] = ((VVoiceBattle)(this)).SoundFollowType.ToString();
			array[32] = ",FadeOutTime:";
			array[33] = ((VVoiceBattle)(this)).FadeOutTime.ToString();
			array[34] = ",FadeOutCurve:";
			array[35] = ((VVoiceBattle)(this)).FadeOutCurve.ToString();
			array[36] = ",WwiseEventName:";
			array[37] = ((VVoiceBattle)(this)).WwiseEventName;
			array[38] = ",WwiseBank:";
			array[39] = ((VVoiceBattle)(this)).WwiseBank;
			array[40] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((VVoiceBattle)(this)).WwiseEventName.ToString();
		}
	}
}
