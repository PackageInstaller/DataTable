namespace cfg.Cultivation
{
	[Serializable]
	[Name("", 0)]
	public sealed class CCultivationStatus : BeanBase
	{
		[fsSerializeAs("ID")]
		[LubanName("ID")]
		private int __ID;

		[fsSerializeAs("NameTextID")]
		[LubanName("NameTextID")]
		private int __NameTextID;

		[fsSerializeAs("DescriptionTextID")]
		[LubanName("DescriptionTextID")]
		private int __DescriptionTextID;

		[fsSerializeAs("Invisible")]
		[LubanName("Invisible")]
		private int __Invisible;

		[fsSerializeAs("Duration")]
		[LubanName("Duration")]
		private int __Duration;

		[fsSerializeAs("DurationInvisible")]
		[LubanName("DurationInvisible")]
		private int __DurationInvisible;

		[fsSerializeAs("Icon")]
		[LubanName("Icon")]
		private string __Icon;

		[fsSerializeAs("DefaultUnlock")]
		[LubanName("DefaultUnlock")]
		private int __DefaultUnlock;

		[fsSerializeAs("ActionPriority")]
		[LubanName("ActionPriority")]
		private int __ActionPriority;

		[fsSerializeAs("StatusType")]
		[LubanName("StatusType")]
		private CultivateStatusTypeBase __StatusType;

		[fsSerializeAs("BuffType")]
		[LubanName("BuffType")]
		private EStatusBuffType __BuffType;

		[fsSerializeAs("TriggerIDList")]
		[LubanName("TriggerIDList")]
		private List<int> __TriggerIDList;

		[fsSerializeAs("EffectIDList")]
		[LubanName("EffectIDList")]
		private List<int> __EffectIDList;

		[fsSerializeAs("StatusTagList")]
		[LubanName("StatusTagList")]
		private List<StatusTagType> __StatusTagList;

		public const int __ID__ = 388682141;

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

		public int NameTextID
		{
			get
			{
				return __NameTextID;
			}
			set
			{
				__NameTextID = value;
			}
		}

		public Text NameTextID_Ref { get; private set; }

		public int DescriptionTextID
		{
			get
			{
				return __DescriptionTextID;
			}
			set
			{
				__DescriptionTextID = value;
			}
		}

		public Text DescriptionTextID_Ref { get; private set; }

		public int Invisible
		{
			get
			{
				return __Invisible;
			}
			set
			{
				__Invisible = value;
			}
		}

		public int Duration
		{
			get
			{
				return __Duration;
			}
			set
			{
				__Duration = value;
			}
		}

		public int DurationInvisible
		{
			get
			{
				return __DurationInvisible;
			}
			set
			{
				__DurationInvisible = value;
			}
		}

		public string Icon
		{
			get
			{
				return __Icon;
			}
			set
			{
				__Icon = value;
			}
		}

		public int DefaultUnlock
		{
			get
			{
				return __DefaultUnlock;
			}
			set
			{
				__DefaultUnlock = value;
			}
		}

		public int ActionPriority
		{
			get
			{
				return __ActionPriority;
			}
			set
			{
				__ActionPriority = value;
			}
		}

		public CultivateStatusTypeBase StatusType
		{
			get
			{
				return __StatusType;
			}
			set
			{
				__StatusType = value;
			}
		}

		public EStatusBuffType BuffType
		{
			get
			{
				return __BuffType;
			}
			set
			{
				__BuffType = value;
			}
		}

		public List<int> TriggerIDList
		{
			get
			{
				return __TriggerIDList;
			}
			set
			{
				__TriggerIDList = value;
			}
		}

		public List<int> EffectIDList
		{
			get
			{
				return __EffectIDList;
			}
			set
			{
				__EffectIDList = value;
			}
		}

		public List<cfg.CommonEffect.CCultivationEffectInfo> EffectIDList_Ref { get; private set; }

		public List<StatusTagType> StatusTagList
		{
			get
			{
				return __StatusTagList;
			}
			set
			{
				__StatusTagList = value;
			}
		}

		public CCultivationStatus(ByteBuf _buf)
		{
			int num = 2;
			int num5 = default;
			int num4 = default;
			int num3 = default;
			int num2 = default;
			int num7 = default;
			int num6 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((num5 < num4) ? 3 : 6);
					break;
				case 1:
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Cultivation.CCultivationStatus)(this)).StatusTagList = (List<cfg.Cultivation.StatusTagType>)(new List<StatusTagType>(num3));
					num2 = 0;
					goto IL_00f7;
				case 6:
					num7 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Cultivation.CCultivationStatus)(this)).EffectIDList = (List<int>)(new List<int>(num7));
					num6 = 0;
					goto IL_0090;
				case 4:
					num = ((num6 >= num7) ? 1 : 8);
					break;
				case 3:
				{
					int item3 = ((ByteBuf)(_buf)).ReadInt();
					((cfg.Cultivation.CCultivationStatus)(this)).TriggerIDList.Add(item3);
					num5 += 1;
					goto IL_00d8;
				}
				case 8:
				{
					int item2 = ((ByteBuf)(_buf)).ReadInt();
					((cfg.Cultivation.CCultivationStatus)(this)).EffectIDList.Add(item2);
					num6 = ExprUtility.Add((num6), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0090;
				}
				default:
					base..ctor();
					((cfg.Cultivation.CCultivationStatus)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.CCultivationStatus)(this)).NameTextID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.CCultivationStatus)(this)).DescriptionTextID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.CCultivationStatus)(this)).Invisible = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.CCultivationStatus)(this)).Duration = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.CCultivationStatus)(this)).DurationInvisible = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.CCultivationStatus)(this)).Icon = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.Cultivation.CCultivationStatus)(this)).DefaultUnlock = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.CCultivationStatus)(this)).ActionPriority = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.CCultivationStatus)(this)).StatusType = (cfg.Cultivation.CultivateStatusTypeBase)(cfg.Cultivation.CultivateStatusTypeBase.DeserializeCultivateStatusTypeBase((ByteBuf)(_buf)));
					((cfg.Cultivation.CCultivationStatus)(this)).BuffType = (cfg.Cultivation.EStatusBuffType)(((ByteBuf)(_buf)).ReadInt());
					num4 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Cultivation.CCultivationStatus)(this)).TriggerIDList = (List<int>)(new List<int>(num4));
					num5 = 0;
					goto IL_00d8;
				case 7:
				{
					StatusTagType item = (StatusTagType)((ByteBuf)(_buf)).ReadInt();
					((cfg.Cultivation.CCultivationStatus)(this)).StatusTagList.Add(item);
					num2 += 1;
					goto IL_00f7;
				}
				case 5:
					{
						if (num2 < num3)
						{
							num = 7;
							break;
						}
						return;
					}
					IL_00d8:
					num = 0;
					break;
					IL_00f7:
					num = 5;
					break;
					IL_0090:
					num = 4;
					break;
				}
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 5;
			int num6 = default;
			int num7 = default;
			int num3 = default;
			int num2 = default;
			int num4 = default;
			int num5 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.Cultivation.CCultivationStatus)(this)).EffectIDList.Add(item);
					num6 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0071;
				}
				case 6:
					num7 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Cultivation.CCultivationStatus)(this)).EffectIDList = (List<int>)(new List<int>(num7));
					num6 = 0;
					goto IL_0071;
				case 2:
					num = ((num6 < num7) ? 8 : 1);
					break;
				case 4:
					if (num3 >= num2)
					{
						return;
					}
					num = 7;
					break;
				case 3:
				{
					int item3 = ((ByteBuf)(_buf)).ReadInt();
					((cfg.Cultivation.CCultivationStatus)(this)).TriggerIDList.Add(item3);
					num4 = ExprUtility.Add((num4), (1));
					goto IL_00cb;
				}
				case 7:
				{
					StatusTagType item2 = (StatusTagType)((ByteBuf)(_buf)).ReadInt();
					((cfg.Cultivation.CCultivationStatus)(this)).StatusTagList.Add(item2);
					num3 += 1;
					goto IL_0153;
				}
				default:
					((cfg.Cultivation.CCultivationStatus)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.CCultivationStatus)(this)).NameTextID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.CCultivationStatus)(this)).DescriptionTextID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.CCultivationStatus)(this)).Invisible = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.CCultivationStatus)(this)).Duration = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.CCultivationStatus)(this)).DurationInvisible = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.CCultivationStatus)(this)).Icon = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.Cultivation.CCultivationStatus)(this)).DefaultUnlock = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.CCultivationStatus)(this)).ActionPriority = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Cultivation.CCultivationStatus)(this)).StatusType = (cfg.Cultivation.CultivateStatusTypeBase)(cfg.Cultivation.CultivateStatusTypeBase.DeserializeCultivateStatusTypeBase((ByteBuf)(_buf)));
					((cfg.Cultivation.CCultivationStatus)(this)).BuffType = (cfg.Cultivation.EStatusBuffType)(((ByteBuf)(_buf)).ReadInt());
					num5 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Cultivation.CCultivationStatus)(this)).TriggerIDList = (List<int>)(new List<int>(num5));
					num4 = 0;
					goto IL_00cb;
				case 0:
					num = ((num4 < num5) ? 3 : 6);
					break;
				case 1:
					{
						num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
						((cfg.Cultivation.CCultivationStatus)(this)).StatusTagList = (List<cfg.Cultivation.StatusTagType>)(new List<StatusTagType>(num2));
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0153;
					}
					IL_0071:
					num = 2;
					break;
					IL_0153:
					num = 4;
					break;
					IL_00cb:
					num = 0;
					break;
				}
			}
		}

		public static CCultivationStatus DeserializeCCultivationStatus(ByteBuf _buf)
		{
			return new CCultivationStatus(_buf);
		}

		public override int GetTypeId()
		{
			return 388682141;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			int num = 0;
			CultivateStatusTypeBase cultivateStatusTypeBase2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = 3;
					break;
				case 2:
					((cfg.Cultivation.CultivateStatusTypeBase)(cultivateStatusTypeBase2)).Resolve((Dictionary<string, object>)(_tables));
					goto case 1;
				default:
				{
					((cfg.Cultivation.CCultivationStatus)(this)).NameTextID_Ref = (Text)(((TbText)(_tables["common.TbText"] as TbText)).GetOrDefault((((cfg.Cultivation.CCultivationStatus)(this)).NameTextID)));
					((cfg.Cultivation.CCultivationStatus)(this)).DescriptionTextID_Ref = (Text)(((TbText)(_tables["common.TbText"] as TbText)).GetOrDefault((((cfg.Cultivation.CCultivationStatus)(this)).DescriptionTextID)));
					CultivateStatusTypeBase cultivateStatusTypeBase = ((cfg.Cultivation.CCultivationStatus)(this)).StatusType;
					if (cultivateStatusTypeBase == null)
					{
						cultivateStatusTypeBase2 = cultivateStatusTypeBase;
						num = 1;
					}
					else
					{
						cultivateStatusTypeBase2 = cultivateStatusTypeBase;
						num = 2;
					}
					break;
				}
				case 3:
				{
					cfg.CommonEffect.TbCultivationEffectInfo tbCultivationEffectInfo = (cfg.CommonEffect.TbCultivationEffectInfo)_tables["CommonEffect.TbCultivationEffectInfo"];
					((cfg.Cultivation.CCultivationStatus)(this)).EffectIDList_Ref = (List<cfg.CommonEffect.CCultivationEffectInfo>)(new List<cfg.CommonEffect.CCultivationEffectInfo>());
					List<int>.Enumerator enumerator = ((cfg.Cultivation.CCultivationStatus)(this)).EffectIDList.GetEnumerator();
					try
					{
						while (true)
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 1;
									continue;
								}
								break;
							}
							int current = enumerator.Current;
							((cfg.Cultivation.CCultivationStatus)(this)).EffectIDList_Ref.Add(((cfg.CommonEffect.TbCultivationEffectInfo)(tbCultivationEffectInfo)).GetOrDefault((current)));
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
			int num = 1;
			CultivateStatusTypeBase cultivateStatusTypeBase = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 0:
					((cfg.Cultivation.CultivateStatusTypeBase)(cultivateStatusTypeBase)).TranslateText((Func<string, string, string>)(translator));
					return;
				}
				CultivateStatusTypeBase cultivateStatusTypeBase2 = ((cfg.Cultivation.CCultivationStatus)(this)).StatusType;
				if (cultivateStatusTypeBase2 == null)
				{
					cultivateStatusTypeBase = cultivateStatusTypeBase2;
					num = 2;
				}
				else
				{
					cultivateStatusTypeBase = cultivateStatusTypeBase2;
					num = 0;
				}
			}
		}

		public override string ToString()
		{
			int num = 3;
			string[] array5 = default;
			string[] array7 = default;
			int num4 = default;
			CultivateStatusTypeBase cultivateStatusTypeBase = default;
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
				case 2:
					array4 = array5;
					array6 = array7;
					num3 = num4;
					obj2 = cultivateStatusTypeBase.ToString();
					goto IL_0240;
				case 1:
					array4 = array5;
					array6 = array7;
					num3 = num4;
					obj2 = null;
					goto IL_0240;
				case 0:
					{
						string[] array = array2;
						array3[num2] = (string)obj;
						array[20] = ",BuffType:";
						array[21] = ((cfg.Cultivation.CCultivationStatus)(this)).BuffType.ToString();
						array[ExprUtility.Multiply((-1705688535), (-2088206810))] = ",TriggerIDList:";
						array[23] = StringUtil.CollectionToString((IEnumerable<int>)(((cfg.Cultivation.CCultivationStatus)(this)).TriggerIDList));
						array[24] = ",EffectIDList:";
						array[ExprUtility.Xor((1470916642), (1470916667))] = StringUtil.CollectionToString((IEnumerable<int>)(((cfg.Cultivation.CCultivationStatus)(this)).EffectIDList));
						array[ExprUtility.Add((2138361805), (-2138361779))] = ",StatusTagList:";
						array[0x663CB294 ^ 1715253903] = StringUtil.CollectionToString((IEnumerable<cfg.Cultivation.StatusTagType>)(((cfg.Cultivation.CCultivationStatus)(this)).StatusTagList));
						array[28] = ",}";
						return string.Concat(array);
					}
					IL_0240:
					obj = obj2;
					num2 = num3;
					array3 = array6;
					array2 = array4;
					num = 0;
					continue;
				}
				string[] array8 = new string[29];
				array8[ExprUtility.Multiply((-1691519837), (0))] = "{ ID:";
				array8[1] = ((cfg.Cultivation.CCultivationStatus)(this)).ID.ToString();
				array8[2] = ",NameTextID:";
				array8[3] = ((cfg.Cultivation.CCultivationStatus)(this)).NameTextID.ToString();
				array8[ExprUtility.Add((2018297415), (-2018297411))] = ",DescriptionTextID:";
				array8[5] = ((cfg.Cultivation.CCultivationStatus)(this)).DescriptionTextID.ToString();
				array8[6] = ",Invisible:";
				array8[7] = ((cfg.Cultivation.CCultivationStatus)(this)).Invisible.ToString();
				array8[8] = ",Duration:";
				array8[9] = ((cfg.Cultivation.CCultivationStatus)(this)).Duration.ToString();
				array8[10] = ",DurationInvisible:";
				array8[11] = ((cfg.Cultivation.CCultivationStatus)(this)).DurationInvisible.ToString();
				array8[12] = ",Icon:";
				array8[13] = ((cfg.Cultivation.CCultivationStatus)(this)).Icon;
				array8[ExprUtility.Add((1343776737), (-1343776723))] = ",DefaultUnlock:";
				array8[ExprUtility.Xor((2145438344), (2145438343))] = ((cfg.Cultivation.CCultivationStatus)(this)).DefaultUnlock.ToString();
				array8[16] = ",ActionPriority:";
				array8[17] = ((cfg.Cultivation.CCultivationStatus)(this)).ActionPriority.ToString();
				array8[18] = ",StatusType:";
				int num5 = 19;
				CultivateStatusTypeBase cultivateStatusTypeBase2 = ((cfg.Cultivation.CCultivationStatus)(this)).StatusType;
				if (cultivateStatusTypeBase2 == null)
				{
					cultivateStatusTypeBase = cultivateStatusTypeBase2;
					num4 = num5;
					array7 = array8;
					array5 = array8;
					num = 1;
				}
				else
				{
					cultivateStatusTypeBase = cultivateStatusTypeBase2;
					num4 = num5;
					array7 = array8;
					array5 = array8;
					num = 2;
				}
			}
		}

		public string DisplayName()
		{
			return ((cfg.Cultivation.CCultivationStatus)(this)).NameTextID.ToString();
		}
	}
}
