namespace cfg.StoryArchive
{
	[Serializable]
	[Name("", 0)]
	public sealed class SpecialNodeItem : BeanBase
	{
		[fsSerializeAs("TriggerNodeID")]
		[LubanName("TriggerNodeID")]
		private int __TriggerNodeID;

		[fsSerializeAs("StepNodeID")]
		[LubanName("StepNodeID")]
		private List<int> __StepNodeID;

		public const int __ID__ = 1480002093;

		public int TriggerNodeID
		{
			get
			{
				return __TriggerNodeID;
			}
			set
			{
				__TriggerNodeID = value;
			}
		}

		public List<int> StepNodeID
		{
			get
			{
				return __StepNodeID;
			}
			set
			{
				__StepNodeID = value;
			}
		}

		public SpecialNodeItem(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1534_default;
			__obf_state_1534_default:
				base..ctor();
				((SpecialNodeItem)(this)).TriggerNodeID = (((ByteBuf)(_buf)).ReadInt());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((SpecialNodeItem)(this)).StepNodeID = (List<int>)(new List<int>(num3));
				num2 = 0;
				goto IL_00b7;
			__obf_state_1534_0:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((SpecialNodeItem)(this)).StepNodeID.Add(item);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00b7;
				}
			__obf_state_1534_2:
				{
					if (num2 < num3)
					{
						goto __obf_state_1534_0;
					}
					return;
				}
			IL_00b7:
				goto __obf_state_1534_2;


		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1535_default;
			__obf_state_1535_default:
				((SpecialNodeItem)(this)).TriggerNodeID = (((ByteBuf)(_buf)).ReadInt());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((SpecialNodeItem)(this)).StepNodeID = (List<int>)(new List<int>(num3));
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_00b1;
			__obf_state_1535_0:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((SpecialNodeItem)(this)).StepNodeID.Add(item);
					num2 += 1;
					goto IL_00b1;
				}
			__obf_state_1535_2:
				{
					if (num2 < num3)
					{
						goto __obf_state_1535_0;
					}
					return;
				}
			IL_00b1:
				goto __obf_state_1535_2;


		}

		public static SpecialNodeItem DeserializeSpecialNodeItem(ByteBuf _buf)
		{
			return new SpecialNodeItem(_buf);
		}

		public override int GetTypeId()
		{
			return 1480002093;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[5];
			array[0] = "{ TriggerNodeID:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((SpecialNodeItem)(this)).TriggerNodeID.ToString();
			array[2] = ",StepNodeID:";
			array[3] = StringUtil.CollectionToString((IEnumerable<int>)(((SpecialNodeItem)(this)).StepNodeID));
			array[4] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
