namespace cfg.sound
{
	public class TbCharacterSound : TableBase<CCharacterSound>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CCharacterSound, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CCharacterSound x)
			{
				return new ValueDropdownItem(((CCharacterSound)(x)).Id + " " + ((CCharacterSound)(x)).DisplayName(), ((CCharacterSound)(x)).Id);
			}
		}

		private readonly Dictionary<int, CCharacterSound> _dataMap;

		private readonly List<CCharacterSound> _dataList;

		public override string NameSpace => "sound";

		public Dictionary<int, CCharacterSound> DataMap => _dataMap;

		public List<CCharacterSound> DataList => _dataList;

		public CCharacterSound this[int key] => _dataMap[key];

		public TbCharacterSound(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1546_default;
			__obf_state_1546_0:
				{
					CCharacterSound cCharacterSound = CCharacterSound.DeserializeCCharacterSound((ByteBuf)(_buf));
					_dataList.Add(cCharacterSound);
					_dataMap.Add(((CCharacterSound)(cCharacterSound)).Id, cCharacterSound);
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_006a;
				}
			__obf_state_1546_default:
				base..ctor();
				_dataMap = new Dictionary<int, CCharacterSound>();
				_dataList = new List<CCharacterSound>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_006a;
			__obf_state_1546_2:
				{
					if (num2 > ExprUtility.Multiply((-1691519837), (0)))
					{
						goto __obf_state_1546_0;
					}
					return;
				}
			IL_006a:
				goto __obf_state_1546_2;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 0;
			int num3 = default;
			int num2 = default;
			CCharacterSound cCharacterSound = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (num3 <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 3;
					continue;
				case 4:
					((ByteBuf)(_buf)).ReaderIndex = (num2);
					((CCharacterSound)(_dataMap[((CCharacterSound)(cCharacterSound)).Id])).ReDeserialize((ByteBuf)(_buf));
					break;
				case 2:
					num3 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0022;
				default:
					num3 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0022;
				case 3:
					{
						num2 = ((ByteBuf)(_buf)).ReaderIndex;
						cCharacterSound = CCharacterSound.DeserializeCCharacterSound((ByteBuf)(_buf));
						if (!((TableBase<CCharacterSound>)(this)).AddItem((CCharacterSound)(cCharacterSound)))
						{
							num = 4;
							continue;
						}
						break;
					}
					IL_0022:
					num = 1;
					continue;
				}
				num = 2;
			}
		}

		public override bool AddItem(CCharacterSound item)
		{
			int num = ((item == null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = (_dataMap.TryAdd(((CCharacterSound)(item)).Id, item) ? 3 : 1);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(CCharacterSound item)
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
					_dataMap.Remove(((CCharacterSound)(item)).Id);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			List<CCharacterSound> list = default;
			Func<CCharacterSound, ValueDropdownItem> func = default;
			while (true)
			{
				List<CCharacterSound> list2;
				Func<CCharacterSound, ValueDropdownItem> func2;
				switch (num)
				{
				case 1:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CCharacterSound x) => new ValueDropdownItem(((CCharacterSound)(x)).Id + " " + ((CCharacterSound)(x)).DisplayName(), ((CCharacterSound)(x)).Id));
					goto IL_0057;
				default:
					list2 = _dataList;
					func2 = <>c.<>9__8_0;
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
						return ((IEnumerable<CCharacterSound>)(list)).Select((Func<CCharacterSound, ValueDropdownItem>)(func));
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

		public CCharacterSound GetOrDefault(int key)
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

		public CCharacterSound Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CCharacterSound>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CCharacterSound)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CCharacterSound>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CCharacterSound)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
