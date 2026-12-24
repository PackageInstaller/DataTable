namespace cfg.Board
{
	[Serializable]
	[Name("", 0)]
	public sealed class CBoardUnlock : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private int __id;

		[fsSerializeAs("NeedPerception")]
		[LubanName("NeedPerception")]
		private List<int> __NeedPerception;

		public const int __ID__ = 1026048943;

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

		public List<int> NeedPerception
		{
			get
			{
				return __NeedPerception;
			}
			set
			{
				__NeedPerception = value;
			}
		}

		public CBoardUnlock(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1949_default;
			__obf_state_1949_default:
				base..ctor();
				((cfg.Board.CBoardUnlock)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((cfg.Board.CBoardUnlock)(this)).NeedPerception = (List<int>)(new List<int>(num3));
				num2 = 0;
				goto IL_0081;
			__obf_state_1949_0:
				if (num2 < num3)
				{
					goto __obf_state_1949_2;
				}
				return;
			__obf_state_1949_2:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.Board.CBoardUnlock)(this)).NeedPerception.Add(item);
					num2 += 1;
					goto IL_0081;
				}
			IL_0081:
				goto __obf_state_1949_0;


		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1950_default;
			__obf_state_1950_default:
				((cfg.Board.CBoardUnlock)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((cfg.Board.CBoardUnlock)(this)).NeedPerception = (List<int>)(new List<int>(num3));
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0074;
			__obf_state_1950_0:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.Board.CBoardUnlock)(this)).NeedPerception.Add(item);
					num2 += 1;
					goto IL_0074;
				}
			__obf_state_1950_1:
				{
					if (num2 < num3)
					{
						goto __obf_state_1950_0;
					}
					return;
				}
			IL_0074:
				goto __obf_state_1950_1;


		}

		public static CBoardUnlock DeserializeCBoardUnlock(ByteBuf _buf)
		{
			return new CBoardUnlock(_buf);
		}

		public override int GetTypeId()
		{
			return 1026048943;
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
			array[1] = ((cfg.Board.CBoardUnlock)(this)).Id.ToString();
			array[2] = ",NeedPerception:";
			array[3] = StringUtil.CollectionToString((IEnumerable<int>)(((cfg.Board.CBoardUnlock)(this)).NeedPerception));
			array[4] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
