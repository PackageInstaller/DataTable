namespace cfg.scene
{
	public class TbScene : TableBase<CBasesScene>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CBasesScene, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CBasesScene x)
			{
				return new ValueDropdownItem(((CBasesScene)(x)).Id + " " + ((CBasesScene)(x)).DisplayName(), ((CBasesScene)(x)).Id);
			}
		}

		private readonly Dictionary<int, CBasesScene> _dataMap;

		private readonly List<CBasesScene> _dataList;

		public override string NameSpace => "scene";

		public Dictionary<int, CBasesScene> DataMap => _dataMap;

		public List<CBasesScene> DataList => _dataList;

		public CBasesScene this[int key] => _dataMap[key];

		public TbScene(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1555_default;
			__obf_state_1555_1:
				{
					CBasesScene cBasesScene = CBasesScene.DeserializeCBasesScene((ByteBuf)(_buf));
					_dataList.Add(cBasesScene);
					_dataMap.Add(((CBasesScene)(cBasesScene)).Id, cBasesScene);
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00a4;
				}
			__obf_state_1555_default:
				base..ctor();
				_dataMap = new Dictionary<int, CBasesScene>();
				_dataList = new List<CBasesScene>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_00a4;
			__obf_state_1555_0:
				{
					if (num2 <= 0)
					{
						return;
					}
					goto __obf_state_1555_1;
				}
			IL_00a4:
				goto __obf_state_1555_0;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 4;
			int num3 = default;
			CBasesScene cBasesScene2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num3 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0050;
				case 1:
					_dataMap[((CBasesScene)(cBasesScene2)).Id] = cBasesScene2;
					goto IL_00fd;
				case 3:
					if (num2 < _dataList.Count)
					{
						num = 0;
						continue;
					}
					return;
				case 5:
					cBasesScene2 = CBasesScene.DeserializeCBasesScene((ByteBuf)(_buf));
					if (!((TableBase<CBasesScene>)(this)).AddItem((CBasesScene)(cBasesScene2)))
					{
						num = 1;
						continue;
					}
					goto IL_00fd;
				case 7:
					num = ((num3 > 0) ? 5 : 6);
					continue;
				case 2:
					num3 = ExprUtility.Subtract((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0050;
				case 6:
					num2 = 0;
					break;
				case 0:
					{
						CBasesScene cBasesScene = _dataList[num2];
						_dataList[num2] = _dataMap[((CBasesScene)(cBasesScene)).Id];
						num2 = ExprUtility.Add((num2), (1));
						break;
					}
					IL_00fd:
					num = 2;
					continue;
					IL_0050:
					num = 7;
					continue;
				}
				num = 3;
			}
		}

		public override bool AddItem(CBasesScene item)
		{
			int num = ((item != null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 2:
					num = ((!_dataMap.TryAdd(((CBasesScene)(item)).Id, item)) ? 3 : 1);
					break;
				case 1:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(CBasesScene item)
		{
			int num = ((item != null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					_dataMap.Remove(((CBasesScene)(item)).Id);
					return (byte)(1) != 0;
				case 2:
					num = ((!_dataList.Remove(item)) ? 1 : 0);
					break;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			Func<CBasesScene, ValueDropdownItem> func = default;
			List<CBasesScene> list = default;
			while (true)
			{
				List<CBasesScene> list2;
				Func<CBasesScene, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CBasesScene x) => new ValueDropdownItem(((CBasesScene)(x)).Id + " " + ((CBasesScene)(x)).DisplayName(), ((CBasesScene)(x)).Id));
					goto IL_0057;
				case 0:
					{
						return ((IEnumerable<CBasesScene>)(list)).Select((Func<CBasesScene, ValueDropdownItem>)(func));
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

		public T GetOrDefaultAs<T>(int key) where T : CBasesScene
		{
			if (!_dataMap.TryGetValue(key, out var value))
			{
				return null;
			}
			return (T)value;
		}

		public T GetAs<T>(int key) where T : CBasesScene
		{
			return (T)_dataMap[key];
		}

		public CBasesScene GetOrDefault(int key)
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

		public CBasesScene Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CBasesScene>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CBasesScene)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CBasesScene>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CBasesScene)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
