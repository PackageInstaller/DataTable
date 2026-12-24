namespace cfg.sound
{
	public class TbSound : TableBase<CSound>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CSound, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CSound x)
			{
				return new ValueDropdownItem(((CSound)(x)).Id + " " + ((CSound)(x)).DisplayName(), ((CSound)(x)).Id);
			}
		}

		private readonly Dictionary<int, CSound> _dataMap;

		private readonly List<CSound> _dataList;

		public override string NameSpace => "sound";

		public Dictionary<int, CSound> DataMap => _dataMap;

		public List<CSound> DataList => _dataList;

		public CSound this[int key] => _dataMap[key];

		public TbSound(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					CSound cSound = CSound.DeserializeCSound((ByteBuf)(_buf));
					_dataList.Add(cSound);
					_dataMap.Add(((CSound)(cSound)).Id, cSound);
					num2 -= 1;
					break;
				}
				default:
					base..ctor();
					_dataMap = new Dictionary<int, CSound>();
					_dataList = new List<CSound>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 1:
					if (num2 > ExprUtility.Multiply((-1691519837), (0)))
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
			int num = 1;
			int num3 = default;
			CSound cSound = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cSound = CSound.DeserializeCSound((ByteBuf)(_buf));
					if (!((TableBase<CSound>)(this)).AddItem((CSound)(cSound)))
					{
						num = 4;
						continue;
					}
					goto IL_006e;
				case 3:
					if (num2 <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 0;
					continue;
				case 2:
					num2 -= 1;
					break;
				case 4:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((CSound)(_dataMap[((CSound)(cSound)).Id])).ReDeserialize((ByteBuf)(_buf));
					goto IL_006e;
				default:
					{
						num2 = ((ByteBuf)(_buf)).ReadSize();
						break;
					}
					IL_006e:
					num = 2;
					continue;
				}
				num = 3;
			}
		}

		public override bool AddItem(CSound item)
		{
			int num = ((item != null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 0:
					num = (_dataMap.TryAdd(((CSound)(item)).Id, item) ? 3 : 1);
					break;
				case 3:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CSound item)
		{
			int num = ((item != null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 0:
					_dataMap.Remove(((CSound)(item)).Id);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					num = (_dataList.Remove(item) ? 0 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			List<CSound> list = default;
			Func<CSound, ValueDropdownItem> func = default;
			while (true)
			{
				List<CSound> list2;
				Func<CSound, ValueDropdownItem> func2;
				switch (num)
				{
				case 0:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CSound x) => new ValueDropdownItem(((CSound)(x)).Id + " " + ((CSound)(x)).DisplayName(), ((CSound)(x)).Id));
					goto IL_0057;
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
				case 2:
					{
						return ((IEnumerable<CSound>)(list)).Select((Func<CSound, ValueDropdownItem>)(func));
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

		public CSound GetOrDefault(int key)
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

		public CSound Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CSound>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CSound)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CSound>.Enumerator enumerator = _dataList.GetEnumerator();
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
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								return;
							}
							break;
						}
						((CSound)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
