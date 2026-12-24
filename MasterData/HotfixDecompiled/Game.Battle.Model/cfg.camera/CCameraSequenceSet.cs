namespace cfg.camera
{
	[Serializable]
	[Name("", 0)]
	public sealed class CCameraSequenceSet : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private int __id;

		[fsSerializeAs("seqList")]
		[LubanName("seqList")]
		private int[] __seqList;

		public const int __ID__ = 1411083234;

		public int Id
		{
			get
			{
				return __id;
			}
			set
			{
				__id = value;
			}
		}

		public int[] SeqList
		{
			get
			{
				return __seqList;
			}
			set
			{
				__seqList = value;
			}
		}

		public CCameraSequenceSet(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1688_default;
			__obf_state_1688_default:
				base..ctor();
				((CCameraSequenceSet)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((CCameraSequenceSet)(this)).SeqList = (new int[num3]);
				num2 = 0;
				goto IL_00a3;
			__obf_state_1688_1:
				{
					int num4 = ((ByteBuf)(_buf)).ReadInt();
					((CCameraSequenceSet)(this)).SeqList[num2] = num4;
					num2 += 1;
					goto IL_00a3;
				}
			__obf_state_1688_0:
				{
					if (num2 < num3)
					{
						goto __obf_state_1688_1;
					}
					return;
				}
			IL_00a3:
				goto __obf_state_1688_0;


		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1689_default;
			__obf_state_1689_1:
				{
					int num4 = ((ByteBuf)(_buf)).ReadInt();
					((CCameraSequenceSet)(this)).SeqList[num3] = num4;
					num3 = ExprUtility.Add((num3), (1));
					goto IL_0053;
				}
			__obf_state_1689_0:
				if (num3 >= num2)
				{
					return;
				}
				goto __obf_state_1689_1;
			__obf_state_1689_default:
				{
					((CCameraSequenceSet)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CCameraSequenceSet)(this)).SeqList = (new int[num2]);
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0053;
				}
			IL_0053:
				goto __obf_state_1689_0;


		}

		public static CCameraSequenceSet DeserializeCCameraSequenceSet(ByteBuf _buf)
		{
			return new CCameraSequenceSet(_buf);
		}

		public override int GetTypeId()
		{
			return 1411083234;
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
			array[0] = "{ Id:";
			array[1] = ((CCameraSequenceSet)(this)).Id.ToString();
			array[2] = ",SeqList:";
			array[3] = StringUtil.CollectionToString((IEnumerable<int>)(((CCameraSequenceSet)(this)).SeqList));
			array[4] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
