namespace cfg.VoiceSys
{
	public class TbVoiceSys : TableBase<CVoiceSys>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CVoiceSys, ValueDropdownItem> <>9__6_0;

			internal ValueDropdownItem <RefTbDropDown>b__6_0(CVoiceSys x)
			{
				return new ValueDropdownItem((((CVoiceSys)(x)).DungeonID, ((CVoiceSys)(x)).SystemID, ((CVoiceSys)(x)).StoryID, ((CVoiceSys)(x)).ScheduleID, ((CVoiceSys)(x)).AudioSignal).ToString() + " " + ((CVoiceSys)(x)).DisplayName(), (((CVoiceSys)(x)).DungeonID, ((CVoiceSys)(x)).SystemID, ((CVoiceSys)(x)).StoryID, ((CVoiceSys)(x)).ScheduleID, ((CVoiceSys)(x)).AudioSignal));
			}
		}

		private readonly List<CVoiceSys> _dataList;

		private Dictionary<(int, int, int, int, AudioSignal), CVoiceSys> _dataMapUnion;

		public override string NameSpace => "VoiceSys";

		public List<CVoiceSys> DataList => _dataList;

		public TbVoiceSys(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					base..ctor();
					_dataList = new List<CVoiceSys>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0082;
				case 3:
				{
					CVoiceSys item = CVoiceSys.DeserializeCVoiceSys((ByteBuf)(_buf));
					_dataList.Add(item);
					num2 -= 1;
					goto IL_0082;
				}
				case 1:
					num = ((num2 > 0) ? 3 : 0);
					break;
				case 0:
					{
						_dataMapUnion = new Dictionary<(int, int, int, int, AudioSignal), CVoiceSys>();
						List<CVoiceSys>.Enumerator enumerator = _dataList.GetEnumerator();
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
										if (!enumerator.MoveNext())
										{
											return;
										}
										num = 0;
										continue;
									}
									break;
								}
								CVoiceSys current = enumerator.Current;
								_dataMapUnion.Add((((CVoiceSys)(current)).DungeonID, ((CVoiceSys)(current)).SystemID, ((CVoiceSys)(current)).StoryID, ((CVoiceSys)(current)).ScheduleID, ((CVoiceSys)(current)).AudioSignal), current);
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
					IL_0082:
					num = 1;
					break;
				}
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 4;
			int num3 = default;
			int num2 = default;
			CVoiceSys cVoiceSys = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (num3 <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 0;
					continue;
				case 0:
					num2 = ((ByteBuf)(_buf)).ReaderIndex;
					cVoiceSys = CVoiceSys.DeserializeCVoiceSys((ByteBuf)(_buf));
					if (!((TableBase<CVoiceSys>)(this)).AddItem((CVoiceSys)(cVoiceSys)))
					{
						num = 3;
						continue;
					}
					goto IL_0066;
				default:
					num3 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 2:
					num3 = ExprUtility.Subtract((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
					break;
				case 3:
					{
						((ByteBuf)(_buf)).ReaderIndex = (num2);
						((CVoiceSys)(_dataMapUnion[(((CVoiceSys)(cVoiceSys)).DungeonID, ((CVoiceSys)(cVoiceSys)).SystemID, ((CVoiceSys)(cVoiceSys)).StoryID, ((CVoiceSys)(cVoiceSys)).ScheduleID, ((CVoiceSys)(cVoiceSys)).AudioSignal)])).ReDeserialize((ByteBuf)(_buf));
						goto IL_0066;
					}
					IL_0066:
					num = 2;
					continue;
				}
				num = 1;
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			List<CVoiceSys> list = default;
			Func<CVoiceSys, ValueDropdownItem> func = default;
			while (true)
			{
				List<CVoiceSys> list2;
				Func<CVoiceSys, ValueDropdownItem> func2;
				switch (num)
				{
				case 2:
					list2 = list;
					func2 = (<>c.<>9__6_0 = (CVoiceSys x) => new ValueDropdownItem((((CVoiceSys)(x)).DungeonID, ((CVoiceSys)(x)).SystemID, ((CVoiceSys)(x)).StoryID, ((CVoiceSys)(x)).ScheduleID, ((CVoiceSys)(x)).AudioSignal).ToString() + " " + ((CVoiceSys)(x)).DisplayName(), (((CVoiceSys)(x)).DungeonID, ((CVoiceSys)(x)).SystemID, ((CVoiceSys)(x)).StoryID, ((CVoiceSys)(x)).ScheduleID, ((CVoiceSys)(x)).AudioSignal)));
					goto IL_0057;
				default:
					list2 = _dataList;
					func2 = <>c.<>9__6_0;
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
						return ((IEnumerable<CVoiceSys>)(list)).Select((Func<CVoiceSys, ValueDropdownItem>)(func));
					}
					IL_0057:
					func = func2;
					list = list2;
					num = 0;
					break;
				}
			}
		}

		public override bool AddItem(CVoiceSys item)
		{
			int num = ((item != null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((!_dataMapUnion.TryAdd((((CVoiceSys)(item)).DungeonID, ((CVoiceSys)(item)).SystemID, ((CVoiceSys)(item)).StoryID, ((CVoiceSys)(item)).ScheduleID, ((CVoiceSys)(item)).AudioSignal), item)) ? 3 : 2);
					break;
				case 2:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CVoiceSys item)
		{
			int num = ((item != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 1:
					_dataMapUnion.Remove((((CVoiceSys)(item)).DungeonID, ((CVoiceSys)(item)).SystemID, ((CVoiceSys)(item)).StoryID, ((CVoiceSys)(item)).ScheduleID, ((CVoiceSys)(item)).AudioSignal));
					return (byte)(1) != 0;
				case 0:
					num = (_dataList.Remove(item) ? 1 : 2);
					break;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable GetDataList()
		{
			return _dataList;
		}

		public CVoiceSys Get(int DungeonID, int SystemID, int StoryID, int ScheduleID, AudioSignal AudioSignal)
		{
			switch (0)
			{
			default:
			{
				if (!_dataMapUnion.TryGetValue((DungeonID, SystemID, StoryID, ScheduleID, AudioSignal), out var value))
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
				List<CVoiceSys>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CVoiceSys)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CVoiceSys>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CVoiceSys)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
