namespace cfg.item
{
	[Serializable]
	[Name("", 0)]
	public sealed class CItemFuncConf : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private int __id;

		[fsSerializeAs("func_type")]
		[LubanName("func_type")]
		private EFuncType __func_type;

		[fsSerializeAs("reuse_able")]
		[LubanName("reuse_able")]
		private int __reuse_able;

		[fsSerializeAs("int_param_list")]
		[LubanName("int_param_list")]
		private List<int> __int_param_list;

		public const int __ID__ = -244989821;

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

		public EFuncType FuncType
		{
			get
			{
				return __func_type;
			}
			set
			{
				__func_type = value;
			}
		}

		public int ReuseAble
		{
			get
			{
				return __reuse_able;
			}
			set
			{
				__reuse_able = value;
			}
		}

		public List<int> IntParamList
		{
			get
			{
				return __int_param_list;
			}
			set
			{
				__int_param_list = value;
			}
		}

		public CItemFuncConf(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1824_default;
			__obf_state_1824_0:
				if (num3 < num2)
				{
					goto __obf_state_1824_2;
				}
				return;
			__obf_state_1824_2:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.item.CItemFuncConf)(this)).IntParamList.Add(item);
					num3 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_002a;
				}
			__obf_state_1824_default:
				{
					base..ctor();
					((cfg.item.CItemFuncConf)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
					((cfg.item.CItemFuncConf)(this)).FuncType = (cfg.item.EFuncType)(((ByteBuf)(_buf)).ReadInt());
					((cfg.item.CItemFuncConf)(this)).ReuseAble = (((ByteBuf)(_buf)).ReadInt());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.item.CItemFuncConf)(this)).IntParamList = (List<int>)(new List<int>(num2));
					num3 = 0;
					goto IL_002a;
				}
			IL_002a:
				goto __obf_state_1824_0;


		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 1;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (num2 >= num3)
					{
						return;
					}
					num = 0;
					continue;
				default:
					((cfg.item.CItemFuncConf)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
					((cfg.item.CItemFuncConf)(this)).FuncType = (cfg.item.EFuncType)(((ByteBuf)(_buf)).ReadInt());
					((cfg.item.CItemFuncConf)(this)).ReuseAble = (((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.item.CItemFuncConf)(this)).IntParamList = (List<int>)(new List<int>(num3));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					break;
				case 0:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.item.CItemFuncConf)(this)).IntParamList.Add(item);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				}
				}
				num = 2;
			}
		}

		public static CItemFuncConf DeserializeCItemFuncConf(ByteBuf _buf)
		{
			return new CItemFuncConf(_buf);
		}

		public override int GetTypeId()
		{
			return -244989821;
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
			array[0] = "{ Id:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.item.CItemFuncConf)(this)).Id.ToString();
			array[2] = ",FuncType:";
			array[3] = ((cfg.item.CItemFuncConf)(this)).FuncType.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",ReuseAble:";
			array[5] = ((cfg.item.CItemFuncConf)(this)).ReuseAble.ToString();
			array[6] = ",IntParamList:";
			array[7] = StringUtil.CollectionToString((IEnumerable<int>)(((cfg.item.CItemFuncConf)(this)).IntParamList));
			array[8] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
