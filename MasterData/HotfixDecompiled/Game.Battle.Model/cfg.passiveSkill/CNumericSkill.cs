namespace cfg.passiveSkill
{
	[Serializable]
	public sealed class CNumericSkill : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private int __id;

		[fsSerializeAs("vTypeID")]
		[LubanName("vTypeID")]
		private int __vTypeID;

		[fsSerializeAs("styleID")]
		[LubanName("styleID")]
		private int __styleID;

		[fsSerializeAs("unlockValue")]
		[LubanName("unlockValue")]
		private int __unlockValue;

		[fsSerializeAs("TypedName")]
		[LubanName("TypedName")]
		private string __TypedName;

		[fsSerializeAs("name")]
		[LubanName("name")]
		private string __name;

		[fsSerializeAs("descID")]
		[LubanName("descID")]
		private int __descID;

		[fsSerializeAs("BattleDescID")]
		[LubanName("BattleDescID")]
		private int __BattleDescID;

		[fsSerializeAs("icon")]
		[LubanName("icon")]
		private string __icon;

		[fsSerializeAs("num")]
		[LubanName("num")]
		private List<NumGroup> __num;

		[fsSerializeAs("pSkillID")]
		[LubanName("pSkillID")]
		private int __pSkillID;

		[fsSerializeAs("pSkillLevel")]
		[LubanName("pSkillLevel")]
		private int __pSkillLevel;

		[fsSerializeAs("bSuperSkill")]
		[LubanName("bSuperSkill")]
		private bool __bSuperSkill;

		[fsSerializeAs("IconType")]
		[LubanName("IconType")]
		private SkillIconType __IconType;

		[fsSerializeAs("VideoPath")]
		[LubanName("VideoPath")]
		private string __VideoPath;

		[fsSerializeAs("DetailID")]
		[LubanName("DetailID")]
		private int __DetailID;

		[fsSerializeAs("Default")]
		[LubanName("Default")]
		private bool __Default;

		[fsSerializeAs("GroupID")]
		[LubanName("GroupID")]
		private int __GroupID;

		[fsSerializeAs("NumericStarInterval")]
		[LubanName("NumericStarInterval")]
		private int __NumericStarInterval;

		[fsSerializeAs("NumOtherCoreboxCharacters")]
		[LubanName("NumOtherCoreboxCharacters")]
		private bool __NumOtherCoreboxCharacters;

		public const int __ID__ = 1460038563;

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
				return __styleID;
			}
			set
			{
				__styleID = value;
			}
		}

		public int UnlockValue
		{
			get
			{
				return __unlockValue;
			}
			set
			{
				__unlockValue = value;
			}
		}

		public string TypedName
		{
			get
			{
				return __TypedName;
			}
			set
			{
				__TypedName = value;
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

		public int DescID
		{
			get
			{
				return __descID;
			}
			set
			{
				__descID = value;
			}
		}

		public int BattleDescID
		{
			get
			{
				return __BattleDescID;
			}
			set
			{
				__BattleDescID = value;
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

		public List<NumGroup> Num
		{
			get
			{
				return __num;
			}
			set
			{
				__num = value;
			}
		}

		public int PSkillID
		{
			get
			{
				return __pSkillID;
			}
			set
			{
				__pSkillID = value;
			}
		}

		public int PSkillLevel
		{
			get
			{
				return __pSkillLevel;
			}
			set
			{
				__pSkillLevel = value;
			}
		}

		public bool BSuperSkill
		{
			get
			{
				return __bSuperSkill;
			}
			set
			{
				__bSuperSkill = value;
			}
		}

		public SkillIconType IconType
		{
			get
			{
				return __IconType;
			}
			set
			{
				__IconType = value;
			}
		}

		public string VideoPath
		{
			get
			{
				return __VideoPath;
			}
			set
			{
				__VideoPath = value;
			}
		}

		public int DetailID
		{
			get
			{
				return __DetailID;
			}
			set
			{
				__DetailID = value;
			}
		}

		public bool Default
		{
			get
			{
				return __Default;
			}
			set
			{
				__Default = value;
			}
		}

		public int GroupID
		{
			get
			{
				return __GroupID;
			}
			set
			{
				__GroupID = value;
			}
		}

		public int NumericStarInterval
		{
			get
			{
				return __NumericStarInterval;
			}
			set
			{
				__NumericStarInterval = value;
			}
		}

		public bool NumOtherCoreboxCharacters
		{
			get
			{
				return __NumOtherCoreboxCharacters;
			}
			set
			{
				__NumOtherCoreboxCharacters = value;
			}
		}

		public CNumericSkill(ByteBuf _buf)
		{
			int num = 3;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					base..ctor();
					((cfg.passiveSkill.CNumericSkill)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
					((cfg.passiveSkill.CNumericSkill)(this)).VTypeID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.passiveSkill.CNumericSkill)(this)).StyleID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.passiveSkill.CNumericSkill)(this)).UnlockValue = (((ByteBuf)(_buf)).ReadInt());
					((cfg.passiveSkill.CNumericSkill)(this)).TypedName = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.passiveSkill.CNumericSkill)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.passiveSkill.CNumericSkill)(this)).DescID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.passiveSkill.CNumericSkill)(this)).BattleDescID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.passiveSkill.CNumericSkill)(this)).Icon = (string)(((ByteBuf)(_buf)).ReadString());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.passiveSkill.CNumericSkill)(this)).Num = (List<cfg.passiveSkill.NumGroup>)(new List<NumGroup>(num3));
					num2 = 0;
					goto IL_001e;
				case 1:
				{
					NumGroup item = cfg.passiveSkill.NumGroup.DeserializeNumGroup((ByteBuf)(_buf));
					((cfg.passiveSkill.CNumericSkill)(this)).Num.Add(item);
					num2 = ExprUtility.Add((num2), (1));
					goto IL_001e;
				}
				case 0:
					num = ((num2 >= num3) ? 2 : 1);
					break;
				case 2:
					{
						((cfg.passiveSkill.CNumericSkill)(this)).PSkillID = (((ByteBuf)(_buf)).ReadInt());
						((cfg.passiveSkill.CNumericSkill)(this)).PSkillLevel = (((ByteBuf)(_buf)).ReadInt());
						((cfg.passiveSkill.CNumericSkill)(this)).BSuperSkill = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						((cfg.passiveSkill.CNumericSkill)(this)).IconType = (cfg.passiveSkill.SkillIconType)(((ByteBuf)(_buf)).ReadInt());
						((cfg.passiveSkill.CNumericSkill)(this)).VideoPath = (string)(((ByteBuf)(_buf)).ReadString());
						((cfg.passiveSkill.CNumericSkill)(this)).DetailID = (((ByteBuf)(_buf)).ReadInt());
						((cfg.passiveSkill.CNumericSkill)(this)).Default = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						((cfg.passiveSkill.CNumericSkill)(this)).GroupID = (((ByteBuf)(_buf)).ReadInt());
						((cfg.passiveSkill.CNumericSkill)(this)).NumericStarInterval = (((ByteBuf)(_buf)).ReadInt());
						((cfg.passiveSkill.CNumericSkill)(this)).NumOtherCoreboxCharacters = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						return;
					}
					IL_001e:
					num = 0;
					break;
				}
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 3;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((num3 >= num2) ? 0 : 1);
					break;
				case 1:
				{
					NumGroup item = cfg.passiveSkill.NumGroup.DeserializeNumGroup((ByteBuf)(_buf));
					((cfg.passiveSkill.CNumericSkill)(this)).Num.Add(item);
					num3 += 1;
					goto IL_0034;
				}
				default:
					((cfg.passiveSkill.CNumericSkill)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
					((cfg.passiveSkill.CNumericSkill)(this)).VTypeID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.passiveSkill.CNumericSkill)(this)).StyleID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.passiveSkill.CNumericSkill)(this)).UnlockValue = (((ByteBuf)(_buf)).ReadInt());
					((cfg.passiveSkill.CNumericSkill)(this)).TypedName = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.passiveSkill.CNumericSkill)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.passiveSkill.CNumericSkill)(this)).DescID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.passiveSkill.CNumericSkill)(this)).BattleDescID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.passiveSkill.CNumericSkill)(this)).Icon = (string)(((ByteBuf)(_buf)).ReadString());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.passiveSkill.CNumericSkill)(this)).Num = (List<cfg.passiveSkill.NumGroup>)(new List<NumGroup>(num2));
					num3 = 0;
					goto IL_0034;
				case 0:
					{
						((cfg.passiveSkill.CNumericSkill)(this)).PSkillID = (((ByteBuf)(_buf)).ReadInt());
						((cfg.passiveSkill.CNumericSkill)(this)).PSkillLevel = (((ByteBuf)(_buf)).ReadInt());
						((cfg.passiveSkill.CNumericSkill)(this)).BSuperSkill = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						((cfg.passiveSkill.CNumericSkill)(this)).IconType = (cfg.passiveSkill.SkillIconType)(((ByteBuf)(_buf)).ReadInt());
						((cfg.passiveSkill.CNumericSkill)(this)).VideoPath = (string)(((ByteBuf)(_buf)).ReadString());
						((cfg.passiveSkill.CNumericSkill)(this)).DetailID = (((ByteBuf)(_buf)).ReadInt());
						((cfg.passiveSkill.CNumericSkill)(this)).Default = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						((cfg.passiveSkill.CNumericSkill)(this)).GroupID = (((ByteBuf)(_buf)).ReadInt());
						((cfg.passiveSkill.CNumericSkill)(this)).NumericStarInterval = (((ByteBuf)(_buf)).ReadInt());
						((cfg.passiveSkill.CNumericSkill)(this)).NumOtherCoreboxCharacters = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						return;
					}
					IL_0034:
					num = 2;
					break;
				}
			}
		}

		public static CNumericSkill DeserializeCNumericSkill(ByteBuf _buf)
		{
			return new CNumericSkill(_buf);
		}

		public override int GetTypeId()
		{
			return 1460038563;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<NumGroup>.Enumerator enumerator = ((cfg.passiveSkill.CNumericSkill)(this)).Num.GetEnumerator();
				try
				{
					NumGroup numGroup = default;
					while (true)
					{
						int num = 3;
						while (true)
						{
							switch (num)
							{
							case 0:
								break;
							case 2:
								((cfg.passiveSkill.NumGroup)(numGroup)).Resolve((Dictionary<string, object>)(_tables));
								break;
							case 3:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 1;
								continue;
							default:
							{
								NumGroup current = enumerator.Current;
								if (current == null)
								{
									numGroup = current;
									num = 0;
								}
								else
								{
									numGroup = current;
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

		public void TranslateText(Func<string, string, string> translator)
		{
			switch (0)
			{
			default:
			{
				List<NumGroup>.Enumerator enumerator = ((cfg.passiveSkill.CNumericSkill)(this)).Num.GetEnumerator();
				try
				{
					NumGroup numGroup = default;
					while (true)
					{
						int num = 3;
						while (true)
						{
							switch (num)
							{
							case 0:
								((cfg.passiveSkill.NumGroup)(numGroup)).TranslateText((Func<string, string, string>)(translator));
								break;
							case 2:
								break;
							case 3:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 1;
								continue;
							default:
							{
								NumGroup current = enumerator.Current;
								if (current == null)
								{
									numGroup = current;
									num = 2;
								}
								else
								{
									numGroup = current;
									num = 0;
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
			string[] array = new string[41];
			array[0] = "{ Id:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.passiveSkill.CNumericSkill)(this)).Id.ToString();
			array[2] = ",VTypeID:";
			array[3] = ((cfg.passiveSkill.CNumericSkill)(this)).VTypeID.ToString();
			array[4] = ",StyleID:";
			array[5] = ((cfg.passiveSkill.CNumericSkill)(this)).StyleID.ToString();
			array[6] = ",UnlockValue:";
			array[7] = ((cfg.passiveSkill.CNumericSkill)(this)).UnlockValue.ToString();
			array[8] = ",TypedName:";
			array[9] = ((cfg.passiveSkill.CNumericSkill)(this)).TypedName;
			array[10] = ",Name:";
			array[11] = ((cfg.passiveSkill.CNumericSkill)(this)).Name;
			array[12] = ",DescID:";
			array[13] = ((cfg.passiveSkill.CNumericSkill)(this)).DescID.ToString();
			array[14] = ",BattleDescID:";
			array[0x7FE0CA88 ^ 2145438343] = ((cfg.passiveSkill.CNumericSkill)(this)).BattleDescID.ToString();
			array[16] = ",Icon:";
			array[17] = ((cfg.passiveSkill.CNumericSkill)(this)).Icon;
			array[18] = ",Num:";
			array[19] = StringUtil.CollectionToString((IEnumerable<cfg.passiveSkill.NumGroup>)(((cfg.passiveSkill.CNumericSkill)(this)).Num));
			array[ExprUtility.Multiply((-875938825), (1760768908))] = ",PSkillID:";
			array[21] = ((cfg.passiveSkill.CNumericSkill)(this)).PSkillID.ToString();
			array[22] = ",PSkillLevel:";
			array[23] = ((cfg.passiveSkill.CNumericSkill)(this)).PSkillLevel.ToString();
			array[24] = ",BSuperSkill:";
			array[25] = ((cfg.passiveSkill.CNumericSkill)(this)).BSuperSkill.ToString();
			array[26] = ",IconType:";
			array[0x663CB294 ^ 1715253903] = ((cfg.passiveSkill.CNumericSkill)(this)).IconType.ToString();
			array[28] = ",VideoPath:";
			array[29] = ((cfg.passiveSkill.CNumericSkill)(this)).VideoPath;
			array[0x23965891 ^ 597055631] = ",DetailID:";
			array[31] = ((cfg.passiveSkill.CNumericSkill)(this)).DetailID.ToString();
			array[32] = ",Default:";
			array[ExprUtility.Add((-1712765078), (1712765111))] = ((cfg.passiveSkill.CNumericSkill)(this)).Default.ToString();
			array[34] = ",GroupID:";
			array[ExprUtility.Multiply((-1468429859), (1466438143))] = ((cfg.passiveSkill.CNumericSkill)(this)).GroupID.ToString();
			array[36] = ",NumericStarInterval:";
			array[37] = ((cfg.passiveSkill.CNumericSkill)(this)).NumericStarInterval.ToString();
			array[38] = ",NumOtherCoreboxCharacters:";
			array[ExprUtility.Add((211491680), (-211491641))] = ((cfg.passiveSkill.CNumericSkill)(this)).NumOtherCoreboxCharacters.ToString();
			array[40] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((cfg.passiveSkill.CNumericSkill)(this)).TypedName.ToString();
		}
	}
}
