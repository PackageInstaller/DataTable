namespace cfg.audio
{
	public class TbAudioMusic : TableBase<CAudioMusic>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CAudioMusic, ValueDropdownItem> <>9__6_0;

			internal ValueDropdownItem <RefTbDropDown>b__6_0(CAudioMusic x)
			{
				return new ValueDropdownItem((((CAudioMusic)(x)).DungeonID, ((CAudioMusic)(x)).SystemID, ((CAudioMusic)(x)).StoryID, ((CAudioMusic)(x)).ScheduleID, ((CAudioMusic)(x)).AudioSignal).ToString() + " " + ((CAudioMusic)(x)).DisplayName(), (((CAudioMusic)(x)).DungeonID, ((CAudioMusic)(x)).SystemID, ((CAudioMusic)(x)).StoryID, ((CAudioMusic)(x)).ScheduleID, ((CAudioMusic)(x)).AudioSignal));
			}
		}

		private readonly List<CAudioMusic> _dataList;

		private Dictionary<(int, int, int, int, AudioSignal), CAudioMusic> _dataMapUnion;

		public override string NameSpace => "audio";

		public List<CAudioMusic> DataList => _dataList;

		public TbAudioMusic(ByteBuf _buf)
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					CAudioMusic item = CAudioMusic.DeserializeCAudioMusic((ByteBuf)(_buf));
					_dataList.Add(item);
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0020;
				}
				case 1:
					num = ((num2 > 0) ? 2 : 0);
					break;
				default:
					base..ctor();
					_dataList = new List<CAudioMusic>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0020;
				case 0:
					{
						_dataMapUnion = new Dictionary<(int, int, int, int, AudioSignal), CAudioMusic>();
						List<CAudioMusic>.Enumerator enumerator = _dataList.GetEnumerator();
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
								CAudioMusic current = enumerator.Current;
								_dataMapUnion.Add((((CAudioMusic)(current)).DungeonID, ((CAudioMusic)(current)).SystemID, ((CAudioMusic)(current)).StoryID, ((CAudioMusic)(current)).ScheduleID, ((CAudioMusic)(current)).AudioSignal), current);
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
					num = 1;
					break;
				}
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			CAudioMusic cAudioMusic = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((ByteBuf)(_buf)).ReaderIndex = (num2);
					((CAudioMusic)(_dataMapUnion[(((CAudioMusic)(cAudioMusic)).DungeonID, ((CAudioMusic)(cAudioMusic)).SystemID, ((CAudioMusic)(cAudioMusic)).StoryID, ((CAudioMusic)(cAudioMusic)).ScheduleID, ((CAudioMusic)(cAudioMusic)).AudioSignal)])).ReDeserialize((ByteBuf)(_buf));
					break;
				case 1:
					num3 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00d5;
				default:
					num3 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_00d5;
				case 3:
					if (num3 > 0)
					{
						num = 4;
						continue;
					}
					return;
				case 4:
					{
						num2 = ((ByteBuf)(_buf)).ReaderIndex;
						cAudioMusic = CAudioMusic.DeserializeCAudioMusic((ByteBuf)(_buf));
						if (!((TableBase<CAudioMusic>)(this)).AddItem((CAudioMusic)(cAudioMusic)))
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_00d5:
					num = 3;
					continue;
				}
				num = 1;
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			List<CAudioMusic> list = default;
			Func<CAudioMusic, ValueDropdownItem> func = default;
			while (true)
			{
				List<CAudioMusic> list2;
				Func<CAudioMusic, ValueDropdownItem> func2;
				switch (num)
				{
				case 1:
					list2 = list;
					func2 = (<>c.<>9__6_0 = (CAudioMusic x) => new ValueDropdownItem((((CAudioMusic)(x)).DungeonID, ((CAudioMusic)(x)).SystemID, ((CAudioMusic)(x)).StoryID, ((CAudioMusic)(x)).ScheduleID, ((CAudioMusic)(x)).AudioSignal).ToString() + " " + ((CAudioMusic)(x)).DisplayName(), (((CAudioMusic)(x)).DungeonID, ((CAudioMusic)(x)).SystemID, ((CAudioMusic)(x)).StoryID, ((CAudioMusic)(x)).ScheduleID, ((CAudioMusic)(x)).AudioSignal)));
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
				case 0:
					{
						return ((IEnumerable<CAudioMusic>)(list)).Select((Func<CAudioMusic, ValueDropdownItem>)(func));
					}
					IL_0057:
					func = func2;
					list = list2;
					num = 0;
					break;
				}
			}
		}

		public override bool AddItem(CAudioMusic item)
		{
			int num = ((item != null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = (_dataMapUnion.TryAdd((((CAudioMusic)(item)).DungeonID, ((CAudioMusic)(item)).SystemID, ((CAudioMusic)(item)).StoryID, ((CAudioMusic)(item)).ScheduleID, ((CAudioMusic)(item)).AudioSignal), item) ? 1 : 3);
					break;
				case 1:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CAudioMusic item)
		{
			int num = ((item != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = (_dataList.Remove(item) ? 1 : 2);
					break;
				case 1:
					_dataMapUnion.Remove((((CAudioMusic)(item)).DungeonID, ((CAudioMusic)(item)).SystemID, ((CAudioMusic)(item)).StoryID, ((CAudioMusic)(item)).ScheduleID, ((CAudioMusic)(item)).AudioSignal));
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable GetDataList()
		{
			return _dataList;
		}

		public CAudioMusic Get(int DungeonID, int SystemID, int StoryID, int ScheduleID, AudioSignal AudioSignal)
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
				List<CAudioMusic>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CAudioMusic)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CAudioMusic>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CAudioMusic)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
