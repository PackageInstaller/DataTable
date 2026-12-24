namespace cfg.action
{
	public class TbAnimationCutscene : TableBase<CAnimationCutscene>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CAnimationCutscene, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CAnimationCutscene x)
			{
				return new ValueDropdownItem(((CAnimationCutscene)(x)).Id + " " + ((CAnimationCutscene)(x)).DisplayName(), ((CAnimationCutscene)(x)).Id);
			}
		}

		private readonly Dictionary<int, CAnimationCutscene> _dataMap;

		private readonly List<CAnimationCutscene> _dataList;

		public override string NameSpace => "action";

		public Dictionary<int, CAnimationCutscene> DataMap => _dataMap;

		public List<CAnimationCutscene> DataList => _dataList;

		public CAnimationCutscene this[int key] => _dataMap[key];

		public TbAnimationCutscene(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1891_default;
			__obf_state_1891_2:
				{
					CAnimationCutscene cAnimationCutscene = CAnimationCutscene.DeserializeCAnimationCutscene((ByteBuf)(_buf));
					_dataList.Add(cAnimationCutscene);
					_dataMap.Add(((CAnimationCutscene)(cAnimationCutscene)).Id, cAnimationCutscene);
					num2 -= 1;
					goto IL_008b;
				}
			__obf_state_1891_default:
				base..ctor();
				_dataMap = new Dictionary<int, CAnimationCutscene>();
				_dataList = new List<CAnimationCutscene>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_008b;
			__obf_state_1891_1:
				{
					if (num2 <= 0)
					{
						return;
					}
					goto __obf_state_1891_2;
				}
			IL_008b:
				goto __obf_state_1891_1;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 3;
			int num2 = default;
			int num3 = default;
			CAnimationCutscene cAnimationCutscene = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 -= 1;
					goto IL_0074;
				case 4:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((CAnimationCutscene)(_dataMap[((CAnimationCutscene)(cAnimationCutscene)).Id])).ReDeserialize((ByteBuf)(_buf));
					break;
				case 0:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cAnimationCutscene = CAnimationCutscene.DeserializeCAnimationCutscene((ByteBuf)(_buf));
					if (!((TableBase<CAnimationCutscene>)(this)).AddItem((CAnimationCutscene)(cAnimationCutscene)))
					{
						num = 4;
						continue;
					}
					break;
				case 1:
					if (num2 > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 0;
						continue;
					}
					return;
				default:
					{
						num2 = ((ByteBuf)(_buf)).ReadSize();
						goto IL_0074;
					}
					IL_0074:
					num = 1;
					continue;
				}
				num = 2;
			}
		}

		public override bool AddItem(CAnimationCutscene item)
		{
			int num = ((item == null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 3:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					num = ((!_dataMap.TryAdd(((CAnimationCutscene)(item)).Id, item)) ? 1 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CAnimationCutscene item)
		{
			int num = ((item != null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 1:
					num = ((!_dataList.Remove(item)) ? 3 : 0);
					break;
				case 0:
					_dataMap.Remove(((CAnimationCutscene)(item)).Id);
					return (byte)(1) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			List<CAnimationCutscene> list = default;
			Func<CAnimationCutscene, ValueDropdownItem> func = default;
			while (true)
			{
				List<CAnimationCutscene> list2;
				Func<CAnimationCutscene, ValueDropdownItem> func2;
				switch (num)
				{
				case 2:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CAnimationCutscene x) => new ValueDropdownItem(((CAnimationCutscene)(x)).Id + " " + ((CAnimationCutscene)(x)).DisplayName(), ((CAnimationCutscene)(x)).Id));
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
				case 0:
					{
						return ((IEnumerable<CAnimationCutscene>)(list)).Select((Func<CAnimationCutscene, ValueDropdownItem>)(func));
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

		public CAnimationCutscene GetOrDefault(int key)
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

		public CAnimationCutscene Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CAnimationCutscene>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CAnimationCutscene)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CAnimationCutscene>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CAnimationCutscene)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
