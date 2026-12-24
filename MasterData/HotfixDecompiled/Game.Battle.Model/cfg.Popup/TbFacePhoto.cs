namespace cfg.Popup
{
	public class TbFacePhoto : TableBase<FacePhoto>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<FacePhoto, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(FacePhoto x)
			{
				return new ValueDropdownItem(((cfg.Popup.FacePhoto)(x)).ID + " " + ((cfg.Popup.FacePhoto)(x)).DisplayName(), ((cfg.Popup.FacePhoto)(x)).ID);
			}
		}

		private readonly Dictionary<int, FacePhoto> _dataMap;

		private readonly List<FacePhoto> _dataList;

		public override string NameSpace => "Popup";

		public Dictionary<int, FacePhoto> DataMap => _dataMap;

		public List<FacePhoto> DataList => _dataList;

		public FacePhoto this[int key] => _dataMap[key];

		public TbFacePhoto(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1588_default;
			__obf_state_1588_default:
				base..ctor();
				_dataMap = new Dictionary<int, FacePhoto>();
				_dataList = new List<FacePhoto>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_001a;
			__obf_state_1588_0:
				if (num2 <= ExprUtility.Multiply((-1691519837), (0)))
				{
					return;
				}
				goto __obf_state_1588_2;
			__obf_state_1588_2:
				{
					FacePhoto facePhoto = cfg.Popup.FacePhoto.DeserializeFacePhoto((ByteBuf)(_buf));
					_dataList.Add(facePhoto);
					_dataMap.Add(((cfg.Popup.FacePhoto)(facePhoto)).ID, facePhoto);
					num2 -= 1;
					goto IL_001a;
				}
			IL_001a:
				goto __obf_state_1588_0;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			int num3 = default;
			FacePhoto facePhoto = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_00af;
				case 0:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((cfg.Popup.FacePhoto)(_dataMap[((cfg.Popup.FacePhoto)(facePhoto)).ID])).ReDeserialize((ByteBuf)(_buf));
					break;
				case 1:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					facePhoto = cfg.Popup.FacePhoto.DeserializeFacePhoto((ByteBuf)(_buf));
					if (!((TableBase<cfg.Popup.FacePhoto>)(this)).AddItem((cfg.Popup.FacePhoto)(facePhoto)))
					{
						num = 0;
						continue;
					}
					break;
				case 3:
					num2 -= 1;
					goto IL_00af;
				case 4:
					{
						if (num2 > 0)
						{
							num = 1;
							continue;
						}
						return;
					}
					IL_00af:
					num = 4;
					continue;
				}
				num = 3;
			}
		}

		public override bool AddItem(FacePhoto item)
		{
			int num = ((item != null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((!_dataMap.TryAdd(((cfg.Popup.FacePhoto)(item)).ID, item)) ? 3 : 0);
					break;
				case 0:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(FacePhoto item)
		{
			int num = ((item == null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((!_dataList.Remove(item)) ? 1 : 2);
					break;
				case 2:
					_dataMap.Remove(((cfg.Popup.FacePhoto)(item)).ID);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			List<FacePhoto> list = default;
			Func<FacePhoto, ValueDropdownItem> func = default;
			while (true)
			{
				List<FacePhoto> list2;
				Func<FacePhoto, ValueDropdownItem> func2;
				switch (num)
				{
				case 2:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (FacePhoto x) => new ValueDropdownItem(((cfg.Popup.FacePhoto)(x)).ID + " " + ((cfg.Popup.FacePhoto)(x)).DisplayName(), ((cfg.Popup.FacePhoto)(x)).ID));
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
						return ((IEnumerable<cfg.Popup.FacePhoto>)(list)).Select((Func<cfg.Popup.FacePhoto, ValueDropdownItem>)(func));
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

		public FacePhoto GetOrDefault(int key)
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

		public FacePhoto Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<FacePhoto>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.Popup.FacePhoto)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<FacePhoto>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.Popup.FacePhoto)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
