namespace cfg.token
{
	[Serializable]
	[Name("", 0)]
	public sealed class CToken : BeanBase
	{
		[fsSerializeAs("Type")]
		[LubanName("Type")]
		private ETokenType __Type;

		[fsSerializeAs("State")]
		[LubanName("State")]
		private int __State;

		[fsSerializeAs("Icon")]
		[LubanName("Icon")]
		private string __Icon;

		[fsSerializeAs("Name")]
		[LubanName("Name")]
		private string __Name;

		[fsSerializeAs("Desc")]
		[LubanName("Desc")]
		private string __Desc;

		[fsSerializeAs("bInherit")]
		[LubanName("bInherit")]
		private bool __bInherit;

		[fsSerializeAs("tokenFlag")]
		[LubanName("tokenFlag")]
		private ETokenFlag __tokenFlag;

		[fsSerializeAs("HoldNum")]
		[LubanName("HoldNum")]
		private cfg.numeric.ENumericId __HoldNum;

		[fsSerializeAs("ActiveNum")]
		[LubanName("ActiveNum")]
		private cfg.numeric.ENumericId __ActiveNum;

		[fsSerializeAs("CostNum")]
		[LubanName("CostNum")]
		private cfg.numeric.ENumericId __CostNum;

		[fsSerializeAs("Max")]
		[LubanName("Max")]
		private int __Max;

		[fsSerializeAs("Target")]
		[LubanName("Target")]
		private ETokenTarget __Target;

		[fsSerializeAs("num")]
		[LubanName("num")]
		private List<cfg.passiveSkill.NumGroup> __num;

		[fsSerializeAs("pSkill")]
		[LubanName("pSkill")]
		private int __pSkill;

		public const int __ID__ = 1084419339;

		public bool IsCharacterSpecial => ((uint)((cfg.token.CToken)(this)).TokenFlag & (uint)16) > (uint)(0);

		public bool IsTeamToken => (uint)ExprUtility.And(((int)((cfg.token.CToken)(this)).TokenFlag), (32)) > (uint)ExprUtility.Multiply((-1691519837), (0));

		public ETokenType Type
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

