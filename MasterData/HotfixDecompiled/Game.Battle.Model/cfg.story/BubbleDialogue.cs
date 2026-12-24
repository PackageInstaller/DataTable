namespace cfg.story
{
	[Serializable]
	[Name("", 0)]
	public sealed class BubbleDialogue : BeanBase
	{
		[fsSerializeAs("ID")]
		[LubanName("ID")]
		private int __ID;

		[fsSerializeAs("ScheduleID")]
		[LubanName("ScheduleID")]
		private int __ScheduleID;

		[fsSerializeAs("Stage")]
		[LubanName("Stage")]
		private cfg.Cultivation.EActionStage __Stage;

		[fsSerializeAs("Type")]
		[LubanName("Type")]
		private cfg.bubbleDialogue.Type __Type;

		[fsSerializeAs("Position")]
		[LubanName("Position")]
		private cfg.bubbleDialogue.Position __Position;

		[fsSerializeAs("Charater")]
		[LubanName("Charater")]
		private int __Charater;

		[fsSerializeAs("Condition")]
		[LubanName("Condition")]
		private cfg.bubbleDialogue.Condition __Condition;

		[fsSerializeAs("ConditionParam")]
		[LubanName("ConditionParam")]
		private string __ConditionParam;

		[fsSerializeAs("Priority")]
		[LubanName("Priority")]
		private int __Priority;

		[fsSerializeAs("Text")]
		[LubanName("Text")]
		private int __Text;

		[fsSerializeAs("WwiseID")]
		[LubanName("WwiseID")]
		private string __WwiseID;

		[fsSerializeAs("DelayTime")]
		[LubanName("DelayTime")]
		private int __DelayTime;

		[fsSerializeAs("Time")]
		[LubanName("Time")]
		private int __Time;

		[fsSerializeAs("Memo")]
		[LubanName("Memo")]
		private string __Memo;

		public const int __ID__ = -609228611;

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

		public int ScheduleID
		{
			get
			{
				return __ScheduleID;
			}
			set
			{
				__ScheduleID = value;
			}
		}

		public cfg.Cultivation.EActionStage Stage
		{
			get
			{
				return __Stage;
			}
			set
			{
				__Stage = value;
			}
		}

		public cfg.bubbleDialogue.Type Type
		{
			get
			{
				return __Type;
			}
			set
			{
				__Type = value;
			}
		}

		public cfg.bubbleDialogue.Position Position
		{
			get
			{
				return __Position;
			}
			set
			{
				__Position = value;
			}
		}

		public int Charater
		{
			get
			{
				return __Charater;
			}
			set
			{
				__Charater = value;
			}
		}

		public cfg.bubbleDialogue.Condition Condition
		{
			get
			{
				return __Condition;
			}
			set
			{
				__Condition = value;
			}
		}

		public string ConditionParam
		{
			get
			{
				return __ConditionParam;
			}
			set
			{
				__ConditionParam = value;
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

		public int Text
		{
			get
			{
				return __Text;
			}
			set
			{
				__Text = value;
			}
		}

		public string WwiseID
		{
			get
			{
				return __WwiseID;
			}
			set
			{
				__WwiseID = value;
			}
		}

		public int DelayTime
		{
			get
			{
				return __DelayTime;
			}
			set
			{
				__DelayTime = value;
			}
		}

		public int Time
		{
			get
			{
				return __Time;
			}
			set
			{
				__Time = value;
			}
		}

		public string Memo
		{
			get
			{
				return __Memo;
			}
			set
			{
				__Memo = value;
			}
		}

		public BubbleDialogue(ByteBuf _buf)
		{
			((BubbleDialogue)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((BubbleDialogue)(this)).ScheduleID = (((ByteBuf)(_buf)).ReadInt());
			((BubbleDialogue)(this)).Stage = (cfg.Cultivation.EActionStage)(((ByteBuf)(_buf)).ReadInt());
			((BubbleDialogue)(this)).Type = (cfg.bubbleDialogue.Type)(((ByteBuf)(_buf)).ReadInt());
			((BubbleDialogue)(this)).Position = (cfg.bubbleDialogue.Position)(((ByteBuf)(_buf)).ReadInt());
			((BubbleDialogue)(this)).Charater = (((ByteBuf)(_buf)).ReadInt());
			((BubbleDialogue)(this)).Condition = (cfg.bubbleDialogue.Condition)(((ByteBuf)(_buf)).ReadInt());
			((BubbleDialogue)(this)).ConditionParam = (string)(((ByteBuf)(_buf)).ReadString());
			((BubbleDialogue)(this)).Priority = (((ByteBuf)(_buf)).ReadInt());
			((BubbleDialogue)(this)).Text = (((ByteBuf)(_buf)).ReadInt());
			((BubbleDialogue)(this)).WwiseID = (string)(((ByteBuf)(_buf)).ReadString());
			((BubbleDialogue)(this)).DelayTime = (((ByteBuf)(_buf)).ReadInt());
			((BubbleDialogue)(this)).Time = (((ByteBuf)(_buf)).ReadInt());
			((BubbleDialogue)(this)).Memo = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((BubbleDialogue)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((BubbleDialogue)(this)).ScheduleID = (((ByteBuf)(_buf)).ReadInt());
			((BubbleDialogue)(this)).Stage = (cfg.Cultivation.EActionStage)(((ByteBuf)(_buf)).ReadInt());
			((BubbleDialogue)(this)).Type = (cfg.bubbleDialogue.Type)(((ByteBuf)(_buf)).ReadInt());
			((BubbleDialogue)(this)).Position = (cfg.bubbleDialogue.Position)(((ByteBuf)(_buf)).ReadInt());
			((BubbleDialogue)(this)).Charater = (((ByteBuf)(_buf)).ReadInt());
			((BubbleDialogue)(this)).Condition = (cfg.bubbleDialogue.Condition)(((ByteBuf)(_buf)).ReadInt());
			((BubbleDialogue)(this)).ConditionParam = (string)(((ByteBuf)(_buf)).ReadString());
			((BubbleDialogue)(this)).Priority = (((ByteBuf)(_buf)).ReadInt());
			((BubbleDialogue)(this)).Text = (((ByteBuf)(_buf)).ReadInt());
			((BubbleDialogue)(this)).WwiseID = (string)(((ByteBuf)(_buf)).ReadString());
			((BubbleDialogue)(this)).DelayTime = (((ByteBuf)(_buf)).ReadInt());
			((BubbleDialogue)(this)).Time = (((ByteBuf)(_buf)).ReadInt());
			((BubbleDialogue)(this)).Memo = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static BubbleDialogue DeserializeBubbleDialogue(ByteBuf _buf)
		{
			return new BubbleDialogue(_buf);
		}

		public override int GetTypeId()
		{
			return -609228611;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[ExprUtility.Xor((886044102), (886044123))];
			array[0] = "{ ID:";
			array[1] = ((BubbleDialogue)(this)).ID.ToString();
			array[2] = ",ScheduleID:";
			array[3] = ((BubbleDialogue)(this)).ScheduleID.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",Stage:";
			array[5] = ((BubbleDialogue)(this)).Stage.ToString();
			array[6] = ",Type:";
			array[7] = ((BubbleDialogue)(this)).Type.ToString();
			array[8] = ",Position:";
			array[9] = ((BubbleDialogue)(this)).Position.ToString();
			array[10] = ",Charater:";
			array[11] = ((BubbleDialogue)(this)).Charater.ToString();
			array[12] = ",Condition:";
			array[13] = ((BubbleDialogue)(this)).Condition.ToString();
			array[14] = ",ConditionParam:";
			array[0x7FE0CA88 ^ 2145438343] = ((BubbleDialogue)(this)).ConditionParam;
			array[16] = ",Priority:";
			array[17] = ((BubbleDialogue)(this)).Priority.ToString();
			array[18] = ",Text:";
			array[19] = ((BubbleDialogue)(this)).Text.ToString();
			array[20] = ",WwiseID:";
			array[21] = ((BubbleDialogue)(this)).WwiseID;
			array[22] = ",DelayTime:";
			array[23] = ((BubbleDialogue)(this)).DelayTime.ToString();
			array[24] = ",Time:";
			array[25] = ((BubbleDialogue)(this)).Time.ToString();
			array[ExprUtility.Add((2138361805), (-2138361779))] = ",Memo:";
			array[0x663CB294 ^ 1715253903] = ((BubbleDialogue)(this)).Memo;
			array[28] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
