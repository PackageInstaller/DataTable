namespace cfg.tag
{
	public class TbTag : TableBase<Tag>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<Tag, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(Tag x)
			{
				return new ValueDropdownItem(((Tag)(x)).Id.ToString() + " " + ((Tag)(x)).DisplayName(), ((Tag)(x)).Id);
			}
		}

		private readonly Dictionary<ETagId, Tag> _dataMap;

		private readonly List<Tag> _dataList;

		public override string NameSpace => "tag";

		public Dictionary<ETagId, Tag> DataMap => _dataMap;

		public List<Tag> DataList => _dataList;

		public Tag this[ETagId key] => _dataMap[key];

		public TbTag(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					base..ctor();
					_dataMap = new Dictionary<ETagId, Tag>();
					_dataList = new List<Tag>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 2:
				{
					Tag tag = Tag.DeserializeTag((ByteBuf)(_buf));
					_dataList.Add(tag);
					_dataMap.Add(((Tag)(tag)).Id, tag);
					num2 = ExprUtility.Subtract((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					break;
				}
				case 1:
					if (num2 > 0)
					{
						num = 2;
						continue;
					}
					return;
				}
				num = 1;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			Tag tag = default;
			int num2 = default;
						goto __obf_state_1511_default;
			__obf_state_1511_0:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				tag = Tag.DeserializeTag((ByteBuf)(_buf));
				if (!((TableBase<Tag>)(this)).AddItem((Tag)(tag)))
				{
					goto __obf_state_1511_2;
				}
				goto IL_0079;
			__obf_state_1511_default:
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0058;
			__obf_state_1511_1:
				num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_0058;
			__obf_state_1511_2:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((Tag)(_dataMap[((Tag)(tag)).Id])).ReDeserialize((ByteBuf)(_buf));
				goto IL_0079;
			__obf_state_1511_3:
				{
					if (num2 > 0)
					{
						goto __obf_state_1511_0;
					}
					return;
				}
			IL_0079:
				goto __obf_state_1511_1;
			IL_0058:
				goto __obf_state_1511_3;


		}

		public override bool AddItem(Tag item)
		{
			int num = ((item != null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((!_dataMap.TryAdd(((Tag)(item)).Id, item)) ? 3 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(Tag item)
		{
			int num = ((item != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((!_dataList.Remove(item)) ? 2 : 1);
					break;
				case 1:
					_dataMap.Remove(((Tag)(item)).Id);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			Func<Tag, ValueDropdownItem> func = default;
			List<Tag> list = default;
			while (true)
			{
				List<Tag> list2;
				Func<Tag, ValueDropdownItem> func2;
				switch (num)
				{
				default:
					list2 = _dataList;
					func2 = <>c.<>9__8_0;
					if (func2 == null)
					{
						func = func2;
						list = list2;
						num = 0;
						break;
					}
					goto IL_0057;
				case 0:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (Tag x) => new ValueDropdownItem(((Tag)(x)).Id.ToString() + " " + ((Tag)(x)).DisplayName(), ((Tag)(x)).Id));
					goto IL_0057;
				case 2:
					{
						return ((IEnumerable<Tag>)(list)).Select((Func<Tag, ValueDropdownItem>)(func));
					}
					IL_0057:
					func = func2;
					list = list2;
					num = 2;
					break;
				}
			}
		}

		public override IEnumerable GetDataList()
		{
			return _dataList;
		}

		public Tag GetOrDefault(ETagId key)
		{
			switch (0)
			{
			default:
			{
				if (!_dataMap.TryGetValue(key, out var value))
				{
					return null;
				}
				return value;
			}
			}
		}

		public Tag Get(ETagId key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<Tag>.Enumerator enumerator = _dataList.GetEnumerator();
				try
				{
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 1;
								continue;
							}
							break;
						}
						((Tag)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<Tag>.Enumerator enumerator = _dataList.GetEnumerator();
				try
				{
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 1;
								continue;
							}
							break;
						}
						((Tag)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
	}
}
