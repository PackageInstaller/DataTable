namespace cfg.Cultivation
{
	[Serializable]
	public sealed class ScriptUnlockTask : BeanBase
	{
		[fsSerializeAs("TaskID")]
		[LubanName("TaskID")]
		private int __TaskID;

		[fsSerializeAs("TaskCondition")]
		[LubanName("TaskCondition")]
		private cfg.CommonCondition.CultivationConditionBase __TaskCondition;

		[fsSerializeAs("TextID")]
		[LubanName("TextID")]
		private int __TextID;

		public const int __ID__ = -1428352748;

		public int TaskID
		{
			get
			{
				return __TaskID;
			}
			set
			{
				__TaskID = value;
			}
		}

		public cfg.CommonCondition.CultivationConditionBase TaskCondition
		{
			get
			{
				return __TaskCondition;
			}
			set
			{
				__TaskCondition = value;
			}
		}

		public int TextID
		{
			get
			{
				return __TextID;
			}
			set
			{
				__TextID = value;
			}
		}

		public Text TextID_Ref { get; private set; }

		public ScriptUnlockTask(ByteBuf _buf)
		{
			((cfg.Cultivation.ScriptUnlockTask)(this)).TaskID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.ScriptUnlockTask)(this)).TaskCondition = (cfg.CommonCondition.CultivationConditionBase)(cfg.CommonCondition.CultivationConditionBase.DeserializeCultivationConditionBase((ByteBuf)(_buf)));
			((cfg.Cultivation.ScriptUnlockTask)(this)).TextID = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.Cultivation.ScriptUnlockTask)(this)).TaskID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.ScriptUnlockTask)(this)).TaskCondition = (cfg.CommonCondition.CultivationConditionBase)(cfg.CommonCondition.CultivationConditionBase.DeserializeCultivationConditionBase((ByteBuf)(_buf)));
			((cfg.Cultivation.ScriptUnlockTask)(this)).TextID = (((ByteBuf)(_buf)).ReadInt());
		}

		public static ScriptUnlockTask DeserializeScriptUnlockTask(ByteBuf _buf)
		{
			return new ScriptUnlockTask(_buf);
		}

		public override int GetTypeId()
		{
			return -1428352748;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			int num = 1;
			cfg.CommonCondition.CultivationConditionBase cultivationConditionBase = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = 2;
					continue;
				case 3:
					((cfg.CommonCondition.CultivationConditionBase)(cultivationConditionBase)).Resolve((Dictionary<string, object>)(_tables));
					goto case 0;
				case 2:
					((cfg.Cultivation.ScriptUnlockTask)(this)).TextID_Ref = (Text)(((TbText)(_tables["common.TbText"] as TbText)).GetOrDefault((((cfg.Cultivation.ScriptUnlockTask)(this)).TextID)));
					return;
				}
				cfg.CommonCondition.CultivationConditionBase cultivationConditionBase2 = ((cfg.Cultivation.ScriptUnlockTask)(this)).TaskCondition;
				if (cultivationConditionBase2 == null)
				{
					cultivationConditionBase = cultivationConditionBase2;
					num = 0;
				}
				else
				{
					cultivationConditionBase = cultivationConditionBase2;
					num = 3;
				}
			}
		}

		public void TranslateText(Func<string, string, string> translator)
		{
			int num = 0;
			cfg.CommonCondition.CultivationConditionBase cultivationConditionBase = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 1:
					((cfg.CommonCondition.CultivationConditionBase)(cultivationConditionBase)).TranslateText((Func<string, string, string>)(translator));
					return;
				}
				cfg.CommonCondition.CultivationConditionBase cultivationConditionBase2 = ((cfg.Cultivation.ScriptUnlockTask)(this)).TaskCondition;
				if (cultivationConditionBase2 == null)
				{
					cultivationConditionBase = cultivationConditionBase2;
					num = 2;
				}
				else
				{
					cultivationConditionBase = cultivationConditionBase2;
					num = 1;
				}
			}
		}

		public override string ToString()
		{
			int num = 1;
			string[] array5 = default;
			string[] array7 = default;
			int num4 = default;
			cfg.CommonCondition.CultivationConditionBase cultivationConditionBase = default;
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
				case 2:
					array4 = array5;
					array6 = array7;
					num3 = num4;
					obj2 = null;
					goto IL_00d2;
				case 0:
					array4 = array5;
					array6 = array7;
					num3 = num4;
					obj2 = cultivationConditionBase.ToString();
					goto IL_00d2;
				case 3:
					{
						string[] array = array2;
						array3[num2] = (string)obj;
						array[4] = ",TextID:";
						array[5] = ((cfg.Cultivation.ScriptUnlockTask)(this)).TextID.ToString();
						array[6] = ",}";
						return string.Concat(array);
					}
					IL_00d2:
					obj = obj2;
					num2 = num3;
					array3 = array6;
					array2 = array4;
					num = 3;
					continue;
				}
				string[] array8 = new string[7];
				array8[ExprUtility.Multiply((-1691519837), (0))] = "{ TaskID:";
				array8[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.Cultivation.ScriptUnlockTask)(this)).TaskID.ToString();
				array8[2] = ",TaskCondition:";
				int num5 = 3;
				cfg.CommonCondition.CultivationConditionBase cultivationConditionBase2 = ((cfg.Cultivation.ScriptUnlockTask)(this)).TaskCondition;
				if (cultivationConditionBase2 == null)
				{
					cultivationConditionBase = cultivationConditionBase2;
					num4 = num5;
					array7 = array8;
					array5 = array8;
					num = 2;
				}
				else
				{
					cultivationConditionBase = cultivationConditionBase2;
					num4 = num5;
					array7 = array8;
					array5 = array8;
					num = 0;
				}
			}
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
