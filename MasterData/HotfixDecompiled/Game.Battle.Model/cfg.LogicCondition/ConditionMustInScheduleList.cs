namespace cfg.LogicCondition
{
	[Serializable]
	[Name("当前是否在指定日期上", 0)]
	public sealed class ConditionMustInScheduleList : ConditionBase
	{
		[fsSerializeAs("MustInList")]
		[LubanName("MustInList")]
		private bool __MustInList;

		[fsSerializeAs("ScheduleIdList")]
		[LubanName("ScheduleIdList")]
		private List<int> __ScheduleIdList;

		public const int __ID__ = -968550035;

		public bool MustInList
		{
			get
			{
				return __MustInList;
			}
			set
			{
				__MustInList = value;
			}
		}

		public List<int> ScheduleIdList
		{
			get
			{
				return __ScheduleIdList;
			}
			set
			{
				__ScheduleIdList = value;
			}
		}

		public ConditionMustInScheduleList(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1618_default;
			__obf_state_1618_0:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.LogicCondition.ConditionMustInScheduleList)(this)).ScheduleIdList.Add(item);
					num3 += 1;
					goto IL_0057;
				}
			__obf_state_1618_2:
				if (num3 < num2)
				{
					goto __obf_state_1618_0;
				}
				return;
			__obf_state_1618_default:
				{
					base..ctor(_buf);
					((cfg.LogicCondition.ConditionMustInScheduleList)(this)).MustInList = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.LogicCondition.ConditionMustInScheduleList)(this)).ScheduleIdList = (List<int>)(new List<int>(num2));
					num3 = 0;
					goto IL_0057;
				}
			IL_0057:
				goto __obf_state_1618_2;


		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1619_default;
			__obf_state_1619_default:
				((cfg.LogicCondition.ConditionMustInScheduleList)(this)).MustInList = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((cfg.LogicCondition.ConditionMustInScheduleList)(this)).ScheduleIdList = (List<int>)(new List<int>(num3));
				num2 = 0;
				goto IL_001a;
			__obf_state_1619_1:
				if (num2 < num3)
				{
					goto __obf_state_1619_0;
				}
				return;
			__obf_state_1619_0:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.LogicCondition.ConditionMustInScheduleList)(this)).ScheduleIdList.Add(item);
					num2 = ExprUtility.Add((num2), (1));
					goto IL_001a;
				}
			IL_001a:
				goto __obf_state_1619_1;


		}

		public static ConditionMustInScheduleList DeserializeConditionMustInScheduleList(ByteBuf _buf)
		{
			return new ConditionMustInScheduleList(_buf);
		}

		public override int GetTypeId()
		{
			return -2037103690 ^ 0x40D15ADB;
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
			string[] array = new string[5];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ MustInList:";
			array[1] = ((cfg.LogicCondition.ConditionMustInScheduleList)(this)).MustInList.ToString();
			array[2] = ",ScheduleIdList:";
			array[3] = StringUtil.CollectionToString((IEnumerable<int>)(((cfg.LogicCondition.ConditionMustInScheduleList)(this)).ScheduleIdList));
			array[4] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
