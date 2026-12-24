namespace cfg.sound
{
	public class TbVTypeHitSound : TableBase<CVTypeHitSound>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CVTypeHitSound, ValueDropdownItem> <>9__6_0;

			internal ValueDropdownItem <RefTbDropDown>b__6_0(CVTypeHitSound x)
			{
				return new ValueDropdownItem((((CVTypeHitSound)(x)).Id, ((CVTypeHitSound)(x)).VTypeID, ((CVTypeHitSound)(x)).WeaponType).ToString() + " " + ((CVTypeHitSound)(x)).DisplayName(), (((CVTypeHitSound)(x)).Id, ((CVTypeHitSound)(x)).VTypeID, ((CVTypeHitSound)(x)).WeaponType));
			}
		}

		private readonly List<CVTypeHitSound> _dataList;

		private Dictionary<(int, int, EVTypeWeaponType), CVTypeHitSound> _dataMapUnion;

		public override string NameSpace => "sound";

		public List<CVTypeHitSound> DataList => _dataList;

		public TbVTypeHitSound(ByteBuf _buf)
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					CVTypeHitSound item = CVTypeHitSound.DeserializeCVTypeHitSound((ByteBuf)(_buf));
					_dataList.Add(item);
					num2 -= 1;
					goto IL_0063;
				}
				case 1:
					num = ((num2 <= 0) ? 0 : 2);
					break;
				default:
					base..ctor();
					_dataList = new List<CVTypeHitSound>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0063;
				case 0:
					{
						_dataMapUnion = new Dictionary<(int, int, EVTypeWeaponType), CVTypeHitSound>();
						List<CVTypeHitSound>.Enumerator enumerator = _dataList.GetEnumerator();
						try
						{
							while (true)
							{
								num = 0;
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
								CVTypeHitSound current = enumerator.Current;
								_dataMapUnion.Add((((CVTypeHitSound)(current)).Id, ((CVTypeHitSound)(current)).VTypeID, ((CVTypeHitSound)(current)).WeaponType), current);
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
					IL_0063:
					num = 1;
					break;
				}
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			int num3 = default;
			CVTypeHitSound cVTypeHitSound = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 = ExprUtility.Subtract((num2), (1));
					break;
				case 2:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((CVTypeHitSound)(_dataMapUnion[(((CVTypeHitSound)(cVTypeHitSound)).Id, ((CVTypeHitSound)(cVTypeHitSound)).VTypeID, ((CVTypeHitSound)(cVTypeHitSound)).WeaponType)])).ReDeserialize((ByteBuf)(_buf));
					goto IL_00d4;
				case 3:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cVTypeHitSound = CVTypeHitSound.DeserializeCVTypeHitSound((ByteBuf)(_buf));
					if (!((TableBase<CVTypeHitSound>)(this)).AddItem((CVTypeHitSound)(cVTypeHitSound)))
					{
						num = 2;
						continue;
					}
					goto IL_00d4;
				default:
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 1:
					{
						if (num2 > 0)
						{
							num = 3;
							continue;
						}
						return;
					}
					IL_00d4:
					num = 4;
					continue;
				}
				num = 1;
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			List<CVTypeHitSound> list = default;
			Func<CVTypeHitSound, ValueDropdownItem> func = default;
			while (true)
			{
				List<CVTypeHitSound> list2;
				Func<CVTypeHitSound, ValueDropdownItem> func2;
				switch (num)
				{
				case 2:
					list2 = list;
					func2 = (<>c.<>9__6_0 = (CVTypeHitSound x) => new ValueDropdownItem((((CVTypeHitSound)(x)).Id, ((CVTypeHitSound)(x)).VTypeID, ((CVTypeHitSound)(x)).WeaponType).ToString() + " " + ((CVTypeHitSound)(x)).DisplayName(), (((CVTypeHitSound)(x)).Id, ((CVTypeHitSound)(x)).VTypeID, ((CVTypeHitSound)(x)).WeaponType)));
					goto IL_0057;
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
				case 1:
					{
						return ((IEnumerable<CVTypeHitSound>)(list)).Select((Func<CVTypeHitSound, ValueDropdownItem>)(func));
					}
					IL_0057:
					func = func2;
					list = list2;
					num = 1;
					break;
				}
			}
		}

		public override bool AddItem(CVTypeHitSound item)
		{
			int num = ((item != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 1:
					_dataList.Add(item);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((!_dataMapUnion.TryAdd((((CVTypeHitSound)(item)).Id, ((CVTypeHitSound)(item)).VTypeID, ((CVTypeHitSound)(item)).WeaponType), item)) ? 2 : 1);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(CVTypeHitSound item)
		{
			int num = ((item == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 1:
					_dataMapUnion.Remove((((CVTypeHitSound)(item)).Id, ((CVTypeHitSound)(item)).VTypeID, ((CVTypeHitSound)(item)).WeaponType));
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					num = (_dataList.Remove(item) ? 1 : 2);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable GetDataList()
		{
			return _dataList;
		}

		public CVTypeHitSound Get(int id, int vTypeID, EVTypeWeaponType weaponType)
		{
			switch (0)
			{
			default:
			{
				if (!_dataMapUnion.TryGetValue((id, vTypeID, weaponType), out var value))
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
				List<CVTypeHitSound>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CVTypeHitSound)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CVTypeHitSound>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CVTypeHitSound)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
