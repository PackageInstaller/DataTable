namespace cfg.camera
{
	public class TbCameraSequence : TableBase<CCameraSequence>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CCameraSequence, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CCameraSequence x)
			{
				return new ValueDropdownItem(((CCameraSequence)(x)).Id + " " + ((CCameraSequence)(x)).DisplayName(), ((CCameraSequence)(x)).Id);
			}
		}

		private readonly Dictionary<int, CCameraSequence> _dataMap;

		private readonly List<CCameraSequence> _dataList;

		public override string NameSpace => "camera";

		public Dictionary<int, CCameraSequence> DataMap => _dataMap;

		public List<CCameraSequence> DataList => _dataList;

		public CCameraSequence this[int key] => _dataMap[key];

		public TbCameraSequence(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1692_default;
			__obf_state_1692_default:
				base..ctor();
				_dataMap = new Dictionary<int, CCameraSequence>();
				_dataList = new List<CCameraSequence>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_004c;
			__obf_state_1692_2:
				if (num2 <= 0)
				{
					return;
				}
				goto __obf_state_1692_0;
			__obf_state_1692_0:
				{
					CCameraSequence cCameraSequence = CCameraSequence.DeserializeCCameraSequence((ByteBuf)(_buf));
					_dataList.Add(cCameraSequence);
					_dataMap.Add(((CCameraSequence)(cCameraSequence)).Id, cCameraSequence);
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_004c;
				}
			IL_004c:
				goto __obf_state_1692_2;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 4;
			int num2 = default;
			int num3 = default;
			CCameraSequence cCameraSequence = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0046;
				case 2:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((CCameraSequence)(_dataMap[((CCameraSequence)(cCameraSequence)).Id])).ReDeserialize((ByteBuf)(_buf));
					break;
				case 1:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cCameraSequence = CCameraSequence.DeserializeCCameraSequence((ByteBuf)(_buf));
					if (!((TableBase<CCameraSequence>)(this)).AddItem((CCameraSequence)(cCameraSequence)))
					{
						num = 2;
						continue;
					}
					break;
				default:
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0046;
				case 0:
					{
						if (num2 > 0)
						{
							num = 1;
							continue;
						}
						return;
					}
					IL_0046:
					num = 0;
					continue;
				}
				num = 3;
			}
		}

		public override bool AddItem(CCameraSequence item)
		{
			int num = ((item != null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((!_dataMap.TryAdd(((CCameraSequence)(item)).Id, item)) ? 3 : 1);
					break;
				case 1:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CCameraSequence item)
		{
			int num = ((item != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 1:
					_dataMap.Remove(((CCameraSequence)(item)).Id);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((!_dataList.Remove(item)) ? 2 : 1);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			List<CCameraSequence> list = default;
			Func<CCameraSequence, ValueDropdownItem> func = default;
			while (true)
			{
				List<CCameraSequence> list2;
				Func<CCameraSequence, ValueDropdownItem> func2;
				switch (num)
				{
				case 2:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CCameraSequence x) => new ValueDropdownItem(((CCameraSequence)(x)).Id + " " + ((CCameraSequence)(x)).DisplayName(), ((CCameraSequence)(x)).Id));
					goto IL_0057;
				default:
					list2 = _dataList;
					func2 = <>c.<>9__8_0;
					if (func2 == null)
					{
						func = func2;
						list = list2;
						num = 2;
						break;
					}
					goto IL_0057;
				case 1:
					{
						return ((IEnumerable<CCameraSequence>)(list)).Select((Func<CCameraSequence, ValueDropdownItem>)(func));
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

		public CCameraSequence GetOrDefault(int key)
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

		public CCameraSequence Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CCameraSequence>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CCameraSequence)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CCameraSequence>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CCameraSequence)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
