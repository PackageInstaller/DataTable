namespace cfg.audio
{
	public class TbStoryAudioSignal : TableBase<CStoryAudioSignal>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CStoryAudioSignal, ValueDropdownItem> <>9__6_0;

			internal ValueDropdownItem <RefTbDropDown>b__6_0(CStoryAudioSignal x)
			{
				return new ValueDropdownItem((((CStoryAudioSignal)(x)).Name, ((CStoryAudioSignal)(x)).State).ToString() + " " + ((CStoryAudioSignal)(x)).DisplayName(), (((CStoryAudioSignal)(x)).Name, ((CStoryAudioSignal)(x)).State));
			}
		}

		private readonly List<CStoryAudioSignal> _dataList;

		private Dictionary<(cfg.Cultivation.EScheduleStageType, SignalStateType), CStoryAudioSignal> _dataMapUnion;

		public override string NameSpace => "audio";

		public List<CStoryAudioSignal> DataList => _dataList;

		public TbStoryAudioSignal(ByteBuf _buf)
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					base..ctor();
					_dataList = new List<CStoryAudioSignal>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0029;
				case 2:
					num = ((num2 > ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					break;
				case 1:
				{
					CStoryAudioSignal item = CStoryAudioSignal.DeserializeCStoryAudioSignal((ByteBuf)(_buf));
					_dataList.Add(item);
					num2 -= 1;
					goto IL_0029;
				}
				case 0:
					{
						_dataMapUnion = new Dictionary<(cfg.Cultivation.EScheduleStageType, SignalStateType), CStoryAudioSignal>();
						List<CStoryAudioSignal>.Enumerator enumerator = _dataList.GetEnumerator();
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
								CStoryAudioSignal current = enumerator.Current;
								_dataMapUnion.Add((((CStoryAudioSignal)(current)).Name, ((CStoryAudioSignal)(current)).State), current);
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
					IL_0029:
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
			CStoryAudioSignal cStoryAudioSignal = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (num2 <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 3;
					continue;
				case 4:
					num2 = ExprUtility.Subtract((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					break;
				case 3:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cStoryAudioSignal = CStoryAudioSignal.DeserializeCStoryAudioSignal((ByteBuf)(_buf));
					if (!((TableBase<CStoryAudioSignal>)(this)).AddItem((CStoryAudioSignal)(cStoryAudioSignal)))
					{
						num = 1;
						continue;
					}
					goto IL_0066;
				case 1:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((CStoryAudioSignal)(_dataMapUnion[(((CStoryAudioSignal)(cStoryAudioSignal)).Name, ((CStoryAudioSignal)(cStoryAudioSignal)).State)])).ReDeserialize((ByteBuf)(_buf));
					goto IL_0066;
				default:
					{
						num2 = ((ByteBuf)(_buf)).ReadSize();
						break;
					}
					IL_0066:
					num = 4;
					continue;
				}
				num = 2;
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			Func<CStoryAudioSignal, ValueDropdownItem> func = default;
			List<CStoryAudioSignal> list = default;
			while (true)
			{
				List<CStoryAudioSignal> list2;
				Func<CStoryAudioSignal, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__6_0 = (CStoryAudioSignal x) => new ValueDropdownItem((((CStoryAudioSignal)(x)).Name, ((CStoryAudioSignal)(x)).State).ToString() + " " + ((CStoryAudioSignal)(x)).DisplayName(), (((CStoryAudioSignal)(x)).Name, ((CStoryAudioSignal)(x)).State)));
					goto IL_0057;
				case 2:
					{
						return ((IEnumerable<CStoryAudioSignal>)(list)).Select((Func<CStoryAudioSignal, ValueDropdownItem>)(func));
					}
					IL_0057:
					func = func2;
					list = list2;
					num = 2;
					break;
				}
			}
		}

		public override bool AddItem(CStoryAudioSignal item)
		{
			int num = ((item != null) ? 2 : 1);
			while (true)
			{
				switch (num)
				{
				case 3:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 2:
					num = (_dataMapUnion.TryAdd((((CStoryAudioSignal)(item)).Name, ((CStoryAudioSignal)(item)).State), item) ? 3 : 0);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CStoryAudioSignal item)
		{
			int num = ((item != null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 0:
					_dataMapUnion.Remove((((CStoryAudioSignal)(item)).Name, ((CStoryAudioSignal)(item)).State));
					return (byte)(1) != 0;
				case 1:
					num = (_dataList.Remove(item) ? 0 : 3);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable GetDataList()
		{
			return _dataList;
		}

		public CStoryAudioSignal Get(cfg.Cultivation.EScheduleStageType Name, SignalStateType State)
		{
			switch (0)
			{
			default:
			{
				if (!_dataMapUnion.TryGetValue((Name, State), out var value))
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
				List<CStoryAudioSignal>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CStoryAudioSignal)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CStoryAudioSignal>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CStoryAudioSignal)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
