namespace cfg.vkey
{
	public class TbPoseVkeyMap : TableBase<PoseVkeyMap>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<PoseVkeyMap, ValueDropdownItem> <>9__6_0;

			internal ValueDropdownItem <RefTbDropDown>b__6_0(PoseVkeyMap x)
			{
				return new ValueDropdownItem((((PoseVkeyMap)(x)).CharacterId, ((PoseVkeyMap)(x)).Pose).ToString() + " " + ((PoseVkeyMap)(x)).DisplayName(), (((PoseVkeyMap)(x)).CharacterId, ((PoseVkeyMap)(x)).Pose));
			}
		}

		private readonly List<PoseVkeyMap> _dataList;

		private Dictionary<(int, cfg.attackCombo.EPoseDirection), PoseVkeyMap> _dataMapUnion;

		public override string NameSpace => "vkey";

		public List<PoseVkeyMap> DataList => _dataList;

		public TbPoseVkeyMap(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					base..ctor();
					_dataList = new List<PoseVkeyMap>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0061;
				case 3:
					num = ((num2 > 0) ? 1 : 0);
					break;
				case 1:
				{
					PoseVkeyMap item = PoseVkeyMap.DeserializePoseVkeyMap((ByteBuf)(_buf));
					_dataList.Add(item);
					num2 -= 1;
					goto IL_0061;
				}
				case 0:
					{
						_dataMapUnion = new Dictionary<(int, cfg.attackCombo.EPoseDirection), PoseVkeyMap>();
						List<PoseVkeyMap>.Enumerator enumerator = _dataList.GetEnumerator();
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
								PoseVkeyMap current = enumerator.Current;
								_dataMapUnion.Add((((PoseVkeyMap)(current)).CharacterId, ((PoseVkeyMap)(current)).Pose), current);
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
					IL_0061:
					num = 3;
					break;
				}
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 2;
			int num3 = default;
			PoseVkeyMap poseVkeyMap = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((PoseVkeyMap)(_dataMapUnion[(((PoseVkeyMap)(poseVkeyMap)).CharacterId, ((PoseVkeyMap)(poseVkeyMap)).Pose)])).ReDeserialize((ByteBuf)(_buf));
					goto IL_006c;
				case 4:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					poseVkeyMap = PoseVkeyMap.DeserializePoseVkeyMap((ByteBuf)(_buf));
					if (!((TableBase<PoseVkeyMap>)(this)).AddItem((PoseVkeyMap)(poseVkeyMap)))
					{
						num = 0;
						continue;
					}
					goto IL_006c;
				default:
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 3:
					num2 = ExprUtility.Subtract((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					break;
				case 1:
					{
						if (num2 <= 0)
						{
							return;
						}
						num = 4;
						continue;
					}
					IL_006c:
					num = 3;
					continue;
				}
				num = 1;
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			Func<PoseVkeyMap, ValueDropdownItem> func = default;
			List<PoseVkeyMap> list = default;
			while (true)
			{
				List<PoseVkeyMap> list2;
				Func<PoseVkeyMap, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__6_0 = (PoseVkeyMap x) => new ValueDropdownItem((((PoseVkeyMap)(x)).CharacterId, ((PoseVkeyMap)(x)).Pose).ToString() + " " + ((PoseVkeyMap)(x)).DisplayName(), (((PoseVkeyMap)(x)).CharacterId, ((PoseVkeyMap)(x)).Pose)));
					goto IL_0057;
				case 1:
					{
						return ((IEnumerable<PoseVkeyMap>)(list)).Select((Func<PoseVkeyMap, ValueDropdownItem>)(func));
					}
					IL_0057:
					func = func2;
					list = list2;
					num = 1;
					break;
				}
			}
		}

		public override bool AddItem(PoseVkeyMap item)
		{
			int num = ((item != null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((!_dataMapUnion.TryAdd((((PoseVkeyMap)(item)).CharacterId, ((PoseVkeyMap)(item)).Pose), item)) ? 3 : 0);
					break;
				case 0:
					_dataList.Add(item);
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(PoseVkeyMap item)
		{
			int num = ((item != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((!_dataList.Remove(item)) ? 2 : 1);
					break;
				case 1:
					_dataMapUnion.Remove((((PoseVkeyMap)(item)).CharacterId, ((PoseVkeyMap)(item)).Pose));
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable GetDataList()
		{
			return _dataList;
		}

		public PoseVkeyMap Get(int characterId, cfg.attackCombo.EPoseDirection pose)
		{
			switch (0)
			{
			default:
			{
				if (!_dataMapUnion.TryGetValue((characterId, pose), out var value))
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
				List<PoseVkeyMap>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((PoseVkeyMap)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<PoseVkeyMap>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((PoseVkeyMap)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
