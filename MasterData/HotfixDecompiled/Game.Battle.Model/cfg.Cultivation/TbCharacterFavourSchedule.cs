namespace cfg.Cultivation
{
	public class TbCharacterFavourSchedule : TableBase<CTbCharacterFavourSchedule>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CTbCharacterFavourSchedule, ValueDropdownItem> <>9__6_0;

			internal ValueDropdownItem <RefTbDropDown>b__6_0(CTbCharacterFavourSchedule x)
			{
				return new ValueDropdownItem((((CTbCharacterFavourSchedule)(x)).IP, ((CTbCharacterFavourSchedule)(x)).ScheduleType).ToString() + " " + ((CTbCharacterFavourSchedule)(x)).DisplayName(), (((CTbCharacterFavourSchedule)(x)).IP, ((CTbCharacterFavourSchedule)(x)).ScheduleType));
			}
		}

		private readonly List<CTbCharacterFavourSchedule> _dataList;

		private Dictionary<(cfg.ip_character.IPCharacterEnum, ECharacterScheduleType), CTbCharacterFavourSchedule> _dataMapUnion;

		public override string NameSpace => "Cultivation";

		public List<CTbCharacterFavourSchedule> DataList => _dataList;

		public TbCharacterFavourSchedule(ByteBuf _buf)
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					CTbCharacterFavourSchedule item = CTbCharacterFavourSchedule.DeserializeCTbCharacterFavourSchedule((ByteBuf)(_buf));
					_dataList.Add(item);
					num2 -= 1;
					goto IL_0063;
				}
				default:
					base..ctor();
					_dataList = new List<CTbCharacterFavourSchedule>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0063;
				case 2:
					num = ((num2 <= 0) ? 0 : 1);
					break;
				case 0:
					{
						_dataMapUnion = new Dictionary<(cfg.ip_character.IPCharacterEnum, ECharacterScheduleType), CTbCharacterFavourSchedule>();
						List<CTbCharacterFavourSchedule>.Enumerator enumerator = _dataList.GetEnumerator();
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
								CTbCharacterFavourSchedule current = enumerator.Current;
								_dataMapUnion.Add((((CTbCharacterFavourSchedule)(current)).IP, ((CTbCharacterFavourSchedule)(current)).ScheduleType), current);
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
					IL_0063:
					num = 2;
					break;
				}
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			int num3 = default;
			CTbCharacterFavourSchedule cTbCharacterFavourSchedule = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (num2 <= 0)
					{
						return;
					}
					num = 3;
					continue;
				case 1:
					num2 = ExprUtility.Subtract((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_00cc;
				case 2:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((CTbCharacterFavourSchedule)(_dataMapUnion[(((CTbCharacterFavourSchedule)(cTbCharacterFavourSchedule)).IP, ((CTbCharacterFavourSchedule)(cTbCharacterFavourSchedule)).ScheduleType)])).ReDeserialize((ByteBuf)(_buf));
					break;
				case 3:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cTbCharacterFavourSchedule = CTbCharacterFavourSchedule.DeserializeCTbCharacterFavourSchedule((ByteBuf)(_buf));
					if (!((TableBase<CTbCharacterFavourSchedule>)(this)).AddItem((CTbCharacterFavourSchedule)(cTbCharacterFavourSchedule)))
					{
						num = 2;
						continue;
					}
					break;
				default:
					{
						num2 = ((ByteBuf)(_buf)).ReadSize();
						goto IL_00cc;
					}
					IL_00cc:
					num = 4;
					continue;
				}
				num = 1;
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			List<CTbCharacterFavourSchedule> list = default;
			Func<CTbCharacterFavourSchedule, ValueDropdownItem> func = default;
			while (true)
			{
				List<CTbCharacterFavourSchedule> list2;
				Func<CTbCharacterFavourSchedule, ValueDropdownItem> func2;
				switch (num)
				{
				case 1:
					list2 = list;
					func2 = (<>c.<>9__6_0 = (CTbCharacterFavourSchedule x) => new ValueDropdownItem((((CTbCharacterFavourSchedule)(x)).IP, ((CTbCharacterFavourSchedule)(x)).ScheduleType).ToString() + " " + ((CTbCharacterFavourSchedule)(x)).DisplayName(), (((CTbCharacterFavourSchedule)(x)).IP, ((CTbCharacterFavourSchedule)(x)).ScheduleType)));
					goto IL_0057;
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
				case 2:
					{
						return ((IEnumerable<CTbCharacterFavourSchedule>)(list)).Select((Func<CTbCharacterFavourSchedule, ValueDropdownItem>)(func));
					}
					IL_0057:
					func = func2;
					list = list2;
					num = 2;
					break;
				}
			}
		}

		public override bool AddItem(CTbCharacterFavourSchedule item)
		{
			int num = ((item == null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 2:
					num = (_dataMapUnion.TryAdd((((CTbCharacterFavourSchedule)(item)).IP, ((CTbCharacterFavourSchedule)(item)).ScheduleType), item) ? 3 : 0);
					break;
				case 3:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 0:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CTbCharacterFavourSchedule item)
		{
			int num = ((item == null) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				case 2:
					_dataMapUnion.Remove((((CTbCharacterFavourSchedule)(item)).IP, ((CTbCharacterFavourSchedule)(item)).ScheduleType));
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					num = ((!_dataList.Remove(item)) ? 3 : 2);
					break;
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

		public CTbCharacterFavourSchedule Get(cfg.ip_character.IPCharacterEnum IP, ECharacterScheduleType ScheduleType)
		{
			switch (0)
			{
			default:
			{
				if (!_dataMapUnion.TryGetValue((IP, ScheduleType), out var value))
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
				List<CTbCharacterFavourSchedule>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CTbCharacterFavourSchedule)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CTbCharacterFavourSchedule>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CTbCharacterFavourSchedule)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
