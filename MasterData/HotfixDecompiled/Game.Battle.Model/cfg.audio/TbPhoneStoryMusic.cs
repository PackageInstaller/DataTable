namespace cfg.audio
{
	public class TbPhoneStoryMusic : TableBase<CPhoneStoryMusic>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CPhoneStoryMusic, ValueDropdownItem> <>9__6_0;

			internal ValueDropdownItem <RefTbDropDown>b__6_0(CPhoneStoryMusic x)
			{
				return new ValueDropdownItem((((CPhoneStoryMusic)(x)).StoryID, ((CPhoneStoryMusic)(x)).NodeUID).ToString() + " " + ((CPhoneStoryMusic)(x)).DisplayName(), (((CPhoneStoryMusic)(x)).StoryID, ((CPhoneStoryMusic)(x)).NodeUID));
			}
		}

		private readonly List<CPhoneStoryMusic> _dataList;

		private Dictionary<(int, long), CPhoneStoryMusic> _dataMapUnion;

		public override string NameSpace => "audio";

		public List<CPhoneStoryMusic> DataList => _dataList;

		public TbPhoneStoryMusic(ByteBuf _buf)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((num2 > ExprUtility.Multiply((-1691519837), (0))) ? 3 : 2);
					break;
				case 3:
				{
					CPhoneStoryMusic item = CPhoneStoryMusic.DeserializeCPhoneStoryMusic((ByteBuf)(_buf));
					_dataList.Add(item);
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_0042;
				}
				default:
					base..ctor();
					_dataList = new List<CPhoneStoryMusic>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0042;
				case 2:
					{
						_dataMapUnion = new Dictionary<(int, long), CPhoneStoryMusic>();
						List<CPhoneStoryMusic>.Enumerator enumerator = _dataList.GetEnumerator();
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
								CPhoneStoryMusic current = enumerator.Current;
								_dataMapUnion.Add((((CPhoneStoryMusic)(current)).StoryID, ((CPhoneStoryMusic)(current)).NodeUID), current);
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
					IL_0042:
					num = 0;
					break;
				}
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
			CPhoneStoryMusic cPhoneStoryMusic = default;
						goto __obf_state_1727_default;
			__obf_state_1727_default:
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0022;
			__obf_state_1727_3:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((CPhoneStoryMusic)(_dataMapUnion[(((CPhoneStoryMusic)(cPhoneStoryMusic)).StoryID, ((CPhoneStoryMusic)(cPhoneStoryMusic)).NodeUID)])).ReDeserialize((ByteBuf)(_buf));
				goto IL_0038;
			__obf_state_1727_2:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cPhoneStoryMusic = CPhoneStoryMusic.DeserializeCPhoneStoryMusic((ByteBuf)(_buf));
				if (!((TableBase<CPhoneStoryMusic>)(this)).AddItem((CPhoneStoryMusic)(cPhoneStoryMusic)))
				{
					goto __obf_state_1727_3;
				}
				goto IL_0038;
			__obf_state_1727_0:
				if (num2 > 0)
				{
					goto __obf_state_1727_2;
				}
				return;
			__obf_state_1727_4:
				{
					num2 -= 1;
					goto IL_0022;
				}
			IL_0022:
				goto __obf_state_1727_0;
			IL_0038:
				goto __obf_state_1727_4;


		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			Func<CPhoneStoryMusic, ValueDropdownItem> func = default;
			List<CPhoneStoryMusic> list = default;
			while (true)
			{
				List<CPhoneStoryMusic> list2;
				Func<CPhoneStoryMusic, ValueDropdownItem> func2;
				switch (num)
				{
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
				case 2:
					list2 = list;
					func2 = (<>c.<>9__6_0 = (CPhoneStoryMusic x) => new ValueDropdownItem((((CPhoneStoryMusic)(x)).StoryID, ((CPhoneStoryMusic)(x)).NodeUID).ToString() + " " + ((CPhoneStoryMusic)(x)).DisplayName(), (((CPhoneStoryMusic)(x)).StoryID, ((CPhoneStoryMusic)(x)).NodeUID)));
					goto IL_0057;
				case 0:
					{
						return ((IEnumerable<CPhoneStoryMusic>)(list)).Select((Func<CPhoneStoryMusic, ValueDropdownItem>)(func));
					}
					IL_0057:
					func = func2;
					list = list2;
					num = 0;
					break;
				}
			}
		}

		public override bool AddItem(CPhoneStoryMusic item)
		{
			int num = ((item != null) ? 2 : 1);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 2:
					num = (_dataMapUnion.TryAdd((((CPhoneStoryMusic)(item)).StoryID, ((CPhoneStoryMusic)(item)).NodeUID), item) ? 3 : 0);
					break;
				case 3:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 0:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CPhoneStoryMusic item)
		{
			int num = ((item != null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					_dataMapUnion.Remove((((CPhoneStoryMusic)(item)).StoryID, ((CPhoneStoryMusic)(item)).NodeUID));
					return (byte)(1) != 0;
				case 2:
					num = (_dataList.Remove(item) ? 1 : 3);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable GetDataList()
		{
			return _dataList;
		}

		public CPhoneStoryMusic Get(int StoryID, long NodeUID)
		{
			switch (0)
			{
			default:
			{
				if (!_dataMapUnion.TryGetValue((StoryID, NodeUID), out var value))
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
				List<CPhoneStoryMusic>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CPhoneStoryMusic)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CPhoneStoryMusic>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CPhoneStoryMusic)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
