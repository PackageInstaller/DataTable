namespace cfg.sound
{
	public class TbVTypeSound : TableBase<CVTypeSound>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CVTypeSound, ValueDropdownItem> <>9__6_0;

			internal ValueDropdownItem <RefTbDropDown>b__6_0(CVTypeSound x)
			{
				return new ValueDropdownItem((((CVTypeSound)(x)).Id, ((CVTypeSound)(x)).VTypeID).ToString() + " " + ((CVTypeSound)(x)).DisplayName(), (((CVTypeSound)(x)).Id, ((CVTypeSound)(x)).VTypeID));
			}
		}

		private readonly List<CVTypeSound> _dataList;

		private Dictionary<(int, int), CVTypeSound> _dataMapUnion;

		public override string NameSpace => "sound";

		public List<CVTypeSound> DataList => _dataList;

		public TbVTypeSound(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					CVTypeSound item = CVTypeSound.DeserializeCVTypeSound((ByteBuf)(_buf));
					_dataList.Add(item);
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_0089;
				}
				default:
					base..ctor();
					_dataList = new List<CVTypeSound>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0089;
				case 1:
					num = ((num2 <= 0) ? 3 : 0);
					break;
				case 3:
					{
						_dataMapUnion = new Dictionary<(int, int), CVTypeSound>();
						List<CVTypeSound>.Enumerator enumerator = _dataList.GetEnumerator();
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
								CVTypeSound current = enumerator.Current;
								_dataMapUnion.Add((((CVTypeSound)(current)).Id, ((CVTypeSound)(current)).VTypeID), current);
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
					IL_0089:
					num = 1;
					break;
				}
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
			CVTypeSound cVTypeSound = default;
						goto __obf_state_1548_default;
			__obf_state_1548_1:
				num2 -= 1;
				goto IL_0050;
			__obf_state_1548_default:
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0050;
			__obf_state_1548_2:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((CVTypeSound)(_dataMapUnion[(((CVTypeSound)(cVTypeSound)).Id, ((CVTypeSound)(cVTypeSound)).VTypeID)])).ReDeserialize((ByteBuf)(_buf));
				goto IL_0058;
			__obf_state_1548_4:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cVTypeSound = CVTypeSound.DeserializeCVTypeSound((ByteBuf)(_buf));
				if (!((TableBase<CVTypeSound>)(this)).AddItem((CVTypeSound)(cVTypeSound)))
				{
					goto __obf_state_1548_2;
				}
				goto IL_0058;
			__obf_state_1548_0:
				{
					if (num2 > 0)
					{
						goto __obf_state_1548_4;
					}
					return;
				}
			IL_0050:
				goto __obf_state_1548_0;
			IL_0058:
				goto __obf_state_1548_1;


		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			Func<CVTypeSound, ValueDropdownItem> func = default;
			List<CVTypeSound> list = default;
			while (true)
			{
				List<CVTypeSound> list2;
				Func<CVTypeSound, ValueDropdownItem> func2;
				switch (num)
				{
				default:
					list2 = _dataList;
					func2 = <>c.<>9__6_0;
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
					func2 = (<>c.<>9__6_0 = (CVTypeSound x) => new ValueDropdownItem((((CVTypeSound)(x)).Id, ((CVTypeSound)(x)).VTypeID).ToString() + " " + ((CVTypeSound)(x)).DisplayName(), (((CVTypeSound)(x)).Id, ((CVTypeSound)(x)).VTypeID)));
					goto IL_0057;
				case 2:
					{
						return ((IEnumerable<CVTypeSound>)(list)).Select((Func<CVTypeSound, ValueDropdownItem>)(func));
					}
					IL_0057:
					func = func2;
					list = list2;
					num = 2;
					break;
				}
			}
		}

		public override bool AddItem(CVTypeSound item)
		{
			int num = ((item == null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 0:
					num = (_dataMapUnion.TryAdd((((CVTypeSound)(item)).Id, ((CVTypeSound)(item)).VTypeID), item) ? 3 : 2);
					break;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CVTypeSound item)
		{
			int num = ((item != null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((!_dataList.Remove(item)) ? 3 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					_dataMapUnion.Remove((((CVTypeSound)(item)).Id, ((CVTypeSound)(item)).VTypeID));
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable GetDataList()
		{
			return _dataList;
		}

		public CVTypeSound Get(int id, int vTypeID)
		{
			switch (0)
			{
			default:
			{
				if (!_dataMapUnion.TryGetValue((id, vTypeID), out var value))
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
				List<CVTypeSound>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CVTypeSound)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CVTypeSound>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CVTypeSound)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
