namespace cfg.story
{
	public class TbCEditorBodyHandheldMapping : TableBase<CEditorBodyHandheldMapping>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CEditorBodyHandheldMapping, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CEditorBodyHandheldMapping x)
			{
				return new ValueDropdownItem(((CEditorBodyHandheldMapping)(x)).BodyID + " " + ((CEditorBodyHandheldMapping)(x)).DisplayName(), ((CEditorBodyHandheldMapping)(x)).BodyID);
			}
		}

		private readonly Dictionary<int, CEditorBodyHandheldMapping> _dataMap;

		private readonly List<CEditorBodyHandheldMapping> _dataList;

		public override string NameSpace => "story";

		public Dictionary<int, CEditorBodyHandheldMapping> DataMap => _dataMap;

		public List<CEditorBodyHandheldMapping> DataList => _dataList;

		public CEditorBodyHandheldMapping this[int key] => _dataMap[key];

		public TbCEditorBodyHandheldMapping(ByteBuf _buf)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (num2 <= 0)
					{
						return;
					}
					num = 2;
					continue;
				case 2:
				{
					CEditorBodyHandheldMapping cEditorBodyHandheldMapping = CEditorBodyHandheldMapping.DeserializeCEditorBodyHandheldMapping((ByteBuf)(_buf));
					_dataList.Add(cEditorBodyHandheldMapping);
					_dataMap.Add(((CEditorBodyHandheldMapping)(cEditorBodyHandheldMapping)).BodyID, cEditorBodyHandheldMapping);
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				}
				default:
					base..ctor();
					_dataMap = new Dictionary<int, CEditorBodyHandheldMapping>();
					_dataList = new List<CEditorBodyHandheldMapping>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				}
				num = 0;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			int num3 = default;
			CEditorBodyHandheldMapping cEditorBodyHandheldMapping = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0030;
				case 2:
					if (num2 <= 0)
					{
						return;
					}
					num = 4;
					continue;
				case 1:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((CEditorBodyHandheldMapping)(_dataMap[((CEditorBodyHandheldMapping)(cEditorBodyHandheldMapping)).BodyID])).ReDeserialize((ByteBuf)(_buf));
					break;
				case 4:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cEditorBodyHandheldMapping = CEditorBodyHandheldMapping.DeserializeCEditorBodyHandheldMapping((ByteBuf)(_buf));
					if (!((TableBase<CEditorBodyHandheldMapping>)(this)).AddItem((CEditorBodyHandheldMapping)(cEditorBodyHandheldMapping)))
					{
						num = 1;
						continue;
					}
					break;
				case 3:
					{
						num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_0030;
					}
					IL_0030:
					num = 2;
					continue;
				}
				num = 3;
			}
		}

		public override bool AddItem(CEditorBodyHandheldMapping item)
		{
			int num = ((item == null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = (_dataMap.TryAdd(((CEditorBodyHandheldMapping)(item)).BodyID, item) ? 3 : 0);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 0:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CEditorBodyHandheldMapping item)
		{
			int num = ((item != null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 0:
					_dataMap.Remove(((CEditorBodyHandheldMapping)(item)).BodyID);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					num = ((!_dataList.Remove(item)) ? 3 : 0);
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
			int num = 0;
			Func<CEditorBodyHandheldMapping, ValueDropdownItem> func = default;
			List<CEditorBodyHandheldMapping> list = default;
			while (true)
			{
				List<CEditorBodyHandheldMapping> list2;
				Func<CEditorBodyHandheldMapping, ValueDropdownItem> func2;
				switch (num)
				{
				default:
					list2 = _dataList;
					func2 = <>c.<>9__8_0;
					if (func2 == null)
					{
						func = func2;
						list = list2;
						num = 2;
						break;
					}
					goto IL_0057;
				case 2:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CEditorBodyHandheldMapping x) => new ValueDropdownItem(((CEditorBodyHandheldMapping)(x)).BodyID + " " + ((CEditorBodyHandheldMapping)(x)).DisplayName(), ((CEditorBodyHandheldMapping)(x)).BodyID));
					goto IL_0057;
				case 1:
					{
						return ((IEnumerable<CEditorBodyHandheldMapping>)(list)).Select((Func<CEditorBodyHandheldMapping, ValueDropdownItem>)(func));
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

		public CEditorBodyHandheldMapping GetOrDefault(int key)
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

		public CEditorBodyHandheldMapping Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CEditorBodyHandheldMapping>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CEditorBodyHandheldMapping)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CEditorBodyHandheldMapping>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CEditorBodyHandheldMapping)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
