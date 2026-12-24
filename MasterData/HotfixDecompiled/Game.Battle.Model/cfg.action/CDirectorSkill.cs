namespace cfg.action
{
	[Serializable]
	[Name("", 0)]
	public sealed class CDirectorSkill : BeanBase
	{
		[fsSerializeAs("ID")]
		[LubanName("ID")]
		private int __ID;

		[fsSerializeAs("evt_tag")]
		[LubanName("evt_tag")]
		private cfg.battle_point_event.EBPTag[] __evt_tag;

		[fsSerializeAs("condition_list")]
		[LubanName("condition_list")]
		private List<cfg.script.CConditionTask> __condition_list;

		[fsSerializeAs("SkillID")]
		[LubanName("SkillID")]
		private int __SkillID;

		[fsSerializeAs("Priority")]
		[LubanName("Priority")]
		private int __Priority;

		public const int __ID__ = -1535280806;

		public int ID
		{
			get
			{
				return __ID;
			}
			set
			{
				__ID = value;
			}
		}

		public cfg.battle_point_event.EBPTag[] EvtTag
		{
			get
			{
				return __evt_tag;
			}
			set
			{
				__evt_tag = value;
			}
		}

		public List<cfg.script.CConditionTask> ConditionList
		{
			get
			{
				return __condition_list;
			}
			set
			{
				__condition_list = value;
			}
		}

		public int SkillID
		{
			get
			{
				return __SkillID;
			}
			set
			{
				__SkillID = value;
			}
		}

		public int Priority
		{
			get
			{
				return __Priority;
			}
			set
			{
				__Priority = value;
			}
		}

		public CDirectorSkill(ByteBuf _buf)
		{
			int num = 1;
			int num4 = default;
			int num2 = default;
			int num3 = default;
			int num5 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
				{
					cfg.battle_point_event.EBPTag eBPTag = (cfg.battle_point_event.EBPTag)((ByteBuf)(_buf)).ReadInt();
					((CDirectorSkill)(this)).EvtTag[num4] = eBPTag;
					num4 += 1;
					goto IL_015d;
				}
				case 0:
				{
					cfg.script.CConditionTask item = cfg.script.CConditionTask.DeserializeCConditionTask((ByteBuf)(_buf));
					((CDirectorSkill)(this)).ConditionList.Add(item);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0169;
				}
				case 6:
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CDirectorSkill)(this)).ConditionList = (List<cfg.script.CConditionTask>)(new List<cfg.script.CConditionTask>(num3));
					num2 = 0;
					goto IL_0169;
				default:
					base..ctor();
					((CDirectorSkill)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
					num5 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CDirectorSkill)(this)).EvtTag = (new cfg.battle_point_event.EBPTag[num5]);
					num4 = 0;
					goto IL_015d;
				case 2:
					num = ((num4 < num5) ? 4 : 6);
					break;
				case 3:
					num = ((num2 < num3) ? 0 : 5);
					break;
				case 5:
					{
						((CDirectorSkill)(this)).SkillID = (((ByteBuf)(_buf)).ReadInt());
						((CDirectorSkill)(this)).Priority = (((ByteBuf)(_buf)).ReadInt());
						return;
					}
					IL_0169:
					num = 3;
					break;
					IL_015d:
					num = 2;
					break;
				}
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 2;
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
					((CDirectorSkill)(this)).ConditionList = (List<cfg.script.CConditionTask>)(new List<cfg.script.CConditionTask>(num5));
					num4 = 0;
					goto IL_0038;
				case 5:
				{
					cfg.battle_point_event.EBPTag eBPTag = (cfg.battle_point_event.EBPTag)((ByteBuf)(_buf)).ReadInt();
					((CDirectorSkill)(this)).EvtTag[num3] = eBPTag;
					num3 = ExprUtility.Add((num3), (1));
					goto IL_0121;
				}
				case 1:
				{
					cfg.script.CConditionTask item = cfg.script.CConditionTask.DeserializeCConditionTask((ByteBuf)(_buf));
					((CDirectorSkill)(this)).ConditionList.Add(item);
					num4 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0038;
				}
				case 0:
					num = ((num4 < num5) ? 1 : 6);
					break;
				case 4:
					num = ((num3 >= num2) ? 3 : 5);
					break;
				default:
					((CDirectorSkill)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CDirectorSkill)(this)).EvtTag = (new cfg.battle_point_event.EBPTag[num2]);
					num3 = 0;
					goto IL_0121;
				case 6:
					{
						((CDirectorSkill)(this)).SkillID = (((ByteBuf)(_buf)).ReadInt());
						((CDirectorSkill)(this)).Priority = (((ByteBuf)(_buf)).ReadInt());
						return;
					}
					IL_0121:
					num = 4;
					break;
					IL_0038:
					num = 0;
					break;
				}
			}
		}

		public static CDirectorSkill DeserializeCDirectorSkill(ByteBuf _buf)
		{
			return new CDirectorSkill(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Xor((1259126797), (-277759657));
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<cfg.script.CConditionTask>.Enumerator enumerator = ((CDirectorSkill)(this)).ConditionList.GetEnumerator();
				try
				{
					cfg.script.CConditionTask cConditionTask = default;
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
							case 1:
								((cfg.script.CConditionTask)(cConditionTask)).Resolve((Dictionary<string, object>)(_tables));
								break;
							case 2:
								break;
							default:
							{
								cfg.script.CConditionTask current = enumerator.Current;
								if (current == null)
								{
									cConditionTask = current;
									num = 2;
								}
								else
								{
									cConditionTask = current;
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
				List<cfg.script.CConditionTask>.Enumerator enumerator = ((CDirectorSkill)(this)).ConditionList.GetEnumerator();
				try
				{
					cfg.script.CConditionTask cConditionTask = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							switch (num)
							{
							default:
							{
								cfg.script.CConditionTask current = enumerator.Current;
								if (current == null)
								{
									cConditionTask = current;
									num = 1;
								}
								else
								{
									cConditionTask = current;
									num = 0;
								}
								continue;
							}
							case 0:
								((cfg.script.CConditionTask)(cConditionTask)).TranslateText((Func<string, string, string>)(translator));
								break;
							case 2:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 3;
								continue;
							case 1:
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
			string[] array = new string[ExprUtility.Multiply((-1698596379), (-1555418321))];
			array[0] = "{ ID:";
			array[1] = ((CDirectorSkill)(this)).ID.ToString();
			array[2] = ",EvtTag:";
			array[3] = StringUtil.CollectionToString((IEnumerable<cfg.battle_point_event.EBPTag>)(((CDirectorSkill)(this)).EvtTag));
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",ConditionList:";
			array[5] = StringUtil.CollectionToString((IEnumerable<cfg.script.CConditionTask>)(((CDirectorSkill)(this)).ConditionList));
			array[6] = ",SkillID:";
			array[7] = ((CDirectorSkill)(this)).SkillID.ToString();
			array[8] = ",Priority:";
			array[9] = ((CDirectorSkill)(this)).Priority.ToString();
			array[10] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
