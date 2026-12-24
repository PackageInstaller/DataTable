namespace cfg.Danmaku
{
	[Serializable]
	[Name("", 0)]
	public sealed class CDanmaku : BeanBase
	{
		[fsSerializeAs("ID")]
		[LubanName("ID")]
		private int __ID;

		[fsSerializeAs("Items")]
		[LubanName("Items")]
		private List<Item> __Items;

		public const int __ID__ = -359051925;

		public int ID
		{
			get
			{
				return __ID;
			}
			set
			{
				__ID = value;
			}
		}

		public List<Item> Items
		{
			get
			{
				return __Items;
			}
			set
			{
				__Items = value;
			}
		}

		public CDanmaku(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
						goto __obf_state_1645_default;
			__obf_state_1645_0:
				{
					Item item = cfg.Danmaku.Item.DeserializeItem((ByteBuf)(_buf));
					((CDanmaku)(this)).Items.Add(item);
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00b7;
				}
			__obf_state_1645_default:
				base..ctor();
				((CDanmaku)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((CDanmaku)(this)).Items = (List<cfg.Danmaku.Item>)(new List<Item>(num3));
				num2 = 0;
				goto IL_00b7;
			__obf_state_1645_2:
				{
					if (num2 < num3)
					{
						goto __obf_state_1645_0;
					}
					return;
				}
			IL_00b7:
				goto __obf_state_1645_2;


		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1646_default;
			__obf_state_1646_2:
				if (num3 < num2)
				{
					goto __obf_state_1646_0;
				}
				return;
			__obf_state_1646_0:
				{
					Item item = cfg.Danmaku.Item.DeserializeItem((ByteBuf)(_buf));
					((CDanmaku)(this)).Items.Add(item);
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_002a;
				}
			__obf_state_1646_default:
				{
					((CDanmaku)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CDanmaku)(this)).Items = (List<cfg.Danmaku.Item>)(new List<Item>(num2));
					num3 = 0;
					goto IL_002a;
				}
			IL_002a:
				goto __obf_state_1646_2;


		}

		public static CDanmaku DeserializeCDanmaku(ByteBuf _buf)
		{
			return new CDanmaku(_buf);
		}

		public override int GetTypeId()
		{
			return -359051925;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<Item>.Enumerator enumerator = ((CDanmaku)(this)).Items.GetEnumerator();
				try
				{
					Item item = default;
					while (true)
					{
						int num = 3;
						while (true)
						{
							switch (num)
							{
							case 2:
								break;
							default:
							{
								Item current = enumerator.Current;
								if (current == null)
								{
									item = current;
									num = 2;
								}
								else
								{
									item = current;
									num = 0;
								}
								continue;
							}
							case 3:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								return;
							case 0:
								((cfg.Danmaku.Item)(item)).Resolve((Dictionary<string, object>)(_tables));
								break;
							}
							break;
						}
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
			switch (0)
			{
			default:
			{
				List<Item>.Enumerator enumerator = ((CDanmaku)(this)).Items.GetEnumerator();
				try
				{
					Item item = default;
					while (true)
					{
						int num = 3;
						while (true)
						{
							switch (num)
							{
							case 0:
								break;
							case 1:
								((cfg.Danmaku.Item)(item)).TranslateText((Func<string, string, string>)(translator));
								break;
							default:
							{
								Item current = enumerator.Current;
								if (current == null)
								{
									item = current;
									num = 0;
								}
								else
								{
									item = current;
									num = 1;
								}
								continue;
							}
							case 3:
								if (enumerator.MoveNext())
								{
									num = 2;
									continue;
								}
								return;
							}
							break;
						}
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

		public override string ToString()
		{
			string[] array = new string[5];
			array[0] = "{ ID:";
			array[1] = ((CDanmaku)(this)).ID.ToString();
			array[2] = ",Items:";
			array[3] = StringUtil.CollectionToString((IEnumerable<cfg.Danmaku.Item>)(((CDanmaku)(this)).Items));
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
