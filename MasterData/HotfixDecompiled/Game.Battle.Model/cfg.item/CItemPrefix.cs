namespace cfg.item
{
	[Serializable]
	[Name("", 0)]
	public sealed class CItemPrefix : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private int __id;

		[fsSerializeAs("name")]
		[LubanName("name")]
		private string __name;

		[fsSerializeAs("add_buff")]
		[LubanName("add_buff")]
		private List<int> __add_buff;

		public const int __ID__ = 689705421;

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

		public List<int> AddBuff
		{
			get
			{
				return __add_buff;
			}
			set
			{
				__add_buff = value;
			}
		}

		public List<Buff> AddBuff_Ref { get; private set; }

		public CItemPrefix(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1825_default;
			__obf_state_1825_0:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((CItemPrefix)(this)).AddBuff.Add(item);
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_001a;
				}
			__obf_state_1825_1:
				if (num3 >= num2)
				{
					return;
				}
				goto __obf_state_1825_0;
			__obf_state_1825_default:
				{
					base..ctor();
					((CItemPrefix)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
					((CItemPrefix)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CItemPrefix)(this)).AddBuff = (List<int>)(new List<int>(num2));
					num3 = 0;
					goto IL_001a;
				}
			IL_001a:
				goto __obf_state_1825_1;


		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1826_default;
			__obf_state_1826_default:
				((CItemPrefix)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
				((CItemPrefix)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((CItemPrefix)(this)).AddBuff = (List<int>)(new List<int>(num3));
				num2 = 0;
				goto IL_001a;
			__obf_state_1826_2:
				if (num2 < num3)
				{
					goto __obf_state_1826_0;
				}
				return;
			__obf_state_1826_0:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((CItemPrefix)(this)).AddBuff.Add(item);
					num2 += 1;
					goto IL_001a;
				}
			IL_001a:
				goto __obf_state_1826_2;


		}

		public static CItemPrefix DeserializeCItemPrefix(ByteBuf _buf)
		{
			return new CItemPrefix(_buf);
		}

		public override int GetTypeId()
		{
			return 689705421;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				TbBuff tbBuff = (TbBuff)_tables["buff.TbBuff"];
				((CItemPrefix)(this)).AddBuff_Ref = (List<Buff>)(new List<Buff>());
				List<int>.Enumerator enumerator = ((CItemPrefix)(this)).AddBuff.GetEnumerator();
				try
				{
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								return;
							}
							break;
						}
						int current = enumerator.Current;
						((CItemPrefix)(this)).AddBuff_Ref.Add(((TbBuff)(tbBuff)).GetOrDefault((current)));
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[7];
			array[0] = "{ Id:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((CItemPrefix)(this)).Id.ToString();
			array[2] = ",Name:";
			array[3] = ((CItemPrefix)(this)).Name;
			array[4] = ",AddBuff:";
			array[5] = StringUtil.CollectionToString((IEnumerable<int>)(((CItemPrefix)(this)).AddBuff));
			array[6] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((CItemPrefix)(this)).Name.ToString();
		}
	}
}
