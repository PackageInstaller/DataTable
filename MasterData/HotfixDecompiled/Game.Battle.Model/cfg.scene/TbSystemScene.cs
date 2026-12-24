namespace cfg.scene
{
	public class TbSystemScene : TableBase<SystemScene>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<SystemScene, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(SystemScene x)
			{
				return new ValueDropdownItem(((CBasesScene)(x)).Id + " " + ((SystemScene)(x)).DisplayName(), ((CBasesScene)(x)).Id);
			}
		}

		private readonly Dictionary<int, SystemScene> _dataMap;

		private readonly List<SystemScene> _dataList;

		public override string NameSpace => "scene";

		public Dictionary<int, SystemScene> DataMap => _dataMap;

		public List<SystemScene> DataList => _dataList;

		public SystemScene this[int key] => _dataMap[key];

		public TbSystemScene(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1557_default;
			__obf_state_1557_1:
				if (num2 > 0)
				{
					goto __obf_state_1557_0;
				}
				return;
			__obf_state_1557_0:
				{
					SystemScene systemScene = SystemScene.DeserializeSystemScene((ByteBuf)(_buf));
					_dataList.Add(systemScene);
					_dataMap.Add(((CBasesScene)(systemScene)).Id, systemScene);
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0022;
				}
			__obf_state_1557_default:
				{
					base..ctor();
					_dataMap = new Dictionary<int, SystemScene>();
					_dataList = new List<SystemScene>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0022;
				}
			IL_0022:
				goto __obf_state_1557_1;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
			SystemScene systemScene = default;
						goto __obf_state_1558_default;
			__obf_state_1558_4:
				num3 -= ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_008d;
			__obf_state_1558_3:
				if (num3 > 0)
				{
					goto __obf_state_1558_1;
				}
				return;
			__obf_state_1558_0:
				((ByteBuf)(_buf)).ReaderIndex = (num2);
				((SystemScene)(_dataMap[((CBasesScene)(systemScene)).Id])).ReDeserialize((ByteBuf)(_buf));
				goto IL_00a6;
			__obf_state_1558_default:
				num3 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_008d;
			__obf_state_1558_1:
				{
					num2 = ((ByteBuf)(_buf)).ReaderIndex;
					systemScene = SystemScene.DeserializeSystemScene((ByteBuf)(_buf));
					if (!((TableBase<SystemScene>)(this)).AddItem((SystemScene)(systemScene)))
					{
						goto __obf_state_1558_0;
					}
					goto IL_00a6;
				}
			IL_00a6:
				goto __obf_state_1558_4;
			IL_008d:
				goto __obf_state_1558_3;


		}

		public override bool AddItem(SystemScene item)
		{
			int num = ((item != null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 0:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 1:
					num = ((!_dataMap.TryAdd(((CBasesScene)(item)).Id, item)) ? 3 : 0);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(SystemScene item)
		{
			int num = ((item != null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((!_dataList.Remove(item)) ? 1 : 0);
					break;
				case 0:
					_dataMap.Remove(((CBasesScene)(item)).Id);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			Func<SystemScene, ValueDropdownItem> func = default;
			List<SystemScene> list = default;
			while (true)
			{
				List<SystemScene> list2;
				Func<SystemScene, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (SystemScene x) => new ValueDropdownItem(((CBasesScene)(x)).Id + " " + ((SystemScene)(x)).DisplayName(), ((CBasesScene)(x)).Id));
					goto IL_0057;
				case 2:
					{
						return ((IEnumerable<SystemScene>)(list)).Select((Func<SystemScene, ValueDropdownItem>)(func));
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

		public SystemScene GetOrDefault(int key)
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

		public SystemScene Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<SystemScene>.Enumerator enumerator = _dataList.GetEnumerator();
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
				List<SystemScene>.Enumerator enumerator = _dataList.GetEnumerator();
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
