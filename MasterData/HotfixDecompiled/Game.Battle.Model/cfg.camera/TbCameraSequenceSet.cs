namespace cfg.camera
{
	public class TbCameraSequenceSet : TableBase<CCameraSequenceSet>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CCameraSequenceSet, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CCameraSequenceSet x)
			{
				return new ValueDropdownItem(((CCameraSequenceSet)(x)).Id + " " + ((CCameraSequenceSet)(x)).DisplayName(), ((CCameraSequenceSet)(x)).Id);
			}
		}

		private readonly Dictionary<int, CCameraSequenceSet> _dataMap;

		private readonly List<CCameraSequenceSet> _dataList;

		public override string NameSpace => "camera";

		public Dictionary<int, CCameraSequenceSet> DataMap => _dataMap;

		public List<CCameraSequenceSet> DataList => _dataList;

		public CCameraSequenceSet this[int key] => _dataMap[key];

		public TbCameraSequenceSet(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1693_default;
			__obf_state_1693_2:
				if (num2 > 0)
				{
					goto __obf_state_1693_0;
				}
				return;
			__obf_state_1693_0:
				{
					CCameraSequenceSet cCameraSequenceSet = CCameraSequenceSet.DeserializeCCameraSequenceSet((ByteBuf)(_buf));
					_dataList.Add(cCameraSequenceSet);
					_dataMap.Add(((CCameraSequenceSet)(cCameraSequenceSet)).Id, cCameraSequenceSet);
					num2 -= 1;
					goto IL_0022;
				}
			__obf_state_1693_default:
				{
					base..ctor();
					_dataMap = new Dictionary<int, CCameraSequenceSet>();
					_dataList = new List<CCameraSequenceSet>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0022;
				}
			IL_0022:
				goto __obf_state_1693_2;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 4;
			int num3 = default;
			int num2 = default;
			CCameraSequenceSet cCameraSequenceSet = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (num3 <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 2;
					continue;
				case 2:
					num2 = ((ByteBuf)(_buf)).ReaderIndex;
					cCameraSequenceSet = CCameraSequenceSet.DeserializeCCameraSequenceSet((ByteBuf)(_buf));
					if (!((TableBase<CCameraSequenceSet>)(this)).AddItem((CCameraSequenceSet)(cCameraSequenceSet)))
					{
						num = 1;
						continue;
					}
					break;
				case 3:
					num3 -= 1;
					goto IL_0022;
				default:
					num3 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0022;
				case 1:
					{
						((ByteBuf)(_buf)).ReaderIndex = (num2);
						((CCameraSequenceSet)(_dataMap[((CCameraSequenceSet)(cCameraSequenceSet)).Id])).ReDeserialize((ByteBuf)(_buf));
						break;
					}
					IL_0022:
					num = 0;
					continue;
				}
				num = 3;
			}
		}

		public override bool AddItem(CCameraSequenceSet item)
		{
			int num = ((item == null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					num = ((!_dataMap.TryAdd(((CCameraSequenceSet)(item)).Id, item)) ? 1 : 0);
					break;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CCameraSequenceSet item)
		{
			int num = ((item == null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 3:
					_dataMap.Remove(((CCameraSequenceSet)(item)).Id);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					num = (_dataList.Remove(item) ? 3 : 1);
					break;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			List<CCameraSequenceSet> list = default;
			Func<CCameraSequenceSet, ValueDropdownItem> func = default;
			while (true)
			{
				List<CCameraSequenceSet> list2;
				Func<CCameraSequenceSet, ValueDropdownItem> func2;
				switch (num)
				{
				case 1:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CCameraSequenceSet x) => new ValueDropdownItem(((CCameraSequenceSet)(x)).Id + " " + ((CCameraSequenceSet)(x)).DisplayName(), ((CCameraSequenceSet)(x)).Id));
					goto IL_0057;
				default:
					list2 = _dataList;
					func2 = <>c.<>9__8_0;
					if (func2 == null)
					{
						func = func2;
						list = list2;
						num = 1;
						break;
					}
					goto IL_0057;
				case 0:
					{
						return ((IEnumerable<CCameraSequenceSet>)(list)).Select((Func<CCameraSequenceSet, ValueDropdownItem>)(func));
					}
					IL_0057:
					func = func2;
					list = list2;
					num = 0;
					break;
				}
			}
		}

		public override IEnumerable GetDataList()
		{
			return _dataList;
		}

		public CCameraSequenceSet GetOrDefault(int key)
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

		public CCameraSequenceSet Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CCameraSequenceSet>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CCameraSequenceSet)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CCameraSequenceSet>.Enumerator enumerator = _dataList.GetEnumerator();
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
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 0;
								continue;
							}
							break;
						}
						((CCameraSequenceSet)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
