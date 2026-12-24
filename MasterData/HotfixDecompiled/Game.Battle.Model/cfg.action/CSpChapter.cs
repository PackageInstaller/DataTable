namespace cfg.action
{
	[Serializable]
	[Name("", 0)]
	public sealed class CSpChapter : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private int __id;

		[fsSerializeAs("desc")]
		[LubanName("desc")]
		private string __desc;

		[fsSerializeAs("Probability")]
		[LubanName("Probability")]
		private float __Probability;

		[fsSerializeAs("ChapterArgv")]
		[LubanName("ChapterArgv")]
		private string __ChapterArgv;

		[fsSerializeAs("Limit")]
		[LubanName("Limit")]
		private int __Limit;

		[fsSerializeAs("evt_tag")]
		[LubanName("evt_tag")]
		private cfg.battle_point_event.EBPTag[] __evt_tag;

		[fsSerializeAs("NormalCamera")]
		[LubanName("NormalCamera")]
		private ECameraTemplateType __NormalCamera;

		[fsSerializeAs("Pr")]
		[LubanName("Pr")]
		private CNumPr __Pr;

		[fsSerializeAs("condition_list")]
		[LubanName("condition_list")]
		private List<cfg.script.CConditionTask> __condition_list;

		public const int __ID__ = -1533538075;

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

		public float Probability
		{
			get
			{
				return __Probability;
			}
			set
			{
				__Probability = value;
			}
		}

		public string ChapterArgv
		{
			get
			{
				return __ChapterArgv;
			}
			set
			{
				__ChapterArgv = value;
			}
		}

		public int Limit
		{
			get
			{
				return __Limit;
			}
			set
			{
				__Limit = value;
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

		public ECameraTemplateType NormalCamera
		{
			get
			{
				return __NormalCamera;
			}
			set
			{
				__NormalCamera = value;
			}
		}

		public CNumPr Pr
		{
			get
			{
				return __Pr;
			}
			set
			{
				__Pr = value;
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

		public CSpChapter(ByteBuf _buf)
		{
			int num = 3;
			int num4 = default;
			int num3 = default;
			int num5 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					cfg.script.CConditionTask item = cfg.script.CConditionTask.DeserializeCConditionTask((ByteBuf)(_buf));
					((CSpChapter)(this)).ConditionList.Add(item);
					num4 += 1;
					goto IL_002b;
				}
				case 0:
				{
					cfg.battle_point_event.EBPTag eBPTag = (cfg.battle_point_event.EBPTag)((ByteBuf)(_buf)).ReadInt();
					((CSpChapter)(this)).EvtTag[num3] = eBPTag;
					num3 += 1;
					goto IL_0065;
				}
				case 5:
					if (num4 >= num5)
					{
						return;
					}
					num = 1;
					break;
				case 2:
					((CSpChapter)(this)).NormalCamera = (ECameraTemplateType)(((ByteBuf)(_buf)).ReadInt());
					((CSpChapter)(this)).Pr = (CNumPr)(CNumPr.DeserializeCNumPr((ByteBuf)(_buf)));
					num5 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CSpChapter)(this)).ConditionList = (List<cfg.script.CConditionTask>)(new List<cfg.script.CConditionTask>(num5));
					num4 = 0;
					goto IL_002b;
				case 4:
					num = ((num3 >= num2) ? 2 : 0);
					break;
				default:
					{
						base..ctor();
						((CSpChapter)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
						((CSpChapter)(this)).Desc = (string)(((ByteBuf)(_buf)).ReadString());
						((CSpChapter)(this)).Probability = (((ByteBuf)(_buf)).ReadFloat());
						((CSpChapter)(this)).ChapterArgv = (string)(((ByteBuf)(_buf)).ReadString());
						((CSpChapter)(this)).Limit = (((ByteBuf)(_buf)).ReadInt());
						num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
						((CSpChapter)(this)).EvtTag = (new cfg.battle_point_event.EBPTag[num2]);
						num3 = 0;
						goto IL_0065;
					}
					IL_0065:
					num = 4;
					break;
					IL_002b:
					num = 5;
					break;
				}
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 3;
			int num3 = default;
			int num5 = default;
			int num4 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((num3 < num5) ? 0 : 5);
					break;
				case 5:
					((CSpChapter)(this)).NormalCamera = (ECameraTemplateType)(((ByteBuf)(_buf)).ReadInt());
					((CSpChapter)(this)).Pr = (CNumPr)(CNumPr.DeserializeCNumPr((ByteBuf)(_buf)));
					num4 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CSpChapter)(this)).ConditionList = (List<cfg.script.CConditionTask>)(new List<cfg.script.CConditionTask>(num4));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0046;
				default:
					((CSpChapter)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
					((CSpChapter)(this)).Desc = (string)(((ByteBuf)(_buf)).ReadString());
					((CSpChapter)(this)).Probability = (((ByteBuf)(_buf)).ReadFloat());
					((CSpChapter)(this)).ChapterArgv = (string)(((ByteBuf)(_buf)).ReadString());
					((CSpChapter)(this)).Limit = (((ByteBuf)(_buf)).ReadInt());
					num5 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CSpChapter)(this)).EvtTag = (new cfg.battle_point_event.EBPTag[num5]);
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_004f;
				case 2:
					if (num2 < num4)
					{
						num = 4;
						break;
					}
					return;
				case 0:
				{
					cfg.battle_point_event.EBPTag eBPTag = (cfg.battle_point_event.EBPTag)((ByteBuf)(_buf)).ReadInt();
					((CSpChapter)(this)).EvtTag[num3] = eBPTag;
					num3 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_004f;
				}
				case 4:
					{
						cfg.script.CConditionTask item = cfg.script.CConditionTask.DeserializeCConditionTask((ByteBuf)(_buf));
						((CSpChapter)(this)).ConditionList.Add(item);
						num2 += 1;
						goto IL_0046;
					}
					IL_004f:
					num = 1;
					break;
					IL_0046:
					num = 2;
					break;
				}
			}
		}

		public static CSpChapter DeserializeCSpChapter(ByteBuf _buf)
		{
			return new CSpChapter(_buf);
		}

		public override int GetTypeId()
		{
			return -1533538075;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			int num = 0;
			CNumPr cNumPr = default;
			cfg.script.CConditionTask cConditionTask = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					CNumPr cNumPr2 = ((CSpChapter)(this)).Pr;
					if (cNumPr2 == null)
					{
						cNumPr = cNumPr2;
						num = 2;
					}
					else
					{
						cNumPr = cNumPr2;
						num = 1;
					}
					break;
				}
				case 1:
					((CNumPr)(cNumPr)).Resolve((Dictionary<string, object>)(_tables));
					goto case 2;
				case 2:
					num = 3;
					break;
				case 3:
				{
					List<cfg.script.CConditionTask>.Enumerator enumerator = ((CSpChapter)(this)).ConditionList.GetEnumerator();
					try
					{
						while (true)
						{
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 3:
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
										num = 2;
									}
									continue;
								}
								case 2:
									((cfg.script.CConditionTask)(cConditionTask)).Resolve((Dictionary<string, object>)(_tables));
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
		}

		public void TranslateText(Func<string, string, string> translator)
		{
			int num = 0;
			CNumPr cNumPr = default;
			cfg.script.CConditionTask cConditionTask = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					CNumPr cNumPr2 = ((CSpChapter)(this)).Pr;
					if (cNumPr2 == null)
					{
						cNumPr = cNumPr2;
						num = 1;
					}
					else
					{
						cNumPr = cNumPr2;
						num = 2;
					}
					break;
				}
				case 1:
					num = 3;
					break;
				case 2:
					((CNumPr)(cNumPr)).TranslateText((Func<string, string, string>)(translator));
					goto case 1;
				case 3:
				{
					List<cfg.script.CConditionTask>.Enumerator enumerator = ((CSpChapter)(this)).ConditionList.GetEnumerator();
					try
					{
						while (true)
						{
							num = 1;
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
										num = 3;
									}
									else
									{
										cConditionTask = current;
										num = 0;
									}
									continue;
								}
								case 1:
									if (enumerator.MoveNext())
									{
										num = 2;
										continue;
									}
									return;
								case 3:
									break;
								case 0:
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
		}

		public override string ToString()
		{
			int num = 3;
			string[] array5 = default;
			string[] array7 = default;
			int num4 = default;
			CNumPr cNumPr = default;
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
				case 0:
					array4 = array5;
					array6 = array7;
					num3 = num4;
					obj2 = cNumPr.ToString();
					goto IL_01e9;
				case 1:
					array4 = array5;
					array6 = array7;
					num3 = num4;
					obj2 = null;
					goto IL_01e9;
				case 2:
					{
						string[] array = array2;
						array3[num2] = (string)obj;
						array[16] = ",ConditionList:";
						array[17] = StringUtil.CollectionToString((IEnumerable<cfg.script.CConditionTask>)(((CSpChapter)(this)).ConditionList));
						array[18] = ",}";
						return string.Concat(array);
					}
					IL_01e9:
					obj = obj2;
					num2 = num3;
					array3 = array6;
					array2 = array4;
					num = 2;
					continue;
				}
				string[] array8 = new string[ExprUtility.Add((-603827156), (603827175))];
				array8[0] = "{ Id:";
				array8[1] = ((CSpChapter)(this)).Id.ToString();
				array8[2] = ",Desc:";
				array8[3] = ((CSpChapter)(this)).Desc;
				array8[4] = ",Probability:";
				array8[5] = ((CSpChapter)(this)).Probability.ToString();
				array8[6] = ",ChapterArgv:";
				array8[7] = ((CSpChapter)(this)).ChapterArgv;
				array8[8] = ",Limit:";
				array8[9] = ((CSpChapter)(this)).Limit.ToString();
				array8[ExprUtility.Add((-201418147), (201418157))] = ",EvtTag:";
				array8[ExprUtility.Multiply((-1698596379), (-1555418321))] = StringUtil.CollectionToString((IEnumerable<cfg.battle_point_event.EBPTag>)(((CSpChapter)(this)).EvtTag));
				array8[12] = ",NormalCamera:";
				array8[13] = ((CSpChapter)(this)).NormalCamera.ToString();
				array8[14] = ",Pr:";
				int num5 = 0x7FE0CA88 ^ 2145438343;
				CNumPr cNumPr2 = ((CSpChapter)(this)).Pr;
				if (cNumPr2 == null)
				{
					cNumPr = cNumPr2;
					num4 = num5;
					array7 = array8;
					array5 = array8;
					num = 1;
				}
				else
				{
					cNumPr = cNumPr2;
					num4 = num5;
					array7 = array8;
					array5 = array8;
					num = 0;
				}
			}
		}

		public string DisplayName()
		{
			return ((CSpChapter)(this)).Desc.ToString();
		}
	}
}
