namespace cfg.LogicCondition
{
	[Serializable]
	[Name("角色日程判断", 0)]
	public sealed class ConditionCharacterArrange : ConditionBase
	{
		[fsSerializeAs("ScheduleId")]
		[LubanName("ScheduleId")]
		private int __ScheduleId;

		[fsSerializeAs("IpIDList")]
		[LubanName("IpIDList")]
		private List<cfg.ip_character.IPCharacterEnum> __IpIDList;

		[fsSerializeAs("ScheduleType")]
		[LubanName("ScheduleType")]
		private cfg.Cultivation.ECharacterScheduleType __ScheduleType;

		[fsSerializeAs("ScheduleSubType")]
		[LubanName("ScheduleSubType")]
		private int __ScheduleSubType;

		[fsSerializeAs("CheckWatching")]
		[LubanName("CheckWatching")]
		private bool __CheckWatching;

		public const int __ID__ = 1046707245;

		public int ScheduleId
		{
			get
			{
				return __ScheduleId;
			}
			set
			{
				__ScheduleId = value;
			}
		}

		public List<cfg.ip_character.IPCharacterEnum> IpIDList
		{
			get
			{
				return __IpIDList;
			}
			set
			{
				__IpIDList = value;
			}
		}

		public cfg.Cultivation.ECharacterScheduleType ScheduleType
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

		public int ScheduleSubType
		{
			get
			{
				return __ScheduleSubType;
			}
			set
			{
				__ScheduleSubType = value;
			}
		}

		public bool CheckWatching
		{
			get
			{
				return __CheckWatching;
			}
			set
			{
				__CheckWatching = value;
			}
		}

		public ConditionCharacterArrange(ByteBuf _buf)
		{
			int num = 0;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					base..ctor(_buf);
					((cfg.LogicCondition.ConditionCharacterArrange)(this)).ScheduleId = (((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.LogicCondition.ConditionCharacterArrange)(this)).IpIDList = (List<cfg.ip_character.IPCharacterEnum>)(new List<cfg.ip_character.IPCharacterEnum>(num3));
					num2 = 0;
					goto IL_007e;
				case 2:
				{
					cfg.ip_character.IPCharacterEnum item = (cfg.ip_character.IPCharacterEnum)((ByteBuf)(_buf)).ReadInt();
					((cfg.LogicCondition.ConditionCharacterArrange)(this)).IpIDList.Add(item);
					num2 += 1;
					goto IL_007e;
				}
				case 3:
					num = ((num2 >= num3) ? 1 : 2);
					break;
				case 1:
					{
						((cfg.LogicCondition.ConditionCharacterArrange)(this)).ScheduleType = (cfg.Cultivation.ECharacterScheduleType)(((ByteBuf)(_buf)).ReadInt());
						((cfg.LogicCondition.ConditionCharacterArrange)(this)).ScheduleSubType = (((ByteBuf)(_buf)).ReadInt());
						((cfg.LogicCondition.ConditionCharacterArrange)(this)).CheckWatching = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						return;
					}
					IL_007e:
					num = 3;
					break;
				}
			}
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			int num = 0;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					((cfg.LogicCondition.ConditionCharacterArrange)(this)).ScheduleId = (((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.LogicCondition.ConditionCharacterArrange)(this)).IpIDList = (List<cfg.ip_character.IPCharacterEnum>)(new List<cfg.ip_character.IPCharacterEnum>(num3));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00d2;
				case 1:
				{
					cfg.ip_character.IPCharacterEnum item = (cfg.ip_character.IPCharacterEnum)((ByteBuf)(_buf)).ReadInt();
					((cfg.LogicCondition.ConditionCharacterArrange)(this)).IpIDList.Add(item);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00d2;
				}
				case 3:
					num = ((num2 < num3) ? 1 : 2);
					break;
				case 2:
					{
						((cfg.LogicCondition.ConditionCharacterArrange)(this)).ScheduleType = (cfg.Cultivation.ECharacterScheduleType)(((ByteBuf)(_buf)).ReadInt());
						((cfg.LogicCondition.ConditionCharacterArrange)(this)).ScheduleSubType = (((ByteBuf)(_buf)).ReadInt());
						((cfg.LogicCondition.ConditionCharacterArrange)(this)).CheckWatching = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						return;
					}
					IL_00d2:
					num = 3;
					break;
				}
			}
		}

		public static ConditionCharacterArrange DeserializeConditionCharacterArrange(ByteBuf _buf)
		{
			return new ConditionCharacterArrange(_buf);
		}

		public override int GetTypeId()
		{
			return 1046707245;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.LogicCondition.ConditionBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.LogicCondition.ConditionBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[ExprUtility.Multiply((-1698596379), (-1555418321))];
			array[0] = "{ ScheduleId:";
			array[1] = ((cfg.LogicCondition.ConditionCharacterArrange)(this)).ScheduleId.ToString();
			array[2] = ",IpIDList:";
			array[3] = StringUtil.CollectionToString((IEnumerable<cfg.ip_character.IPCharacterEnum>)(((cfg.LogicCondition.ConditionCharacterArrange)(this)).IpIDList));
			array[4] = ",ScheduleType:";
			array[5] = ((cfg.LogicCondition.ConditionCharacterArrange)(this)).ScheduleType.ToString();
			array[6] = ",ScheduleSubType:";
			array[7] = ((cfg.LogicCondition.ConditionCharacterArrange)(this)).ScheduleSubType.ToString();
			array[8] = ",CheckWatching:";
			array[9] = ((cfg.LogicCondition.ConditionCharacterArrange)(this)).CheckWatching.ToString();
			array[ExprUtility.Add((-201418147), (201418157))] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
