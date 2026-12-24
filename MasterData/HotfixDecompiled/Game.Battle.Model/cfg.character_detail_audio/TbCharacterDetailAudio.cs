namespace cfg.character_detail_audio
{
	public class TbCharacterDetailAudio : TableBase<CCharacterDetailAudio>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CCharacterDetailAudio, ValueDropdownItem> <>9__6_0;

			internal ValueDropdownItem <RefTbDropDown>b__6_0(CCharacterDetailAudio x)
			{
				return new ValueDropdownItem((((CCharacterDetailAudio)(x)).IP, ((CCharacterDetailAudio)(x)).Cam).ToString() + " " + ((CCharacterDetailAudio)(x)).DisplayName(), (((CCharacterDetailAudio)(x)).IP, ((CCharacterDetailAudio)(x)).Cam));
			}
		}

		private readonly List<CCharacterDetailAudio> _dataList;

		private Dictionary<(cfg.ip_character.IPCharacterEnum, string), CCharacterDetailAudio> _dataMapUnion;

		public override string NameSpace => "character_detail_audio";

		public List<CCharacterDetailAudio> DataList => _dataList;

		public TbCharacterDetailAudio(ByteBuf _buf)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					base..ctor();
					_dataList = new List<CCharacterDetailAudio>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0079;
				case 2:
				{
					CCharacterDetailAudio item = CCharacterDetailAudio.DeserializeCCharacterDetailAudio((ByteBuf)(_buf));
					_dataList.Add(item);
					num2 -= 1;
					goto IL_0079;
				}
				case 0:
					num = ((num2 > 0) ? 2 : 3);
					break;
				case 3:
					{
						_dataMapUnion = new Dictionary<(cfg.ip_character.IPCharacterEnum, string), CCharacterDetailAudio>();
						List<CCharacterDetailAudio>.Enumerator enumerator = _dataList.GetEnumerator();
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
								CCharacterDetailAudio current = enumerator.Current;
								_dataMapUnion.Add((((CCharacterDetailAudio)(current)).IP, ((CCharacterDetailAudio)(current)).Cam), current);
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
					IL_0079:
					num = 0;
					break;
				}
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			CCharacterDetailAudio cCharacterDetailAudio = default;
			int num2 = default;
						goto __obf_state_1682_default;
			__obf_state_1682_4:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cCharacterDetailAudio = CCharacterDetailAudio.DeserializeCCharacterDetailAudio((ByteBuf)(_buf));
				if (!((TableBase<CCharacterDetailAudio>)(this)).AddItem((CCharacterDetailAudio)(cCharacterDetailAudio)))
				{
					goto __obf_state_1682_2;
				}
				goto IL_00c9;
			__obf_state_1682_0:
				if (num2 <= ExprUtility.Multiply((-1691519837), (0)))
				{
					return;
				}
				goto __obf_state_1682_4;
			__obf_state_1682_2:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((CCharacterDetailAudio)(_dataMapUnion[(((CCharacterDetailAudio)(cCharacterDetailAudio)).IP, ((CCharacterDetailAudio)(cCharacterDetailAudio)).Cam)])).ReDeserialize((ByteBuf)(_buf));
				goto IL_00c9;
			__obf_state_1682_default:
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0050;
			__obf_state_1682_1:
				{
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_0050;
				}
			IL_0050:
				goto __obf_state_1682_0;
			IL_00c9:
				goto __obf_state_1682_1;


		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			Func<CCharacterDetailAudio, ValueDropdownItem> func = default;
			List<CCharacterDetailAudio> list = default;
			while (true)
			{
				List<CCharacterDetailAudio> list2;
				Func<CCharacterDetailAudio, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__6_0 = (CCharacterDetailAudio x) => new ValueDropdownItem((((CCharacterDetailAudio)(x)).IP, ((CCharacterDetailAudio)(x)).Cam).ToString() + " " + ((CCharacterDetailAudio)(x)).DisplayName(), (((CCharacterDetailAudio)(x)).IP, ((CCharacterDetailAudio)(x)).Cam)));
					goto IL_0057;
				case 2:
					{
						return ((IEnumerable<CCharacterDetailAudio>)(list)).Select((Func<CCharacterDetailAudio, ValueDropdownItem>)(func));
					}
					IL_0057:
					func = func2;
					list = list2;
					num = 2;
					break;
				}
			}
		}

		public override bool AddItem(CCharacterDetailAudio item)
		{
			int num = ((item == null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = (_dataMapUnion.TryAdd((((CCharacterDetailAudio)(item)).IP, ((CCharacterDetailAudio)(item)).Cam), item) ? 3 : 1);
					break;
				case 3:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CCharacterDetailAudio item)
		{
			int num = ((item != null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((!_dataList.Remove(item)) ? 3 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					_dataMapUnion.Remove((((CCharacterDetailAudio)(item)).IP, ((CCharacterDetailAudio)(item)).Cam));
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

		public CCharacterDetailAudio Get(cfg.ip_character.IPCharacterEnum IP, string Cam)
		{
			switch (0)
			{
			default:
			{
				if (!_dataMapUnion.TryGetValue((IP, Cam), out var value))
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
				List<CCharacterDetailAudio>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CCharacterDetailAudio)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CCharacterDetailAudio>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CCharacterDetailAudio)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
