namespace cfg.animation
{
	public class TbAnimationPrefix : TableBase<CAnimationPrefix>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CAnimationPrefix, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CAnimationPrefix x)
			{
				return new ValueDropdownItem(((CAnimationPrefix)(x)).CharaId + " " + ((CAnimationPrefix)(x)).DisplayName(), ((CAnimationPrefix)(x)).CharaId);
			}
		}

		private readonly Dictionary<int, CAnimationPrefix> _dataMap;

		private readonly List<CAnimationPrefix> _dataList;

		public override string NameSpace => "animation";

		public Dictionary<int, CAnimationPrefix> DataMap => _dataMap;

		public List<CAnimationPrefix> DataList => _dataList;

		public CAnimationPrefix this[int key] => _dataMap[key];

		public TbAnimationPrefix(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1945_default;
			__obf_state_1945_default:
				base..ctor();
				_dataMap = new Dictionary<int, CAnimationPrefix>();
				_dataList = new List<CAnimationPrefix>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_00ad;
			__obf_state_1945_1:
				{
					CAnimationPrefix cAnimationPrefix = CAnimationPrefix.DeserializeCAnimationPrefix((ByteBuf)(_buf));
					_dataList.Add(cAnimationPrefix);
					_dataMap.Add(((CAnimationPrefix)(cAnimationPrefix)).CharaId, cAnimationPrefix);
					num2 = ExprUtility.Subtract((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_00ad;
				}
			__obf_state_1945_0:
				{
					if (num2 <= 0)
					{
						return;
					}
					goto __obf_state_1945_1;
				}
			IL_00ad:
				goto __obf_state_1945_0;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num2 = default;
			CAnimationPrefix cAnimationPrefix = default;
			int num3 = default;
						goto __obf_state_1946_default;
			__obf_state_1946_0:
				num2 = ((ByteBuf)(_buf)).ReaderIndex;
				cAnimationPrefix = CAnimationPrefix.DeserializeCAnimationPrefix((ByteBuf)(_buf));
				if (!((TableBase<CAnimationPrefix>)(this)).AddItem((CAnimationPrefix)(cAnimationPrefix)))
				{
					goto __obf_state_1946_1;
				}
				goto IL_002a;
			__obf_state_1946_2:
				num3 -= 1;
				goto IL_0062;
			__obf_state_1946_default:
				num3 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0062;
			__obf_state_1946_3:
				if (num3 > 0)
				{
					goto __obf_state_1946_0;
				}
				return;
			__obf_state_1946_1:
				{
					((ByteBuf)(_buf)).ReaderIndex = (num2);
					((CAnimationPrefix)(_dataMap[((CAnimationPrefix)(cAnimationPrefix)).CharaId])).ReDeserialize((ByteBuf)(_buf));
					goto IL_002a;
				}
			IL_002a:
				goto __obf_state_1946_2;
			IL_0062:
				goto __obf_state_1946_3;


		}

		public override bool AddItem(CAnimationPrefix item)
		{
			int num = ((item != null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 1:
					num = ((!_dataMap.TryAdd(((CAnimationPrefix)(item)).CharaId, item)) ? 3 : 0);
					break;
				case 0:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CAnimationPrefix item)
		{
			int num = ((item == null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((!_dataList.Remove(item)) ? 1 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					_dataMap.Remove(((CAnimationPrefix)(item)).CharaId);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			Func<CAnimationPrefix, ValueDropdownItem> func = default;
			List<CAnimationPrefix> list = default;
			while (true)
			{
				List<CAnimationPrefix> list2;
				Func<CAnimationPrefix, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CAnimationPrefix x) => new ValueDropdownItem(((CAnimationPrefix)(x)).CharaId + " " + ((CAnimationPrefix)(x)).DisplayName(), ((CAnimationPrefix)(x)).CharaId));
					goto IL_0057;
				case 1:
					{
						return ((IEnumerable<CAnimationPrefix>)(list)).Select((Func<CAnimationPrefix, ValueDropdownItem>)(func));
					}
					IL_0057:
					func = func2;
					list = list2;
					num = 1;
					break;
				}
			}
		}

		public override IEnumerable GetDataList()
		{
			return _dataList;
		}

		public CAnimationPrefix GetOrDefault(int key)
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

		public CAnimationPrefix Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CAnimationPrefix>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CAnimationPrefix)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CAnimationPrefix>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CAnimationPrefix)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
