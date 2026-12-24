namespace cfg.Loading
{
	[Serializable]
	[Name("", 0)]
	public sealed class CCultivateLoading : BeanBase
	{
		[fsSerializeAs("LoadingID")]
		[LubanName("LoadingID")]
		private int __LoadingID;

		[fsSerializeAs("ScriptID")]
		[LubanName("ScriptID")]
		private int __ScriptID;

		[fsSerializeAs("ScheduleID")]
		[LubanName("ScheduleID")]
		private int __ScheduleID;

		[fsSerializeAs("NextStage")]
		[LubanName("NextStage")]
		private cfg.Cultivation.EScheduleStageType __NextStage;

		[fsSerializeAs("PrevStage")]
		[LubanName("PrevStage")]
		private cfg.Cultivation.EScheduleStageType __PrevStage;

		[fsSerializeAs("UIPath")]
		[LubanName("UIPath")]
		private string __UIPath;

		[fsSerializeAs("AvailableEnterType")]
		[LubanName("AvailableEnterType")]
		private cfg.Cultivation.EScheduleStageEnterType __AvailableEnterType;

		[fsSerializeAs("OverrideSystemLoading")]
		[LubanName("OverrideSystemLoading")]
		private int __OverrideSystemLoading;

		[fsSerializeAs("OverrideSceneLoading")]
		[LubanName("OverrideSceneLoading")]
		private int __OverrideSceneLoading;

		public const int __ID__ = 2133710786;

		public int LoadingID
		{
			get
			{
				return __LoadingID;
			}
			set
			{
				__LoadingID = value;
			}
		}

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

		public cfg.Cultivation.EScheduleStageType NextStage
		{
			get
			{
				return __NextStage;
			}
			set
			{
				__NextStage = value;
			}
		}

		public cfg.Cultivation.EScheduleStageType PrevStage
		{
			get
			{
				return __PrevStage;
			}
			set
			{
				__PrevStage = value;
			}
		}

		public string UIPath
		{
			get
			{
				return __UIPath;
			}
			set
			{
				__UIPath = value;
			}
		}

		public cfg.Cultivation.EScheduleStageEnterType AvailableEnterType
		{
			get
			{
				return __AvailableEnterType;
			}
			set
			{
				__AvailableEnterType = value;
			}
		}

		public int OverrideSystemLoading
		{
			get
			{
				return __OverrideSystemLoading;
			}
			set
			{
				__OverrideSystemLoading = value;
			}
		}

		public int OverrideSceneLoading
		{
			get
			{
				return __OverrideSceneLoading;
			}
			set
			{
				__OverrideSceneLoading = value;
			}
		}

		public CCultivateLoading(ByteBuf _buf)
		{
			((CCultivateLoading)(this)).LoadingID = (((ByteBuf)(_buf)).ReadInt());
			((CCultivateLoading)(this)).ScriptID = (((ByteBuf)(_buf)).ReadInt());
			((CCultivateLoading)(this)).ScheduleID = (((ByteBuf)(_buf)).ReadInt());
			((CCultivateLoading)(this)).NextStage = (cfg.Cultivation.EScheduleStageType)(((ByteBuf)(_buf)).ReadInt());
			((CCultivateLoading)(this)).PrevStage = (cfg.Cultivation.EScheduleStageType)(((ByteBuf)(_buf)).ReadInt());
			((CCultivateLoading)(this)).UIPath = (string)(((ByteBuf)(_buf)).ReadString());
			((CCultivateLoading)(this)).AvailableEnterType = (cfg.Cultivation.EScheduleStageEnterType)(((ByteBuf)(_buf)).ReadInt());
			((CCultivateLoading)(this)).OverrideSystemLoading = (((ByteBuf)(_buf)).ReadInt());
			((CCultivateLoading)(this)).OverrideSceneLoading = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CCultivateLoading)(this)).LoadingID = (((ByteBuf)(_buf)).ReadInt());
			((CCultivateLoading)(this)).ScriptID = (((ByteBuf)(_buf)).ReadInt());
			((CCultivateLoading)(this)).ScheduleID = (((ByteBuf)(_buf)).ReadInt());
			((CCultivateLoading)(this)).NextStage = (cfg.Cultivation.EScheduleStageType)(((ByteBuf)(_buf)).ReadInt());
			((CCultivateLoading)(this)).PrevStage = (cfg.Cultivation.EScheduleStageType)(((ByteBuf)(_buf)).ReadInt());
			((CCultivateLoading)(this)).UIPath = (string)(((ByteBuf)(_buf)).ReadString());
			((CCultivateLoading)(this)).AvailableEnterType = (cfg.Cultivation.EScheduleStageEnterType)(((ByteBuf)(_buf)).ReadInt());
			((CCultivateLoading)(this)).OverrideSystemLoading = (((ByteBuf)(_buf)).ReadInt());
			((CCultivateLoading)(this)).OverrideSceneLoading = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CCultivateLoading DeserializeCCultivateLoading(ByteBuf _buf)
		{
			return new CCultivateLoading(_buf);
		}

		public override int GetTypeId()
		{
			return 2133710786;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[ExprUtility.Add((-603827156), (603827175))];
			array[0] = "{ LoadingID:";
			array[1] = ((CCultivateLoading)(this)).LoadingID.ToString();
			array[2] = ",ScriptID:";
			array[3] = ((CCultivateLoading)(this)).ScriptID.ToString();
			array[4] = ",ScheduleID:";
			array[5] = ((CCultivateLoading)(this)).ScheduleID.ToString();
			array[6] = ",NextStage:";
			array[7] = ((CCultivateLoading)(this)).NextStage.ToString();
			array[8] = ",PrevStage:";
			array[9] = ((CCultivateLoading)(this)).PrevStage.ToString();
			array[ExprUtility.Add((-201418147), (201418157))] = ",UIPath:";
			array[11] = ((CCultivateLoading)(this)).UIPath;
			array[12] = ",AvailableEnterType:";
			array[13] = ((CCultivateLoading)(this)).AvailableEnterType.ToString();
			array[14] = ",OverrideSystemLoading:";
			array[0x7FE0CA88 ^ 2145438343] = ((CCultivateLoading)(this)).OverrideSystemLoading.ToString();
			array[16] = ",OverrideSceneLoading:";
			array[17] = ((CCultivateLoading)(this)).OverrideSceneLoading.ToString();
			array[18] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
