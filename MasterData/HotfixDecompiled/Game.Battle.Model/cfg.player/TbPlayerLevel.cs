namespace cfg.player
{
	public class TbPlayerLevel : TableBase<PlayerLevel>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<PlayerLevel, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(PlayerLevel x)
			{
				return new ValueDropdownItem(((PlayerLevel)(x)).Id + " " + ((PlayerLevel)(x)).DisplayName(), ((PlayerLevel)(x)).Id);
			}
		}

		private readonly Dictionary<int, PlayerLevel> _dataMap;

		private readonly List<PlayerLevel> _dataList;

		public override string NameSpace => "player";

		public Dictionary<int, PlayerLevel> DataMap => _dataMap;

		public List<PlayerLevel> DataList => _dataList;

		public PlayerLevel this[int key] => _dataMap[key];

		public TbPlayerLevel(ByteBuf _buf)
		{
			int num = 2;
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
					num = 1;
					continue;
				case 1:
				{
					PlayerLevel playerLevel = PlayerLevel.DeserializePlayerLevel((ByteBuf)(_buf));
					_dataList.Add(playerLevel);
					_dataMap.Add(((PlayerLevel)(playerLevel)).Id, playerLevel);
					num2 = ExprUtility.Subtract((num2), (1));
					break;
				}
				default:
					base..ctor();
					_dataMap = new Dictionary<int, PlayerLevel>();
					_dataList = new List<PlayerLevel>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				}
				num = 0;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 3;
			int num3 = default;
			PlayerLevel playerLevel = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((PlayerLevel)(_dataMap[((PlayerLevel)(playerLevel)).Id])).ReDeserialize((ByteBuf)(_buf));
					break;
				case 4:
					if (num2 <= 0)
					{
						return;
					}
					num = 0;
					continue;
				case 0:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					playerLevel = PlayerLevel.DeserializePlayerLevel((ByteBuf)(_buf));
					if (!((TableBase<PlayerLevel>)(this)).AddItem((PlayerLevel)(playerLevel)))
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0025;
				case 2:
					{
						num2 -= 1;
						goto IL_0025;
					}
					IL_0025:
					num = 4;
					continue;
				}
				num = 2;
			}
		}

		public override bool AddItem(PlayerLevel item)
		{
			int num = ((item == null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((!_dataMap.TryAdd(((PlayerLevel)(item)).Id, item)) ? 3 : 1);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(PlayerLevel item)
		{
			int num = ((item == null) ? 3 : 2);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((!_dataList.Remove(item)) ? 1 : 0);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					_dataMap.Remove(((PlayerLevel)(item)).Id);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			Func<PlayerLevel, ValueDropdownItem> func = default;
			List<PlayerLevel> list = default;
			while (true)
			{
				List<PlayerLevel> list2;
				Func<PlayerLevel, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (PlayerLevel x) => new ValueDropdownItem(((PlayerLevel)(x)).Id + " " + ((PlayerLevel)(x)).DisplayName(), ((PlayerLevel)(x)).Id));
					goto IL_0057;
				case 1:
					{
						return ((IEnumerable<PlayerLevel>)(list)).Select((Func<PlayerLevel, ValueDropdownItem>)(func));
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

		public PlayerLevel GetOrDefault(int key)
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

		public PlayerLevel Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<PlayerLevel>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((PlayerLevel)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<PlayerLevel>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((PlayerLevel)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
