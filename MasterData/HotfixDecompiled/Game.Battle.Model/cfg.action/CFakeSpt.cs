namespace cfg.action
{
	[Serializable]
	[Name("", 0)]
	public sealed class CFakeSpt : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private int __id;

		[fsSerializeAs("desc")]
		[LubanName("desc")]
		private string __desc;

		[fsSerializeAs("dungeonId")]
		[LubanName("dungeonId")]
		private int[] __dungeonId;

		[fsSerializeAs("priority")]
		[LubanName("priority")]
		private int __priority;

		[fsSerializeAs("bCanRepeat")]
		[LubanName("bCanRepeat")]
		private bool __bCanRepeat;

		[fsSerializeAs("selfTeam")]
		[LubanName("selfTeam")]
		private int[] __selfTeam;

		[fsSerializeAs("enemyTeam")]
		[LubanName("enemyTeam")]
		private int[] __enemyTeam;

		[fsSerializeAs("fileName")]
		[LubanName("fileName")]
		private string __fileName;

		[fsSerializeAs("condition_list")]
		[LubanName("condition_list")]
		private List<cfg.script.CConditionTask> __condition_list;

		public const int __ID__ = 497293591;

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

		public string Desc
		{
			get
			{
				return __desc;
			}
			set
			{
				__desc = value;
			}
		}

		public int[] DungeonId
		{
			get
			{
				return __dungeonId;
			}
			set
			{
				__dungeonId = value;
			}
		}

		public int Priority
		{
			get
			{
				return __priority;
			}
			set
			{
				__priority = value;
			}
		}

		public bool BCanRepeat
		{
			get
			{
				return __bCanRepeat;
			}
			set
			{
				__bCanRepeat = value;
			}
		}

		public int[] SelfTeam
		{
			get
			{
				return __selfTeam;
			}
			set
			{
				__selfTeam = value;
			}
		}

		public int[] EnemyTeam
		{
			get
			{
				return __enemyTeam;
			}
			set
			{
				__enemyTeam = value;
			}
		}

		public string FileName
		{
			get
			{
				return __fileName;
			}
			set
			{
				__fileName = value;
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

		public CFakeSpt(ByteBuf _buf)
		{
			int num = 7;
			int num7 = default;
			int num10 = default;
			int num9 = default;
			int num5 = default;
			int num2 = default;
			int num11 = default;
			int num6 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (num7 >= num10)
					{
						return;
					}
					num = 9;
					break;
				case 10:
				{
					int num8 = ((ByteBuf)(_buf)).ReadInt();
					((CFakeSpt)(this)).EnemyTeam[num9] = num8;
					num9 += 1;
					goto IL_0177;
				}
				case 0:
				{
					int num4 = ((ByteBuf)(_buf)).ReadInt();
					((CFakeSpt)(this)).SelfTeam[num5] = num4;
					num5 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_021c;
				}
				case 11:
				{
					int num12 = ((ByteBuf)(_buf)).ReadInt();
					((CFakeSpt)(this)).DungeonId[num2] = num12;
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0210;
				}
				case 8:
					num11 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CFakeSpt)(this)).EnemyTeam = (new int[num11]);
					num9 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0177;
				case 4:
					num = ((num9 < num11) ? 10 : 1);
					break;
				case 1:
					((CFakeSpt)(this)).FileName = (string)(((ByteBuf)(_buf)).ReadString());
					num10 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CFakeSpt)(this)).ConditionList = (List<cfg.script.CConditionTask>)(new List<cfg.script.CConditionTask>(num10));
					num7 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00be;
				case 2:
					num = ((num5 < num6) ? 0 : 8);
					break;
				case 9:
				{
					cfg.script.CConditionTask item = cfg.script.CConditionTask.DeserializeCConditionTask((ByteBuf)(_buf));
					((CFakeSpt)(this)).ConditionList.Add(item);
					num7 = ExprUtility.Add((num7), (1));
					goto IL_00be;
				}
				default:
					base..ctor();
					((CFakeSpt)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
					((CFakeSpt)(this)).Desc = (string)(((ByteBuf)(_buf)).ReadString());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CFakeSpt)(this)).DungeonId = (new int[num3]);
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0210;
				case 3:
					((CFakeSpt)(this)).Priority = (((ByteBuf)(_buf)).ReadInt());
					((CFakeSpt)(this)).BCanRepeat = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					num6 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CFakeSpt)(this)).SelfTeam = (new int[num6]);
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_021c;
				case 5:
					{
						num = ((num2 < num3) ? 11 : 3);
						break;
					}
					IL_0210:
					num = 5;
					break;
					IL_021c:
					num = 2;
					break;
					IL_00be:
					num = 6;
					break;
					IL_0177:
					num = 4;
					break;
				}
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 7;
			int num7 = default;
			int num3 = default;
			int num2 = default;
			int num5 = default;
			int num10 = default;
			int num11 = default;
			int num6 = default;
			int num8 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					int num12 = ((ByteBuf)(_buf)).ReadInt();
					((CFakeSpt)(this)).EnemyTeam[num7] = num12;
					num7 = ExprUtility.Add((num7), (1));
					goto IL_00f4;
				}
				default:
					((CFakeSpt)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
					((CFakeSpt)(this)).Desc = (string)(((ByteBuf)(_buf)).ReadString());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CFakeSpt)(this)).DungeonId = (new int[num3]);
					num2 = 0;
					goto IL_014e;
				case 2:
				{
					int num9 = ((ByteBuf)(_buf)).ReadInt();
					((CFakeSpt)(this)).DungeonId[num2] = num9;
					num2 += 1;
					goto IL_014e;
				}
				case 10:
				{
					int num4 = ((ByteBuf)(_buf)).ReadInt();
					((CFakeSpt)(this)).SelfTeam[num5] = num4;
					num5 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_028f;
				}
				case 6:
				{
					cfg.script.CConditionTask item = cfg.script.CConditionTask.DeserializeCConditionTask((ByteBuf)(_buf));
					((CFakeSpt)(this)).ConditionList.Add(item);
					num10 = ExprUtility.Add((num10), (1));
					goto IL_01cf;
				}
				case 11:
					((CFakeSpt)(this)).FileName = (string)(((ByteBuf)(_buf)).ReadString());
					num11 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CFakeSpt)(this)).ConditionList = (List<cfg.script.CConditionTask>)(new List<cfg.script.CConditionTask>(num11));
					num10 = 0;
					goto IL_01cf;
				case 9:
					num = ((num5 < num6) ? 10 : 5);
					break;
				case 5:
					num8 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CFakeSpt)(this)).EnemyTeam = (new int[num8]);
					num7 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00f4;
				case 3:
					if (num10 < num11)
					{
						num = 6;
						break;
					}
					return;
				case 4:
					num = ((num7 < num8) ? 1 : 11);
					break;
				case 8:
					((CFakeSpt)(this)).Priority = (((ByteBuf)(_buf)).ReadInt());
					((CFakeSpt)(this)).BCanRepeat = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					num6 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CFakeSpt)(this)).SelfTeam = (new int[num6]);
					num5 = 0;
					goto IL_028f;
				case 0:
					{
						num = ((num2 >= num3) ? 8 : 2);
						break;
					}
					IL_028f:
					num = 9;
					break;
					IL_014e:
					num = 0;
					break;
					IL_00f4:
					num = 4;
					break;
					IL_01cf:
					num = 3;
					break;
				}
			}
		}

		public static CFakeSpt DeserializeCFakeSpt(ByteBuf _buf)
		{
			return new CFakeSpt(_buf);
		}

		public override int GetTypeId()
		{
			return 497293591;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<cfg.script.CConditionTask>.Enumerator enumerator = ((CFakeSpt)(this)).ConditionList.GetEnumerator();
				try
				{
					cfg.script.CConditionTask cConditionTask = default;
					while (true)
					{
						int num = 3;
						while (true)
						{
							switch (num)
							{
							case 3:
								if (enumerator.MoveNext())
								{
									num = 2;
									continue;
								}
								return;
							case 0:
								break;
							default:
							{
								cfg.script.CConditionTask current = enumerator.Current;
								if (current == null)
								{
									cConditionTask = current;
									num = 0;
								}
								else
								{
									cConditionTask = current;
									num = 1;
								}
								continue;
							}
							case 1:
								((cfg.script.CConditionTask)(cConditionTask)).Resolve((Dictionary<string, object>)(_tables));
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
				List<cfg.script.CConditionTask>.Enumerator enumerator = ((CFakeSpt)(this)).ConditionList.GetEnumerator();
				try
				{
					cfg.script.CConditionTask cConditionTask = default;
					while (true)
					{
						int num = 3;
						while (true)
						{
							switch (num)
							{
							case 0:
								break;
							default:
							{
								cfg.script.CConditionTask current = enumerator.Current;
								if (current == null)
								{
									cConditionTask = current;
									num = 0;
								}
								else
								{
									cConditionTask = current;
									num = 1;
								}
								continue;
							}
							case 3:
								if (enumerator.MoveNext())
								{
									num = 2;
									continue;
								}
								return;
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
			string[] array = new string[19];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ Id:";
			array[1] = ((CFakeSpt)(this)).Id.ToString();
			array[2] = ",Desc:";
			array[3] = ((CFakeSpt)(this)).Desc;
			array[4] = ",DungeonId:";
			array[5] = StringUtil.CollectionToString((IEnumerable<int>)(((CFakeSpt)(this)).DungeonId));
			array[6] = ",Priority:";
			array[7] = ((CFakeSpt)(this)).Priority.ToString();
			array[8] = ",BCanRepeat:";
			array[9] = ((CFakeSpt)(this)).BCanRepeat.ToString();
			array[10] = ",SelfTeam:";
			array[11] = StringUtil.CollectionToString((IEnumerable<int>)(((CFakeSpt)(this)).SelfTeam));
			array[ExprUtility.Xor((-2121671537), (-2121671549))] = ",EnemyTeam:";
			array[13] = StringUtil.CollectionToString((IEnumerable<int>)(((CFakeSpt)(this)).EnemyTeam));
			array[14] = ",FileName:";
			array[0x7FE0CA88 ^ 2145438343] = ((CFakeSpt)(this)).FileName;
			array[16] = ",ConditionList:";
			array[17] = StringUtil.CollectionToString((IEnumerable<cfg.script.CConditionTask>)(((CFakeSpt)(this)).ConditionList));
			array[18] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((CFakeSpt)(this)).Desc.ToString();
		}
	}
}
