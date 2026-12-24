namespace cfg.action
{
	[Serializable]
	public sealed class CPerformAction : BeanBase, ICharacterExportData, IExcelExportData
	{
		[fsSerializeAs("ownerID")]
		[LubanName("ownerID")]
		private int __ownerID;

		[fsSerializeAs("id")]
		[LubanName("id")]
		private int __id;

		[fsSerializeAs("name")]
		[LubanName("name")]
		private string __name;

		[fsSerializeAs("InputList")]
		[LubanName("InputList")]
		private string __InputList;

		[fsSerializeAs("InputType")]
		[LubanName("InputType")]
		private cfg.Perform.EInputType __InputType;

		[ExcelInLine(";")]
		[fsSerializeAs("AttackChangeList")]
		[LubanName("AttackChangeList")]
		private int[] __AttackChangeList;

		[fsSerializeAs("actionType")]
		[LubanName("actionType")]
		private cfg.Perform.EPerformAction __actionType;

		[fsSerializeAs("defPerformAction")]
		[LubanName("defPerformAction")]
		private cfg.Perform.EPerformAction __defPerformAction;

		[fsSerializeAs("bIgnoreDef")]
		[LubanName("bIgnoreDef")]
		private bool __bIgnoreDef;

		[fsSerializeAs("ComboSelectorGroup")]
		[LubanName("ComboSelectorGroup")]
		private List<CComboCondition> __ComboSelectorGroup;

		[ExcelInLine(";")]
		[fsSerializeAs("AbortPerformList")]
		[LubanName("AbortPerformList")]
		private cfg.Perform.EPerformType[] __AbortPerformList;

		[fsSerializeAs("ActionTag")]
		[LubanName("ActionTag")]
		private cfg.Perform.EActionTag[] __ActionTag;

		[HideInInspector]
		[fsSerializeAs("ResultExpression")]
		[LubanName("ResultExpression")]
		private cfg.numeric.EExpression __ResultExpression;

		[HideInInspector]
		[fsSerializeAs("bBackstage")]
		[LubanName("bBackstage")]
		private bool __bBackstage;

		[ExcelInLine(";")]
		[fsSerializeAs("DeriveList")]
		[LubanName("DeriveList")]
		private int[] __DeriveList;

		[ExcelInLine(";")]
		[fsSerializeAs("UnDeriveList")]
		[LubanName("UnDeriveList")]
		private int[] __UnDeriveList;

		[HideInInspector]
		[fsSerializeAs("bDeriveChange")]
		[LubanName("bDeriveChange")]
		private bool __bDeriveChange;

		[HideInInspector]
		[fsSerializeAs("bDeriveSupport")]
		[LubanName("bDeriveSupport")]
		private bool __bDeriveSupport;

		public const int __ID__ = 252911660;

		public TableBase Table => ((Tables)(CfgManager.tables)).TbPerformAction;

		public int OwnerId => ((CPerformAction)(this)).OwnerID;

		public string ExportDataName => "表演";

		public string IndexString => "ownerID+id";

		public string IndexKey => ZString.Concat((((CPerformAction)(this)).OwnerID), (string)("_"), (((CPerformAction)(this)).Id));

		public string ExportFileName => ZString.Concat((string)("AI_"), (string)(((IExcelExportData)(this)).OwnerName));

		public int OwnerID
		{
			get
			{
				return __ownerID;
			}
			set
			{
				__ownerID = value;
			}
		}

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

		public string InputList
		{
			get
			{
				return __InputList;
			}
			set
			{
				__InputList = value;
			}
		}

		public cfg.Perform.EInputType InputType
		{
			get
			{
				return __InputType;
			}
			set
			{
				__InputType = value;
			}
		}

		public int[] AttackChangeList
		{
			get
			{
				return __AttackChangeList;
			}
			set
			{
				__AttackChangeList = value;
			}
		}

		public cfg.Perform.EPerformAction ActionType
		{
			get
			{
				return __actionType;
			}
			set
			{
				__actionType = value;
			}
		}

		public cfg.Perform.EPerformAction DefPerformAction
		{
			get
			{
				return __defPerformAction;
			}
			set
			{
				__defPerformAction = value;
			}
		}

		public bool BIgnoreDef
		{
			get
			{
				return __bIgnoreDef;
			}
			set
			{
				__bIgnoreDef = value;
			}
		}

		public List<CComboCondition> ComboSelectorGroup
		{
			get
			{
				return __ComboSelectorGroup;
			}
			set
			{
				__ComboSelectorGroup = value;
			}
		}

		public cfg.Perform.EPerformType[] AbortPerformList
		{
			get
			{
				return __AbortPerformList;
			}
			set
			{
				__AbortPerformList = value;
			}
		}

		public cfg.Perform.EActionTag[] ActionTag
		{
			get
			{
				return __ActionTag;
			}
			set
			{
				__ActionTag = value;
			}
		}

		public cfg.numeric.EExpression ResultExpression
		{
			get
			{
				return __ResultExpression;
			}
			set
			{
				__ResultExpression = value;
			}
		}

		public bool BBackstage
		{
			get
			{
				return __bBackstage;
			}
			set
			{
				__bBackstage = value;
			}
		}

		public int[] DeriveList
		{
			get
			{
				return __DeriveList;
			}
			set
			{
				__DeriveList = value;
			}
		}

		public int[] UnDeriveList
		{
			get
			{
				return __UnDeriveList;
			}
			set
			{
				__UnDeriveList = value;
			}
		}

		public bool BDeriveChange
		{
			get
			{
				return __bDeriveChange;
			}
			set
			{
				__bDeriveChange = value;
			}
		}

		public bool BDeriveSupport
		{
			get
			{
				return __bDeriveSupport;
			}
			set
			{
				__bDeriveSupport = value;
			}
		}

		public CPerformAction(ByteBuf _buf)
		{
			int num = 18;
			int num7 = default;
			int num6 = default;
			int num2 = default;
			int num8 = default;
			int num13 = default;
			int num4 = default;
			int num5 = default;
			int num12 = default;
			int num14 = default;
			int num9 = default;
			int num10 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					num = ((num7 < num6) ? 6 : 2);
					break;
				case 7:
				{
					int num11 = ((ByteBuf)(_buf)).ReadInt();
					((CPerformAction)(this)).DeriveList[num2] = num11;
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0184;
				}
				case 8:
					num = ((num8 < num13) ? 1 : 3);
					break;
				case 10:
					num = ((num4 < num5) ? 4 : 14);
					break;
				case 0:
					num = ((num12 >= num14) ? 16 : 17);
					break;
				case 11:
				{
					int num16 = ((ByteBuf)(_buf)).ReadInt();
					((CPerformAction)(this)).AttackChangeList[num9] = num16;
					num9 += 1;
					goto IL_0527;
				}
				case 6:
				{
					int num15 = ((ByteBuf)(_buf)).ReadInt();
					((CPerformAction)(this)).UnDeriveList[num7] = num15;
					num7 = ExprUtility.Add((num7), (1));
					goto IL_00c6;
				}
				case 14:
					num14 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CPerformAction)(this)).ActionTag = (new cfg.Perform.EActionTag[num14]);
					num12 = 0;
					goto IL_00f6;
				case 4:
				{
					cfg.Perform.EPerformType ePerformType = (cfg.Perform.EPerformType)((ByteBuf)(_buf)).ReadInt();
					((CPerformAction)(this)).AbortPerformList[num4] = ePerformType;
					num4 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_02a5;
				}
				case 12:
					((CPerformAction)(this)).ActionType = (cfg.Perform.EPerformAction)(((ByteBuf)(_buf)).ReadInt());
					((CPerformAction)(this)).DefPerformAction = (cfg.Perform.EPerformAction)(((ByteBuf)(_buf)).ReadInt());
					((CPerformAction)(this)).BIgnoreDef = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					num13 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CPerformAction)(this)).ComboSelectorGroup = (List<CComboCondition>)(new List<CComboCondition>(num13));
					num8 = 0;
					goto IL_00ba;
				default:
					base..ctor();
					((CPerformAction)(this)).OwnerID = (((ByteBuf)(_buf)).ReadInt());
					((CPerformAction)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
					((CPerformAction)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
					((CPerformAction)(this)).InputList = (string)(((ByteBuf)(_buf)).ReadString());
					((CPerformAction)(this)).InputType = (cfg.Perform.EInputType)(((ByteBuf)(_buf)).ReadInt());
					num10 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CPerformAction)(this)).AttackChangeList = (new int[num10]);
					num9 = 0;
					goto IL_0527;
				case 17:
				{
					cfg.Perform.EActionTag eActionTag = (cfg.Perform.EActionTag)((ByteBuf)(_buf)).ReadInt();
					((CPerformAction)(this)).ActionTag[num12] = eActionTag;
					num12 += 1;
					goto IL_00f6;
				}
				case 3:
					num5 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CPerformAction)(this)).AbortPerformList = (new cfg.Perform.EPerformType[num5]);
					num4 = 0;
					goto IL_02a5;
				case 5:
					num = ((num9 < num10) ? 11 : 12);
					break;
				case 1:
				{
					CComboCondition item = CComboCondition.DeserializeCComboCondition((ByteBuf)(_buf));
					((CPerformAction)(this)).ComboSelectorGroup.Add(item);
					num8 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00ba;
				}
				case 13:
					num6 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CPerformAction)(this)).UnDeriveList = (new int[num6]);
					num7 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00c6;
				case 16:
					((CPerformAction)(this)).ResultExpression = (cfg.numeric.EExpression)(((ByteBuf)(_buf)).ReadInt());
					((CPerformAction)(this)).BBackstage = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CPerformAction)(this)).DeriveList = (new int[num3]);
					num2 = 0;
					goto IL_0184;
				case 15:
					num = ((num2 >= num3) ? 13 : 7);
					break;
				case 2:
					{
						((CPerformAction)(this)).BDeriveChange = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						((CPerformAction)(this)).BDeriveSupport = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						return;
					}
					IL_0184:
					num = 15;
					break;
					IL_00ba:
					num = 8;
					break;
					IL_02a5:
					num = 10;
					break;
					IL_00f6:
					num = 0;
					break;
					IL_00c6:
					num = 9;
					break;
					IL_0527:
					num = 5;
					break;
				}
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 2;
			int num10 = default;
			int num13 = default;
			int num2 = default;
			int num15 = default;
			int num11 = default;
			int num7 = default;
			int num6 = default;
			int num4 = default;
			int num5 = default;
			int num9 = default;
			int num8 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 14:
					num = ((num10 >= num13) ? 1 : 4);
					break;
				case 11:
				{
					int num16 = ((ByteBuf)(_buf)).ReadInt();
					((CPerformAction)(this)).AttackChangeList[num2] = num16;
					num2 += 1;
					goto IL_01ab;
				}
				case 18:
					num15 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CPerformAction)(this)).AbortPerformList = (new cfg.Perform.EPerformType[num15]);
					num11 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_035b;
				case 5:
					num = ((num7 >= num6) ? 16 : 9);
					break;
				case 10:
					((CPerformAction)(this)).ActionType = (cfg.Perform.EPerformAction)(((ByteBuf)(_buf)).ReadInt());
					((CPerformAction)(this)).DefPerformAction = (cfg.Perform.EPerformAction)(((ByteBuf)(_buf)).ReadInt());
					((CPerformAction)(this)).BIgnoreDef = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					num4 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CPerformAction)(this)).ComboSelectorGroup = (List<CComboCondition>)(new List<CComboCondition>(num4));
					num5 = 0;
					goto IL_007f;
				case 6:
					num = ((num11 < num15) ? 12 : 8);
					break;
				case 13:
					num = ((num5 >= num4) ? 18 : 3);
					break;
				case 15:
					num = ((num9 >= num8) ? 0 : 7);
					break;
				case 3:
				{
					CComboCondition item = CComboCondition.DeserializeCComboCondition((ByteBuf)(_buf));
					((CPerformAction)(this)).ComboSelectorGroup.Add(item);
					num5 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_007f;
				}
				case 9:
				{
					int num14 = ((ByteBuf)(_buf)).ReadInt();
					((CPerformAction)(this)).UnDeriveList[num7] = num14;
					num7 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_052f;
				}
				case 8:
					num13 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CPerformAction)(this)).ActionTag = (new cfg.Perform.EActionTag[num13]);
					num10 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01b7;
				case 7:
				{
					int num12 = ((ByteBuf)(_buf)).ReadInt();
					((CPerformAction)(this)).DeriveList[num9] = num12;
					num9 += 1;
					goto IL_0076;
				}
				case 12:
				{
					cfg.Perform.EPerformType ePerformType = (cfg.Perform.EPerformType)((ByteBuf)(_buf)).ReadInt();
					((CPerformAction)(this)).AbortPerformList[num11] = ePerformType;
					num11 = ExprUtility.Add((num11), (1));
					goto IL_035b;
				}
				case 4:
				{
					cfg.Perform.EActionTag eActionTag = (cfg.Perform.EActionTag)((ByteBuf)(_buf)).ReadInt();
					((CPerformAction)(this)).ActionTag[num10] = eActionTag;
					num10 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_01b7;
				}
				default:
					((CPerformAction)(this)).OwnerID = (((ByteBuf)(_buf)).ReadInt());
					((CPerformAction)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
					((CPerformAction)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
					((CPerformAction)(this)).InputList = (string)(((ByteBuf)(_buf)).ReadString());
					((CPerformAction)(this)).InputType = (cfg.Perform.EInputType)(((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CPerformAction)(this)).AttackChangeList = (new int[num3]);
					num2 = 0;
					goto IL_01ab;
				case 1:
					((CPerformAction)(this)).ResultExpression = (cfg.numeric.EExpression)(((ByteBuf)(_buf)).ReadInt());
					((CPerformAction)(this)).BBackstage = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					num8 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CPerformAction)(this)).DeriveList = (new int[num8]);
					num9 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0076;
				case 0:
					num6 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CPerformAction)(this)).UnDeriveList = (new int[num6]);
					num7 = 0;
					goto IL_052f;
				case 17:
					num = ((num2 >= num3) ? 10 : 11);
					break;
				case 16:
					{
						((CPerformAction)(this)).BDeriveChange = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						((CPerformAction)(this)).BDeriveSupport = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						return;
					}
					IL_007f:
					num = 13;
					break;
					IL_0076:
					num = 15;
					break;
					IL_01b7:
					num = 14;
					break;
					IL_052f:
					num = 5;
					break;
					IL_01ab:
					num = 17;
					break;
					IL_035b:
					num = 6;
					break;
				}
			}
		}

		public static CPerformAction DeserializeCPerformAction(ByteBuf _buf)
		{
			return new CPerformAction(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Add((-1000510545), (1253422205));
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CComboCondition>.Enumerator enumerator = ((CPerformAction)(this)).ComboSelectorGroup.GetEnumerator();
				try
				{
					CComboCondition cComboCondition = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							switch (num)
							{
							default:
							{
								CComboCondition current = enumerator.Current;
								if (current == null)
								{
									cComboCondition = current;
									num = 1;
								}
								else
								{
									cComboCondition = current;
									num = 3;
								}
								continue;
							}
							case 1:
								break;
							case 3:
								((CComboCondition)(cComboCondition)).Resolve((Dictionary<string, object>)(_tables));
								break;
							case 2:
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
				List<CComboCondition>.Enumerator enumerator = ((CPerformAction)(this)).ComboSelectorGroup.GetEnumerator();
				try
				{
					CComboCondition cComboCondition = default;
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 2:
								break;
							default:
							{
								CComboCondition current = enumerator.Current;
								if (current == null)
								{
									cComboCondition = current;
									num = 2;
								}
								else
								{
									cComboCondition = current;
									num = 3;
								}
								continue;
							}
							case 3:
								((CComboCondition)(cComboCondition)).TranslateText((Func<string, string, string>)(translator));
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

		public override string ToString()
		{
			string[] array = new string[37];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ OwnerID:";
			array[1] = ((CPerformAction)(this)).OwnerID.ToString();
			array[2] = ",Id:";
			array[3] = ((CPerformAction)(this)).Id.ToString();
			array[4] = ",Name:";
			array[5] = ((CPerformAction)(this)).Name;
			array[6] = ",InputList:";
			array[7] = ((CPerformAction)(this)).InputList;
			array[8] = ",InputType:";
			array[9] = ((CPerformAction)(this)).InputType.ToString();
			array[ExprUtility.Add((-201418147), (201418157))] = ",AttackChangeList:";
			array[11] = StringUtil.CollectionToString((IEnumerable<int>)(((CPerformAction)(this)).AttackChangeList));
			array[12] = ",ActionType:";
			array[13] = ((CPerformAction)(this)).ActionType.ToString();
			array[14] = ",DefPerformAction:";
			array[0x7FE0CA88 ^ 2145438343] = ((CPerformAction)(this)).DefPerformAction.ToString();
			array[16] = ",BIgnoreDef:";
			array[17] = ((CPerformAction)(this)).BIgnoreDef.ToString();
			array[18] = ",ComboSelectorGroup:";
			array[19] = StringUtil.CollectionToString((IEnumerable<CComboCondition>)(((CPerformAction)(this)).ComboSelectorGroup));
			array[20] = ",AbortPerformList:";
			array[21] = StringUtil.CollectionToString((IEnumerable<cfg.Perform.EPerformType>)(((CPerformAction)(this)).AbortPerformList));
			array[22] = ",ActionTag:";
			array[23] = StringUtil.CollectionToString((IEnumerable<cfg.Perform.EActionTag>)(((CPerformAction)(this)).ActionTag));
			array[24] = ",ResultExpression:";
			array[25] = ((CPerformAction)(this)).ResultExpression.ToString();
			array[26] = ",BBackstage:";
			array[0x663CB294 ^ 1715253903] = ((CPerformAction)(this)).BBackstage.ToString();
			array[28] = ",DeriveList:";
			array[29] = StringUtil.CollectionToString((IEnumerable<int>)(((CPerformAction)(this)).DeriveList));
			array[0x23965891 ^ 597055631] = ",UnDeriveList:";
			array[ExprUtility.Add((-883016648), (883016679))] = StringUtil.CollectionToString((IEnumerable<int>)(((CPerformAction)(this)).UnDeriveList));
			array[32] = ",BDeriveChange:";
			array[ExprUtility.Add((-1712765078), (1712765111))] = ((CPerformAction)(this)).BDeriveChange.ToString();
			array[34] = ",BDeriveSupport:";
			array[35] = ((CPerformAction)(this)).BDeriveSupport.ToString();
			array[36] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((CPerformAction)(this)).Name.ToString();
		}
	}
}
