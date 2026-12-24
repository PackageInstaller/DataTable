namespace cfg.talks
{
	public class TbBehaviourTalk : TableBase<CBehaviourTalk>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CBehaviourTalk, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CBehaviourTalk x)
			{
				return new ValueDropdownItem(((CBehaviourTalk)(x)).Id.ToString() + " " + ((CBehaviourTalk)(x)).DisplayName(), ((CBehaviourTalk)(x)).Id);
			}
		}

		private readonly Dictionary<EBehaviourType, CBehaviourTalk> _dataMap;

		private readonly List<CBehaviourTalk> _dataList;

		public override string NameSpace => "talks";

		public Dictionary<EBehaviourType, CBehaviourTalk> DataMap => _dataMap;

		public List<CBehaviourTalk> DataList => _dataList;

		public CBehaviourTalk this[EBehaviourType key] => _dataMap[key];

		public TbBehaviourTalk(ByteBuf _buf)
		{
			int num = 0;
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
					num = 1;
					continue;
				case 1:
				{
					CBehaviourTalk cBehaviourTalk = CBehaviourTalk.DeserializeCBehaviourTalk((ByteBuf)(_buf));
					_dataList.Add(cBehaviourTalk);
					_dataMap.Add(((CBehaviourTalk)(cBehaviourTalk)).Id, cBehaviourTalk);
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				}
				default:
					base..ctor();
					_dataMap = new Dictionary<EBehaviourType, CBehaviourTalk>();
					_dataList = new List<CBehaviourTalk>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				}
				num = 2;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 3;
			int num3 = default;
			int num2 = default;
			CBehaviourTalk cBehaviourTalk = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (num3 <= 0)
					{
						return;
					}
					num = 0;
					continue;
				case 2:
					num3 = ExprUtility.Subtract((num3), (1));
					break;
				case 1:
					((ByteBuf)(_buf)).ReaderIndex = (num2);
					((CBehaviourTalk)(_dataMap[((CBehaviourTalk)(cBehaviourTalk)).Id])).ReDeserialize((ByteBuf)(_buf));
					goto IL_0056;
				default:
					num3 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 0:
					{
						num2 = ((ByteBuf)(_buf)).ReaderIndex;
						cBehaviourTalk = CBehaviourTalk.DeserializeCBehaviourTalk((ByteBuf)(_buf));
						if (!((TableBase<CBehaviourTalk>)(this)).AddItem((CBehaviourTalk)(cBehaviourTalk)))
						{
							num = 1;
							continue;
						}
						goto IL_0056;
					}
					IL_0056:
					num = 2;
					continue;
				}
				num = 4;
			}
		}

		public override bool AddItem(CBehaviourTalk item)
		{
			int num = ((item == null) ? 0 : 3);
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
					num = ((!_dataMap.TryAdd(((CBehaviourTalk)(item)).Id, item)) ? 2 : 1);
					break;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CBehaviourTalk item)
		{
			int num = ((item == null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((!_dataList.Remove(item)) ? 1 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					_dataMap.Remove(((CBehaviourTalk)(item)).Id);
					return (byte)(1) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			Func<CBehaviourTalk, ValueDropdownItem> func = default;
			List<CBehaviourTalk> list = default;
			while (true)
			{
				List<CBehaviourTalk> list2;
				Func<CBehaviourTalk, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CBehaviourTalk x) => new ValueDropdownItem(((CBehaviourTalk)(x)).Id.ToString() + " " + ((CBehaviourTalk)(x)).DisplayName(), ((CBehaviourTalk)(x)).Id));
					goto IL_0057;
				case 2:
					{
						return ((IEnumerable<CBehaviourTalk>)(list)).Select((Func<CBehaviourTalk, ValueDropdownItem>)(func));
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

		public CBehaviourTalk GetOrDefault(EBehaviourType key)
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

		public CBehaviourTalk Get(EBehaviourType key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CBehaviourTalk>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CBehaviourTalk)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CBehaviourTalk>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CBehaviourTalk)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
