namespace cfg.Board
{
	[Serializable]
	[Name("", 0)]
	public sealed class CMercenary : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private int __id;

		[fsSerializeAs("name")]
		[LubanName("name")]
		private string __name;

		[fsSerializeAs("Level")]
		[LubanName("Level")]
		private int __Level;

		[fsSerializeAs("vTypeID")]
		[LubanName("vTypeID")]
		private int __vTypeID;

		[fsSerializeAs("StyleID")]
		[LubanName("StyleID")]
		private int __StyleID;

		[fsSerializeAs("CharacterSkill")]
		[LubanName("CharacterSkill")]
		private List<int> __CharacterSkill;

		[fsSerializeAs("OtherPSkill")]
		[LubanName("OtherPSkill")]
		private List<CPSkillInfo> __OtherPSkill;

		[fsSerializeAs("logic")]
		[LubanName("logic")]
		private int __logic;

		[fsSerializeAs("willpower")]
		[LubanName("willpower")]
		private int __willpower;

		[fsSerializeAs("perception")]
		[LubanName("perception")]
		private int __perception;

		public const int __ID__ = 1819993115;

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

		public int Level
		{
			get
			{
				return __Level;
			}
			set
			{
				__Level = value;
			}
		}

		public int VTypeID
		{
			get
			{
				return __vTypeID;
			}
			set
			{
				__vTypeID = value;
			}
		}

		public int StyleID
		{
			get
			{
				return __StyleID;
			}
			set
			{
				__StyleID = value;
			}
		}

		public List<int> CharacterSkill
		{
			get
			{
				return __CharacterSkill;
			}
			set
			{
				__CharacterSkill = value;
			}
		}

		public List<CPSkillInfo> OtherPSkill
		{
			get
			{
				return __OtherPSkill;
			}
			set
			{
				__OtherPSkill = value;
			}
		}

		public int Logic
		{
			get
			{
				return __logic;
			}
			set
			{
				__logic = value;
			}
		}

		public int Willpower
		{
			get
			{
				return __willpower;
			}
			set
			{
				__willpower = value;
			}
		}

		public int Perception
		{
			get
			{
				return __perception;
			}
			set
			{
				__perception = value;
			}
		}

