namespace cfg.passiveSkill
{
	[Serializable]
	[Name("被动技基类", 0)]
	public abstract class PassiveSkill : BeanBase, IExcelExportData
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private int __id;

		[fsSerializeAs("level")]
		[LubanName("level")]
		private int __level;

		[fsSerializeAs("type")]
		[LubanName("type")]
		private cfg.passive.EPSkillType __type;

		[fsSerializeAs("effectType")]
		[LubanName("effectType")]
		private cfg.passive.EPSkillEffectType __effectType;

		[fsSerializeAs("name")]
		[LubanName("name")]
		private string __name;

		[HideInInspector]
		[fsSerializeAs("icon")]
		[LubanName("icon")]
		private string __icon;

		[HideInInspector]
		[fsSerializeAs("BG")]
		[LubanName("BG")]
		private string __BG;

		[TextArea]
		[fsSerializeAs("desc")]
		[LubanName("desc")]
		private string __desc;

		[fsSerializeAs("costCharge")]
		[LubanName("costCharge")]
		private int __costCharge;

		[fsSerializeAs("maxCharge")]
		[LubanName("maxCharge")]
		private int __maxCharge;

		[fsSerializeAs("chargeType")]
		[LubanName("chargeType")]
		private cfg.passive.EPSkillChargeType __chargeType;

		[fsSerializeAs("chargeNumeric")]
		[LubanName("chargeNumeric")]
		private cfg.numeric.ENumericId __chargeNumeric;

		[fsSerializeAs("chargePercent")]
		[LubanName("chargePercent")]
		private bool __chargePercent;

		[fsSerializeAs("chargeSource")]
		[LubanName("chargeSource")]
		private cfg.passive.EPSkillChargeSource __chargeSource;

		[fsSerializeAs("priority")]
		[LubanName("priority")]
		private int __priority;

		[fsSerializeAs("attrCheckCondition")]
		[LubanName("attrCheckCondition")]
		private List<PassiveSkillAttrCheckCondition> __attrCheckCondition;

		[ExcelInLine(";")]
		[fsSerializeAs("tags")]
		[LubanName("tags")]
		private List<cfg.passive.EPSkillTag> __tags;

		[SerializeField]
		[fsSerializeAs("graph_id")]
		[LubanName("graph_id")]
		private cfg.buff.BuffGraph __graph_id;

		public TableBase Table => ((Tables)(CfgManager.tables)).TBPassiveSkill;

		public int OwnerId => (int)((cfg.passiveSkill.PassiveSkill)(this)).Type;

		public System.Type TableValueType => typeof(PassiveSkill);

		public string ExportDataName
		{
			get
			{
				int num = 2;
				object result = default;
				while (true)
				{
					string text;
					switch (num)
					{
					case 1:
						text = "";
						goto IL_004e;
					default:
						text = ((cfg.passive.EPSkillType)((int)((cfg.passiveSkill.PassiveSkill)(this)).Type)).ToLabelString();
						if (text == null)
						{
							result = text;
							num = 1;
							break;
						}
						goto IL_004e;
					case 0:
						{
							return (string)result;
						}
						IL_004e:
						result = text;
						num = 0;
						break;
					}
				}
			}
		}

		public string OwnerName => $"PassiveSkill_{((cfg.passiveSkill.PassiveSkill)(this)).Type}_Gen";

		public string IndexString => "id+level";

		public string IndexKey => ZString.Concat((((cfg.passiveSkill.PassiveSkill)(this)).Id), (string)("_"), (((cfg.passiveSkill.PassiveSkill)(this)).Level));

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

		public int Level
		{
			get
			{
				return __level;
			}
			set
			{
				__level = value;
			}
		}

		public cfg.passive.EPSkillType Type
		{
			get
			{
				return __type;
			}
			set
			{
				__type = value;
			}
		}

