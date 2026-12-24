namespace cfg.scene
{
	public class TbSceneLightInfo : TableBase<SceneLightInfo>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<SceneLightInfo, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(SceneLightInfo x)
			{
				return new ValueDropdownItem(((SceneLightInfo)(x)).SceneId + " " + ((SceneLightInfo)(x)).DisplayName(), ((SceneLightInfo)(x)).SceneId);
			}
		}

		private readonly Dictionary<int, SceneLightInfo> _dataMap;

		private readonly List<SceneLightInfo> _dataList;

		public override string NameSpace => "scene";

		public Dictionary<int, SceneLightInfo> DataMap => _dataMap;

		public List<SceneLightInfo> DataList => _dataList;

		public SceneLightInfo this[int key] => _dataMap[key];

		public TbSceneLightInfo(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1556_default;
			__obf_state_1556_1:
				{
					SceneLightInfo sceneLightInfo = SceneLightInfo.DeserializeSceneLightInfo((ByteBuf)(_buf));
					_dataList.Add(sceneLightInfo);
					_dataMap.Add(((SceneLightInfo)(sceneLightInfo)).SceneId, sceneLightInfo);
					num2 -= 1;
					goto IL_009b;
				}
			__obf_state_1556_default:
				base..ctor();
				_dataMap = new Dictionary<int, SceneLightInfo>();
				_dataList = new List<SceneLightInfo>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_009b;
			__obf_state_1556_0:
				{
					if (num2 <= 0)
					{
						return;
					}
					goto __obf_state_1556_1;
				}
			IL_009b:
				goto __obf_state_1556_0;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 3;
			int num3 = default;
			SceneLightInfo sceneLightInfo = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					sceneLightInfo = SceneLightInfo.DeserializeSceneLightInfo((ByteBuf)(_buf));
					if (!((TableBase<SceneLightInfo>)(this)).AddItem((SceneLightInfo)(sceneLightInfo)))
					{
						num = 0;
						continue;
					}
					break;
				case 4:
					if (num2 <= 0)
					{
						return;
					}
					num = 2;
					continue;
				case 0:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((SceneLightInfo)(_dataMap[((SceneLightInfo)(sceneLightInfo)).SceneId])).ReDeserialize((ByteBuf)(_buf));
					break;
				default:
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0065;
				case 1:
					{
						num2 -= 1;
						goto IL_0065;
					}
					IL_0065:
					num = 4;
					continue;
				}
				num = 1;
			}
		}

		public override bool AddItem(SceneLightInfo item)
		{
			int num = ((item != null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 1:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 3:
					num = ((!_dataMap.TryAdd(((SceneLightInfo)(item)).SceneId, item)) ? 2 : 1);
					break;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(SceneLightInfo item)
		{
			int num = ((item == null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 3:
					_dataMap.Remove(((SceneLightInfo)(item)).SceneId);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					num = (_dataList.Remove(item) ? 3 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			Func<SceneLightInfo, ValueDropdownItem> func = default;
			List<SceneLightInfo> list = default;
			while (true)
			{
				List<SceneLightInfo> list2;
				Func<SceneLightInfo, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (SceneLightInfo x) => new ValueDropdownItem(((SceneLightInfo)(x)).SceneId + " " + ((SceneLightInfo)(x)).DisplayName(), ((SceneLightInfo)(x)).SceneId));
					goto IL_0057;
				case 1:
					{
						return ((IEnumerable<SceneLightInfo>)(list)).Select((Func<SceneLightInfo, ValueDropdownItem>)(func));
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

		public SceneLightInfo GetOrDefault(int key)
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

		public SceneLightInfo Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<SceneLightInfo>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((SceneLightInfo)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<SceneLightInfo>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((SceneLightInfo)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
