namespace cfg.action
{
	[Serializable]
	public sealed class CChangeDef : CChangeSkill, ICharacterExportData, IExcelExportData
	{
		[ExcelCellOrder(10)]
		[fsSerializeAs("Type")]
		[LubanName("Type")]
		private cfg.attackCombo.EChangeDefType __Type;

		[fsSerializeAs("priority")]
		[LubanName("priority")]
		private int __priority;

		[ExcelCellLength(10)]
		[ExcelCellOrder(10)]
		[fsSerializeAs("condition_list")]
		[LubanName("condition_list")]
		private List<cfg.script.CConditionTask> __condition_list;

		[ExcelInLine(";")]
		[ExcelCellOrder(11)]
		[HideInInspector]
		[fsSerializeAs("SpChapterList")]
		[LubanName("SpChapterList")]
		private int[] __SpChapterList;

		public const int __ID__ = 1590597610;

		public TableBase Table => ((Tables)(CfgManager.tables)).TbChangeDef;

		public int OwnerId => ((CChangeSkill)(this)).OwnerID;

		public string ExportDataName => "换人防御";

		public string IndexString => "ownerID+id";

		public string IndexKey => ZString.Concat((((CChangeSkill)(this)).OwnerID), (string)("_"), (((CChangeSkill)(this)).Id));

		public string ExportFileName => ZString.Concat((string)("AI_"), (string)(((IExcelExportData)(this)).OwnerName));

		public cfg.attackCombo.EChangeDefType Type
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

		public int[] SpChapterList
		{
			get
			{
				return __SpChapterList;
			}
			set
			{
				__SpChapterList = value;
			}
		}

