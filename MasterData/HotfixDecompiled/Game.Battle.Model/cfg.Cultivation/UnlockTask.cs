namespace cfg.Cultivation
{
	[Serializable]
	[Name("解锁调查任务", 0)]
	public sealed class UnlockTask : InquiryRewardBase
	{
		[fsSerializeAs("InquiryTaskType")]
		[LubanName("InquiryTaskType")]
		private int __InquiryTaskType;

		[fsSerializeAs("TaskID")]
		[LubanName("TaskID")]
		private List<int> __TaskID;

		public const int __ID__ = 1073931753;

		public int InquiryTaskType
		{
			get
			{
				return __InquiryTaskType;
			}
			set
			{
				__InquiryTaskType = value;
			}
		}

		public List<int> TaskID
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

		public UnlockTask(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1875_default;
			__obf_state_1875_default:
				base..ctor(_buf);
				((cfg.Cultivation.UnlockTask)(this)).InquiryTaskType = (((ByteBuf)(_buf)).ReadInt());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((cfg.Cultivation.UnlockTask)(this)).TaskID = (List<int>)(new List<int>(num3));
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_001a;
			__obf_state_1875_0:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.Cultivation.UnlockTask)(this)).TaskID.Add(item);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_001a;
				}
			__obf_state_1875_1:
				{
					if (num2 < num3)
					{
						goto __obf_state_1875_0;
					}
					return;
				}
			IL_001a:
				goto __obf_state_1875_1;


		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1876_default;
			__obf_state_1876_default:
				((cfg.Cultivation.UnlockTask)(this)).InquiryTaskType = (((ByteBuf)(_buf)).ReadInt());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((cfg.Cultivation.UnlockTask)(this)).TaskID = (List<int>)(new List<int>(num3));
				num2 = 0;
				goto IL_0022;
			__obf_state_1876_2:
				if (num2 < num3)
				{
					goto __obf_state_1876_0;
				}
				return;
			__obf_state_1876_0:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.Cultivation.UnlockTask)(this)).TaskID.Add(item);
					num2 += 1;
					goto IL_0022;
				}
			IL_0022:
				goto __obf_state_1876_2;


		}

		public static UnlockTask DeserializeUnlockTask(ByteBuf _buf)
		{
			return new UnlockTask(_buf);
		}

		public override int GetTypeId()
		{
			return 1073931753;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.Cultivation.InquiryRewardBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.Cultivation.InquiryRewardBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[5];
			array[0] = "{ InquiryTaskType:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.Cultivation.UnlockTask)(this)).InquiryTaskType.ToString();
			array[2] = ",TaskID:";
			array[3] = StringUtil.CollectionToString((IEnumerable<int>)(((cfg.Cultivation.UnlockTask)(this)).TaskID));
			array[4] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
