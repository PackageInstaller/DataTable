namespace cfg.audio
{
	public class TbCutsceneMusicClip : TableBase<CCutsceneMusicClip>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CCutsceneMusicClip, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CCutsceneMusicClip x)
			{
				return new ValueDropdownItem(((CCutsceneMusicClip)(x)).CutsceneName + " " + ((CCutsceneMusicClip)(x)).DisplayName(), ((CCutsceneMusicClip)(x)).CutsceneName);
			}
		}

		private readonly Dictionary<string, CCutsceneMusicClip> _dataMap;

		private readonly List<CCutsceneMusicClip> _dataList;

		public override string NameSpace => "audio";

		public Dictionary<string, CCutsceneMusicClip> DataMap => _dataMap;

		public List<CCutsceneMusicClip> DataList => _dataList;

		public CCutsceneMusicClip this[string key] => _dataMap[key];

		public TbCutsceneMusicClip(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1723_default;
			__obf_state_1723_default:
				base..ctor();
				_dataMap = new Dictionary<string, CCutsceneMusicClip>();
				_dataList = new List<CCutsceneMusicClip>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_001a;
			__obf_state_1723_0:
				{
					CCutsceneMusicClip cCutsceneMusicClip = CCutsceneMusicClip.DeserializeCCutsceneMusicClip((ByteBuf)(_buf));
					_dataList.Add(cCutsceneMusicClip);
					_dataMap.Add(((CCutsceneMusicClip)(cCutsceneMusicClip)).CutsceneName, cCutsceneMusicClip);
					num2 -= 1;
					goto IL_001a;
				}
			__obf_state_1723_1:
				{
					if (num2 > 0)
					{
						goto __obf_state_1723_0;
					}
					return;
				}
			IL_001a:
				goto __obf_state_1723_1;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			CCutsceneMusicClip cCutsceneMusicClip = default;
			int num2 = default;
						goto __obf_state_1724_default;
			__obf_state_1724_4:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cCutsceneMusicClip = CCutsceneMusicClip.DeserializeCCutsceneMusicClip((ByteBuf)(_buf));
				if (!((TableBase<CCutsceneMusicClip>)(this)).AddItem((CCutsceneMusicClip)(cCutsceneMusicClip)))
				{
					goto __obf_state_1724_1;
				}
				goto IL_007e;
			__obf_state_1724_2:
				num2 = ExprUtility.Subtract((num2), (1));
				goto IL_005d;
			__obf_state_1724_1:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((CCutsceneMusicClip)(_dataMap[((CCutsceneMusicClip)(cCutsceneMusicClip)).CutsceneName])).ReDeserialize((ByteBuf)(_buf));
				goto IL_007e;
			__obf_state_1724_3:
				if (num2 > 0)
				{
					goto __obf_state_1724_4;
				}
				return;
			__obf_state_1724_default:
				{
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_005d;
				}
			IL_007e:
				goto __obf_state_1724_2;
			IL_005d:
				goto __obf_state_1724_3;


		}

		public override bool AddItem(CCutsceneMusicClip item)
		{
			int num = ((item != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = (_dataMap.TryAdd(((CCutsceneMusicClip)(item)).CutsceneName, item) ? 1 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CCutsceneMusicClip item)
		{
			int num = ((item == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((!_dataList.Remove(item)) ? 1 : 2);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					_dataMap.Remove(((CCutsceneMusicClip)(item)).CutsceneName);
					return (byte)(1) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			List<CCutsceneMusicClip> list = default;
			Func<CCutsceneMusicClip, ValueDropdownItem> func = default;
			while (true)
			{
				List<CCutsceneMusicClip> list2;
				Func<CCutsceneMusicClip, ValueDropdownItem> func2;
				switch (num)
				{
				case 2:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CCutsceneMusicClip x) => new ValueDropdownItem(((CCutsceneMusicClip)(x)).CutsceneName + " " + ((CCutsceneMusicClip)(x)).DisplayName(), ((CCutsceneMusicClip)(x)).CutsceneName));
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
						return ((IEnumerable<CCutsceneMusicClip>)(list)).Select((Func<CCutsceneMusicClip, ValueDropdownItem>)(func));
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

		public CCutsceneMusicClip GetOrDefault(string key)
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

		public CCutsceneMusicClip Get(string key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CCutsceneMusicClip>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CCutsceneMusicClip)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CCutsceneMusicClip>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CCutsceneMusicClip)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
