namespace cfg.PreWarStoryLogic
{
	[Serializable]
	[Name("", 0)]
	public sealed class CPreWarStoryLogic : BeanBase
	{
		[fsSerializeAs("DungeonID")]
		[LubanName("DungeonID")]
		private int __DungeonID;

		[fsSerializeAs("LogicItems")]
		[LubanName("LogicItems")]
		private List<Item> __LogicItems;

		public const int __ID__ = -1918735951;

		public int DungeonID
		{
			get
			{
				return __DungeonID;
			}
			set
			{
				__DungeonID = value;
			}
		}

		public List<Item> LogicItems
		{
			get
			{
				return __LogicItems;
			}
			set
			{
				__LogicItems = value;
			}
		}

		public CPreWarStoryLogic(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
						goto __obf_state_1575_default;
			__obf_state_1575_2:
				if (num2 < num3)
				{
					goto __obf_state_1575_0;
				}
				return;
			__obf_state_1575_default:
				base..ctor();
				((CPreWarStoryLogic)(this)).DungeonID = (((ByteBuf)(_buf)).ReadInt());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((CPreWarStoryLogic)(this)).LogicItems = (List<cfg.PreWarStoryLogic.Item>)(new List<Item>(num3));
				num2 = 0;
				goto IL_001a;
			__obf_state_1575_0:
				{
					Item item = cfg.PreWarStoryLogic.Item.DeserializeItem((ByteBuf)(_buf));
					((CPreWarStoryLogic)(this)).LogicItems.Add(item);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_001a;
				}
			IL_001a:
				goto __obf_state_1575_2;


		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1576_default;
			__obf_state_1576_2:
				if (num3 < num2)
				{
					goto __obf_state_1576_0;
				}
				return;
			__obf_state_1576_0:
				{
					Item item = cfg.PreWarStoryLogic.Item.DeserializeItem((ByteBuf)(_buf));
					((CPreWarStoryLogic)(this)).LogicItems.Add(item);
					num3 += 1;
					goto IL_0022;
				}
			__obf_state_1576_default:
				{
					((CPreWarStoryLogic)(this)).DungeonID = (((ByteBuf)(_buf)).ReadInt());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CPreWarStoryLogic)(this)).LogicItems = (List<cfg.PreWarStoryLogic.Item>)(new List<Item>(num2));
					num3 = 0;
					goto IL_0022;
				}
			IL_0022:
				goto __obf_state_1576_2;


		}

		public static CPreWarStoryLogic DeserializeCPreWarStoryLogic(ByteBuf _buf)
		{
			return new CPreWarStoryLogic(_buf);
		}

		public override int GetTypeId()
		{
			return -1918735951;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<Item>.Enumerator enumerator = ((CPreWarStoryLogic)(this)).LogicItems.GetEnumerator();
				try
				{
					Item item = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 0:
								((cfg.PreWarStoryLogic.Item)(item)).Resolve((Dictionary<string, object>)(_tables));
								break;
							case 3:
								break;
							default:
							{
								Item current = enumerator.Current;
								if (current == null)
								{
									item = current;
									num = 3;
								}
								else
								{
									item = current;
									num = 0;
								}
								continue;
							}
							case 2:
								if (enumerator.MoveNext())
								{
									num = 1;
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

		public void TranslateText(Func<string, string, string> translator)
		{
			switch (0)
			{
			default:
			{
				List<Item>.Enumerator enumerator = ((CPreWarStoryLogic)(this)).LogicItems.GetEnumerator();
				try
				{
					Item item = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 3:
								break;
							case 0:
								((cfg.PreWarStoryLogic.Item)(item)).TranslateText((Func<string, string, string>)(translator));
								break;
							default:
							{
								Item current = enumerator.Current;
								if (current == null)
								{
									item = current;
									num = 3;
								}
								else
								{
									item = current;
									num = 0;
								}
								continue;
							}
							case 2:
								if (enumerator.MoveNext())
								{
									num = 1;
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
			array[0] = "{ DungeonID:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((CPreWarStoryLogic)(this)).DungeonID.ToString();
			array[2] = ",LogicItems:";
			array[3] = StringUtil.CollectionToString((IEnumerable<cfg.PreWarStoryLogic.Item>)(((CPreWarStoryLogic)(this)).LogicItems));
			array[4] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
