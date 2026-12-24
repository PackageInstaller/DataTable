namespace cfg.Cultivation
{
	[Serializable]
	public sealed class ScriptResultCfg : BeanBase
	{
		[fsSerializeAs("ScriptResultID")]
		[LubanName("ScriptResultID")]
		private int __ScriptResultID;

		[fsSerializeAs("ResultType")]
		[LubanName("ResultType")]
		private ScriptEndType __ResultType;

		[fsSerializeAs("Priority")]
		[LubanName("Priority")]
		private int __Priority;

		[fsSerializeAs("PassType")]
		[LubanName("PassType")]
		private ScriptPassType __PassType;

		[fsSerializeAs("ResultCondition")]
		[LubanName("ResultCondition")]
		private cfg.LogicCondition.ConditionBase __ResultCondition;

		[fsSerializeAs("LogicID")]
		[LubanName("LogicID")]
		private int __LogicID;

		[fsSerializeAs("ItemId")]
		[LubanName("ItemId")]
		private int __ItemId;

		[fsSerializeAs("IpId")]
		[LubanName("IpId")]
		private cfg.ip_character.IPCharacterEnum __IpId;

		[fsSerializeAs("TagDesc")]
		[LubanName("TagDesc")]
		private int __TagDesc;

		[fsSerializeAs("ItemCount")]
		[LubanName("ItemCount")]
		private int __ItemCount;

		public const int __ID__ = 2041394044;

		public int ScriptResultID
		{
			get
			{
				return __ScriptResultID;
			}
			set
			{
				__ScriptResultID = value;
			}
		}

		public ScriptEndType ResultType
		{
			get
			{
				return __ResultType;
			}
			set
			{
				__ResultType = value;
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

		public ScriptPassType PassType
		{
			get
			{
				return __PassType;
			}
			set
			{
				__PassType = value;
			}
		}

		public cfg.LogicCondition.ConditionBase ResultCondition
		{
			get
			{
				return __ResultCondition;
			}
			set
			{
				__ResultCondition = value;
			}
		}

		public int LogicID
		{
			get
			{
				return __LogicID;
			}
			set
			{
				__LogicID = value;
			}
		}

		public int ItemId
		{
			get
			{
				return __ItemId;
			}
			set
			{
				__ItemId = value;
			}
		}

		public cfg.ip_character.IPCharacterEnum IpId
		{
			get
			{
				return __IpId;
			}
			set
			{
				__IpId = value;
			}
		}

		public int TagDesc
		{
			get
			{
				return __TagDesc;
			}
			set
			{
				__TagDesc = value;
			}
		}

		public int ItemCount
		{
			get
			{
				return __ItemCount;
			}
			set
			{
				__ItemCount = value;
			}
		}

		public ScriptResultCfg(ByteBuf _buf)
		{
			((cfg.Cultivation.ScriptResultCfg)(this)).ScriptResultID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.ScriptResultCfg)(this)).ResultType = (cfg.Cultivation.ScriptEndType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.ScriptResultCfg)(this)).Priority = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.ScriptResultCfg)(this)).PassType = (cfg.Cultivation.ScriptPassType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.ScriptResultCfg)(this)).ResultCondition = (cfg.LogicCondition.ConditionBase)(cfg.LogicCondition.ConditionBase.DeserializeConditionBase((ByteBuf)(_buf)));
			((cfg.Cultivation.ScriptResultCfg)(this)).LogicID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.ScriptResultCfg)(this)).ItemId = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.ScriptResultCfg)(this)).IpId = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.ScriptResultCfg)(this)).TagDesc = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.ScriptResultCfg)(this)).ItemCount = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.Cultivation.ScriptResultCfg)(this)).ScriptResultID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.ScriptResultCfg)(this)).ResultType = (cfg.Cultivation.ScriptEndType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.ScriptResultCfg)(this)).Priority = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.ScriptResultCfg)(this)).PassType = (cfg.Cultivation.ScriptPassType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.ScriptResultCfg)(this)).ResultCondition = (cfg.LogicCondition.ConditionBase)(cfg.LogicCondition.ConditionBase.DeserializeConditionBase((ByteBuf)(_buf)));
			((cfg.Cultivation.ScriptResultCfg)(this)).LogicID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.ScriptResultCfg)(this)).ItemId = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.ScriptResultCfg)(this)).IpId = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.ScriptResultCfg)(this)).TagDesc = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.ScriptResultCfg)(this)).ItemCount = (((ByteBuf)(_buf)).ReadInt());
		}

		public static ScriptResultCfg DeserializeScriptResultCfg(ByteBuf _buf)
		{
			return new ScriptResultCfg(_buf);
		}

		public override int GetTypeId()
		{
			return 2041394044;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			int num = 0;
			cfg.LogicCondition.ConditionBase conditionBase = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 1:
					((cfg.LogicCondition.ConditionBase)(conditionBase)).Resolve((Dictionary<string, object>)(_tables));
					return;
				}
				cfg.LogicCondition.ConditionBase conditionBase2 = ((cfg.Cultivation.ScriptResultCfg)(this)).ResultCondition;
				if (conditionBase2 == null)
				{
					conditionBase = conditionBase2;
					num = 2;
				}
				else
				{
					conditionBase = conditionBase2;
					num = 1;
				}
			}
		}

		public void TranslateText(Func<string, string, string> translator)
		{
			int num = 0;
			cfg.LogicCondition.ConditionBase conditionBase = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 2:
					((cfg.LogicCondition.ConditionBase)(conditionBase)).TranslateText((Func<string, string, string>)(translator));
					return;
				}
				cfg.LogicCondition.ConditionBase conditionBase2 = ((cfg.Cultivation.ScriptResultCfg)(this)).ResultCondition;
				if (conditionBase2 == null)
				{
					conditionBase = conditionBase2;
					num = 1;
				}
				else
				{
					conditionBase = conditionBase2;
					num = 2;
				}
			}
		}

		public override string ToString()
		{
			int num = 2;
			string[] array5 = default;
			string[] array7 = default;
			int num4 = default;
			cfg.LogicCondition.ConditionBase conditionBase = default;
			string[] array2 = default;
			string[] array3 = default;
			int num2 = default;
			object obj = default;
			while (true)
			{
				string[] array4;
				string[] array6;
				int num3;
				object obj2;
				switch (num)
				{
				case 3:
					array4 = array5;
					array6 = array7;
					num3 = num4;
					obj2 = null;
					goto IL_0163;
				case 1:
					array4 = array5;
					array6 = array7;
					num3 = num4;
					obj2 = conditionBase.ToString();
					goto IL_0163;
				case 0:
					{
						string[] array = array2;
						array3[num2] = (string)obj;
						array[10] = ",LogicID:";
						array[11] = ((cfg.Cultivation.ScriptResultCfg)(this)).LogicID.ToString();
						array[12] = ",ItemId:";
						array[13] = ((cfg.Cultivation.ScriptResultCfg)(this)).ItemId.ToString();
						array[14] = ",IpId:";
						array[0x7FE0CA88 ^ 2145438343] = ((cfg.Cultivation.ScriptResultCfg)(this)).IpId.ToString();
						array[16] = ",TagDesc:";
						array[17] = ((cfg.Cultivation.ScriptResultCfg)(this)).TagDesc.ToString();
						array[18] = ",ItemCount:";
						array[19] = ((cfg.Cultivation.ScriptResultCfg)(this)).ItemCount.ToString();
						array[20] = ",}";
						return string.Concat(array);
					}
					IL_0163:
					obj = obj2;
					num2 = num3;
					array3 = array6;
					array2 = array4;
					num = 0;
					continue;
				}
				string[] array8 = new string[21];
				array8[0] = "{ ScriptResultID:";
				array8[1] = ((cfg.Cultivation.ScriptResultCfg)(this)).ScriptResultID.ToString();
				array8[2] = ",ResultType:";
				array8[3] = ((cfg.Cultivation.ScriptResultCfg)(this)).ResultType.ToString();
				array8[ExprUtility.Add((2018297415), (-2018297411))] = ",Priority:";
				array8[5] = ((cfg.Cultivation.ScriptResultCfg)(this)).Priority.ToString();
				array8[6] = ",PassType:";
				array8[7] = ((cfg.Cultivation.ScriptResultCfg)(this)).PassType.ToString();
				array8[8] = ",ResultCondition:";
				int num5 = 9;
				cfg.LogicCondition.ConditionBase conditionBase2 = ((cfg.Cultivation.ScriptResultCfg)(this)).ResultCondition;
				if (conditionBase2 == null)
				{
					conditionBase = conditionBase2;
					num4 = num5;
					array7 = array8;
					array5 = array8;
					num = 3;
				}
				else
				{
					conditionBase = conditionBase2;
					num4 = num5;
					array7 = array8;
					array5 = array8;
					num = 1;
				}
			}
		}

		public string DisplayName()
		{
			return ((cfg.Cultivation.ScriptResultCfg)(this)).TagDesc.ToString();
		}
	}
}
