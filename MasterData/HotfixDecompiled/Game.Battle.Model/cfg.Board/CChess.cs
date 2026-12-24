namespace cfg.Board
{
	[Serializable]
	public sealed class CChess : BeanBase, IExcelExportData
	{
		[StructLayout(LayoutKind.Sequential, Size = 1)]
		private struct CompareChessLevel : IComparer<CChessLevel>
		{
			public int Compare(CChessLevel a, CChessLevel b)
			{
				return ((cfg.Board.CChessLevel)(a)).ChessLevel.CompareTo(((cfg.Board.CChessLevel)(b)).ChessLevel);
			}
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CChessLevel, bool> <>9__3_0;

			internal bool <OnExport>b__3_0(CChessLevel x)
			{
				return (uint)((cfg.Board.CChessLevel)(x)).ChessLevel > (uint)ExprUtility.Multiply((-1691519837), (0));
			}
		}

		[fsSerializeAs("id")]
		[LubanName("id")]
		private int __id;

		[fsSerializeAs("name")]
		[LubanName("name")]
		private string __name;

		[fsSerializeAs("StoryDesc")]
		[LubanName("StoryDesc")]
		private string __StoryDesc;

		[fsSerializeAs("icon")]
		[LubanName("icon")]
		private string __icon;

		[fsSerializeAs("Type")]
		[LubanName("Type")]
		private ECellType __Type;

		[fsSerializeAs("rarity")]
		[LubanName("rarity")]
		private ERarityType __rarity;

		[fsSerializeAs("sizeX")]
		[LubanName("sizeX")]
		private int __sizeX;

		[fsSerializeAs("sizeY")]
		[LubanName("sizeY")]
		private int __sizeY;

		[fsSerializeAs("Tags")]
		[LubanName("Tags")]
		private List<CChessTag> __Tags;

		[fsSerializeAs("KeyNumeric")]
		[LubanName("KeyNumeric")]
		private cfg.numeric.ENumericId __KeyNumeric;

		[fsSerializeAs("BuffDesc")]
		[LubanName("BuffDesc")]
		private string __BuffDesc;

		[Space(10f)]
		[fsSerializeAs("LevelList")]
		[LubanName("LevelList")]
		private List<CChessLevel> __LevelList;

		[fsSerializeAs("BuffEffectList")]
		[LubanName("BuffEffectList")]
		private List<CChessBuffEffect> __BuffEffectList;

		public const int __ID__ = -1395833691;

		public CChessLevel DefaultLevel
		{
			get
			{
				int num = 0;
				CChessLevel result = default;
				while (true)
				{
					CChessLevel cChessLevel;
					switch (num)
					{
					case 2:
						cChessLevel = new CChessLevel();
						goto IL_004e;
					default:
						cChessLevel = ((IEnumerable<cfg.Board.CChessLevel>)(((cfg.Board.CChess)(this)).LevelList)).FirstOrDefault();
						if (cChessLevel == null)
						{
							result = cChessLevel;
							num = 2;
							break;
						}
						goto IL_004e;
					case 1:
						{
							return result;
						}
						IL_004e:
						result = cChessLevel;
						num = 1;
						break;
					}
				}
			}
		}

		public TableBase Table => ((Tables)(CfgManager.tables)).TbChess;

		public int OwnerId => (int)((cfg.Board.CChess)(this)).Type;

		public string ExportDataName
		{
			get
			{
				int num = 1;
				object result = default;
				while (true)
				{
					string text;
					switch (num)
					{
					default:
						text = ((cfg.Board.ECellType)((int)((cfg.Board.CChess)(this)).Type)).ToLabelString();
						if (text == null)
						{
							result = text;
							num = 0;
							break;
						}
						goto IL_004e;
					case 0:
						text = "";
						goto IL_004e;
					case 2:
						{
							return (string)result;
						}
						IL_004e:
						result = text;
						num = 2;
						break;
					}
				}
			}
		}

		public string OwnerName => "Board_Gen";

		public string IndexString => "id";

		public string IndexKey => ((cfg.Board.CChess)(this)).Id.ToString();

		public bool ServerGroup => (byte)(1) != 0;

		public EExportMode ExportMode => (EExportMode)(1);

		public int Id
		{
			get
			{
				return __id;
			}
			set
			{
				__id = value;
			}
		}

		public string Name
		{
			get
			{
				return __name;
			}
			set
			{
				__name = value;
			}
		}

		public string StoryDesc
		{
			get
			{
				return __StoryDesc;
			}
			set
			{
				__StoryDesc = value;
			}
		}

		public string Icon
		{
			get
			{
				return __icon;
			}
			set
			{
				__icon = value;
			}
		}

		public ECellType Type
		{
			get
			{
				return __Type;
			}
			set
			{
				__Type = value;
			}
		}

		public ERarityType Rarity
		{
			get
			{
				return __rarity;
			}
			set
			{
				__rarity = value;
			}
		}

		public int SizeX
		{
			get
			{
				return __sizeX;
			}
			set
			{
				__sizeX = value;
			}
		}

		public int SizeY
		{
			get
			{
				return __sizeY;
			}
			set
			{
				__sizeY = value;
			}
		}

		public List<CChessTag> Tags
		{
			get
			{
				return __Tags;
			}
			set
			{
				__Tags = value;
			}
		}

		public cfg.numeric.ENumericId KeyNumeric
		{
			get
			{
				return __KeyNumeric;
			}
			set
			{
				__KeyNumeric = value;
			}
		}

		public string BuffDesc
		{
			get
			{
				return __BuffDesc;
			}
			set
			{
				__BuffDesc = value;
			}
		}

		public List<CChessLevel> LevelList
		{
			get
			{
				return __LevelList;
			}
			set
			{
				__LevelList = value;
			}
		}

		public List<CChessBuffEffect> BuffEffectList
		{
			get
			{
				return __BuffEffectList;
			}
			set
			{
				__BuffEffectList = value;
			}
		}

		public bool HasBuffEffect()
		{
			switch (0)
			{
			default:
			{
				List<CChessBuffEffect>.Enumerator enumerator = ((cfg.Board.CChess)(this)).BuffEffectList.GetEnumerator();
				try
				{
					while (true)
					{
						IL_0072:
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0033;
								}
								num = 1;
								continue;
							case 2:
								return (byte)(1) != 0;
							}
							if (((cfg.Board.CChessBuffEffect)(enumerator.Current)).PowerStar != 0)
							{
								num = 2;
								continue;
							}
							goto IL_0072;
							continue;
							end_IL_0033:
							break;
						}
						break;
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
				return 0 switch
				{
					_ => (byte)(0) != 0, 
				};
			}
			}
		}

		public void OnExport()
		{
			int num = 3;
			Func<CChessLevel, bool> func = default;
			List<CChessLevel> list = default;
			while (true)
			{
				List<CChessLevel> list3;
				Func<CChessLevel, bool> func2;
				switch (num)
				{
				case 7:
				{
					CChessLevel cChessLevel = JSONSerializer.Clone((cfg.Board.CChessLevel)(((IEnumerable<cfg.Board.CChessLevel>)(((cfg.Board.CChess)(this)).LevelList)).First()));
					((cfg.Board.CChessLevel)(cChessLevel)).ChessLevel = (0);
					((cfg.Board.CChess)(this)).LevelList.Add(cChessLevel);
					goto IL_0092;
				}
				default:
					if (((cfg.Board.CChess)(this)).LevelList.Count == 0)
					{
						num = 0;
						break;
					}
					goto IL_009d;
				case 8:
					InsertionSort.Sort<cfg.Board.CChessLevel, cfg.Board.CChess.CompareChessLevel>((IList<cfg.Board.CChessLevel>)(((cfg.Board.CChess)(this)).LevelList));
					list3 = ((cfg.Board.CChess)(this)).LevelList;
					func2 = <>c.<>9__3_0;
					if (func2 == null)
					{
						func = func2;
						list = list3;
						num = 1;
						break;
					}
					goto IL_0234;
				case 6:
					InsertionSort.Sort<cfg.Board.CChessLevel, cfg.Board.CChess.CompareChessLevel>((IList<cfg.Board.CChessLevel>)(((cfg.Board.CChess)(this)).LevelList));
					if (((cfg.Board.CChess)(this)).Tags.Count == 0)
					{
						num = 5;
						break;
					}
					goto IL_011b;
				case 1:
					list3 = list;
					func2 = (<>c.<>9__3_0 = (CChessLevel x) => (uint)((cfg.Board.CChessLevel)(x)).ChessLevel > (uint)ExprUtility.Multiply((-1691519837), (0)));
					goto IL_0234;
				case 4:
					if (string.IsNullOrEmpty(((cfg.Board.CChess)(this)).Icon))
					{
						num = 2;
						break;
					}
					return;
				case 5:
				{
					List<CChessTag> list2 = ((cfg.Board.CChess)(this)).Tags;
					CChessTag cChessTag = new CChessTag();
					((cfg.Board.CChessTag)(cChessTag)).Tag = (cfg.Board.EChessTag)(ExprUtility.Multiply((-1691519837), (0)));
					((cfg.Board.CChessTag)(cChessTag)).TagColor = (cfg.Board.EChessTagColor)(ExprUtility.Multiply((-1691519837), (0)));
					list2.Add(cChessTag);
					goto IL_011b;
				}
				case 9:
					if (((IEnumerable<cfg.Board.CChessLevel>)(list)).All((Func<cfg.Board.CChessLevel, bool>)(func)))
					{
						num = 7;
						break;
					}
					goto IL_0092;
				case 2:
					((cfg.Board.CChess)(this)).Icon = (string)(((cfg.Board.CChess)(this)).Id.ToString());
					return;
				case 0:
					{
						((cfg.Board.CChess)(this)).LevelList.Add(new CChessLevel());
						goto IL_009d;
					}
					IL_0092:
					num = 6;
					break;
					IL_009d:
					num = 8;
					break;
					IL_011b:
					num = 4;
					break;
					IL_0234:
					func = func2;
					list = list3;
					num = 9;
					break;
				}
			}
		}

		public CChess(ByteBuf _buf)
		{
			int num = 0;
			int num6 = default;
			int num7 = default;
			int num3 = default;
			int num4 = default;
			int num2 = default;
			int num5 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
				{
					CChessLevel item2 = cfg.Board.CChessLevel.DeserializeCChessLevel((ByteBuf)(_buf));
					((cfg.Board.CChess)(this)).LevelList.Add(item2);
					num6 = ExprUtility.Add((num6), (1));
					goto IL_011b;
				}
				case 3:
					((cfg.Board.CChess)(this)).KeyNumeric = (cfg.numeric.ENumericId)(((ByteBuf)(_buf)).ReadInt());
					((cfg.Board.CChess)(this)).BuffDesc = (string)(((ByteBuf)(_buf)).ReadString());
					num7 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Board.CChess)(this)).LevelList = (List<cfg.Board.CChessLevel>)(new List<CChessLevel>(num7));
					num6 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_011b;
				case 4:
				{
					CChessBuffEffect item = cfg.Board.CChessBuffEffect.DeserializeCChessBuffEffect((ByteBuf)(_buf));
					((cfg.Board.CChess)(this)).BuffEffectList.Add(item);
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0086;
				}
				case 2:
				{
					CChessTag item3 = cfg.Board.CChessTag.DeserializeCChessTag((ByteBuf)(_buf));
					((cfg.Board.CChess)(this)).Tags.Add(item3);
					num4 = ExprUtility.Add((num4), (1));
					goto IL_009e;
				}
				case 7:
					if (num3 < num2)
					{
						num = 4;
						break;
					}
					return;
				default:
					base..ctor();
					((cfg.Board.CChess)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Board.CChess)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.Board.CChess)(this)).StoryDesc = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.Board.CChess)(this)).Icon = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.Board.CChess)(this)).Type = (cfg.Board.ECellType)(((ByteBuf)(_buf)).ReadInt());
					((cfg.Board.CChess)(this)).Rarity = (cfg.Board.ERarityType)(((ByteBuf)(_buf)).ReadInt());
					((cfg.Board.CChess)(this)).SizeX = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Board.CChess)(this)).SizeY = (((ByteBuf)(_buf)).ReadInt());
					num5 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Board.CChess)(this)).Tags = (List<cfg.Board.CChessTag>)(new List<CChessTag>(num5));
					num4 = 0;
					goto IL_009e;
				case 8:
					num = ((num6 < num7) ? 5 : 1);
					break;
				case 6:
					num = ((num4 < num5) ? 2 : 3);
					break;
				case 1:
					{
						num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
						((cfg.Board.CChess)(this)).BuffEffectList = (List<cfg.Board.CChessBuffEffect>)(new List<CChessBuffEffect>(num2));
						num3 = 0;
						goto IL_0086;
					}
					IL_0086:
					num = 7;
					break;
					IL_011b:
					num = 8;
					break;
					IL_009e:
					num = 6;
					break;
				}
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 4;
			int num5 = default;
			int num4 = default;
			int num6 = default;
			int num7 = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((num5 < num4) ? 1 : 6);
					break;
				case 2:
				{
					CChessLevel item = cfg.Board.CChessLevel.DeserializeCChessLevel((ByteBuf)(_buf));
					((cfg.Board.CChess)(this)).LevelList.Add(item);
					num6 = ExprUtility.Add((num6), (1));
					goto IL_017e;
				}
				case 1:
				{
					CChessTag item3 = cfg.Board.CChessTag.DeserializeCChessTag((ByteBuf)(_buf));
					((cfg.Board.CChess)(this)).Tags.Add(item3);
					num5 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0172;
				}
				case 6:
					((cfg.Board.CChess)(this)).KeyNumeric = (cfg.numeric.ENumericId)(((ByteBuf)(_buf)).ReadInt());
					((cfg.Board.CChess)(this)).BuffDesc = (string)(((ByteBuf)(_buf)).ReadString());
					num7 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Board.CChess)(this)).LevelList = (List<cfg.Board.CChessLevel>)(new List<CChessLevel>(num7));
					num6 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_017e;
				case 0:
				{
					CChessBuffEffect item2 = cfg.Board.CChessBuffEffect.DeserializeCChessBuffEffect((ByteBuf)(_buf));
					((cfg.Board.CChess)(this)).BuffEffectList.Add(item2);
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00dd;
				}
				case 7:
					if (num3 < num2)
					{
						num = 0;
						break;
					}
					return;
				case 8:
					num = ((num6 >= num7) ? 3 : 2);
					break;
				default:
					((cfg.Board.CChess)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Board.CChess)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.Board.CChess)(this)).StoryDesc = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.Board.CChess)(this)).Icon = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.Board.CChess)(this)).Type = (cfg.Board.ECellType)(((ByteBuf)(_buf)).ReadInt());
					((cfg.Board.CChess)(this)).Rarity = (cfg.Board.ERarityType)(((ByteBuf)(_buf)).ReadInt());
					((cfg.Board.CChess)(this)).SizeX = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Board.CChess)(this)).SizeY = (((ByteBuf)(_buf)).ReadInt());
					num4 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Board.CChess)(this)).Tags = (List<cfg.Board.CChessTag>)(new List<CChessTag>(num4));
					num5 = 0;
					goto IL_0172;
				case 3:
					{
						num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
						((cfg.Board.CChess)(this)).BuffEffectList = (List<cfg.Board.CChessBuffEffect>)(new List<CChessBuffEffect>(num2));
						num3 = 0;
						goto IL_00dd;
					}
					IL_017e:
					num = 8;
					break;
					IL_00dd:
					num = 7;
					break;
					IL_0172:
					num = 5;
					break;
				}
			}
		}

		public static CChess DeserializeCChess(ByteBuf _buf)
		{
			return new CChess(_buf);
		}

		public override int GetTypeId()
		{
			return -1395833691;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CChessTag>.Enumerator enumerator = ((cfg.Board.CChess)(this)).Tags.GetEnumerator();
				try
				{
					CChessTag cChessTag = default;
					while (true)
					{
						IL_0050:
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 3:
								break;
							default:
							{
								CChessTag current = enumerator.Current;
								if (current == null)
								{
									cChessTag = current;
									num = 3;
								}
								else
								{
									cChessTag = current;
									num = 0;
								}
								continue;
							}
							case 0:
								((cfg.Board.CChessTag)(cChessTag)).Resolve((Dictionary<string, object>)(_tables));
								break;
							case 2:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								goto end_IL_0033;
							}
							goto IL_0050;
							continue;
							end_IL_0033:
							break;
						}
						break;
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
				switch (0)
				{
				default:
				{
					List<CChessLevel>.Enumerator enumerator2 = ((cfg.Board.CChess)(this)).LevelList.GetEnumerator();
					try
					{
						CChessLevel cChessLevel = default;
						while (true)
						{
							IL_011d:
							int num = 3;
							while (true)
							{
								switch (num)
								{
								default:
								{
									CChessLevel current2 = enumerator2.Current;
									if (current2 == null)
									{
										cChessLevel = current2;
										num = 0;
									}
									else
									{
										cChessLevel = current2;
										num = 1;
									}
									continue;
								}
								case 0:
									break;
								case 1:
									((cfg.Board.CChessLevel)(cChessLevel)).Resolve((Dictionary<string, object>)(_tables));
									break;
								case 3:
									if (!enumerator2.MoveNext())
									{
										goto end_IL_00f9;
									}
									num = 2;
									continue;
								}
								goto IL_011d;
								continue;
								end_IL_00f9:
								break;
							}
							break;
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
					switch (0)
					{
					default:
					{
						List<CChessBuffEffect>.Enumerator enumerator3 = ((cfg.Board.CChess)(this)).BuffEffectList.GetEnumerator();
						try
						{
							CChessBuffEffect cChessBuffEffect = default;
							while (true)
							{
								int num = 0;
								while (true)
								{
									switch (num)
									{
									default:
									{
										CChessBuffEffect current3 = enumerator3.Current;
										if (current3 == null)
										{
											cChessBuffEffect = current3;
											num = 2;
										}
										else
										{
											cChessBuffEffect = current3;
											num = 3;
										}
										continue;
									}
									case 3:
										((cfg.Board.CChessBuffEffect)(cChessBuffEffect)).Resolve((Dictionary<string, object>)(_tables));
										break;
									case 0:
										if (enumerator3.MoveNext())
										{
											num = 1;
											continue;
										}
										return;
									case 2:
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
								((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					}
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
				List<CChessTag>.Enumerator enumerator = ((cfg.Board.CChess)(this)).Tags.GetEnumerator();
				try
				{
					CChessTag cChessTag = default;
					while (true)
					{
						IL_0065:
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 2:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								goto end_IL_0033;
							case 3:
								break;
							default:
							{
								CChessTag current = enumerator.Current;
								if (current == null)
								{
									cChessTag = current;
									num = 3;
								}
								else
								{
									cChessTag = current;
									num = 0;
								}
								continue;
							}
							case 0:
								((cfg.Board.CChessTag)(cChessTag)).TranslateText((Func<string, string, string>)(translator));
								break;
							}
							goto IL_0065;
							continue;
							end_IL_0033:
							break;
						}
						break;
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
				switch (0)
				{
				default:
				{
					List<CChessLevel>.Enumerator enumerator2 = ((cfg.Board.CChess)(this)).LevelList.GetEnumerator();
					try
					{
						CChessLevel cChessLevel = default;
						while (true)
						{
							IL_011d:
							int num = 3;
							while (true)
							{
								switch (num)
								{
								default:
								{
									CChessLevel current2 = enumerator2.Current;
									if (current2 == null)
									{
										cChessLevel = current2;
										num = 2;
									}
									else
									{
										cChessLevel = current2;
										num = 0;
									}
									continue;
								}
								case 2:
									break;
								case 0:
									((cfg.Board.CChessLevel)(cChessLevel)).TranslateText((Func<string, string, string>)(translator));
									break;
								case 3:
									if (!enumerator2.MoveNext())
									{
										goto end_IL_00f9;
									}
									num = 1;
									continue;
								}
								goto IL_011d;
								continue;
								end_IL_00f9:
								break;
							}
							break;
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
					switch (0)
					{
					default:
					{
						List<CChessBuffEffect>.Enumerator enumerator3 = ((cfg.Board.CChess)(this)).BuffEffectList.GetEnumerator();
						try
						{
							CChessBuffEffect cChessBuffEffect = default;
							while (true)
							{
								int num = 1;
								while (true)
								{
									switch (num)
									{
									case 0:
										break;
									case 1:
										if (!enumerator3.MoveNext())
										{
											return;
										}
										num = 2;
										continue;
									case 3:
										((cfg.Board.CChessBuffEffect)(cChessBuffEffect)).TranslateText((Func<string, string, string>)(translator));
										break;
									default:
									{
										CChessBuffEffect current3 = enumerator3.Current;
										if (current3 == null)
										{
											cChessBuffEffect = current3;
											num = 0;
										}
										else
										{
											cChessBuffEffect = current3;
											num = 3;
										}
										continue;
									}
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
								((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					}
				}
				}
			}
			}
		}

		public override string ToString()
		{
			string[] array = new string[0x663CB294 ^ 1715253903];
			array[0] = "{ Id:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.Board.CChess)(this)).Id.ToString();
			array[2] = ",Name:";
			array[3] = ((cfg.Board.CChess)(this)).Name;
			array[4] = ",StoryDesc:";
			array[5] = ((cfg.Board.CChess)(this)).StoryDesc;
			array[6] = ",Icon:";
			array[7] = ((cfg.Board.CChess)(this)).Icon;
			array[8] = ",Type:";
			array[9] = ((cfg.Board.CChess)(this)).Type.ToString();
			array[10] = ",Rarity:";
			array[11] = ((cfg.Board.CChess)(this)).Rarity.ToString();
			array[12] = ",SizeX:";
			array[13] = ((cfg.Board.CChess)(this)).SizeX.ToString();
			array[ExprUtility.Add((1343776737), (-1343776723))] = ",SizeY:";
			array[ExprUtility.Xor((2145438344), (2145438343))] = ((cfg.Board.CChess)(this)).SizeY.ToString();
			array[16] = ",Tags:";
			array[17] = StringUtil.CollectionToString((IEnumerable<cfg.Board.CChessTag>)(((cfg.Board.CChess)(this)).Tags));
			array[18] = ",KeyNumeric:";
			array[19] = ((cfg.Board.CChess)(this)).KeyNumeric.ToString();
			array[ExprUtility.Multiply((-875938825), (1760768908))] = ",BuffDesc:";
			array[21] = ((cfg.Board.CChess)(this)).BuffDesc;
			array[22] = ",LevelList:";
			array[23] = StringUtil.CollectionToString((IEnumerable<cfg.Board.CChessLevel>)(((cfg.Board.CChess)(this)).LevelList));
			array[24] = ",BuffEffectList:";
			array[25] = StringUtil.CollectionToString((IEnumerable<cfg.Board.CChessBuffEffect>)(((cfg.Board.CChess)(this)).BuffEffectList));
			array[ExprUtility.Add((2138361805), (-2138361779))] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((cfg.Board.CChess)(this)).Name.ToString();
		}
	}
}
