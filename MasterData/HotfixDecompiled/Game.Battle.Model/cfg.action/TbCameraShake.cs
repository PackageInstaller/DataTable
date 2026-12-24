namespace cfg.action
{
	public class TbCameraShake : TableBase<CCameraShake>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CCameraShake, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CCameraShake x)
			{
				return new ValueDropdownItem(((CCameraShake)(x)).Id + " " + ((CCameraShake)(x)).DisplayName(), ((CCameraShake)(x)).Id);
			}
		}

		private readonly Dictionary<int, CCameraShake> _dataMap;

		private readonly List<CCameraShake> _dataList;

		public override string NameSpace => "action";

		public Dictionary<int, CCameraShake> DataMap => _dataMap;

		public List<CCameraShake> DataList => _dataList;

		public CCameraShake this[int key] => _dataMap[key];

		public TbCameraShake(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1894_default;
			__obf_state_1894_default:
				base..ctor();
				_dataMap = new Dictionary<int, CCameraShake>();
				_dataList = new List<CCameraShake>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_001a;
			__obf_state_1894_2:
				{
					CCameraShake cCameraShake = CCameraShake.DeserializeCCameraShake((ByteBuf)(_buf));
					_dataList.Add(cCameraShake);
					_dataMap.Add(((CCameraShake)(cCameraShake)).Id, cCameraShake);
					num2 -= 1;
					goto IL_001a;
				}
			__obf_state_1894_0:
				{
					if (num2 > ExprUtility.Multiply((-1691519837), (0)))
					{
						goto __obf_state_1894_2;
					}
					return;
				}
			IL_001a:
				goto __obf_state_1894_0;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
			CCameraShake cCameraShake = default;
						goto __obf_state_1895_default;
			__obf_state_1895_default:
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_00b9;
			__obf_state_1895_4:
				if (num2 <= ExprUtility.Multiply((-1691519837), (0)))
				{
					return;
				}
				goto __obf_state_1895_1;
			__obf_state_1895_0:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((CCameraShake)(_dataMap[((CCameraShake)(cCameraShake)).Id])).ReDeserialize((ByteBuf)(_buf));
				goto IL_004f;
			__obf_state_1895_1:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cCameraShake = CCameraShake.DeserializeCCameraShake((ByteBuf)(_buf));
				if (!((TableBase<CCameraShake>)(this)).AddItem((CCameraShake)(cCameraShake)))
				{
					goto __obf_state_1895_0;
				}
				goto IL_004f;
			__obf_state_1895_3:
				{
					num2 -= 1;
					goto IL_00b9;
				}
			IL_004f:
				goto __obf_state_1895_3;
			IL_00b9:
				goto __obf_state_1895_4;


		}

		public override bool AddItem(CCameraShake item)
		{
			int num = ((item == null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((!_dataMap.TryAdd(((CCameraShake)(item)).Id, item)) ? 0 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 0:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CCameraShake item)
		{
			int num = ((item != null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((!_dataList.Remove(item)) ? 3 : 1);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					_dataMap.Remove(((CCameraShake)(item)).Id);
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			List<CCameraShake> list = default;
			Func<CCameraShake, ValueDropdownItem> func = default;
			while (true)
			{
				List<CCameraShake> list2;
				Func<CCameraShake, ValueDropdownItem> func2;
				switch (num)
				{
				case 2:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CCameraShake x) => new ValueDropdownItem(((CCameraShake)(x)).Id + " " + ((CCameraShake)(x)).DisplayName(), ((CCameraShake)(x)).Id));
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
						return ((IEnumerable<CCameraShake>)(list)).Select((Func<CCameraShake, ValueDropdownItem>)(func));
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

		public CCameraShake GetOrDefault(int key)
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

		public CCameraShake Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CCameraShake>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CCameraShake)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CCameraShake>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CCameraShake)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