		public int State
		{
			get
			{
				return __State;
			}
			set
			{
				__State = value;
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

		public string Name
		{
			get
			{
				return __Name;
			}
			set
			{
				__Name = value;
			}
		}

		public string Desc
		{
			get
			{
				return __Desc;
			}
			set
			{
				__Desc = value;
			}
		}

		public bool BInherit
		{
			get
			{
				return __bInherit;
			}
			set
			{
				__bInherit = value;
			}
		}

		public ETokenFlag TokenFlag
		{
			get
			{
				return __tokenFlag;
			}
			set
			{
				__tokenFlag = value;
			}
		}

		public cfg.numeric.ENumericId HoldNum
		{
			get
			{
				return __HoldNum;
			}
			set
			{
				__HoldNum = value;
			}
		}

		public cfg.numeric.ENumericId ActiveNum
		{
			get
			{
				return __ActiveNum;
			}
			set
			{
				__ActiveNum = value;
			}
		}

		public cfg.numeric.ENumericId CostNum
		{
			get
			{
				return __CostNum;
			}
			set
			{
				__CostNum = value;
			}
		}

		public int Max
		{
			get
			{
				return __Max;
			}
			set
			{
				__Max = value;
			}
		}

		public ETokenTarget Target
		{
			get
			{
				return __Target;
			}
			set
			{
				__Target = value;
			}
		}

		public List<cfg.passiveSkill.NumGroup> Num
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

		public int PSkill
		{
			get
			{
				return __pSkill;
			}
			set
			{
				__pSkill = value;
			}
		}

		public CToken(ByteBuf _buf)
		{
			int num = 2;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					base..ctor();
					((cfg.token.CToken)(this)).Type = (cfg.token.ETokenType)(((ByteBuf)(_buf)).ReadInt());
					((cfg.token.CToken)(this)).State = (((ByteBuf)(_buf)).ReadInt());
					((cfg.token.CToken)(this)).Icon = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.token.CToken)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.token.CToken)(this)).Desc = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.token.CToken)(this)).BInherit = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					((cfg.token.CToken)(this)).TokenFlag = (cfg.token.ETokenFlag)(((ByteBuf)(_buf)).ReadInt());
					((cfg.token.CToken)(this)).HoldNum = (cfg.numeric.ENumericId)(((ByteBuf)(_buf)).ReadInt());
					((cfg.token.CToken)(this)).ActiveNum = (cfg.numeric.ENumericId)(((ByteBuf)(_buf)).ReadInt());
					((cfg.token.CToken)(this)).CostNum = (cfg.numeric.ENumericId)(((ByteBuf)(_buf)).ReadInt());
					((cfg.token.CToken)(this)).Max = (((ByteBuf)(_buf)).ReadInt());
					((cfg.token.CToken)(this)).Target = (cfg.token.ETokenTarget)(((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.token.CToken)(this)).Num = (List<cfg.passiveSkill.NumGroup>)(new List<cfg.passiveSkill.NumGroup>(num3));
					num2 = 0;
					goto IL_0172;
				case 3:
					num = ((num2 >= num3) ? 0 : 1);
					break;
				case 1:
				{
					cfg.passiveSkill.NumGroup item = cfg.passiveSkill.NumGroup.DeserializeNumGroup((ByteBuf)(_buf));
					((cfg.token.CToken)(this)).Num.Add(item);
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0172;
				}
				case 0:
					{
						((cfg.token.CToken)(this)).PSkill = (((ByteBuf)(_buf)).ReadInt());
						return;
					}
					IL_0172:
					num = 3;
					break;
				}
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 0;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					((cfg.token.CToken)(this)).Type = (cfg.token.ETokenType)(((ByteBuf)(_buf)).ReadInt());
					((cfg.token.CToken)(this)).State = (((ByteBuf)(_buf)).ReadInt());
					((cfg.token.CToken)(this)).Icon = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.token.CToken)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.token.CToken)(this)).Desc = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.token.CToken)(this)).BInherit = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					((cfg.token.CToken)(this)).TokenFlag = (cfg.token.ETokenFlag)(((ByteBuf)(_buf)).ReadInt());
					((cfg.token.CToken)(this)).HoldNum = (cfg.numeric.ENumericId)(((ByteBuf)(_buf)).ReadInt());
					((cfg.token.CToken)(this)).ActiveNum = (cfg.numeric.ENumericId)(((ByteBuf)(_buf)).ReadInt());
					((cfg.token.CToken)(this)).CostNum = (cfg.numeric.ENumericId)(((ByteBuf)(_buf)).ReadInt());
					((cfg.token.CToken)(this)).Max = (((ByteBuf)(_buf)).ReadInt());
					((cfg.token.CToken)(this)).Target = (cfg.token.ETokenTarget)(((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.token.CToken)(this)).Num = (List<cfg.passiveSkill.NumGroup>)(new List<cfg.passiveSkill.NumGroup>(num3));
					num2 = 0;
					goto IL_0161;
				case 3:
					num = ((num2 < num3) ? 1 : 2);
					break;
				case 1:
				{
					cfg.passiveSkill.NumGroup item = cfg.passiveSkill.NumGroup.DeserializeNumGroup((ByteBuf)(_buf));
					((cfg.token.CToken)(this)).Num.Add(item);
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0161;
				}
				case 2:
					{
						((cfg.token.CToken)(this)).PSkill = (((ByteBuf)(_buf)).ReadInt());
						return;
					}
					IL_0161:
					num = 3;
					break;
				}
			}
		}

		public static CToken DeserializeCToken(ByteBuf _buf)
		{
			return new CToken(_buf);
		}

		public override int GetTypeId()
		{
			return 1084419339;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<cfg.passiveSkill.NumGroup>.Enumerator enumerator = ((cfg.token.CToken)(this)).Num.GetEnumerator();
				try
				{
					cfg.passiveSkill.NumGroup numGroup = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 3:
								break;
							case 1:
								((cfg.passiveSkill.NumGroup)(numGroup)).Resolve((Dictionary<string, object>)(_tables));
								break;
							default:
							{
								cfg.passiveSkill.NumGroup current = enumerator.Current;
								if (current == null)
								{
									numGroup = current;
									num = 3;
								}
								else
								{
									numGroup = current;
									num = 1;
								}
								continue;
							}
							case 0:
								if (enumerator.MoveNext())
								{
									num = 2;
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
				List<cfg.passiveSkill.NumGroup>.Enumerator enumerator = ((cfg.token.CToken)(this)).Num.GetEnumerator();
				try
				{
					cfg.passiveSkill.NumGroup numGroup = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								return;
							default:
							{
								cfg.passiveSkill.NumGroup current = enumerator.Current;
								if (current == null)
								{
									numGroup = current;
									num = 3;
								}
								else
								{
									numGroup = current;
									num = 2;
								}
								continue;
							}
							case 3:
								break;
							case 2:
								((cfg.passiveSkill.NumGroup)(numGroup)).TranslateText((Func<string, string, string>)(translator));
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
			string[] array = new string[29];
			array[0] = "{ Type:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.token.CToken)(this)).Type.ToString();
			array[2] = ",State:";
			array[3] = ((cfg.token.CToken)(this)).State.ToString();
			array[4] = ",Icon:";
			array[5] = ((cfg.token.CToken)(this)).Icon;
			array[6] = ",Name:";
			array[7] = ((cfg.token.CToken)(this)).Name;
			array[8] = ",Desc:";
			array[9] = ((cfg.token.CToken)(this)).Desc;
			array[10] = ",BInherit:";
			array[11] = ((cfg.token.CToken)(this)).BInherit.ToString();
			array[ExprUtility.Xor((-2121671537), (-2121671549))] = ",TokenFlag:";
			array[13] = ((cfg.token.CToken)(this)).TokenFlag.ToString();
			array[14] = ",HoldNum:";
			array[0x7FE0CA88 ^ 2145438343] = ((cfg.token.CToken)(this)).HoldNum.ToString();
			array[16] = ",ActiveNum:";
			array[17] = ((cfg.token.CToken)(this)).ActiveNum.ToString();
			array[18] = ",CostNum:";
			array[19] = ((cfg.token.CToken)(this)).CostNum.ToString();
			array[20] = ",Max:";
			array[ExprUtility.Add((-225272162), (225272183))] = ((cfg.token.CToken)(this)).Max.ToString();
			array[ExprUtility.Multiply((-1705688535), (-2088206810))] = ",Target:";
			array[23] = ((cfg.token.CToken)(this)).Target.ToString();
			array[ExprUtility.Xor((-1461353317), (-1461353341))] = ",Num:";
			array[25] = StringUtil.CollectionToString((IEnumerable<cfg.passiveSkill.NumGroup>)(((cfg.token.CToken)(this)).Num));
			array[26] = ",PSkill:";
			array[ExprUtility.Xor((1715253908), (1715253903))] = ((cfg.token.CToken)(this)).PSkill.ToString();
			array[28] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((cfg.token.CToken)(this)).Name.ToString();
		}
	}
}
