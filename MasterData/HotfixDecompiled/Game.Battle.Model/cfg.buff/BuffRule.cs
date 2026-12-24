namespace cfg.buff
{
	[Serializable]
	[Name("", 0)]
	public sealed class BuffRule : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private EBuffType __id;

		[fsSerializeAs("replace_types")]
		[LubanName("replace_types")]
		private List<EBuffType> __replace_types;

		[fsSerializeAs("discard_types")]
		[LubanName("discard_types")]
		private List<EBuffType> __discard_types;

		[fsSerializeAs("max_count")]
		[LubanName("max_count")]
		private int __max_count;

		public const int __ID__ = -937382582;

		public EBuffType Id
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

		public List<EBuffType> ReplaceTypes
		{
			get
			{
				return __replace_types;
			}
			set
			{
				__replace_types = value;
			}
		}

		public List<EBuffType> DiscardTypes
		{
			get
			{
				return __discard_types;
			}
			set
			{
				__discard_types = value;
			}
		}

		public int MaxCount
		{
			get
			{
				return __max_count;
			}
			set
			{
				__max_count = value;
			}
		}

		public BuffRule(ByteBuf _buf)
		{
			int num = 6;
			int num5 = default;
			int num4 = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					base..ctor();
					((BuffRule)(this)).Id = (cfg.buff.EBuffType)(((ByteBuf)(_buf)).ReadInt());
					num5 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((BuffRule)(this)).ReplaceTypes = (List<cfg.buff.EBuffType>)(new List<EBuffType>(num5));
					num4 = 0;
					goto IL_0147;
				case 4:
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((BuffRule)(this)).DiscardTypes = (List<cfg.buff.EBuffType>)(new List<EBuffType>(num3));
					num2 = 0;
					goto IL_0086;
				case 5:
				{
					EBuffType item2 = (EBuffType)((ByteBuf)(_buf)).ReadInt();
					((BuffRule)(this)).ReplaceTypes.Add(item2);
					num4 += 1;
					goto IL_0147;
				}
				case 0:
					num = ((num4 >= num5) ? 4 : 5);
					break;
				case 2:
					num = ((num2 < num3) ? 3 : 1);
					break;
				case 3:
				{
					EBuffType item = (EBuffType)((ByteBuf)(_buf)).ReadInt();
					((BuffRule)(this)).DiscardTypes.Add(item);
					num2 += 1;
					goto IL_0086;
				}
				case 1:
					{
						((BuffRule)(this)).MaxCount = (((ByteBuf)(_buf)).ReadInt());
						return;
					}
					IL_0086:
					num = 2;
					break;
					IL_0147:
					num = 0;
					break;
				}
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 1;
			int num4 = default;
			int num5 = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((num4 >= num5) ? 2 : 3);
					break;
				case 5:
					num5 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((BuffRule)(this)).DiscardTypes = (List<cfg.buff.EBuffType>)(new List<EBuffType>(num5));
					num4 = 0;
					goto IL_0039;
				default:
					((BuffRule)(this)).Id = (cfg.buff.EBuffType)(((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((BuffRule)(this)).ReplaceTypes = (List<cfg.buff.EBuffType>)(new List<EBuffType>(num3));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_018d;
				case 0:
				{
					EBuffType item2 = (EBuffType)((ByteBuf)(_buf)).ReadInt();
					((BuffRule)(this)).ReplaceTypes.Add(item2);
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_018d;
				}
				case 3:
				{
					EBuffType item = (EBuffType)((ByteBuf)(_buf)).ReadInt();
					((BuffRule)(this)).DiscardTypes.Add(item);
					num4 = ExprUtility.Add((num4), (1));
					goto IL_0039;
				}
				case 6:
					num = ((num2 >= num3) ? 5 : 0);
					break;
				case 2:
					{
						((BuffRule)(this)).MaxCount = (((ByteBuf)(_buf)).ReadInt());
						return;
					}
					IL_0039:
					num = 4;
					break;
					IL_018d:
					num = 6;
					break;
				}
			}
		}

		public static BuffRule DeserializeBuffRule(ByteBuf _buf)
		{
			return new BuffRule(_buf);
		}

		public override int GetTypeId()
		{
			return -937382582;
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
			array[1] = ((BuffRule)(this)).Id.ToString();
			array[2] = ",ReplaceTypes:";
			array[3] = StringUtil.CollectionToString((IEnumerable<cfg.buff.EBuffType>)(((BuffRule)(this)).ReplaceTypes));
			array[4] = ",DiscardTypes:";
			array[5] = StringUtil.CollectionToString((IEnumerable<cfg.buff.EBuffType>)(((BuffRule)(this)).DiscardTypes));
			array[6] = ",MaxCount:";
			array[7] = ((BuffRule)(this)).MaxCount.ToString();
			array[8] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
