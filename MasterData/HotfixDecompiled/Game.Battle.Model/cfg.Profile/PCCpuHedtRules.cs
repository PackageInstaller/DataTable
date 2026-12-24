namespace cfg.Profile
{
	[Serializable]
	[Name("", 0)]
	public sealed class PCCpuHedtRules : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private int __id;

		[fsSerializeAs("match_keyword")]
		[LubanName("match_keyword")]
		private string __match_keyword;

		[fsSerializeAs("min_threads")]
		[LubanName("min_threads")]
		private int __min_threads;

		[fsSerializeAs("grade")]
		[LubanName("grade")]
		private int __grade;

		public const int __ID__ = -992474502;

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

		public string MatchKeyword
		{
			get
			{
				return __match_keyword;
			}
			set
			{
				__match_keyword = value;
			}
		}

		public int MinThreads
		{
			get
			{
				return __min_threads;
			}
			set
			{
				__min_threads = value;
			}
		}

		public int Grade
		{
			get
			{
				return __grade;
			}
			set
			{
				__grade = value;
			}
		}

		public PCCpuHedtRules(ByteBuf _buf)
		{
			((PCCpuHedtRules)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
			((PCCpuHedtRules)(this)).MatchKeyword = (string)(((ByteBuf)(_buf)).ReadString());
			((PCCpuHedtRules)(this)).MinThreads = (((ByteBuf)(_buf)).ReadInt());
			((PCCpuHedtRules)(this)).Grade = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((PCCpuHedtRules)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
			((PCCpuHedtRules)(this)).MatchKeyword = (string)(((ByteBuf)(_buf)).ReadString());
			((PCCpuHedtRules)(this)).MinThreads = (((ByteBuf)(_buf)).ReadInt());
			((PCCpuHedtRules)(this)).Grade = (((ByteBuf)(_buf)).ReadInt());
		}

		public static PCCpuHedtRules DeserializePCCpuHedtRules(ByteBuf _buf)
		{
			return new PCCpuHedtRules(_buf);
		}

		public override int GetTypeId()
		{
			return -992474502;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[9];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ Id:";
			array[1] = ((PCCpuHedtRules)(this)).Id.ToString();
			array[2] = ",MatchKeyword:";
			array[3] = ((PCCpuHedtRules)(this)).MatchKeyword;
			array[4] = ",MinThreads:";
			array[5] = ((PCCpuHedtRules)(this)).MinThreads.ToString();
			array[6] = ",Grade:";
			array[7] = ((PCCpuHedtRules)(this)).Grade.ToString();
			array[8] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
