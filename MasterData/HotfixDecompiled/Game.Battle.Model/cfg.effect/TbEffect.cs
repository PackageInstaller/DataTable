namespace cfg.effect
{
	public class TbEffect : TableBase<Effect>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<Effect, ValueDropdownItem> <>9__33_0;

			internal ValueDropdownItem <RefTbDropDown>b__33_0(Effect x)
			{
				return new ValueDropdownItem(((Effect)(x)).Id + " " + ((Effect)(x)).DisplayName(), ((Effect)(x)).Id);
			}
		}

		public const int CrushEffectId = 103;

		public const int CrushMaterialEffectId = 109;

		private readonly Dictionary<int, Effect> _dataMap;

		private readonly List<Effect> _dataList;

		public static string CrushEffect
		{
			get
			{
				int num = 1;
				Effect effect = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						return null;
					case 0:
						return ((Effect)(effect)).EffectPrefab;
					}
					Effect effect2 = ((TbEffect)(((Tables)(CfgManager.tables)).TbEffect)).GetOrDefault((103));
					if (effect2 == null)
					{
						effect = effect2;
						num = 2;
					}
					else
					{
						effect = effect2;
						num = 0;
					}
				}
			}
		}

		public static string FocusEffect
		{
			get
			{
				int num = 2;
				Effect effect = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						return null;
					case 0:
						return ((Effect)(effect)).EffectPrefab;
					}
					Effect effect2 = ((TbEffect)(((Tables)(CfgManager.tables)).TbEffect)).GetOrDefault((104));
					if (effect2 == null)
					{
						effect = effect2;
						num = 1;
					}
					else
					{
						effect = effect2;
						num = 0;
					}
				}
			}
		}

		public static string CrushMaterialEffect
		{
			get
			{
				int num = 0;
				Effect effect = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						return null;
					case 1:
						return ((Effect)(effect)).EffectPrefab;
					}
					Effect effect2 = ((TbEffect)(((Tables)(CfgManager.tables)).TbEffect)).GetOrDefault((109));
					if (effect2 == null)
					{
						effect = effect2;
						num = 2;
					}
					else
					{
						effect = effect2;
						num = 1;
					}
				}
			}
		}

		public static string FocusMaterialEffect
		{
			get
			{
				int num = 1;
				Effect effect = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						return null;
					case 2:
						return ((Effect)(effect)).EffectPrefab;
					}
					Effect effect2 = ((TbEffect)(((Tables)(CfgManager.tables)).TbEffect)).GetOrDefault((110));
					if (effect2 == null)
					{
						effect = effect2;
						num = 0;
					}
					else
					{
						effect = effect2;
						num = 2;
					}
				}
			}
		}

		public static string HurtMaterialEffect
		{
			get
			{
				int num = 0;
				Effect effect = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						return null;
					case 2:
						return ((Effect)(effect)).EffectPrefab;
					}
					Effect effect2 = ((TbEffect)(((Tables)(CfgManager.tables)).TbEffect)).GetOrDefault((105));
					if (effect2 == null)
					{
						effect = effect2;
						num = 1;
					}
					else
					{
						effect = effect2;
						num = 2;
					}
				}
			}
		}

		public static string DodgeMaterialEffect
		{
			get
			{
				int num = 0;
				Effect effect = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						return null;
					case 2:
						return ((Effect)(effect)).EffectPrefab;
					}
					Effect effect2 = ((TbEffect)(((Tables)(CfgManager.tables)).TbEffect)).GetOrDefault((106));
					if (effect2 == null)
					{
						effect = effect2;
						num = 1;
					}
					else
					{
						effect = effect2;
						num = 2;
					}
				}
			}
		}

		public static string DodgeMaterialEffect3
		{
			get
			{
				int num = 1;
				Effect effect = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						return null;
					case 2:
						return ((Effect)(effect)).EffectPrefab;
					}
					Effect effect2 = ((TbEffect)(((Tables)(CfgManager.tables)).TbEffect)).GetOrDefault((120));
					if (effect2 == null)
					{
						effect = effect2;
						num = 0;
					}
					else
					{
						effect = effect2;
						num = 2;
					}
				}
			}
		}

		public static string DodgeEffect
		{
			get
			{
				int num = 2;
				Effect effect = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						return null;
					case 1:
						return ((Effect)(effect)).EffectPrefab;
					}
					Effect effect2 = ((TbEffect)(((Tables)(CfgManager.tables)).TbEffect)).GetOrDefault((111));
					if (effect2 == null)
					{
						effect = effect2;
						num = 0;
					}
					else
					{
						effect = effect2;
						num = 1;
					}
				}
			}
		}

		public static string CharacterEnterMaterialEffect
		{
			get
			{
				int num = 2;
				Effect effect = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						return null;
					case 0:
						return ((Effect)(effect)).EffectPrefab;
					}
					Effect effect2 = ((TbEffect)(((Tables)(CfgManager.tables)).TbEffect)).GetOrDefault((107));
					if (effect2 == null)
					{
						effect = effect2;
						num = 1;
					}
					else
					{
						effect = effect2;
						num = 0;
					}
				}
			}
		}

		public static string CharacterExitMaterialEffect
		{
			get
			{
				int num = 0;
				Effect effect = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						return null;
					case 1:
						return ((Effect)(effect)).EffectPrefab;
					}
					Effect effect2 = ((TbEffect)(((Tables)(CfgManager.tables)).TbEffect)).GetOrDefault((108));
					if (effect2 == null)
					{
						effect = effect2;
						num = 2;
					}
					else
					{
						effect = effect2;
						num = 1;
					}
				}
			}
		}

		public static string CharacterEnterOutBattleMaterialEffect
		{
			get
			{
				int num = 2;
				Effect effect = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						return null;
					case 0:
						return ((Effect)(effect)).EffectPrefab;
					}
					Effect effect2 = ((TbEffect)(((Tables)(CfgManager.tables)).TbEffect)).GetOrDefault((112));
					if (effect2 == null)
					{
						effect = effect2;
						num = 1;
					}
					else
					{
						effect = effect2;
						num = 0;
					}
				}
			}
		}

		public override string NameSpace => "effect";

		public Dictionary<int, Effect> DataMap => _dataMap;

		public List<Effect> DataList => _dataList;

		public Effect this[int key] => _dataMap[key];

		public static void GetAllEffects(in IList<string> effects)
		{
			int num = 1;
			CBodyTypeEffect current = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (effects == null)
					{
						return;
					}
					break;
				case 0:
				{
					effects.Clear();
					effects.Add(TbEffect.CrushEffect);
					effects.Add(TbEffect.FocusEffect);
					effects.Add(TbEffect.CrushMaterialEffect);
					effects.Add(TbEffect.FocusMaterialEffect);
					effects.Add(TbEffect.HurtMaterialEffect);
					effects.Add(TbEffect.DodgeMaterialEffect);
					effects.Add(TbEffect.DodgeEffect);
					effects.Add(TbEffect.DodgeMaterialEffect3);
					List<CBodyTypeEffect>.Enumerator enumerator = ((TbBodyTypeEffect)(((Tables)(CfgManager.tables)).TbBodyTypeEffect)).DataList.GetEnumerator();
					try
					{
						while (true)
						{
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 3:
									if (!effects.Contains(((CBodyTypeEffect)(current)).EffectPrefab))
									{
										num = 1;
										continue;
									}
									break;
								case 2:
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 0;
									continue;
								default:
									current = enumerator.Current;
									if (!string.IsNullOrEmpty(((CBodyTypeEffect)(current)).EffectPrefab))
									{
										num = 3;
										continue;
									}
									break;
								case 1:
									effects.Add(((CBodyTypeEffect)(current)).EffectPrefab);
									break;
								}
								break;
							}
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
				num = 0;
			}
		}

		public TbEffect(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					Effect effect = Effect.DeserializeEffect((ByteBuf)(_buf));
					_dataList.Add(effect);
					_dataMap.Add(((Effect)(effect)).Id, effect);
					num2 = ExprUtility.Subtract((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					break;
				}
				case 0:
					if (num2 <= 0)
					{
						return;
					}
					num = 1;
					continue;
				default:
					base..ctor();
					_dataMap = new Dictionary<int, Effect>();
					_dataList = new List<Effect>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				}
				num = 0;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 1;
			int num2 = default;
			int num3 = default;
			Effect effect = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 0:
					if (num2 <= 0)
					{
						return;
					}
					num = 4;
					continue;
				case 3:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((Effect)(_dataMap[((Effect)(effect)).Id])).ReDeserialize((ByteBuf)(_buf));
					goto IL_004b;
				case 4:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					effect = Effect.DeserializeEffect((ByteBuf)(_buf));
					if (!((TableBase<Effect>)(this)).AddItem((Effect)(effect)))
					{
						num = 3;
						continue;
					}
					goto IL_004b;
				case 2:
					{
						num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
						break;
					}
					IL_004b:
					num = 2;
					continue;
				}
				num = 0;
			}
		}

		public override bool AddItem(Effect item)
		{
			int num = ((item != null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					_dataList.Add(item);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					num = ((!_dataMap.TryAdd(((Effect)(item)).Id, item)) ? 2 : 1);
					break;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(Effect item)
		{
			int num = ((item != null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = (_dataList.Remove(item) ? 3 : 1);
					break;
				case 3:
					_dataMap.Remove(((Effect)(item)).Id);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			Func<Effect, ValueDropdownItem> func = default;
			List<Effect> list = default;
			while (true)
			{
				List<Effect> list2;
				Func<Effect, ValueDropdownItem> func2;
				switch (num)
				{
				default:
					list2 = _dataList;
					func2 = <>c.<>9__33_0;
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
					func2 = (<>c.<>9__33_0 = (Effect x) => new ValueDropdownItem(((Effect)(x)).Id + " " + ((Effect)(x)).DisplayName(), ((Effect)(x)).Id));
					goto IL_0057;
				case 0:
					{
						return ((IEnumerable<Effect>)(list)).Select((Func<Effect, ValueDropdownItem>)(func));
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

		public Effect GetOrDefault(int key)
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

		public Effect Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<Effect>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((Effect)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<Effect>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((Effect)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
