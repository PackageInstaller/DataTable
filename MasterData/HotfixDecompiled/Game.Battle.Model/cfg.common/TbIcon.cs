namespace cfg.common
{
	public class TbIcon : TableBase<Icon>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<Icon, ValueDropdownItem> <>9__7_0;

			internal ValueDropdownItem <RefTbDropDown>b__7_0(Icon x)
			{
				return new ValueDropdownItem(((Icon)(x)).Id + " " + ((Icon)(x)).DisplayName(), ((Icon)(x)).Id);
			}
		}

		private readonly List<Icon> _dataList;

		private Dictionary<int, Icon> _dataMap_id;

		private Dictionary<string, Icon> _dataMap_name;

		public override string NameSpace => "common";

		public List<Icon> DataList => _dataList;

		public TbIcon(ByteBuf _buf)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					Icon item = Icon.DeserializeIcon((ByteBuf)(_buf));
					_dataList.Add(item);
					num2 -= 1;
					goto IL_008c;
				}
				case 0:
					num = ((num2 > ExprUtility.Multiply((-1691519837), (0))) ? 2 : 3);
					break;
				default:
					base..ctor();
					_dataList = new List<Icon>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_008c;
				case 3:
					{
						_dataMap_id = new Dictionary<int, Icon>();
						_dataMap_name = new Dictionary<string, Icon>();
						List<Icon>.Enumerator enumerator = _dataList.GetEnumerator();
						try
						{
							while (true)
							{
								num = 1;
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
								Icon current = enumerator.Current;
								_dataMap_id.Add(((Icon)(current)).Id, current);
								_dataMap_name.Add(((Icon)(current)).Name, current);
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
					IL_008c:
					num = 0;
					break;
				}
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 4;
			int num2 = default;
			Icon icon = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 = ((ByteBuf)(_buf)).ReaderIndex;
					icon = Icon.DeserializeIcon((ByteBuf)(_buf));
					if (!((TableBase<Icon>)(this)).AddItem((Icon)(icon)))
					{
						num = 2;
						continue;
					}
					break;
				default:
					num3 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_008c;
				case 1:
					num3 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_008c;
				case 3:
					if (num3 > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 0;
						continue;
					}
					return;
				case 2:
					{
						((ByteBuf)(_buf)).ReaderIndex = (num2);
						((Icon)(_dataMap_id[((Icon)(icon)).Id])).ReDeserialize((ByteBuf)(_buf));
						break;
					}
					IL_008c:
					num = 3;
					continue;
				}
				num = 1;
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			Func<Icon, ValueDropdownItem> func = default;
			List<Icon> list = default;
			while (true)
			{
				List<Icon> list2;
				Func<Icon, ValueDropdownItem> func2;
				switch (num)
				{
				default:
					list2 = _dataList;
					func2 = <>c.<>9__7_0;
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
					func2 = (<>c.<>9__7_0 = (Icon x) => new ValueDropdownItem(((Icon)(x)).Id + " " + ((Icon)(x)).DisplayName(), ((Icon)(x)).Id));
					goto IL_0057;
				case 1:
					{
						return ((IEnumerable<Icon>)(list)).Select((Func<Icon, ValueDropdownItem>)(func));
					}
					IL_0057:
					func = func2;
					list = list2;
					num = 1;
					break;
				}
			}
		}

		public override bool AddItem(Icon item)
		{
			int num = ((item != null) ? 2 : 4);
						goto __obf_state_1927_2;
			__obf_state_1927_2:
				if (!_dataMap_id.ContainsKey(((Icon)(item)).Id))
				{
					goto __obf_state_1927_0;
				}
				goto IL_00d6;
			__obf_state_1927_1:
				_dataMap_id.Add(((Icon)(item)).Id, item);
				_dataMap_name.Add(((Icon)(item)).Name, item);
				_dataList.Add(item);
				return (byte)(1) != 0;
			__obf_state_1927_0:
				if (!_dataMap_name.ContainsKey(((Icon)(item)).Name))
				{
					goto __obf_state_1927_1;
				}
				goto IL_00d6;
			__obf_state_1927_default:
				return (byte)(0) != 0;
			__obf_state_1927_3:
				{
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			IL_00d6:
				goto __obf_state_1927_3;


		}

		public override bool RemoveItem(Icon item)
		{
			int num = ((item != null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((!_dataList.Remove(item)) ? 3 : 1);
					break;
				case 1:
					_dataMap_id.Remove(((Icon)(item)).Id);
					_dataMap_name.Remove(((Icon)(item)).Name);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable GetDataList()
		{
			return _dataList;
		}

		public Icon GetById(int key)
		{
			switch (0)
			{
			default:
			{
				if (!_dataMap_id.TryGetValue(key, out var value))
				{
					return null;
				}
				return value;
			}
			}
		}

		public Icon GetByName(string key)
		{
			switch (0)
			{
			default:
			{
				if (!_dataMap_name.TryGetValue(key, out var value))
				{
					return null;
				}
				return value;
			}
			}
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<Icon>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((Icon)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<Icon>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((Icon)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
