namespace cfg.effect
{
	public class TbEffectTemplate : TableBase<CEffectTemplate>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CEffectTemplate, ValueDropdownItem> <>9__6_0;

			internal ValueDropdownItem <RefTbDropDown>b__6_0(CEffectTemplate x)
			{
				return new ValueDropdownItem((((CEffectTemplate)(x)).Id, ((CEffectTemplate)(x)).BattlePointId).ToString() + " " + ((CEffectTemplate)(x)).DisplayName(), (((CEffectTemplate)(x)).Id, ((CEffectTemplate)(x)).BattlePointId));
			}
		}

		private readonly List<CEffectTemplate> _dataList;

		private Dictionary<(int, int), CEffectTemplate> _dataMapUnion;

		public override string NameSpace => "effect";

		public List<CEffectTemplate> DataList => _dataList;

		public TbEffectTemplate(ByteBuf _buf)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((num2 <= ExprUtility.Multiply((-1691519837), (0))) ? 2 : 3);
					break;
				case 3:
				{
					CEffectTemplate item = CEffectTemplate.DeserializeCEffectTemplate((ByteBuf)(_buf));
					_dataList.Add(item);
					num2 -= 1;
					goto IL_0039;
				}
				default:
					base..ctor();
					_dataList = new List<CEffectTemplate>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0039;
				case 2:
					{
						_dataMapUnion = new Dictionary<(int, int), CEffectTemplate>();
						List<CEffectTemplate>.Enumerator enumerator = _dataList.GetEnumerator();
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
								CEffectTemplate current = enumerator.Current;
								_dataMapUnion.Add((((CEffectTemplate)(current)).Id, ((CEffectTemplate)(current)).BattlePointId), current);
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
					IL_0039:
					num = 0;
					break;
				}
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 2;
			int num3 = default;
			int num2 = default;
			CEffectTemplate cEffectTemplate = default;
			while (true)
			{
				switch (num)
				{
				default:
					num3 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 3:
					((ByteBuf)(_buf)).ReaderIndex = (num2);
					((CEffectTemplate)(_dataMapUnion[(((CEffectTemplate)(cEffectTemplate)).Id, ((CEffectTemplate)(cEffectTemplate)).BattlePointId)])).ReDeserialize((ByteBuf)(_buf));
					goto IL_0022;
				case 0:
					if (num3 <= 0)
					{
						return;
					}
					num = 4;
					continue;
				case 1:
					num3 = ExprUtility.Subtract((num3), (1));
					break;
				case 4:
					{
						num2 = ((ByteBuf)(_buf)).ReaderIndex;
						cEffectTemplate = CEffectTemplate.DeserializeCEffectTemplate((ByteBuf)(_buf));
						if (!((TableBase<CEffectTemplate>)(this)).AddItem((CEffectTemplate)(cEffectTemplate)))
						{
							num = 3;
							continue;
						}
						goto IL_0022;
					}
					IL_0022:
					num = 1;
					continue;
				}
				num = 0;
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			Func<CEffectTemplate, ValueDropdownItem> func = default;
			List<CEffectTemplate> list = default;
			while (true)
			{
				List<CEffectTemplate> list2;
				Func<CEffectTemplate, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__6_0 = (CEffectTemplate x) => new ValueDropdownItem((((CEffectTemplate)(x)).Id, ((CEffectTemplate)(x)).BattlePointId).ToString() + " " + ((CEffectTemplate)(x)).DisplayName(), (((CEffectTemplate)(x)).Id, ((CEffectTemplate)(x)).BattlePointId)));
					goto IL_0057;
				case 0:
					{
						return ((IEnumerable<CEffectTemplate>)(list)).Select((Func<CEffectTemplate, ValueDropdownItem>)(func));
					}
					IL_0057:
					func = func2;
					list = list2;
					num = 0;
					break;
				}
			}
		}

		public override bool AddItem(CEffectTemplate item)
		{
			int num = ((item == null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 3:
					_dataList.Add(item);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					num = (_dataMapUnion.TryAdd((((CEffectTemplate)(item)).Id, ((CEffectTemplate)(item)).BattlePointId), item) ? 3 : 1);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(CEffectTemplate item)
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
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					_dataMapUnion.Remove((((CEffectTemplate)(item)).Id, ((CEffectTemplate)(item)).BattlePointId));
					return (byte)(1) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable GetDataList()
		{
			return _dataList;
		}

		public CEffectTemplate Get(int id, int battle_point_id)
		{
			switch (0)
			{
			default:
			{
				if (!_dataMapUnion.TryGetValue((id, battle_point_id), out var value))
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
				List<CEffectTemplate>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CEffectTemplate)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CEffectTemplate>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CEffectTemplate)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
