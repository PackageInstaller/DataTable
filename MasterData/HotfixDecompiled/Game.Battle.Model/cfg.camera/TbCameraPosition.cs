namespace cfg.camera
{
	public class TbCameraPosition : TableBase<CCameraPosition>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CCameraPosition, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CCameraPosition x)
			{
				return new ValueDropdownItem(((CCameraPosition)(x)).Id.ToString() + " " + ((CCameraPosition)(x)).DisplayName(), ((CCameraPosition)(x)).Id);
			}
		}

		private readonly Dictionary<ECameraTemplateType, CCameraPosition> _dataMap;

		private readonly List<CCameraPosition> _dataList;

		public override string NameSpace => "camera";

		public Dictionary<ECameraTemplateType, CCameraPosition> DataMap => _dataMap;

		public List<CCameraPosition> DataList => _dataList;

		public CCameraPosition this[ECameraTemplateType key] => _dataMap[key];

		public TbCameraPosition(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1690_default;
			__obf_state_1690_0:
				if (num2 <= ExprUtility.Multiply((-1691519837), (0)))
				{
					return;
				}
				goto __obf_state_1690_2;
			__obf_state_1690_default:
				base..ctor();
				_dataMap = new Dictionary<ECameraTemplateType, CCameraPosition>();
				_dataList = new List<CCameraPosition>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_001a;
			__obf_state_1690_2:
				{
					CCameraPosition cCameraPosition = CCameraPosition.DeserializeCCameraPosition((ByteBuf)(_buf));
					_dataList.Add(cCameraPosition);
					_dataMap.Add(((CCameraPosition)(cCameraPosition)).Id, cCameraPosition);
					num2 -= 1;
					goto IL_001a;
				}
			IL_001a:
				goto __obf_state_1690_0;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			int num3 = default;
			CCameraPosition cCameraPosition = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 -= 1;
					goto IL_0032;
				case 3:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cCameraPosition = CCameraPosition.DeserializeCCameraPosition((ByteBuf)(_buf));
					if (!((TableBase<CCameraPosition>)(this)).AddItem((CCameraPosition)(cCameraPosition)))
					{
						num = 4;
						continue;
					}
					break;
				case 4:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((CCameraPosition)(_dataMap[((CCameraPosition)(cCameraPosition)).Id])).ReDeserialize((ByteBuf)(_buf));
					break;
				default:
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0032;
				case 0:
					{
						if (num2 > ExprUtility.Multiply((-1691519837), (0)))
						{
							num = 3;
							continue;
						}
						return;
					}
					IL_0032:
					num = 0;
					continue;
				}
				num = 1;
			}
		}

		public override bool AddItem(CCameraPosition item)
		{
			int num = ((item == null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 0:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					num = (_dataMap.TryAdd(((CCameraPosition)(item)).Id, item) ? 0 : 1);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(CCameraPosition item)
		{
			int num = ((item != null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 0:
					num = (_dataList.Remove(item) ? 3 : 1);
					break;
				case 3:
					_dataMap.Remove(((CCameraPosition)(item)).Id);
					return (byte)(1) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			Func<CCameraPosition, ValueDropdownItem> func = default;
			List<CCameraPosition> list = default;
			while (true)
			{
				List<CCameraPosition> list2;
				Func<CCameraPosition, ValueDropdownItem> func2;
				switch (num)
				{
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
				case 1:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CCameraPosition x) => new ValueDropdownItem(((CCameraPosition)(x)).Id.ToString() + " " + ((CCameraPosition)(x)).DisplayName(), ((CCameraPosition)(x)).Id));
					goto IL_0057;
				case 0:
					{
						return ((IEnumerable<CCameraPosition>)(list)).Select((Func<CCameraPosition, ValueDropdownItem>)(func));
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

		public CCameraPosition GetOrDefault(ECameraTemplateType key)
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

		public CCameraPosition Get(ECameraTemplateType key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CCameraPosition>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CCameraPosition)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CCameraPosition>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CCameraPosition)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
