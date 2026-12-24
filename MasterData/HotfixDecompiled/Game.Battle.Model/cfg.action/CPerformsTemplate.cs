namespace cfg.action
{
	[Serializable]
	[Name("", 0)]
	public sealed class CPerformsTemplate : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private int __id;

		[fsSerializeAs("name")]
		[LubanName("name")]
		private string __name;

		[fsSerializeAs("elements")]
		[LubanName("elements")]
		private cfg.Perform.EPerformType[] __elements;

		public const int __ID__ = 255688823;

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

		public string Name
		{
			get
			{
				return __name;
			}
			set
			{
				__name = value;
			}
		}

		public cfg.Perform.EPerformType[] Elements
		{
			get
			{
				return __elements;
			}
			set
			{
				__elements = value;
			}
		}

		public CPerformsTemplate(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
						goto __obf_state_1886_default;
			__obf_state_1886_2:
				{
					cfg.Perform.EPerformType ePerformType = (cfg.Perform.EPerformType)((ByteBuf)(_buf)).ReadInt();
					((CPerformsTemplate)(this)).Elements[num2] = ePerformType;
					num2 += 1;
					goto IL_004c;
				}
			__obf_state_1886_default:
				base..ctor();
				((CPerformsTemplate)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
				((CPerformsTemplate)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((CPerformsTemplate)(this)).Elements = (new cfg.Perform.EPerformType[num3]);
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_004c;
			__obf_state_1886_0:
				{
					if (num2 < num3)
					{
						goto __obf_state_1886_2;
					}
					return;
				}
			IL_004c:
				goto __obf_state_1886_0;


		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1887_default;
			__obf_state_1887_default:
				((CPerformsTemplate)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
				((CPerformsTemplate)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((CPerformsTemplate)(this)).Elements = (new cfg.Perform.EPerformType[num3]);
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_001a;
			__obf_state_1887_0:
				{
					cfg.Perform.EPerformType ePerformType = (cfg.Perform.EPerformType)((ByteBuf)(_buf)).ReadInt();
					((CPerformsTemplate)(this)).Elements[num2] = ePerformType;
					num2 += 1;
					goto IL_001a;
				}
			__obf_state_1887_1:
				{
					if (num2 < num3)
					{
						goto __obf_state_1887_0;
					}
					return;
				}
			IL_001a:
				goto __obf_state_1887_1;


		}

		public static CPerformsTemplate DeserializeCPerformsTemplate(ByteBuf _buf)
		{
			return new CPerformsTemplate(_buf);
		}

		public override int GetTypeId()
		{
			return 255688823;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[7];
			array[0] = "{ Id:";
			array[1] = ((CPerformsTemplate)(this)).Id.ToString();
			array[2] = ",Name:";
			array[3] = ((CPerformsTemplate)(this)).Name;
			array[4] = ",Elements:";
			array[5] = StringUtil.CollectionToString((IEnumerable<cfg.Perform.EPerformType>)(((CPerformsTemplate)(this)).Elements));
			array[6] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((CPerformsTemplate)(this)).Name.ToString();
		}
	}
}
