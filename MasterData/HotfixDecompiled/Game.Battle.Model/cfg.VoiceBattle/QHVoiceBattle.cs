namespace cfg.VoiceBattle
{
	public class QHVoiceBattle : TableBase<VVoiceBattle>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<VVoiceBattle, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(VVoiceBattle x)
			{
				return new ValueDropdownItem(((VVoiceBattle)(x)).NodeID + " " + ((VVoiceBattle)(x)).DisplayName(), ((VVoiceBattle)(x)).NodeID);
			}
		}

		private readonly Dictionary<int, VVoiceBattle> _dataMap;

		private readonly List<VVoiceBattle> _dataList;

		public override string NameSpace => "VoiceBattle";

		public Dictionary<int, VVoiceBattle> DataMap => _dataMap;

		public List<VVoiceBattle> DataList => _dataList;

		public VVoiceBattle this[int key] => _dataMap[key];

		public QHVoiceBattle(ByteBuf _buf)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (num2 <= 0)
					{
						return;
					}
					num = 0;
					continue;
				case 0:
				{
					VVoiceBattle vVoiceBattle = VVoiceBattle.DeserializeVVoiceBattle((ByteBuf)(_buf));
					_dataList.Add(vVoiceBattle);
					_dataMap.Add(((VVoiceBattle)(vVoiceBattle)).NodeID, vVoiceBattle);
					num2 -= 1;
					break;
				}
				default:
					base..ctor();
					_dataMap = new Dictionary<int, VVoiceBattle>();
					_dataList = new List<VVoiceBattle>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				}
				num = 2;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			int num3 = default;
			VVoiceBattle vVoiceBattle = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (num2 <= 0)
					{
						return;
					}
					num = 1;
					continue;
				case 2:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((VVoiceBattle)(_dataMap[((VVoiceBattle)(vVoiceBattle)).NodeID])).ReDeserialize((ByteBuf)(_buf));
					break;
				case 3:
					num2 -= 1;
					goto IL_0025;
				case 1:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					vVoiceBattle = VVoiceBattle.DeserializeVVoiceBattle((ByteBuf)(_buf));
					if (!((TableBase<VVoiceBattle>)(this)).AddItem((VVoiceBattle)(vVoiceBattle)))
					{
						num = 2;
						continue;
					}
					break;
				default:
					{
						num2 = ((ByteBuf)(_buf)).ReadSize();
						goto IL_0025;
					}
					IL_0025:
					num = 4;
					continue;
				}
				num = 3;
			}
		}

		public override bool AddItem(VVoiceBattle item)
		{
			int num = ((item != null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 3:
					num = (_dataMap.TryAdd(((VVoiceBattle)(item)).NodeID, item) ? 1 : 2);
					break;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(VVoiceBattle item)
		{
			int num = ((item == null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 2:
					num = (_dataList.Remove(item) ? 3 : 0);
					break;
				case 3:
					_dataMap.Remove(((VVoiceBattle)(item)).NodeID);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			List<VVoiceBattle> list = default;
			Func<VVoiceBattle, ValueDropdownItem> func = default;
			while (true)
			{
				List<VVoiceBattle> list2;
				Func<VVoiceBattle, ValueDropdownItem> func2;
				switch (num)
				{
				case 1:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (VVoiceBattle x) => new ValueDropdownItem(((VVoiceBattle)(x)).NodeID + " " + ((VVoiceBattle)(x)).DisplayName(), ((VVoiceBattle)(x)).NodeID));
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
				case 2:
					{
						return ((IEnumerable<VVoiceBattle>)(list)).Select((Func<VVoiceBattle, ValueDropdownItem>)(func));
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

		public VVoiceBattle GetOrDefault(int key)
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

		public VVoiceBattle Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<VVoiceBattle>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((VVoiceBattle)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<VVoiceBattle>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((VVoiceBattle)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
