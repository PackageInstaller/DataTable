namespace cfg.skill
{
	[Serializable]
	public sealed class CCommonSkill : BeanBase, ICharacterExportData, IExcelExportData
	{
		[HideInInspector]
		[fsSerializeAs("id")]
		[LubanName("id")]
		private int __id;

		[fsSerializeAs("character_id")]
		[LubanName("character_id")]
		private int __character_id;

		[fsSerializeAs("name")]
		[LubanName("name")]
		private string __name;

		[fsSerializeAs("bLoadOnPreBattle")]
		[LubanName("bLoadOnPreBattle")]
		private bool __bLoadOnPreBattle;

		[ExcelInLine(";")]
		[fsSerializeAs("StateTags")]
		[LubanName("StateTags")]
		private List<cfg.battle_point_event.EStateTag> __StateTags;

		[SerializeField]
		[fsSerializeAs("subskill_list")]
		[LubanName("subskill_list")]
		private List<CSubSkill> __subskill_list;

		public const int __ID__ = -1970632864;

		public TableBase Table => ((Tables)(CfgManager.tables)).TbCommonSkill;

		public int OwnerId => ((CCommonSkill)(this)).CharacterId;

		public string ExportDataName => "技能";

		public string IndexString => "id";

		public string IndexKey => ((CCommonSkill)(this)).Id.ToString();

		public string ExportFileName => ZString.Concat((string)("Skill_"), (string)(((IExcelExportData)(this)).OwnerName));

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

		public int CharacterId
		{
			get
			{
				return __character_id;
			}
			set
			{
				__character_id = value;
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

		public bool BLoadOnPreBattle
		{
			get
			{
				return __bLoadOnPreBattle;
			}
			set
			{
				__bLoadOnPreBattle = value;
			}
		}

		public List<cfg.battle_point_event.EStateTag> StateTags
		{
			get
			{
				return __StateTags;
			}
			set
			{
				__StateTags = value;
			}
		}

		public List<CSubSkill> SubskillList
		{
			get
			{
				return __subskill_list;
			}
			set
			{
				__subskill_list = value;
			}
		}

		public CCommonSkill(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			int num4 = default;
			int num3 = default;
			int num5 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
				{
					CSubSkill item = CSubSkill.DeserializeCSubSkill((ByteBuf)(_buf));
					((CCommonSkill)(this)).SubskillList.Add(item);
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00ad;
				}
				case 1:
				{
					cfg.battle_point_event.EStateTag item2 = (cfg.battle_point_event.EStateTag)((ByteBuf)(_buf)).ReadInt();
					((CCommonSkill)(this)).StateTags.Add(item2);
					num4 += 1;
					goto IL_006e;
				}
				case 4:
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CCommonSkill)(this)).SubskillList = (List<CSubSkill>)(new List<CSubSkill>(num3));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00ad;
				default:
					base..ctor();
					((CCommonSkill)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
					((CCommonSkill)(this)).CharacterId = (((ByteBuf)(_buf)).ReadInt());
					((CCommonSkill)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
					((CCommonSkill)(this)).BLoadOnPreBattle = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					num5 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CCommonSkill)(this)).StateTags = (List<cfg.battle_point_event.EStateTag>)(new List<cfg.battle_point_event.EStateTag>(num5));
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_006e;
				case 2:
					num = ((num4 >= num5) ? 4 : 1);
					break;
				case 3:
					{
						if (num2 >= num3)
						{
							return;
						}
						num = 5;
						break;
					}
					IL_006e:
					num = 2;
					break;
					IL_00ad:
					num = 3;
					break;
				}
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 2;
			int num4 = default;
			int num5 = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (num4 >= num5)
					{
						return;
					}
					num = 5;
					continue;
				case 3:
					num5 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CCommonSkill)(this)).SubskillList = (List<CSubSkill>)(new List<CSubSkill>(num5));
					num4 = 0;
					goto IL_01a1;
				case 5:
				{
					CSubSkill item2 = CSubSkill.DeserializeCSubSkill((ByteBuf)(_buf));
					((CCommonSkill)(this)).SubskillList.Add(item2);
					num4 += 1;
					goto IL_01a1;
				}
				case 4:
				{
					cfg.battle_point_event.EStateTag item = (cfg.battle_point_event.EStateTag)((ByteBuf)(_buf)).ReadInt();
					((CCommonSkill)(this)).StateTags.Add(item);
					num3 = ExprUtility.Add((num3), (1));
					break;
				}
				case 0:
					num = ((num3 >= num2) ? 3 : 4);
					continue;
				default:
					{
						((CCommonSkill)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
						((CCommonSkill)(this)).CharacterId = (((ByteBuf)(_buf)).ReadInt());
						((CCommonSkill)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
						((CCommonSkill)(this)).BLoadOnPreBattle = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
						((CCommonSkill)(this)).StateTags = (List<cfg.battle_point_event.EStateTag>)(new List<cfg.battle_point_event.EStateTag>(num2));
						num3 = 0;
						break;
					}
					IL_01a1:
					num = 1;
					continue;
				}
				num = 0;
			}
		}

		public static CCommonSkill DeserializeCCommonSkill(ByteBuf _buf)
		{
			return new CCommonSkill(_buf);
		}

		public override int GetTypeId()
		{
			return -1970632864;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CSubSkill>.Enumerator enumerator = ((CCommonSkill)(this)).SubskillList.GetEnumerator();
				try
				{
					CSubSkill cSubSkill = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 2:
								((CSubSkill)(cSubSkill)).Resolve((Dictionary<string, object>)(_tables));
								break;
							default:
							{
								CSubSkill current = enumerator.Current;
								if (current == null)
								{
									cSubSkill = current;
									num = 1;
								}
								else
								{
									cSubSkill = current;
									num = 2;
								}
								continue;
							}
							case 1:
								break;
							case 0:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 3;
								continue;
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
				List<CSubSkill>.Enumerator enumerator = ((CCommonSkill)(this)).SubskillList.GetEnumerator();
				try
				{
					CSubSkill cSubSkill = default;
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
								num = 3;
								continue;
							case 2:
								((CSubSkill)(cSubSkill)).TranslateText((Func<string, string, string>)(translator));
								break;
							case 1:
								break;
							default:
							{
								CSubSkill current = enumerator.Current;
								if (current == null)
								{
									cSubSkill = current;
									num = 1;
								}
								else
								{
									cSubSkill = current;
									num = 2;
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
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		public override string ToString()
		{
			string[] array = new string[13];
			array[0] = "{ Id:";
			array[1] = ((CCommonSkill)(this)).Id.ToString();
			array[2] = ",CharacterId:";
			array[3] = ((CCommonSkill)(this)).CharacterId.ToString();
			array[4] = ",Name:";
			array[5] = ((CCommonSkill)(this)).Name;
			array[6] = ",BLoadOnPreBattle:";
			array[7] = ((CCommonSkill)(this)).BLoadOnPreBattle.ToString();
			array[8] = ",StateTags:";
			array[9] = StringUtil.CollectionToString((IEnumerable<cfg.battle_point_event.EStateTag>)(((CCommonSkill)(this)).StateTags));
			array[10] = ",SubskillList:";
			array[11] = StringUtil.CollectionToString((IEnumerable<CSubSkill>)(((CCommonSkill)(this)).SubskillList));
			array[12] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return StringUtil.CollectionToString((IEnumerable<CSubSkill>)(((CCommonSkill)(this)).SubskillList)).ToString();
		}
	}
}