		public cfg.passive.EPSkillEffectType EffectType
		{
			get
			{
				return __effectType;
			}
			set
			{
				__effectType = value;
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

		public int CostCharge
		{
			get
			{
				return __costCharge;
			}
			set
			{
				__costCharge = value;
			}
		}

		public int MaxCharge
		{
			get
			{
				return __maxCharge;
			}
			set
			{
				__maxCharge = value;
			}
		}

		public cfg.passive.EPSkillChargeType ChargeType
		{
			get
			{
				return __chargeType;
			}
			set
			{
				__chargeType = value;
			}
		}

		public cfg.numeric.ENumericId ChargeNumeric
		{
			get
			{
				return __chargeNumeric;
			}
			set
			{
				__chargeNumeric = value;
			}
		}

		public bool ChargePercent
		{
			get
			{
				return __chargePercent;
			}
			set
			{
				__chargePercent = value;
			}
		}

		public cfg.passive.EPSkillChargeSource ChargeSource
		{
			get
			{
				return __chargeSource;
			}
			set
			{
				__chargeSource = value;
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

		public List<PassiveSkillAttrCheckCondition> AttrCheckCondition
		{
			get
			{
				return __attrCheckCondition;
			}
			set
			{
				__attrCheckCondition = value;
			}
		}

		public List<cfg.passive.EPSkillTag> Tags
		{
			get
			{
				return __tags;
			}
			set
			{
				__tags = value;
			}
		}

		public cfg.buff.BuffGraph GraphId
		{
			get
			{
				return __graph_id;
			}
			set
			{
				__graph_id = value;
			}
		}

		public void OnExport()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (string.IsNullOrEmpty(((cfg.passiveSkill.PassiveSkill)(this)).Icon))
					{
						break;
					}
					return;
				case 1:
					((cfg.passiveSkill.PassiveSkill)(this)).Icon = (string)(((cfg.passiveSkill.PassiveSkill)(this)).Id.ToString());
					return;
				}
				num = 1;
			}
		}

		private PassiveSkillAttrCheckCondition CreateAttrCheckCondition()
		{
			return (PassiveSkillAttrCheckCondition)FormatterServices.GetUninitializedObject(typeof(PassiveSkillAttrCheckCondition));
		}

		public PassiveSkill(ByteBuf _buf)
		{
			int num = 1;
			int num5 = default;
			int num3 = default;
			int num4 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					cfg.passive.EPSkillTag item2 = (cfg.passive.EPSkillTag)((ByteBuf)(_buf)).ReadInt();
					((cfg.passiveSkill.PassiveSkill)(this)).Tags.Add(item2);
					num5 += 1;
					goto IL_02b5;
				}
				case 2:
				{
					PassiveSkillAttrCheckCondition item = cfg.passiveSkill.PassiveSkillAttrCheckCondition.DeserializePassiveSkillAttrCheckCondition((ByteBuf)(_buf));
					((cfg.passiveSkill.PassiveSkill)(this)).AttrCheckCondition.Add(item);
					num3 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_002f;
				}
				case 5:
					num = ((num5 < num4) ? 0 : 4);
					break;
				case 3:
					num4 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.passiveSkill.PassiveSkill)(this)).Tags = (List<cfg.passive.EPSkillTag>)(new List<cfg.passive.EPSkillTag>(num4));
					num5 = 0;
					goto IL_02b5;
				case 6:
					num = ((num3 >= num2) ? 3 : 2);
					break;
				default:
					base..ctor();
					((cfg.passiveSkill.PassiveSkill)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
					((cfg.passiveSkill.PassiveSkill)(this)).Level = (((ByteBuf)(_buf)).ReadInt());
					((cfg.passiveSkill.PassiveSkill)(this)).Type = (cfg.passive.EPSkillType)(((ByteBuf)(_buf)).ReadInt());
					((cfg.passiveSkill.PassiveSkill)(this)).EffectType = (cfg.passive.EPSkillEffectType)(((ByteBuf)(_buf)).ReadInt());
					((cfg.passiveSkill.PassiveSkill)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.passiveSkill.PassiveSkill)(this)).Icon = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.passiveSkill.PassiveSkill)(this)).BG = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.passiveSkill.PassiveSkill)(this)).Desc = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.passiveSkill.PassiveSkill)(this)).CostCharge = (((ByteBuf)(_buf)).ReadInt());
					((cfg.passiveSkill.PassiveSkill)(this)).MaxCharge = (((ByteBuf)(_buf)).ReadInt());
					((cfg.passiveSkill.PassiveSkill)(this)).ChargeType = (cfg.passive.EPSkillChargeType)(((ByteBuf)(_buf)).ReadInt());
					((cfg.passiveSkill.PassiveSkill)(this)).ChargeNumeric = (cfg.numeric.ENumericId)(((ByteBuf)(_buf)).ReadInt());
					((cfg.passiveSkill.PassiveSkill)(this)).ChargePercent = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					((cfg.passiveSkill.PassiveSkill)(this)).ChargeSource = (cfg.passive.EPSkillChargeSource)(((ByteBuf)(_buf)).ReadInt());
					((cfg.passiveSkill.PassiveSkill)(this)).Priority = (((ByteBuf)(_buf)).ReadInt());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.passiveSkill.PassiveSkill)(this)).AttrCheckCondition = (List<cfg.passiveSkill.PassiveSkillAttrCheckCondition>)(new List<PassiveSkillAttrCheckCondition>(num2));
					num3 = 0;
					goto IL_002f;
				case 4:
					{
						((cfg.passiveSkill.PassiveSkill)(this)).GraphId = (cfg.buff.BuffGraph)(cfg.buff.BuffGraph.DeserializeBuffGraph((ByteBuf)(_buf)));
						return;
					}
					IL_002f:
					num = 6;
					break;
					IL_02b5:
					num = 5;
					break;
				}
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 4;
			int num3 = default;
			int num2 = default;
			int num5 = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.passiveSkill.PassiveSkill)(this)).Tags = (List<cfg.passive.EPSkillTag>)(new List<cfg.passive.EPSkillTag>(num3));
					num2 = 0;
					goto IL_02b5;
				case 6:
				{
					cfg.passive.EPSkillTag item = (cfg.passive.EPSkillTag)((ByteBuf)(_buf)).ReadInt();
					((cfg.passiveSkill.PassiveSkill)(this)).Tags.Add(item);
					num2 += 1;
					goto IL_02b5;
				}
				case 1:
					num = ((num5 >= num4) ? 3 : 5);
					break;
				case 5:
				{
					PassiveSkillAttrCheckCondition item2 = cfg.passiveSkill.PassiveSkillAttrCheckCondition.DeserializePassiveSkillAttrCheckCondition((ByteBuf)(_buf));
					((cfg.passiveSkill.PassiveSkill)(this)).AttrCheckCondition.Add(item2);
					num5 = ExprUtility.Add((num5), (1));
					goto IL_02a9;
				}
				default:
					((cfg.passiveSkill.PassiveSkill)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
					((cfg.passiveSkill.PassiveSkill)(this)).Level = (((ByteBuf)(_buf)).ReadInt());
					((cfg.passiveSkill.PassiveSkill)(this)).Type = (cfg.passive.EPSkillType)(((ByteBuf)(_buf)).ReadInt());
					((cfg.passiveSkill.PassiveSkill)(this)).EffectType = (cfg.passive.EPSkillEffectType)(((ByteBuf)(_buf)).ReadInt());
					((cfg.passiveSkill.PassiveSkill)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.passiveSkill.PassiveSkill)(this)).Icon = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.passiveSkill.PassiveSkill)(this)).BG = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.passiveSkill.PassiveSkill)(this)).Desc = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.passiveSkill.PassiveSkill)(this)).CostCharge = (((ByteBuf)(_buf)).ReadInt());
					((cfg.passiveSkill.PassiveSkill)(this)).MaxCharge = (((ByteBuf)(_buf)).ReadInt());
					((cfg.passiveSkill.PassiveSkill)(this)).ChargeType = (cfg.passive.EPSkillChargeType)(((ByteBuf)(_buf)).ReadInt());
					((cfg.passiveSkill.PassiveSkill)(this)).ChargeNumeric = (cfg.numeric.ENumericId)(((ByteBuf)(_buf)).ReadInt());
					((cfg.passiveSkill.PassiveSkill)(this)).ChargePercent = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					((cfg.passiveSkill.PassiveSkill)(this)).ChargeSource = (cfg.passive.EPSkillChargeSource)(((ByteBuf)(_buf)).ReadInt());
					((cfg.passiveSkill.PassiveSkill)(this)).Priority = (((ByteBuf)(_buf)).ReadInt());
					num4 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.passiveSkill.PassiveSkill)(this)).AttrCheckCondition = (List<cfg.passiveSkill.PassiveSkillAttrCheckCondition>)(new List<PassiveSkillAttrCheckCondition>(num4));
					num5 = 0;
					goto IL_02a9;
				case 0:
					num = ((num2 < num3) ? 6 : 2);
					break;
				case 2:
					{
						((cfg.passiveSkill.PassiveSkill)(this)).GraphId = (cfg.buff.BuffGraph)(cfg.buff.BuffGraph.DeserializeBuffGraph((ByteBuf)(_buf)));
						return;
					}
					IL_02b5:
					num = 0;
					break;
					IL_02a9:
					num = 1;
					break;
				}
			}
		}

		public static PassiveSkill DeserializePassiveSkill(ByteBuf _buf)
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ((ByteBuf)(_buf)).ReadInt();
					num = ((num2 > 693444373) ? 7 : 2);
					continue;
				case 1:
					if (num2 != 1161642470)
					{
						break;
					}
					num = 3;
					continue;
				case 5:
					if (num2 != ExprUtility.Multiply((188245919), (1863355595)))
					{
						break;
					}
					num = 8;
					continue;
				case 4:
					return new CharacterPassiveSkill(_buf);
				case 0:
					return new ScenePassiveSkill(_buf);
				case 3:
					return new TacticPassiveSkill(_buf);
				case 2:
					num = ((num2 == 331623538) ? 0 : 5);
					continue;
				case 7:
					num = ((num2 != ExprUtility.Multiply((-1393595127), (-637135913))) ? 1 : 4);
					continue;
				case 8:
					return new NormalPassiveSkill(_buf);
				}
				break;
			}
			throw new Bright.Serialization.SerializationException();
		}

		public virtual void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<PassiveSkillAttrCheckCondition>.Enumerator enumerator = ((cfg.passiveSkill.PassiveSkill)(this)).AttrCheckCondition.GetEnumerator();
				int num;
				try
				{
					PassiveSkillAttrCheckCondition passiveSkillAttrCheckCondition = default;
					while (true)
					{
						IL_006a:
						num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0033;
								}
								num = 3;
								continue;
							case 1:
								((cfg.passiveSkill.PassiveSkillAttrCheckCondition)(passiveSkillAttrCheckCondition)).Resolve((Dictionary<string, object>)(_tables));
								break;
							case 2:
								break;
							default:
							{
								PassiveSkillAttrCheckCondition current = enumerator.Current;
								if (current == null)
								{
									passiveSkillAttrCheckCondition = current;
									num = 2;
								}
								else
								{
									passiveSkillAttrCheckCondition = current;
									num = 1;
								}
								continue;
							}
							}
							goto IL_006a;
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
				num = 1;
				cfg.buff.BuffGraph buffGraph = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						return;
					case 0:
						((cfg.buff.BuffGraph)(buffGraph)).Resolve((Dictionary<string, object>)(_tables));
						return;
					}
					cfg.buff.BuffGraph buffGraph2 = ((cfg.passiveSkill.PassiveSkill)(this)).GraphId;
					if (buffGraph2 == null)
					{
						buffGraph = buffGraph2;
						num = 2;
					}
					else
					{
						buffGraph = buffGraph2;
						num = 0;
					}
				}
			}
			}
		}

		public virtual void TranslateText(Func<string, string, string> translator)
		{
			switch (0)
			{
			default:
			{
				List<PassiveSkillAttrCheckCondition>.Enumerator enumerator = ((cfg.passiveSkill.PassiveSkill)(this)).AttrCheckCondition.GetEnumerator();
				int num;
				try
				{
					PassiveSkillAttrCheckCondition passiveSkillAttrCheckCondition = default;
					while (true)
					{
						IL_007e:
						num = 0;
						while (true)
						{
							switch (num)
							{
							case 2:
								((cfg.passiveSkill.PassiveSkillAttrCheckCondition)(passiveSkillAttrCheckCondition)).TranslateText((Func<string, string, string>)(translator));
								break;
							default:
							{
								PassiveSkillAttrCheckCondition current = enumerator.Current;
								if (current == null)
								{
									passiveSkillAttrCheckCondition = current;
									num = 1;
								}
								else
								{
									passiveSkillAttrCheckCondition = current;
									num = 2;
								}
								continue;
							}
							case 0:
								if (enumerator.MoveNext())
								{
									num = 3;
									continue;
								}
								goto end_IL_0033;
							case 1:
								break;
							}
							goto IL_007e;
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
				num = 1;
				cfg.buff.BuffGraph buffGraph = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						return;
					case 0:
						((cfg.buff.BuffGraph)(buffGraph)).TranslateText((Func<string, string, string>)(translator));
						return;
					}
					cfg.buff.BuffGraph buffGraph2 = ((cfg.passiveSkill.PassiveSkill)(this)).GraphId;
					if (buffGraph2 == null)
					{
						buffGraph = buffGraph2;
						num = 2;
					}
					else
					{
						buffGraph = buffGraph2;
						num = 0;
					}
				}
			}
			}
		}

		public override string ToString()
		{
			int num = 1;
			string[] array5 = default;
			string[] array7 = default;
			int num4 = default;
			cfg.buff.BuffGraph buffGraph = default;
			string[] array2 = default;
			string[] array3 = default;
			int num2 = default;
			object obj = default;
			while (true)
			{
				string[] array4;
				string[] array6;
				int num3;
				object obj2;
				switch (num)
				{
				case 3:
					array4 = array5;
					array6 = array7;
					num3 = num4;
					obj2 = null;
					goto IL_03f8;
				case 2:
					array4 = array5;
					array6 = array7;
					num3 = num4;
					obj2 = buffGraph.ToString();
					goto IL_03f8;
				case 0:
					{
						string[] array = array2;
						array3[num2] = (string)obj;
						array[36] = ",}";
						return string.Concat(array);
					}
					IL_03f8:
					obj = obj2;
					num2 = num3;
					array3 = array6;
					array2 = array4;
					num = 0;
					continue;
				}
				string[] array8 = new string[37];
				array8[0] = "{ Id:";
				array8[1] = ((cfg.passiveSkill.PassiveSkill)(this)).Id.ToString();
				array8[2] = ",Level:";
				array8[3] = ((cfg.passiveSkill.PassiveSkill)(this)).Level.ToString();
				array8[ExprUtility.Add((2018297415), (-2018297411))] = ",Type:";
				array8[5] = ((cfg.passiveSkill.PassiveSkill)(this)).Type.ToString();
				array8[6] = ",EffectType:";
				array8[7] = ((cfg.passiveSkill.PassiveSkill)(this)).EffectType.ToString();
				array8[8] = ",Name:";
				array8[9] = ((cfg.passiveSkill.PassiveSkill)(this)).Name;
				array8[10] = ",Icon:";
				array8[ExprUtility.Multiply((-1698596379), (-1555418321))] = ((cfg.passiveSkill.PassiveSkill)(this)).Icon;
				array8[12] = ",BG:";
				array8[13] = ((cfg.passiveSkill.PassiveSkill)(this)).BG;
				array8[ExprUtility.Add((1343776737), (-1343776723))] = ",Desc:";
				array8[ExprUtility.Xor((2145438344), (2145438343))] = ((cfg.passiveSkill.PassiveSkill)(this)).Desc;
				array8[16] = ",CostCharge:";
				array8[17] = ((cfg.passiveSkill.PassiveSkill)(this)).CostCharge.ToString();
				array8[18] = ",MaxCharge:";
				array8[19] = ((cfg.passiveSkill.PassiveSkill)(this)).MaxCharge.ToString();
				array8[20] = ",ChargeType:";
				array8[21] = ((cfg.passiveSkill.PassiveSkill)(this)).ChargeType.ToString();
				array8[ExprUtility.Multiply((-1705688535), (-2088206810))] = ",ChargeNumeric:";
				array8[23] = ((cfg.passiveSkill.PassiveSkill)(this)).ChargeNumeric.ToString();
				array8[24] = ",ChargePercent:";
				array8[ExprUtility.Xor((1470916642), (1470916667))] = ((cfg.passiveSkill.PassiveSkill)(this)).ChargePercent.ToString();
				array8[26] = ",ChargeSource:";
				array8[0x663CB294 ^ 1715253903] = ((cfg.passiveSkill.PassiveSkill)(this)).ChargeSource.ToString();
				array8[28] = ",Priority:";
				array8[29] = ((cfg.passiveSkill.PassiveSkill)(this)).Priority.ToString();
				array8[ExprUtility.Xor((597055633), (597055631))] = ",AttrCheckCondition:";
				array8[ExprUtility.Add((-883016648), (883016679))] = StringUtil.CollectionToString((IEnumerable<cfg.passiveSkill.PassiveSkillAttrCheckCondition>)(((cfg.passiveSkill.PassiveSkill)(this)).AttrCheckCondition));
				array8[32] = ",Tags:";
				array8[ExprUtility.Add((-1712765078), (1712765111))] = StringUtil.CollectionToString((IEnumerable<cfg.passive.EPSkillTag>)(((cfg.passiveSkill.PassiveSkill)(this)).Tags));
				array8[34] = ",GraphId:";
				int num5 = 35;
				cfg.buff.BuffGraph buffGraph2 = ((cfg.passiveSkill.PassiveSkill)(this)).GraphId;
				if (buffGraph2 == null)
				{
					buffGraph = buffGraph2;
					num4 = num5;
					array7 = array8;
					array5 = array8;
					num = 3;
				}
				else
				{
					buffGraph = buffGraph2;
					num4 = num5;
					array7 = array8;
					array5 = array8;
					num = 2;
				}
			}
		}

		public string DisplayName()
		{
			return ((cfg.passiveSkill.PassiveSkill)(this)).Name.ToString();
		}
	}
}
