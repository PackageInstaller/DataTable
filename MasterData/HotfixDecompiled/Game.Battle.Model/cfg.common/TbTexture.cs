namespace cfg.common
{
	public class TbTexture : TableBase<Texture>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<Texture, ValueDropdownItem> <>9__7_0;

			internal ValueDropdownItem <RefTbDropDown>b__7_0(Texture x)
			{
				return new ValueDropdownItem(((cfg.common.Texture)(x)).Id + " " + ((cfg.common.Texture)(x)).DisplayName(), ((cfg.common.Texture)(x)).Id);
			}
		}

		private readonly List<Texture> _dataList;

		private Dictionary<int, Texture> _dataMap_id;

		private Dictionary<string, Texture> _dataMap_name;

		public override string NameSpace => "common";

		public List<Texture> DataList => _dataList;

		public TbTexture(ByteBuf _buf)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					Texture item = cfg.common.Texture.DeserializeTexture((ByteBuf)(_buf));
					_dataList.Add(item);
					num2 -= 1;
					goto IL_008c;
				}
				default:
					base..ctor();
					_dataList = new List<Texture>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_008c;
				case 2:
					num = ((num2 > 0) ? 0 : 3);
					break;
				case 3:
					{
						_dataMap_id = new Dictionary<int, Texture>();
						_dataMap_name = new Dictionary<string, Texture>();
						List<Texture>.Enumerator enumerator = _dataList.GetEnumerator();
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
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										return;
									}
									break;
								}
								Texture current = enumerator.Current;
								_dataMap_id.Add(((cfg.common.Texture)(current)).Id, current);
								_dataMap_name.Add(((cfg.common.Texture)(current)).Name, current);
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
					IL_008c:
					num = 2;
					break;
				}
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 3;
			int num3 = default;
			Texture texture = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					texture = cfg.common.Texture.DeserializeTexture((ByteBuf)(_buf));
					if (!((TableBase<cfg.common.Texture>)(this)).AddItem((cfg.common.Texture)(texture)))
					{
						num = 4;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_0089;
				case 0:
					if (num2 <= 0)
					{
						return;
					}
					num = 2;
					continue;
				case 4:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((cfg.common.Texture)(_dataMap_id[((cfg.common.Texture)(texture)).Id])).ReDeserialize((ByteBuf)(_buf));
					break;
				default:
					{
						num2 = ((ByteBuf)(_buf)).ReadSize();
						goto IL_0089;
					}
					IL_0089:
					num = 0;
					continue;
				}
				num = 1;
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			List<Texture> list = default;
			Func<Texture, ValueDropdownItem> func = default;
			while (true)
			{
				List<Texture> list2;
				Func<Texture, ValueDropdownItem> func2;
				switch (num)
				{
				case 0:
					list2 = list;
					func2 = (<>c.<>9__7_0 = (Texture x) => new ValueDropdownItem(((cfg.common.Texture)(x)).Id + " " + ((cfg.common.Texture)(x)).DisplayName(), ((cfg.common.Texture)(x)).Id));
					goto IL_0057;
				default:
					list2 = _dataList;
					func2 = <>c.<>9__7_0;
					if (func2 == null)
					{
						func = func2;
						list = list2;
						num = 0;
						break;
					}
					goto IL_0057;
				case 2:
					{
						return ((IEnumerable<cfg.common.Texture>)(list)).Select((Func<cfg.common.Texture, ValueDropdownItem>)(func));
					}
					IL_0057:
					func = func2;
					list = list2;
					num = 2;
					break;
				}
			}
		}

		public override bool AddItem(Texture item)
		{
			int num = ((item == null) ? 3 : 0);
						goto __obf_state_1933_1;
			__obf_state_1933_2:
				_dataMap_id.Add(((cfg.common.Texture)(item)).Id, item);
				_dataMap_name.Add(((cfg.common.Texture)(item)).Name, item);
				_dataList.Add(item);
				return (byte)(1) != 0;
			__obf_state_1933_1:
				if (!_dataMap_name.ContainsKey(((cfg.common.Texture)(item)).Name))
				{
					goto __obf_state_1933_2;
				}
				goto IL_00cb;
			__obf_state_1933_default:
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			__obf_state_1933_0:
				if (!_dataMap_id.ContainsKey(((cfg.common.Texture)(item)).Id))
				{
					goto __obf_state_1933_1;
				}
				goto IL_00cb;
			__obf_state_1933_4:
				{
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			IL_00cb:
				goto __obf_state_1933_4;


		}

		public override bool RemoveItem(Texture item)
		{
			int num = ((item != null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					_dataMap_id.Remove(((cfg.common.Texture)(item)).Id);
					_dataMap_name.Remove(((cfg.common.Texture)(item)).Name);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					num = (_dataList.Remove(item) ? 1 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable GetDataList()
		{
			return _dataList;
		}

		public Texture GetById(int key)
		{
			switch (0)
			{
			default:
			{
				if (!_dataMap_id.TryGetValue(key, out var value))
				{
					return null;
				}
				return value;
			}
			}
		}

		public Texture GetByName(string key)
		{
			switch (0)
			{
			default:
			{
				if (!_dataMap_name.TryGetValue(key, out var value))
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
				List<Texture>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.common.Texture)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<Texture>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.common.Texture)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
