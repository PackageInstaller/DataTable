namespace cfg.Board
{
	[Serializable]
	public sealed class CBondConf : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private int __id;

		[fsSerializeAs("name")]
		[LubanName("name")]
		private string __name;

		[fsSerializeAs("icon")]
		[LubanName("icon")]
		private string __icon;

		[fsSerializeAs("BG")]
		[LubanName("BG")]
		private string __BG;

		[fsSerializeAs("Quality")]
		[LubanName("Quality")]
		private int __Quality;

		[fsSerializeAs("bGlobal")]
		[LubanName("bGlobal")]
		private bool __bGlobal;

		[fsSerializeAs("Condition")]
		[LubanName("Condition")]
		private List<CChessTagNum> __Condition;

		[fsSerializeAs("pSkillID")]
		[LubanName("pSkillID")]
		private int __pSkillID;

		[fsSerializeAs("pSkillLevel")]
		[LubanName("pSkillLevel")]
		private int __pSkillLevel;

		public const int __ID__ = 1009109186;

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

		public string BG
		{
			get
			{
				return __BG;
			}
			set
			{
				__BG = value;
			}
		}

		public int Quality
		{
			get
			{
				return __Quality;
			}
			set
			{
				__Quality = value;
			}
		}

		public bool BGlobal
		{
			get
			{
				return __bGlobal;
			}
			set
			{
				__bGlobal = value;
			}
		}

		public List<CChessTagNum> Condition
		{
			get
			{
				return __Condition;
			}
			set
			{
				__Condition = value;
			}
		}

		public int PSkillID
		{
			get
			{
				return __pSkillID;
			}
			set
			{
				__pSkillID = value;
			}
		}

		public int PSkillLevel
		{
			get
			{
				return __pSkillLevel;
			}
			set
			{
				__pSkillLevel = value;
			}
		}

		public CBondConf(ByteBuf _buf)
		{
			int num = 1;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((num2 >= num3) ? 3 : 2);
					break;
				default:
					base..ctor();
					((cfg.Board.CBondConf)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Board.CBondConf)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.Board.CBondConf)(this)).Icon = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.Board.CBondConf)(this)).BG = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.Board.CBondConf)(this)).Quality = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Board.CBondConf)(this)).BGlobal = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Board.CBondConf)(this)).Condition = (List<cfg.Board.CChessTagNum>)(new List<CChessTagNum>(num3));
					num2 = 0;
					goto IL_010a;
				case 2:
				{
					CChessTagNum item = cfg.Board.CChessTagNum.DeserializeCChessTagNum((ByteBuf)(_buf));
					((cfg.Board.CBondConf)(this)).Condition.Add(item);
					num2 += 1;
					goto IL_010a;
				}
				case 3:
					{
						((cfg.Board.CBondConf)(this)).PSkillID = (((ByteBuf)(_buf)).ReadInt());
						((cfg.Board.CBondConf)(this)).PSkillLevel = (((ByteBuf)(_buf)).ReadInt());
						return;
					}
					IL_010a:
					num = 0;
					break;
				}
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 1;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((num2 < num3) ? 0 : 3);
					break;
				default:
					((cfg.Board.CBondConf)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Board.CBondConf)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.Board.CBondConf)(this)).Icon = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.Board.CBondConf)(this)).BG = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.Board.CBondConf)(this)).Quality = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Board.CBondConf)(this)).BGlobal = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Board.CBondConf)(this)).Condition = (List<cfg.Board.CChessTagNum>)(new List<CChessTagNum>(num3));
					num2 = 0;
					goto IL_002f;
				case 0:
				{
					CChessTagNum item = cfg.Board.CChessTagNum.DeserializeCChessTagNum((ByteBuf)(_buf));
					((cfg.Board.CBondConf)(this)).Condition.Add(item);
					num2 += 1;
					goto IL_002f;
				}
				case 3:
					{
						((cfg.Board.CBondConf)(this)).PSkillID = (((ByteBuf)(_buf)).ReadInt());
						((cfg.Board.CBondConf)(this)).PSkillLevel = (((ByteBuf)(_buf)).ReadInt());
						return;
					}
					IL_002f:
					num = 2;
					break;
				}
			}
		}

		public static CBondConf DeserializeCBondConf(ByteBuf _buf)
		{
			return new CBondConf(_buf);
		}

		public override int GetTypeId()
		{
			return 0x34AA34D5 ^ 143653911;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CChessTagNum>.Enumerator enumerator = ((cfg.Board.CBondConf)(this)).Condition.GetEnumerator();
				try
				{
					CChessTagNum cChessTagNum = default;
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							default:
							{
								CChessTagNum current = enumerator.Current;
								if (current == null)
								{
									cChessTagNum = current;
									num = 2;
								}
								else
								{
									cChessTagNum = current;
									num = 3;
								}
								continue;
							}
							case 3:
								((cfg.Board.CChessTagNum)(cChessTagNum)).Resolve((Dictionary<string, object>)(_tables));
								break;
							case 2:
								break;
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
				List<CChessTagNum>.Enumerator enumerator = ((cfg.Board.CBondConf)(this)).Condition.GetEnumerator();
				try
				{
					CChessTagNum cChessTagNum = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							switch (num)
							{
							default:
							{
								CChessTagNum current = enumerator.Current;
								if (current == null)
								{
									cChessTagNum = current;
									num = 1;
								}
								else
								{
									cChessTagNum = current;
									num = 3;
								}
								continue;
							}
							case 2:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 0;
								continue;
							case 1:
								break;
							case 3:
								((cfg.Board.CChessTagNum)(cChessTagNum)).TranslateText((Func<string, string, string>)(translator));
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
		}

		public override string ToString()
		{
			string[] array = new string[19];
			array[0] = "{ Id:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.Board.CBondConf)(this)).Id.ToString();
			array[2] = ",Name:";
			array[3] = ((cfg.Board.CBondConf)(this)).Name;
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",Icon:";
			array[5] = ((cfg.Board.CBondConf)(this)).Icon;
			array[6] = ",BG:";
			array[7] = ((cfg.Board.CBondConf)(this)).BG;
			array[8] = ",Quality:";
			array[9] = ((cfg.Board.CBondConf)(this)).Quality.ToString();
			array[ExprUtility.Add((-201418147), (201418157))] = ",BGlobal:";
			array[11] = ((cfg.Board.CBondConf)(this)).BGlobal.ToString();
			array[12] = ",Condition:";
			array[13] = StringUtil.CollectionToString((IEnumerable<cfg.Board.CChessTagNum>)(((cfg.Board.CBondConf)(this)).Condition));
			array[14] = ",PSkillID:";
			array[0x7FE0CA88 ^ 2145438343] = ((cfg.Board.CBondConf)(this)).PSkillID.ToString();
			array[16] = ",PSkillLevel:";
			array[17] = ((cfg.Board.CBondConf)(this)).PSkillLevel.ToString();
			array[18] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((cfg.Board.CBondConf)(this)).Name.ToString();
		}
	}
}
