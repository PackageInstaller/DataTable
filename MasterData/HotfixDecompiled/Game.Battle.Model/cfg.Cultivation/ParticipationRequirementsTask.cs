namespace cfg.Cultivation
{
	[Serializable]
	public sealed class ParticipationRequirementsTask : BeanBase
	{
		[fsSerializeAs("TaskID")]
		[LubanName("TaskID")]
		private int __TaskID;

		[fsSerializeAs("TaskDescription")]
		[LubanName("TaskDescription")]
		private string __TaskDescription;

		[fsSerializeAs("TaskCondition")]
		[LubanName("TaskCondition")]
		private cfg.CommonCondition.CultivationConditionBase __TaskCondition;

		public const int __ID__ = -236470634;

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

		public string TaskDescription
		{
			get
			{
				return __TaskDescription;
			}
			set
			{
				__TaskDescription = value;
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

		public ParticipationRequirementsTask(ByteBuf _buf)
		{
			((cfg.Cultivation.ParticipationRequirementsTask)(this)).TaskID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.ParticipationRequirementsTask)(this)).TaskDescription = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.Cultivation.ParticipationRequirementsTask)(this)).TaskCondition = (cfg.CommonCondition.CultivationConditionBase)(cfg.CommonCondition.CultivationConditionBase.DeserializeCultivationConditionBase((ByteBuf)(_buf)));
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.Cultivation.ParticipationRequirementsTask)(this)).TaskID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.ParticipationRequirementsTask)(this)).TaskDescription = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.Cultivation.ParticipationRequirementsTask)(this)).TaskCondition = (cfg.CommonCondition.CultivationConditionBase)(cfg.CommonCondition.CultivationConditionBase.DeserializeCultivationConditionBase((ByteBuf)(_buf)));
		}

		public static ParticipationRequirementsTask DeserializeParticipationRequirementsTask(ByteBuf _buf)
		{
			return new ParticipationRequirementsTask(_buf);
		}

		public override int GetTypeId()
		{
			return -236470634;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			int num = 2;
			cfg.CommonCondition.CultivationConditionBase cultivationConditionBase = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 0:
					((cfg.CommonCondition.CultivationConditionBase)(cultivationConditionBase)).Resolve((Dictionary<string, object>)(_tables));
					return;
				}
				cfg.CommonCondition.CultivationConditionBase cultivationConditionBase2 = ((cfg.Cultivation.ParticipationRequirementsTask)(this)).TaskCondition;
				if (cultivationConditionBase2 == null)
				{
					cultivationConditionBase = cultivationConditionBase2;
					num = 1;
				}
				else
				{
					cultivationConditionBase = cultivationConditionBase2;
					num = 0;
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
				case 1:
					return;
				case 2:
					((cfg.CommonCondition.CultivationConditionBase)(cultivationConditionBase)).TranslateText((Func<string, string, string>)(translator));
					return;
				}
				cfg.CommonCondition.CultivationConditionBase cultivationConditionBase2 = ((cfg.Cultivation.ParticipationRequirementsTask)(this)).TaskCondition;
				if (cultivationConditionBase2 == null)
				{
					cultivationConditionBase = cultivationConditionBase2;
					num = 1;
				}
				else
				{
					cultivationConditionBase = cultivationConditionBase2;
					num = 2;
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
					obj2 = cultivationConditionBase.ToString();
					goto IL_00f9;
				case 3:
					array4 = array5;
					array6 = array7;
					num3 = num4;
					obj2 = null;
					goto IL_00f9;
				case 0:
					{
						string[] array = array2;
						array3[num2] = (string)obj;
						array[6] = ",}";
						return string.Concat(array);
					}
					IL_00f9:
					obj = obj2;
					num2 = num3;
					array3 = array6;
					array2 = array4;
					num = 0;
					continue;
				}
				string[] array8 = new string[7];
				array8[0] = "{ TaskID:";
				array8[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.Cultivation.ParticipationRequirementsTask)(this)).TaskID.ToString();
				array8[2] = ",TaskDescription:";
				array8[3] = ((cfg.Cultivation.ParticipationRequirementsTask)(this)).TaskDescription;
				array8[ExprUtility.Add((2018297415), (-2018297411))] = ",TaskCondition:";
				int num5 = 5;
				cfg.CommonCondition.CultivationConditionBase cultivationConditionBase2 = ((cfg.Cultivation.ParticipationRequirementsTask)(this)).TaskCondition;
				if (cultivationConditionBase2 == null)
				{
					cultivationConditionBase = cultivationConditionBase2;
					num4 = num5;
					array7 = array8;
					array5 = array8;
					num = 3;
				}
				else
				{
					cultivationConditionBase = cultivationConditionBase2;
					num4 = num5;
					array7 = array8;
					array5 = array8;
					num = 2;
				}
			}
		}

		public string DisplayName()
		{
			return ((cfg.Cultivation.ParticipationRequirementsTask)(this)).TaskDescription.ToString();
		}
	}
}
