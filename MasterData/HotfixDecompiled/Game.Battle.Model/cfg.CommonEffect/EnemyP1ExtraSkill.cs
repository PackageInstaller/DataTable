namespace cfg.CommonEffect
{
	[Serializable]
	[Name("敌方芯盒一号位加skill", 0)]
	public sealed class EnemyP1ExtraSkill : CultivationEffectBase
	{
		[fsSerializeAs("NumericList")]
		[LubanName("NumericList")]
		private List<ChessNumericPair> __NumericList;

		[fsSerializeAs("PSkillList")]
		[LubanName("PSkillList")]
		private List<ChessPSkillPair> __PSkillList;

		public const int __ID__ = 1435244120;

		public List<ChessNumericPair> NumericList
		{
			get
			{
				return __NumericList;
			}
			set
			{
				__NumericList = value;
			}
		}

		public List<ChessPSkillPair> PSkillList
		{
			get
			{
				return __PSkillList;
			}
			set
			{
				__PSkillList = value;
			}
		}

		public EnemyP1ExtraSkill(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			int num3 = default;
			int num4 = default;
			int num5 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
				{
					ChessNumericPair item = cfg.CommonEffect.ChessNumericPair.DeserializeChessNumericPair((ByteBuf)(_buf));
					((cfg.CommonEffect.EnemyP1ExtraSkill)(this)).NumericList.Add(item);
					num2 = ExprUtility.Add((num2), (1));
					break;
				}
				default:
					base..ctor(_buf);
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.CommonEffect.EnemyP1ExtraSkill)(this)).NumericList = (List<cfg.CommonEffect.ChessNumericPair>)(new List<ChessNumericPair>(num3));
					num2 = 0;
					break;
				case 5:
				{
					ChessPSkillPair item2 = cfg.CommonEffect.ChessPSkillPair.DeserializeChessPSkillPair((ByteBuf)(_buf));
					((cfg.CommonEffect.EnemyP1ExtraSkill)(this)).PSkillList.Add(item2);
					num4 = ExprUtility.Add((num4), (1));
					goto IL_0149;
				}
				case 3:
					num5 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.CommonEffect.EnemyP1ExtraSkill)(this)).PSkillList = (List<cfg.CommonEffect.ChessPSkillPair>)(new List<ChessPSkillPair>(num5));
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0149;
				case 1:
					if (num4 < num5)
					{
						num = 5;
						continue;
					}
					return;
				case 0:
					{
						num = ((num2 >= num3) ? 3 : 4);
						continue;
					}
					IL_0149:
					num = 1;
					continue;
				}
				num = 0;
			}
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			int num = 5;
			int num5 = default;
			int num4 = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num5 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.CommonEffect.EnemyP1ExtraSkill)(this)).PSkillList = (List<cfg.CommonEffect.ChessPSkillPair>)(new List<ChessPSkillPair>(num5));
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00f8;
				case 2:
				{
					ChessPSkillPair item = cfg.CommonEffect.ChessPSkillPair.DeserializeChessPSkillPair((ByteBuf)(_buf));
					((cfg.CommonEffect.EnemyP1ExtraSkill)(this)).PSkillList.Add(item);
					num4 += 1;
					goto IL_00f8;
				}
				case 4:
				{
					ChessNumericPair item2 = cfg.CommonEffect.ChessNumericPair.DeserializeChessNumericPair((ByteBuf)(_buf));
					((cfg.CommonEffect.EnemyP1ExtraSkill)(this)).NumericList.Add(item2);
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				}
				case 1:
					num = ((num3 >= num2) ? 3 : 4);
					continue;
				case 0:
					if (num4 < num5)
					{
						num = 2;
						continue;
					}
					return;
				default:
					{
						num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
						((cfg.CommonEffect.EnemyP1ExtraSkill)(this)).NumericList = (List<cfg.CommonEffect.ChessNumericPair>)(new List<ChessNumericPair>(num2));
						num3 = 0;
						break;
					}
					IL_00f8:
					num = 0;
					continue;
				}
				num = 1;
			}
		}

		public static EnemyP1ExtraSkill DeserializeEnemyP1ExtraSkill(ByteBuf _buf)
		{
			return new EnemyP1ExtraSkill(_buf);
		}

		public override int GetTypeId()
		{
			return 1435244120;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				((cfg.CommonEffect.CultivationEffectBase)(this)).Resolve((Dictionary<string, object>)(_tables));
				List<ChessNumericPair>.Enumerator enumerator = ((cfg.CommonEffect.EnemyP1ExtraSkill)(this)).NumericList.GetEnumerator();
				try
				{
					ChessNumericPair chessNumericPair = default;
					while (true)
					{
						IL_008a:
						int num = 0;
						while (true)
						{
							switch (num)
							{
							default:
							{
								ChessNumericPair current = enumerator.Current;
								if (current == null)
								{
									chessNumericPair = current;
									num = 2;
								}
								else
								{
									chessNumericPair = current;
									num = 1;
								}
								continue;
							}
							case 0:
								if (!enumerator.MoveNext())
								{
									goto end_IL_003f;
								}
								num = 3;
								continue;
							case 1:
								((cfg.CommonEffect.ChessNumericPair)(chessNumericPair)).Resolve((Dictionary<string, object>)(_tables));
								break;
							case 2:
								break;
							}
							goto IL_008a;
							continue;
							end_IL_003f:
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
					List<ChessPSkillPair>.Enumerator enumerator2 = ((cfg.CommonEffect.EnemyP1ExtraSkill)(this)).PSkillList.GetEnumerator();
					try
					{
						ChessPSkillPair chessPSkillPair = default;
						while (true)
						{
							int num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (enumerator2.MoveNext())
									{
										num = 3;
										continue;
									}
									return;
								case 1:
									((cfg.CommonEffect.ChessPSkillPair)(chessPSkillPair)).Resolve((Dictionary<string, object>)(_tables));
									break;
								case 2:
									break;
								default:
								{
									ChessPSkillPair current2 = enumerator2.Current;
									if (current2 == null)
									{
										chessPSkillPair = current2;
										num = 2;
									}
									else
									{
										chessPSkillPair = current2;
										num = 1;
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
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
			}
			}
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			switch (0)
			{
			default:
			{
				((cfg.CommonEffect.CultivationEffectBase)(this)).TranslateText((Func<string, string, string>)(translator));
				List<ChessNumericPair>.Enumerator enumerator = ((cfg.CommonEffect.EnemyP1ExtraSkill)(this)).NumericList.GetEnumerator();
				try
				{
					ChessNumericPair chessNumericPair = default;
					while (true)
					{
						IL_007b:
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 2:
								((cfg.CommonEffect.ChessNumericPair)(chessNumericPair)).TranslateText((Func<string, string, string>)(translator));
								break;
							default:
							{
								ChessNumericPair current = enumerator.Current;
								if (current == null)
								{
									chessNumericPair = current;
									num = 1;
								}
								else
								{
									chessNumericPair = current;
									num = 2;
								}
								continue;
							}
							case 1:
								break;
							case 0:
								if (enumerator.MoveNext())
								{
									num = 3;
									continue;
								}
								goto end_IL_003f;
							}
							goto IL_007b;
							continue;
							end_IL_003f:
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
					List<ChessPSkillPair>.Enumerator enumerator2 = ((cfg.CommonEffect.EnemyP1ExtraSkill)(this)).PSkillList.GetEnumerator();
					try
					{
						ChessPSkillPair chessPSkillPair = default;
						while (true)
						{
							int num = 0;
							while (true)
							{
								switch (num)
								{
								case 1:
									((cfg.CommonEffect.ChessPSkillPair)(chessPSkillPair)).TranslateText((Func<string, string, string>)(translator));
									break;
								case 0:
									if (enumerator2.MoveNext())
									{
										num = 3;
										continue;
									}
									return;
								default:
								{
									ChessPSkillPair current2 = enumerator2.Current;
									if (current2 == null)
									{
										chessPSkillPair = current2;
										num = 2;
									}
									else
									{
										chessPSkillPair = current2;
										num = 1;
									}
									continue;
								}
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
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
			}
			}
		}

		public override string ToString()
		{
			string[] array = new string[5];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ NumericList:";
			array[1] = StringUtil.CollectionToString((IEnumerable<cfg.CommonEffect.ChessNumericPair>)(((cfg.CommonEffect.EnemyP1ExtraSkill)(this)).NumericList));
			array[2] = ",PSkillList:";
			array[3] = StringUtil.CollectionToString((IEnumerable<cfg.CommonEffect.ChessPSkillPair>)(((cfg.CommonEffect.EnemyP1ExtraSkill)(this)).PSkillList));
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
