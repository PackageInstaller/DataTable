namespace cfg.PresetTeam
{
	[Serializable]
	public sealed class CSelectTacticConf : BeanBase
	{
		[fsSerializeAs("round")]
		[LubanName("round")]
		private int __round;

		[fsSerializeAs("tacticID")]
		[LubanName("tacticID")]
		private int __tacticID;

		[fsSerializeAs("condition_list")]
		[LubanName("condition_list")]
		private List<cfg.script.CConditionTask> __condition_list;

		public const int __ID__ = 1834452361;

		public int Round
		{
			get
			{
				return __round;
			}
			set
			{
				__round = value;
			}
		}

		public int TacticID
		{
			get
			{
				return __tacticID;
			}
			set
			{
				__tacticID = value;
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

		public CSelectTacticConf(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1581_default;
			__obf_state_1581_default:
				base..ctor();
				((cfg.PresetTeam.CSelectTacticConf)(this)).Round = (((ByteBuf)(_buf)).ReadInt());
				((cfg.PresetTeam.CSelectTacticConf)(this)).TacticID = (((ByteBuf)(_buf)).ReadInt());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((cfg.PresetTeam.CSelectTacticConf)(this)).ConditionList = (List<cfg.script.CConditionTask>)(new List<cfg.script.CConditionTask>(num3));
				num2 = 0;
				goto IL_001a;
			__obf_state_1581_2:
				if (num2 >= num3)
				{
					return;
				}
				goto __obf_state_1581_0;
			__obf_state_1581_0:
				{
					cfg.script.CConditionTask item = cfg.script.CConditionTask.DeserializeCConditionTask((ByteBuf)(_buf));
					((cfg.PresetTeam.CSelectTacticConf)(this)).ConditionList.Add(item);
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_001a;
				}
			IL_001a:
				goto __obf_state_1581_2;


		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1582_default;
			__obf_state_1582_default:
				((cfg.PresetTeam.CSelectTacticConf)(this)).Round = (((ByteBuf)(_buf)).ReadInt());
				((cfg.PresetTeam.CSelectTacticConf)(this)).TacticID = (((ByteBuf)(_buf)).ReadInt());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((cfg.PresetTeam.CSelectTacticConf)(this)).ConditionList = (List<cfg.script.CConditionTask>)(new List<cfg.script.CConditionTask>(num3));
				num2 = 0;
				goto IL_008c;
			__obf_state_1582_2:
				if (num2 < num3)
				{
					goto __obf_state_1582_0;
				}
				return;
			__obf_state_1582_0:
				{
					cfg.script.CConditionTask item = cfg.script.CConditionTask.DeserializeCConditionTask((ByteBuf)(_buf));
					((cfg.PresetTeam.CSelectTacticConf)(this)).ConditionList.Add(item);
					num2 += 1;
					goto IL_008c;
				}
			IL_008c:
				goto __obf_state_1582_2;


		}

		public static CSelectTacticConf DeserializeCSelectTacticConf(ByteBuf _buf)
		{
			return new CSelectTacticConf(_buf);
		}

		public override int GetTypeId()
		{
			return 1834452361;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<cfg.script.CConditionTask>.Enumerator enumerator = ((cfg.PresetTeam.CSelectTacticConf)(this)).ConditionList.GetEnumerator();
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
							case 3:
								break;
							case 0:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 2;
								continue;
							case 1:
								((cfg.script.CConditionTask)(cConditionTask)).Resolve((Dictionary<string, object>)(_tables));
								break;
							default:
							{
								cfg.script.CConditionTask current = enumerator.Current;
								if (current == null)
								{
									cConditionTask = current;
									num = 3;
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
				List<cfg.script.CConditionTask>.Enumerator enumerator = ((cfg.PresetTeam.CSelectTacticConf)(this)).ConditionList.GetEnumerator();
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
							case 3:
								break;
							case 0:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 2;
								continue;
							default:
							{
								cfg.script.CConditionTask current = enumerator.Current;
								if (current == null)
								{
									cConditionTask = current;
									num = 3;
								}
								else
								{
									cConditionTask = current;
									num = 1;
								}
								continue;
							}
							case 1:
								((cfg.script.CConditionTask)(cConditionTask)).TranslateText((Func<string, string, string>)(translator));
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
			string[] array = new string[7];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ Round:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.PresetTeam.CSelectTacticConf)(this)).Round.ToString();
			array[2] = ",TacticID:";
			array[3] = ((cfg.PresetTeam.CSelectTacticConf)(this)).TacticID.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",ConditionList:";
			array[5] = StringUtil.CollectionToString((IEnumerable<cfg.script.CConditionTask>)(((cfg.PresetTeam.CSelectTacticConf)(this)).ConditionList));
			array[6] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
