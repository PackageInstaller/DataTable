namespace cfg.Energy
{
	public class TbEnergyOption : TableBase<CEnergyOption>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CEnergyOption, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CEnergyOption x)
			{
				return new ValueDropdownItem(((CEnergyOption)(x)).IndexID + " " + ((CEnergyOption)(x)).DisplayName(), ((CEnergyOption)(x)).IndexID);
			}
		}

		private readonly Dictionary<int, CEnergyOption> _dataMap;

		private readonly List<CEnergyOption> _dataList;

		public override string NameSpace => "Energy";

		public Dictionary<int, CEnergyOption> DataMap => _dataMap;

		public List<CEnergyOption> DataList => _dataList;

		public CEnergyOption this[int key] => _dataMap[key];

		public TbEnergyOption(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (num2 <= 0)
					{
						return;
					}
					num = 0;
					continue;
				default:
					base..ctor();
					_dataMap = new Dictionary<int, CEnergyOption>();
					_dataList = new List<CEnergyOption>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 0:
				{
					CEnergyOption cEnergyOption = CEnergyOption.DeserializeCEnergyOption((ByteBuf)(_buf));
					_dataList.Add(cEnergyOption);
					_dataMap.Add(((CEnergyOption)(cEnergyOption)).IndexID, cEnergyOption);
					num2 -= 1;
					break;
				}
				}
				num = 1;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 0;
			int num3 = default;
			CEnergyOption cEnergyOption = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((CEnergyOption)(_dataMap[((CEnergyOption)(cEnergyOption)).IndexID])).ReDeserialize((ByteBuf)(_buf));
					goto IL_0022;
				default:
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 2:
					num2 = ExprUtility.Subtract((num2), (1));
					break;
				case 3:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cEnergyOption = CEnergyOption.DeserializeCEnergyOption((ByteBuf)(_buf));
					if (!((TableBase<CEnergyOption>)(this)).AddItem((CEnergyOption)(cEnergyOption)))
					{
						num = 4;
						continue;
					}
					goto IL_0022;
				case 1:
					{
						if (num2 > ExprUtility.Multiply((-1691519837), (0)))
						{
							num = 3;
							continue;
						}
						return;
					}
					IL_0022:
					num = 2;
					continue;
				}
				num = 1;
			}
		}

		public override bool AddItem(CEnergyOption item)
		{
			int num = ((item == null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = (_dataMap.TryAdd(((CEnergyOption)(item)).IndexID, item) ? 3 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(CEnergyOption item)
		{
			int num = ((item != null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((!_dataList.Remove(item)) ? 3 : 0);
					break;
				case 0:
					_dataMap.Remove(((CEnergyOption)(item)).IndexID);
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			List<CEnergyOption> list = default;
			Func<CEnergyOption, ValueDropdownItem> func = default;
			while (true)
			{
				List<CEnergyOption> list2;
				Func<CEnergyOption, ValueDropdownItem> func2;
				switch (num)
				{
				case 2:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CEnergyOption x) => new ValueDropdownItem(((CEnergyOption)(x)).IndexID + " " + ((CEnergyOption)(x)).DisplayName(), ((CEnergyOption)(x)).IndexID));
					goto IL_0057;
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
				case 1:
					{
						return ((IEnumerable<CEnergyOption>)(list)).Select((Func<CEnergyOption, ValueDropdownItem>)(func));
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

		public CEnergyOption GetOrDefault(int key)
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

		public CEnergyOption Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CEnergyOption>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CEnergyOption)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CEnergyOption>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CEnergyOption)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
