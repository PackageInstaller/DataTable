namespace cfg.camera
{
	public class TBCameraReplaceConf : TableBase<CCameraReplaceConf>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CCameraReplaceConf, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CCameraReplaceConf x)
			{
				return new ValueDropdownItem(((CCameraReplaceConf)(x)).ID + " " + ((CCameraReplaceConf)(x)).DisplayName(), ((CCameraReplaceConf)(x)).ID);
			}
		}

		private readonly Dictionary<int, CCameraReplaceConf> _dataMap;

		private readonly List<CCameraReplaceConf> _dataList;

		public override string NameSpace => "camera";

		public Dictionary<int, CCameraReplaceConf> DataMap => _dataMap;

		public List<CCameraReplaceConf> DataList => _dataList;

		public CCameraReplaceConf this[int key] => _dataMap[key];

		public TBCameraReplaceConf(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					base..ctor();
					_dataMap = new Dictionary<int, CCameraReplaceConf>();
					_dataList = new List<CCameraReplaceConf>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 1:
				{
					CCameraReplaceConf cCameraReplaceConf = CCameraReplaceConf.DeserializeCCameraReplaceConf((ByteBuf)(_buf));
					_dataList.Add(cCameraReplaceConf);
					_dataMap.Add(((CCameraReplaceConf)(cCameraReplaceConf)).ID, cCameraReplaceConf);
					num2 = ExprUtility.Subtract((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					break;
				}
				case 0:
					if (num2 > 0)
					{
						num = 1;
						continue;
					}
					return;
				}
				num = 0;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num2 = default;
			CCameraReplaceConf cCameraReplaceConf = default;
			int num3 = default;
						goto __obf_state_1691_default;
			__obf_state_1691_0:
				num2 = ((ByteBuf)(_buf)).ReaderIndex;
				cCameraReplaceConf = CCameraReplaceConf.DeserializeCCameraReplaceConf((ByteBuf)(_buf));
				if (!((TableBase<CCameraReplaceConf>)(this)).AddItem((CCameraReplaceConf)(cCameraReplaceConf)))
				{
					goto __obf_state_1691_4;
				}
				goto IL_0022;
			__obf_state_1691_default:
				num3 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0070;
			__obf_state_1691_3:
				if (num3 <= 0)
				{
					return;
				}
				goto __obf_state_1691_0;
			__obf_state_1691_2:
				num3 -= 1;
				goto IL_0070;
			__obf_state_1691_4:
				{
					((ByteBuf)(_buf)).ReaderIndex = (num2);
					((CCameraReplaceConf)(_dataMap[((CCameraReplaceConf)(cCameraReplaceConf)).ID])).ReDeserialize((ByteBuf)(_buf));
					goto IL_0022;
				}
			IL_0022:
				goto __obf_state_1691_2;
			IL_0070:
				goto __obf_state_1691_3;


		}

		public override bool AddItem(CCameraReplaceConf item)
		{
			int num = ((item != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = (_dataMap.TryAdd(((CCameraReplaceConf)(item)).ID, item) ? 2 : 1);
					break;
				case 2:
					_dataList.Add(item);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(CCameraReplaceConf item)
		{
			int num = ((item == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = (_dataList.Remove(item) ? 1 : 2);
					break;
				case 1:
					_dataMap.Remove(((CCameraReplaceConf)(item)).ID);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			Func<CCameraReplaceConf, ValueDropdownItem> func = default;
			List<CCameraReplaceConf> list = default;
			while (true)
			{
				List<CCameraReplaceConf> list2;
				Func<CCameraReplaceConf, ValueDropdownItem> func2;
				switch (num)
				{
				default:
					list2 = _dataList;
					func2 = <>c.<>9__8_0;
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
					func2 = (<>c.<>9__8_0 = (CCameraReplaceConf x) => new ValueDropdownItem(((CCameraReplaceConf)(x)).ID + " " + ((CCameraReplaceConf)(x)).DisplayName(), ((CCameraReplaceConf)(x)).ID));
					goto IL_0057;
				case 1:
					{
						return ((IEnumerable<CCameraReplaceConf>)(list)).Select((Func<CCameraReplaceConf, ValueDropdownItem>)(func));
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

		public CCameraReplaceConf GetOrDefault(int key)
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

		public CCameraReplaceConf Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CCameraReplaceConf>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CCameraReplaceConf)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CCameraReplaceConf>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CCameraReplaceConf)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