		public CMercenary(ByteBuf _buf)
		{
			int num = 3;
			int num4 = default;
			int num3 = default;
			int num2 = default;
			int num5 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.Board.CMercenary)(this)).CharacterSkill.Add(item);
					num4 += 1;
					goto IL_01ab;
				}
				case 4:
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Board.CMercenary)(this)).OtherPSkill = (List<cfg.Board.CPSkillInfo>)(new List<CPSkillInfo>(num3));
					num2 = 0;
					goto IL_019f;
				default:
					base..ctor();
					((cfg.Board.CMercenary)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Board.CMercenary)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.Board.CMercenary)(this)).Level = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Board.CMercenary)(this)).VTypeID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Board.CMercenary)(this)).StyleID = (((ByteBuf)(_buf)).ReadInt());
					num5 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Board.CMercenary)(this)).CharacterSkill = (List<int>)(new List<int>(num5));
					num4 = 0;
					goto IL_01ab;
				case 6:
				{
					CPSkillInfo item2 = cfg.Board.CPSkillInfo.DeserializeCPSkillInfo((ByteBuf)(_buf));
					((cfg.Board.CMercenary)(this)).OtherPSkill.Add(item2);
					num2 += 1;
					goto IL_019f;
				}
				case 2:
					num = ((num4 < num5) ? 1 : 4);
					break;
				case 0:
					num = ((num2 >= num3) ? 5 : 6);
					break;
				case 5:
					{
						((cfg.Board.CMercenary)(this)).Logic = (((ByteBuf)(_buf)).ReadInt());
						((cfg.Board.CMercenary)(this)).Willpower = (((ByteBuf)(_buf)).ReadInt());
						((cfg.Board.CMercenary)(this)).Perception = (((ByteBuf)(_buf)).ReadInt());
						return;
					}
					IL_019f:
					num = 0;
					break;
					IL_01ab:
					num = 2;
					break;
				}
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 4;
			int num3 = default;
			int num5 = default;
			int num4 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num = ((num3 < num5) ? 3 : 2);
					break;
				default:
					((cfg.Board.CMercenary)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Board.CMercenary)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.Board.CMercenary)(this)).Level = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Board.CMercenary)(this)).VTypeID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Board.CMercenary)(this)).StyleID = (((ByteBuf)(_buf)).ReadInt());
					num4 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Board.CMercenary)(this)).CharacterSkill = (List<int>)(new List<int>(num4));
					num2 = 0;
					goto IL_0039;
				case 0:
					num5 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Board.CMercenary)(this)).OtherPSkill = (List<cfg.Board.CPSkillInfo>)(new List<CPSkillInfo>(num5));
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_016c;
				case 5:
					num = ((num2 >= num4) ? 0 : 1);
					break;
				case 3:
				{
					CPSkillInfo item2 = cfg.Board.CPSkillInfo.DeserializeCPSkillInfo((ByteBuf)(_buf));
					((cfg.Board.CMercenary)(this)).OtherPSkill.Add(item2);
					num3 += 1;
					goto IL_016c;
				}
				case 1:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.Board.CMercenary)(this)).CharacterSkill.Add(item);
					num2 += 1;
					goto IL_0039;
				}
				case 2:
					{
						((cfg.Board.CMercenary)(this)).Logic = (((ByteBuf)(_buf)).ReadInt());
						((cfg.Board.CMercenary)(this)).Willpower = (((ByteBuf)(_buf)).ReadInt());
						((cfg.Board.CMercenary)(this)).Perception = (((ByteBuf)(_buf)).ReadInt());
						return;
					}
					IL_0039:
					num = 5;
					break;
					IL_016c:
					num = 6;
					break;
				}
			}
		}

		public static CMercenary DeserializeCMercenary(ByteBuf _buf)
		{
			return new CMercenary(_buf);
		}

		public override int GetTypeId()
		{
			return 1819993115;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CPSkillInfo>.Enumerator enumerator = ((cfg.Board.CMercenary)(this)).OtherPSkill.GetEnumerator();
				try
				{
					CPSkillInfo cPSkillInfo = default;
					while (true)
					{
						int num = 3;
						while (true)
						{
							switch (num)
							{
							case 1:
								((cfg.Board.CPSkillInfo)(cPSkillInfo)).Resolve((Dictionary<string, object>)(_tables));
								break;
							case 3:
								if (enumerator.MoveNext())
								{
									num = 2;
									continue;
								}
								return;
							default:
							{
								CPSkillInfo current = enumerator.Current;
								if (current == null)
								{
									cPSkillInfo = current;
									num = 0;
								}
								else
								{
									cPSkillInfo = current;
									num = 1;
								}
								continue;
							}
							case 0:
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

		public void TranslateText(Func<string, string, string> translator)
		{
			switch (0)
			{
			default:
			{
				List<CPSkillInfo>.Enumerator enumerator = ((cfg.Board.CMercenary)(this)).OtherPSkill.GetEnumerator();
				try
				{
					CPSkillInfo cPSkillInfo = default;
					while (true)
					{
						int num = 3;
						while (true)
						{
							switch (num)
							{
							case 3:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 1;
								continue;
							default:
							{
								CPSkillInfo current = enumerator.Current;
								if (current == null)
								{
									cPSkillInfo = current;
									num = 2;
								}
								else
								{
									cPSkillInfo = current;
									num = 0;
								}
								continue;
							}
							case 2:
								break;
							case 0:
								((cfg.Board.CPSkillInfo)(cPSkillInfo)).TranslateText((Func<string, string, string>)(translator));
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
			string[] array = new string[21];
			array[0] = "{ Id:";
			array[1] = ((cfg.Board.CMercenary)(this)).Id.ToString();
			array[2] = ",Name:";
			array[3] = ((cfg.Board.CMercenary)(this)).Name;
			array[4] = ",Level:";
			array[5] = ((cfg.Board.CMercenary)(this)).Level.ToString();
			array[6] = ",VTypeID:";
			array[7] = ((cfg.Board.CMercenary)(this)).VTypeID.ToString();
			array[8] = ",StyleID:";
			array[9] = ((cfg.Board.CMercenary)(this)).StyleID.ToString();
			array[10] = ",CharacterSkill:";
			array[11] = StringUtil.CollectionToString((IEnumerable<int>)(((cfg.Board.CMercenary)(this)).CharacterSkill));
			array[12] = ",OtherPSkill:";
			array[13] = StringUtil.CollectionToString((IEnumerable<cfg.Board.CPSkillInfo>)(((cfg.Board.CMercenary)(this)).OtherPSkill));
			array[ExprUtility.Add((1343776737), (-1343776723))] = ",Logic:";
			array[0x7FE0CA88 ^ 2145438343] = ((cfg.Board.CMercenary)(this)).Logic.ToString();
			array[16] = ",Willpower:";
			array[17] = ((cfg.Board.CMercenary)(this)).Willpower.ToString();
			array[18] = ",Perception:";
			array[19] = ((cfg.Board.CMercenary)(this)).Perception.ToString();
			array[20] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((cfg.Board.CMercenary)(this)).Name.ToString();
		}
	}
}
