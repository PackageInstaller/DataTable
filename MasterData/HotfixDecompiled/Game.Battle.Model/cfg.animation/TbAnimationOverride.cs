namespace cfg.animation
{
	public class TbAnimationOverride : TableBase<CAnimationOverride>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CAnimationOverride, ValueDropdownItem> <>9__6_0;

			internal ValueDropdownItem <RefTbDropDown>b__6_0(CAnimationOverride x)
			{
				return new ValueDropdownItem((((CAnimationOverride)(x)).CharacterId, ((CAnimationOverride)(x)).AnimId).ToString() + " " + ((CAnimationOverride)(x)).DisplayName(), (((CAnimationOverride)(x)).CharacterId, ((CAnimationOverride)(x)).AnimId));
			}
		}

		private readonly List<CAnimationOverride> _dataList;

		private Dictionary<(int, int), CAnimationOverride> _dataMapUnion;

		public override string NameSpace => "animation";

		public List<CAnimationOverride> DataList => _dataList;

		public TbAnimationOverride(ByteBuf _buf)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					base..ctor();
					_dataList = new List<CAnimationOverride>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0048;
				case 2:
					num = ((num2 > 0) ? 0 : 3);
					break;
				case 0:
				{
					CAnimationOverride item = CAnimationOverride.DeserializeCAnimationOverride((ByteBuf)(_buf));
					_dataList.Add(item);
					num2 -= 1;
					goto IL_0048;
				}
				case 3:
					{
						_dataMapUnion = new Dictionary<(int, int), CAnimationOverride>();
						List<CAnimationOverride>.Enumerator enumerator = _dataList.GetEnumerator();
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
								CAnimationOverride current = enumerator.Current;
								_dataMapUnion.Add((((CAnimationOverride)(current)).CharacterId, ((CAnimationOverride)(current)).AnimId), current);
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
					IL_0048:
					num = 2;
					break;
				}
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
			CAnimationOverride cAnimationOverride = default;
						goto __obf_state_1944_default;
			__obf_state_1944_0:
				if (num3 <= ExprUtility.Multiply((-1691519837), (0)))
				{
					return;
				}
				goto __obf_state_1944_2;
			__obf_state_1944_1:
				num3 -= 1;
				goto IL_003e;
			__obf_state_1944_default:
				num3 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_003e;
			__obf_state_1944_4:
				((ByteBuf)(_buf)).ReaderIndex = (num2);
				((CAnimationOverride)(_dataMapUnion[(((CAnimationOverride)(cAnimationOverride)).CharacterId, ((CAnimationOverride)(cAnimationOverride)).AnimId)])).ReDeserialize((ByteBuf)(_buf));
				goto IL_005e;
			__obf_state_1944_2:
				{
					num2 = ((ByteBuf)(_buf)).ReaderIndex;
					cAnimationOverride = CAnimationOverride.DeserializeCAnimationOverride((ByteBuf)(_buf));
					if (!((TableBase<CAnimationOverride>)(this)).AddItem((CAnimationOverride)(cAnimationOverride)))
					{
						goto __obf_state_1944_4;
					}
					goto IL_005e;
				}
			IL_005e:
				goto __obf_state_1944_1;
			IL_003e:
				goto __obf_state_1944_0;


		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			Func<CAnimationOverride, ValueDropdownItem> func = default;
			List<CAnimationOverride> list = default;
			while (true)
			{
				List<CAnimationOverride> list2;
				Func<CAnimationOverride, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__6_0 = (CAnimationOverride x) => new ValueDropdownItem((((CAnimationOverride)(x)).CharacterId, ((CAnimationOverride)(x)).AnimId).ToString() + " " + ((CAnimationOverride)(x)).DisplayName(), (((CAnimationOverride)(x)).CharacterId, ((CAnimationOverride)(x)).AnimId)));
					goto IL_0057;
				case 1:
					{
						return ((IEnumerable<CAnimationOverride>)(list)).Select((Func<CAnimationOverride, ValueDropdownItem>)(func));
					}
					IL_0057:
					func = func2;
					list = list2;
					num = 1;
					break;
				}
			}
		}

		public override bool AddItem(CAnimationOverride item)
		{
			int num = ((item == null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 3:
					_dataList.Add(item);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 2:
					num = (_dataMapUnion.TryAdd((((CAnimationOverride)(item)).CharacterId, ((CAnimationOverride)(item)).AnimId), item) ? 3 : 0);
					break;
				case 0:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CAnimationOverride item)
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
					_dataMapUnion.Remove((((CAnimationOverride)(item)).CharacterId, ((CAnimationOverride)(item)).AnimId));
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

		public CAnimationOverride Get(int character_id, int anim_id)
		{
			switch (0)
			{
			default:
			{
				if (!_dataMapUnion.TryGetValue((character_id, anim_id), out var value))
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
				List<CAnimationOverride>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CAnimationOverride)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CAnimationOverride>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CAnimationOverride)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
