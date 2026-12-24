namespace cfg.action
{
	public class TbAction : TableBase<Action>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<Action, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(Action x)
			{
				return new ValueDropdownItem(((cfg.action.Action)(x)).Id.ToString() + " " + ((cfg.action.Action)(x)).DisplayName(), ((cfg.action.Action)(x)).Id);
			}
		}

		private readonly Dictionary<EActionType, Action> _dataMap;

		private readonly List<Action> _dataList;

		public override string NameSpace => "action";

		public Dictionary<EActionType, Action> DataMap => _dataMap;

		public List<Action> DataList => _dataList;

		public Action this[EActionType key] => _dataMap[key];

		public TbAction(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1889_default;
			__obf_state_1889_default:
				base..ctor();
				_dataMap = new Dictionary<EActionType, Action>();
				_dataList = new List<Action>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_001a;
			__obf_state_1889_1:
				{
					Action action = cfg.action.Action.DeserializeAction((ByteBuf)(_buf));
					_dataList.Add(action);
					_dataMap.Add(((cfg.action.Action)(action)).Id, action);
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_001a;
				}
			__obf_state_1889_2:
				{
					if (num2 <= 0)
					{
						return;
					}
					goto __obf_state_1889_1;
				}
			IL_001a:
				goto __obf_state_1889_2;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			Action action = default;
			int num2 = default;
						goto __obf_state_1890_default;
			__obf_state_1890_2:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((cfg.action.Action)(_dataMap[((cfg.action.Action)(action)).Id])).ReDeserialize((ByteBuf)(_buf));
				goto IL_00a5;
			__obf_state_1890_1:
				num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_0075;
			__obf_state_1890_0:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				action = cfg.action.Action.DeserializeAction((ByteBuf)(_buf));
				if (!((TableBase<cfg.action.Action>)(this)).AddItem((cfg.action.Action)(action)))
				{
					goto __obf_state_1890_2;
				}
				goto IL_00a5;
			__obf_state_1890_3:
				if (num2 > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_1890_0;
				}
				return;
			__obf_state_1890_default:
				{
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0075;
				}
			IL_00a5:
				goto __obf_state_1890_1;
			IL_0075:
				goto __obf_state_1890_3;


		}

		public override bool AddItem(Action item)
		{
			int num = ((item != null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 2:
					num = (_dataMap.TryAdd(((cfg.action.Action)(item)).Id, item) ? 0 : 1);
					break;
				case 0:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(Action item)
		{
			int num = ((item == null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					_dataMap.Remove(((cfg.action.Action)(item)).Id);
					return (byte)(1) != 0;
				case 3:
					num = (_dataList.Remove(item) ? 0 : 1);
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
			Func<Action, ValueDropdownItem> func = default;
			List<Action> list = default;
			while (true)
			{
				List<Action> list2;
				Func<Action, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (Action x) => new ValueDropdownItem(((cfg.action.Action)(x)).Id.ToString() + " " + ((cfg.action.Action)(x)).DisplayName(), ((cfg.action.Action)(x)).Id));
					goto IL_0057;
				case 1:
					{
						return ((IEnumerable<cfg.action.Action>)(list)).Select((Func<cfg.action.Action, ValueDropdownItem>)(func));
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

		public Action GetOrDefault(EActionType key)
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

		public Action Get(EActionType key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<Action>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.action.Action)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<Action>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.action.Action)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
