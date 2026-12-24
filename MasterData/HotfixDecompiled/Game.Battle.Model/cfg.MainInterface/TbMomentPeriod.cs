namespace cfg.MainInterface
{
	public class TbMomentPeriod : TableBase<CMomentPeriod>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CMomentPeriod, ValueDropdownItem> <>9__6_0;

			internal ValueDropdownItem <RefTbDropDown>b__6_0(CMomentPeriod x)
			{
				return new ValueDropdownItem(((CMomentPeriod)(x)).StartTime + " " + ((CMomentPeriod)(x)).DisplayName(), ((CMomentPeriod)(x)).StartTime);
			}
		}

		private readonly List<CMomentPeriod> _dataList;

		private Dictionary<string, CMomentPeriod> _dataMap_start_time;

		public override string NameSpace => "MainInterface";

		public List<CMomentPeriod> DataList => _dataList;

		public TbMomentPeriod(ByteBuf _buf)
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					CMomentPeriod item = CMomentPeriod.DeserializeCMomentPeriod((ByteBuf)(_buf));
					_dataList.Add(item);
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_0020;
				}
				default:
					base..ctor();
					_dataList = new List<CMomentPeriod>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0020;
				case 0:
					num = ((num2 <= 0) ? 2 : 1);
					break;
				case 2:
					{
						_dataMap_start_time = new Dictionary<string, CMomentPeriod>();
						List<CMomentPeriod>.Enumerator enumerator = _dataList.GetEnumerator();
						try
						{
							while (true)
							{
								num = 0;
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
								CMomentPeriod current = enumerator.Current;
								_dataMap_start_time.Add(((CMomentPeriod)(current)).StartTime, current);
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
					IL_0020:
					num = 0;
					break;
				}
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 4;
			int num2 = default;
			CMomentPeriod cMomentPeriod = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 = ((ByteBuf)(_buf)).ReaderIndex;
					cMomentPeriod = CMomentPeriod.DeserializeCMomentPeriod((ByteBuf)(_buf));
					if (!((TableBase<CMomentPeriod>)(this)).AddItem((CMomentPeriod)(cMomentPeriod)))
					{
						num = 1;
						continue;
					}
					break;
				case 2:
					num3 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00d5;
				case 0:
					if (num3 <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 3;
					continue;
				default:
					num3 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_00d5;
				case 1:
					{
						((ByteBuf)(_buf)).ReaderIndex = (num2);
						((CMomentPeriod)(_dataMap_start_time[((CMomentPeriod)(cMomentPeriod)).StartTime])).ReDeserialize((ByteBuf)(_buf));
						break;
					}
					IL_00d5:
					num = 0;
					continue;
				}
				num = 2;
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			Func<CMomentPeriod, ValueDropdownItem> func = default;
			List<CMomentPeriod> list = default;
			while (true)
			{
				List<CMomentPeriod> list2;
				Func<CMomentPeriod, ValueDropdownItem> func2;
				switch (num)
				{
				default:
					list2 = _dataList;
					func2 = <>c.<>9__6_0;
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
					func2 = (<>c.<>9__6_0 = (CMomentPeriod x) => new ValueDropdownItem(((CMomentPeriod)(x)).StartTime + " " + ((CMomentPeriod)(x)).DisplayName(), ((CMomentPeriod)(x)).StartTime));
					goto IL_0057;
				case 0:
					{
						return ((IEnumerable<CMomentPeriod>)(list)).Select((Func<CMomentPeriod, ValueDropdownItem>)(func));
					}
					IL_0057:
					func = func2;
					list = list2;
					num = 0;
					break;
				}
			}
		}

		public override bool AddItem(CMomentPeriod item)
		{
			int num = ((item == null) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 1:
					num = ((!_dataMap_start_time.ContainsKey(((CMomentPeriod)(item)).StartTime)) ? 2 : 3);
					break;
				case 2:
					_dataMap_start_time.Add(((CMomentPeriod)(item)).StartTime, item);
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(CMomentPeriod item)
		{
			int num = ((item != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((!_dataList.Remove(item)) ? 2 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					_dataMap_start_time.Remove(((CMomentPeriod)(item)).StartTime);
					return (byte)(1) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable GetDataList()
		{
			return _dataList;
		}

		public CMomentPeriod GetByStartTime(string key)
		{
			switch (0)
			{
			default:
			{
				if (!_dataMap_start_time.TryGetValue(key, out var value))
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
				List<CMomentPeriod>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CMomentPeriod)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CMomentPeriod>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CMomentPeriod)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