		public CChangeDef(ByteBuf _buf)
		{
			int num = 0;
			int num3 = default;
			int num2 = default;
			int num5 = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((num3 < num2) ? 4 : 2);
					break;
				case 5:
				{
					int num6 = ((ByteBuf)(_buf)).ReadInt();
					((CChangeDef)(this)).SpChapterList[num5] = num6;
					num5 = ExprUtility.Add((num5), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_008d;
				}
				case 4:
				{
					cfg.script.CConditionTask item = cfg.script.CConditionTask.DeserializeCConditionTask((ByteBuf)(_buf));
					((CChangeDef)(this)).ConditionList.Add(item);
					num3 += 1;
					goto IL_0081;
				}
				case 3:
					if (num5 < num4)
					{
						num = 5;
						break;
					}
					return;
				case 2:
					num4 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CChangeDef)(this)).SpChapterList = (new int[num4]);
					num5 = 0;
					goto IL_008d;
				default:
					{
						base..ctor(_buf);
						((CChangeDef)(this)).Type = (cfg.attackCombo.EChangeDefType)(((ByteBuf)(_buf)).ReadInt());
						((CChangeDef)(this)).Priority = (((ByteBuf)(_buf)).ReadInt());
						num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
						((CChangeDef)(this)).ConditionList = (List<cfg.script.CConditionTask>)(new List<cfg.script.CConditionTask>(num2));
						num3 = 0;
						goto IL_0081;
					}
					IL_0081:
					num = 1;
					break;
					IL_008d:
					num = 3;
					break;
				}
			}
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			int num = 5;
			int num2 = default;
			int num5 = default;
			int num4 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					int num6 = ((ByteBuf)(_buf)).ReadInt();
					((CChangeDef)(this)).SpChapterList[num2] = num6;
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00df;
				}
				default:
					((CChangeDef)(this)).Type = (cfg.attackCombo.EChangeDefType)(((ByteBuf)(_buf)).ReadInt());
					((CChangeDef)(this)).Priority = (((ByteBuf)(_buf)).ReadInt());
					num5 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CChangeDef)(this)).ConditionList = (List<cfg.script.CConditionTask>)(new List<cfg.script.CConditionTask>(num5));
					num4 = 0;
					goto IL_0175;
				case 3:
				{
					cfg.script.CConditionTask item = cfg.script.CConditionTask.DeserializeCConditionTask((ByteBuf)(_buf));
					((CChangeDef)(this)).ConditionList.Add(item);
					num4 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0175;
				}
				case 4:
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CChangeDef)(this)).SpChapterList = (new int[num3]);
					num2 = 0;
					goto IL_00df;
				case 2:
					num = ((num4 < num5) ? 3 : 4);
					break;
				case 0:
					{
						if (num2 < num3)
						{
							num = 1;
							break;
						}
						return;
					}
					IL_0175:
					num = 2;
					break;
					IL_00df:
					num = 0;
					break;
				}
			}
		}

		public static CChangeDef DeserializeCChangeDef(ByteBuf _buf)
		{
			return new CChangeDef(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Xor((-2130192579), (-540458793));
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				((CChangeSkill)(this)).Resolve((Dictionary<string, object>)(_tables));
				List<cfg.script.CConditionTask>.Enumerator enumerator = ((CChangeDef)(this)).ConditionList.GetEnumerator();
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
								((cfg.script.CConditionTask)(cConditionTask)).Resolve((Dictionary<string, object>)(_tables));
								break;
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
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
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
				((CChangeSkill)(this)).TranslateText((Func<string, string, string>)(translator));
				List<cfg.script.CConditionTask>.Enumerator enumerator = ((CChangeDef)(this)).ConditionList.GetEnumerator();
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
							case 3:
								((cfg.script.CConditionTask)(cConditionTask)).TranslateText((Func<string, string, string>)(translator));
								break;
							case 2:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 0;
								continue;
							case 1:
								break;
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
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		public override string ToString()
		{
			string[] array = new string[ExprUtility.Add((-1712765078), (1712765111))];
			array[0] = "{ OwnerID:";
			array[1] = ((CChangeSkill)(this)).OwnerID.ToString();
			array[2] = ",Id:";
			array[3] = ((CChangeSkill)(this)).Id.ToString();
			array[4] = ",Desc:";
			array[5] = ((CChangeSkill)(this)).Desc;
			array[6] = ",ExitType:";
			array[7] = ((CChangeSkill)(this)).ExitType.ToString();
			array[8] = ",MemberIdx:";
			array[9] = ((CChangeSkill)(this)).MemberIdx.ToString();
			array[10] = ",AppearType:";
			array[11] = ((CChangeSkill)(this)).AppearType.ToString();
			array[12] = ",AppearRot:";
			array[13] = ((CChangeSkill)(this)).AppearRot.ToString();
			array[14] = ",AppearDis:";
			array[0x7FE0CA88 ^ 2145438343] = ((CChangeSkill)(this)).AppearDis.ToString();
			array[16] = ",BNewImmediately:";
			array[17] = ((CChangeSkill)(this)).BNewImmediately.ToString();
			array[18] = ",BOldAction:";
			array[ExprUtility.Add((-603827156), (603827175))] = ((CChangeSkill)(this)).BOldAction.ToString();
			array[ExprUtility.Multiply((-875938825), (1760768908))] = ",CurCharacterTags:";
			array[ExprUtility.Add((-225272162), (225272183))] = StringUtil.CollectionToString((IEnumerable<cfg.character.ECharacterTag>)(((CChangeSkill)(this)).CurCharacterTags));
			array[22] = ",BRefCamera:";
			array[23] = ((CChangeSkill)(this)).BRefCamera.ToString();
			array[24] = ",Type:";
			array[ExprUtility.Xor((1470916642), (1470916667))] = ((CChangeDef)(this)).Type.ToString();
			array[26] = ",Priority:";
			array[0x663CB294 ^ 1715253903] = ((CChangeDef)(this)).Priority.ToString();
			array[28] = ",ConditionList:";
			array[29] = StringUtil.CollectionToString((IEnumerable<cfg.script.CConditionTask>)(((CChangeDef)(this)).ConditionList));
			array[0x23965891 ^ 597055631] = ",SpChapterList:";
			array[31] = StringUtil.CollectionToString((IEnumerable<int>)(((CChangeDef)(this)).SpChapterList));
			array[32] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ((CChangeSkill)(this)).Desc.ToString();
		}
	}
}
