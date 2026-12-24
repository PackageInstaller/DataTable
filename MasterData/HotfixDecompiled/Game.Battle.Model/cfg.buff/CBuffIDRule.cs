namespace cfg.buff
{
	[Serializable]
	[Name("", 0)]
	public sealed class CBuffIDRule : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private int __id;

		[fsSerializeAs("replace_types")]
		[LubanName("replace_types")]
		private List<int> __replace_types;

		[fsSerializeAs("discard_types")]
		[LubanName("discard_types")]
		private List<int> __discard_types;

		public const int __ID__ = -2120721326;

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

		public List<int> ReplaceTypes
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

		public List<int> DiscardTypes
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

		public CBuffIDRule(ByteBuf _buf)
		{
			int num = 5;
			int num4 = default;
			int num2 = default;
			int num5 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((CBuffIDRule)(this)).ReplaceTypes.Add(item);
					num4 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0034;
				}
				case 4:
				{
					int item2 = ((ByteBuf)(_buf)).ReadInt();
					((CBuffIDRule)(this)).DiscardTypes.Add(item2);
					num2 += 1;
					goto IL_00a4;
				}
				default:
					base..ctor();
					((CBuffIDRule)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
					num5 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CBuffIDRule)(this)).ReplaceTypes = (List<int>)(new List<int>(num5));
					num4 = 0;
					goto IL_0034;
				case 2:
					num = ((num4 < num5) ? 3 : 1);
					break;
				case 1:
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CBuffIDRule)(this)).DiscardTypes = (List<int>)(new List<int>(num3));
					num2 = 0;
					goto IL_00a4;
				case 0:
					{
						if (num2 < num3)
						{
							num = 4;
							break;
						}
						return;
					}
					IL_00a4:
					num = 0;
					break;
					IL_0034:
					num = 2;
					break;
				}
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 0;
			int num5 = default;
			int num2 = default;
			int num4 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				default:
					((CBuffIDRule)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
					num5 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CBuffIDRule)(this)).ReplaceTypes = (List<int>)(new List<int>(num5));
					num2 = 0;
					goto IL_00d8;
				case 5:
				{
					int item2 = ((ByteBuf)(_buf)).ReadInt();
					((CBuffIDRule)(this)).DiscardTypes.Add(item2);
					num4 += 1;
					break;
				}
				case 3:
					if (num4 < num3)
					{
						num = 5;
						continue;
					}
					return;
				case 2:
					num = ((num2 >= num5) ? 1 : 4);
					continue;
				case 1:
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CBuffIDRule)(this)).DiscardTypes = (List<int>)(new List<int>(num3));
					num4 = 0;
					break;
				case 4:
					{
						int item = ((ByteBuf)(_buf)).ReadInt();
						((CBuffIDRule)(this)).ReplaceTypes.Add(item);
						num2 += 1;
						goto IL_00d8;
					}
					IL_00d8:
					num = 2;
					continue;
				}
				num = 3;
			}
		}

		public static CBuffIDRule DeserializeCBuffIDRule(ByteBuf _buf)
		{
			return new CBuffIDRule(_buf);
		}

		public override int GetTypeId()
		{
			return -2120721326;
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
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ Id:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((CBuffIDRule)(this)).Id.ToString();
			array[2] = ",ReplaceTypes:";
			array[3] = StringUtil.CollectionToString((IEnumerable<int>)(((CBuffIDRule)(this)).ReplaceTypes));
			array[4] = ",DiscardTypes:";
			array[5] = StringUtil.CollectionToString((IEnumerable<int>)(((CBuffIDRule)(this)).DiscardTypes));
			array[6] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
