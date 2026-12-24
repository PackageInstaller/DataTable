namespace cfg.ip_character
{
	public class TbIPCharacter : TableBase<CIPCharacter>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CIPCharacter, ValueDropdownItem> <>9__11_0;

			internal ValueDropdownItem <RefTbDropDown>b__11_0(CIPCharacter x)
			{
				return new ValueDropdownItem(((cfg.ip_character.CIPCharacter)(x)).Id.ToString() + " " + ((cfg.ip_character.CIPCharacter)(x)).DisplayName(), ((cfg.ip_character.CIPCharacter)(x)).Id);
			}
		}

		private readonly Dictionary<IPCharacterEnum, CIPCharacter> _dataMap;

		private readonly List<CIPCharacter> _dataList;

		public override string NameSpace => "ip_character";

		public Dictionary<IPCharacterEnum, CIPCharacter> DataMap => _dataMap;

		public List<CIPCharacter> DataList => _dataList;

		public CIPCharacter this[IPCharacterEnum key] => _dataMap[key];

		public string GetCharacterName(int ipId)
		{
			try
			{
				int num = 3;
				object result = default;
				CIPCharacter cIPCharacter = default;
				while (true)
				{
					string text;
					switch (num)
					{
					case 1:
						return (string)result;
					case 0:
						text = string.Empty;
						goto IL_0075;
					default:
						cIPCharacter = ((cfg.ip_character.TbIPCharacter)(this)).GetOrDefault((cfg.ip_character.IPCharacterEnum)(ipId));
						num = ((cIPCharacter == null) ? 4 : 2);
						break;
					case 2:
						text = ((cfg.ip_character.CIPCharacter)(cIPCharacter)).Name;
						if (text == null)
						{
							result = text;
							num = 0;
							break;
						}
						goto IL_0075;
					case 4:
						{
							return string.Empty;
						}
						IL_0075:
						result = text;
						num = 1;
						break;
					}
				}
			}
			catch
			{
				return 0 switch
				{
					_ => string.Empty, 
				};
			}
		}

		public int GetPhoneId(IPCharacterEnum ipId)
		{
			int num;
			if (ipId != IPCharacterEnum.None)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_0037;
			IL_0037:
			num = 1;
			goto IL_000b;
			IL_000b:
			CIPCharacter cIPCharacter = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					cIPCharacter = ((cfg.ip_character.TbIPCharacter)(this)).GetOrDefault((cfg.ip_character.IPCharacterEnum)((int)ipId));
					num = ((cIPCharacter == null) ? 6 : 5);
					continue;
				case 1:
					return 0;
				case 5:
					num = ((((cfg.ip_character.CIPCharacter)(cIPCharacter)).PhoneID > ExprUtility.Multiply((-1691519837), (0))) ? 4 : 0);
					continue;
				case 6:
					Log.Error((string)(ZString.Format((string)("TbIPCharacter 缺少角色配置，无法获取 PhoneID: ipId = {0}"), (cfg.ip_character.IPCharacterEnum)((int)ipId))));
					return 0;
				case 0:
					Log.Error((string)(ZString.Format((string)("TbIPCharacter 角色 PhoneID 为空: ipId = {0}"), (cfg.ip_character.IPCharacterEnum)((int)ipId))));
					return 0;
				case 4:
					return ((cfg.ip_character.CIPCharacter)(cIPCharacter)).PhoneID;
				}
				if (ipId == (IPCharacterEnum)-1)
				{
					break;
				}
				num = 3;
			}
			goto IL_0037;
		}

		public int GetPhoneId(int ipId)
		{
			return ((cfg.ip_character.TbIPCharacter)(this)).GetPhoneId((cfg.ip_character.IPCharacterEnum)(ipId));
		}

		public TbIPCharacter(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1757_default;
			__obf_state_1757_2:
				{
					CIPCharacter cIPCharacter = cfg.ip_character.CIPCharacter.DeserializeCIPCharacter((ByteBuf)(_buf));
					_dataList.Add(cIPCharacter);
					_dataMap.Add(((cfg.ip_character.CIPCharacter)(cIPCharacter)).Id, cIPCharacter);
					num2 -= 1;
					goto IL_002a;
				}
			__obf_state_1757_default:
				base..ctor();
				_dataMap = new Dictionary<IPCharacterEnum, CIPCharacter>();
				_dataList = new List<CIPCharacter>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_002a;
			__obf_state_1757_0:
				{
					if (num2 > 0)
					{
						goto __obf_state_1757_2;
					}
					return;
				}
			IL_002a:
				goto __obf_state_1757_0;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 4;
			int num3 = default;
			int num2 = default;
			CIPCharacter cIPCharacter = default;
			while (true)
			{
				switch (num)
				{
				default:
					num3 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_00a4;
				case 0:
					if (num3 <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 1;
					continue;
				case 3:
					num3 = ExprUtility.Subtract((num3), (1));
					goto IL_00a4;
				case 2:
					((ByteBuf)(_buf)).ReaderIndex = (num2);
					((cfg.ip_character.CIPCharacter)(_dataMap[((cfg.ip_character.CIPCharacter)(cIPCharacter)).Id])).ReDeserialize((ByteBuf)(_buf));
					break;
				case 1:
					{
						num2 = ((ByteBuf)(_buf)).ReaderIndex;
						cIPCharacter = cfg.ip_character.CIPCharacter.DeserializeCIPCharacter((ByteBuf)(_buf));
						if (!((TableBase<cfg.ip_character.CIPCharacter>)(this)).AddItem((cfg.ip_character.CIPCharacter)(cIPCharacter)))
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_00a4:
					num = 0;
					continue;
				}
				num = 3;
			}
		}

		public override bool AddItem(CIPCharacter item)
		{
			int num = ((item == null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = (_dataMap.TryAdd(((cfg.ip_character.CIPCharacter)(item)).Id, item) ? 3 : 0);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 0:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CIPCharacter item)
		{
			int num = ((item != null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((!_dataList.Remove(item)) ? 3 : 2);
					break;
				case 2:
					_dataMap.Remove(((cfg.ip_character.CIPCharacter)(item)).Id);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			List<CIPCharacter> list = default;
			Func<CIPCharacter, ValueDropdownItem> func = default;
			while (true)
			{
				List<CIPCharacter> list2;
				Func<CIPCharacter, ValueDropdownItem> func2;
				switch (num)
				{
				case 1:
					list2 = list;
					func2 = (<>c.<>9__11_0 = (CIPCharacter x) => new ValueDropdownItem(((cfg.ip_character.CIPCharacter)(x)).Id.ToString() + " " + ((cfg.ip_character.CIPCharacter)(x)).DisplayName(), ((cfg.ip_character.CIPCharacter)(x)).Id));
					goto IL_0057;
				default:
					list2 = _dataList;
					func2 = <>c.<>9__11_0;
					if (func2 == null)
					{
						func = func2;
						list = list2;
						num = 1;
						break;
					}
					goto IL_0057;
				case 0:
					{
						return ((IEnumerable<cfg.ip_character.CIPCharacter>)(list)).Select((Func<cfg.ip_character.CIPCharacter, ValueDropdownItem>)(func));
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

		public CIPCharacter GetOrDefault(IPCharacterEnum key)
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

		public CIPCharacter Get(IPCharacterEnum key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CIPCharacter>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.ip_character.CIPCharacter)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CIPCharacter>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.ip_character.CIPCharacter)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
