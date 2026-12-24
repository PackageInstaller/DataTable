namespace cfg.action
{
	public class TbBonusScene : TableBase<CBonusScene>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CBonusScene, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CBonusScene x)
			{
				return new ValueDropdownItem(((CBonusScene)(x)).Id + " " + ((CBonusScene)(x)).DisplayName(), ((CBonusScene)(x)).Id);
			}
		}

		private readonly Dictionary<int, CBonusScene> _dataMap;

		private readonly List<CBonusScene> _dataList;

		public override string NameSpace => "action";

		public Dictionary<int, CBonusScene> DataMap => _dataMap;

		public List<CBonusScene> DataList => _dataList;

		public CBonusScene this[int key] => _dataMap[key];

		public TbBonusScene(ByteBuf _buf)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (num2 <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 0;
					continue;
				default:
					base..ctor();
					_dataMap = new Dictionary<int, CBonusScene>();
					_dataList = new List<CBonusScene>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 0:
				{
					CBonusScene cBonusScene = CBonusScene.DeserializeCBonusScene((ByteBuf)(_buf));
					_dataList.Add(cBonusScene);
					_dataMap.Add(((CBonusScene)(cBonusScene)).Id, cBonusScene);
					num2 -= 1;
					break;
				}
				}
				num = 2;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 0;
			int num3 = default;
			CBonusScene cBonusScene = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cBonusScene = CBonusScene.DeserializeCBonusScene((ByteBuf)(_buf));
					if (!((TableBase<CBonusScene>)(this)).AddItem((CBonusScene)(cBonusScene)))
					{
						num = 1;
						continue;
					}
					break;
				case 4:
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_00a0;
				case 1:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((CBonusScene)(_dataMap[((CBonusScene)(cBonusScene)).Id])).ReDeserialize((ByteBuf)(_buf));
					break;
				default:
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_00a0;
				case 2:
					{
						if (num2 <= 0)
						{
							return;
						}
						num = 3;
						continue;
					}
					IL_00a0:
					num = 2;
					continue;
				}
				num = 4;
			}
		}

		public override bool AddItem(CBonusScene item)
		{
			int num = ((item == null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = (_dataMap.TryAdd(((CBonusScene)(item)).Id, item) ? 3 : 0);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 0:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CBonusScene item)
		{
			int num = ((item == null) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				case 2:
					_dataMap.Remove(((CBonusScene)(item)).Id);
					return (byte)(1) != 0;
				case 1:
					num = ((!_dataList.Remove(item)) ? 3 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			Func<CBonusScene, ValueDropdownItem> func = default;
			List<CBonusScene> list = default;
			while (true)
			{
				List<CBonusScene> list2;
				Func<CBonusScene, ValueDropdownItem> func2;
				switch (num)
				{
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
				case 1:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CBonusScene x) => new ValueDropdownItem(((CBonusScene)(x)).Id + " " + ((CBonusScene)(x)).DisplayName(), ((CBonusScene)(x)).Id));
					goto IL_0057;
				case 2:
					{
						return ((IEnumerable<CBonusScene>)(list)).Select((Func<CBonusScene, ValueDropdownItem>)(func));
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

		public CBonusScene GetOrDefault(int key)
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

		public CBonusScene Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CBonusScene>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CBonusScene)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CBonusScene>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CBonusScene)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
