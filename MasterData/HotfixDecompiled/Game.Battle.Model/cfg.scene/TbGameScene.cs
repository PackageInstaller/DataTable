namespace cfg.scene
{
	public class TbGameScene : TableBase<GameScene>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<GameScene, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(GameScene x)
			{
				return new ValueDropdownItem(((CBasesScene)(x)).Id + " " + ((GameScene)(x)).DisplayName(), ((CBasesScene)(x)).Id);
			}
		}

		private readonly Dictionary<int, GameScene> _dataMap;

		private readonly List<GameScene> _dataList;

		public override string NameSpace => "scene";

		public Dictionary<int, GameScene> DataMap => _dataMap;

		public List<GameScene> DataList => _dataList;

		public GameScene this[int key] => _dataMap[key];

		public TbGameScene(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (num2 > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 1;
						continue;
					}
					return;
				case 1:
				{
					GameScene gameScene = GameScene.DeserializeGameScene((ByteBuf)(_buf));
					_dataList.Add(gameScene);
					_dataMap.Add(((CBasesScene)(gameScene)).Id, gameScene);
					num2 = ExprUtility.Subtract((num2), (1));
					break;
				}
				default:
					base..ctor();
					_dataMap = new Dictionary<int, GameScene>();
					_dataList = new List<GameScene>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				}
				num = 0;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
			GameScene gameScene = default;
						goto __obf_state_1554_default;
			__obf_state_1554_default:
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0022;
			__obf_state_1554_2:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				gameScene = GameScene.DeserializeGameScene((ByteBuf)(_buf));
				if (!((TableBase<GameScene>)(this)).AddItem((GameScene)(gameScene)))
				{
					goto __obf_state_1554_4;
				}
				goto IL_0097;
			__obf_state_1554_4:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((GameScene)(_dataMap[((CBasesScene)(gameScene)).Id])).ReDeserialize((ByteBuf)(_buf));
				goto IL_0097;
			__obf_state_1554_0:
				num2 -= 1;
				goto IL_0022;
			__obf_state_1554_3:
				{
					if (num2 > ExprUtility.Multiply((-1691519837), (0)))
					{
						goto __obf_state_1554_2;
					}
					return;
				}
			IL_0022:
				goto __obf_state_1554_3;
			IL_0097:
				goto __obf_state_1554_0;


		}

		public override bool AddItem(GameScene item)
		{
			int num = ((item != null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((!_dataMap.TryAdd(((CBasesScene)(item)).Id, item)) ? 3 : 1);
					break;
				case 1:
					_dataList.Add(item);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(GameScene item)
		{
			int num = ((item != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((!_dataList.Remove(item)) ? 2 : 1);
					break;
				case 1:
					_dataMap.Remove(((CBasesScene)(item)).Id);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			List<GameScene> list = default;
			Func<GameScene, ValueDropdownItem> func = default;
			while (true)
			{
				List<GameScene> list2;
				Func<GameScene, ValueDropdownItem> func2;
				switch (num)
				{
				case 0:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (GameScene x) => new ValueDropdownItem(((CBasesScene)(x)).Id + " " + ((GameScene)(x)).DisplayName(), ((CBasesScene)(x)).Id));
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
				case 1:
					{
						return ((IEnumerable<GameScene>)(list)).Select((Func<GameScene, ValueDropdownItem>)(func));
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

		public GameScene GetOrDefault(int key)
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

		public GameScene Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<GameScene>.Enumerator enumerator = _dataList.GetEnumerator();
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
				List<GameScene>.Enumerator enumerator = _dataList.GetEnumerator();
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
