namespace cfg.action
{
	[Serializable]
	[Name("", 0)]
	public sealed class CMoveSkill : BeanBase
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

		[fsSerializeAs("Type")]
		[LubanName("Type")]
		private cfg.attackCombo.EMoveSkillType __Type;

		[fsSerializeAs("cd")]
		[LubanName("cd")]
		private float __cd;

		[fsSerializeAs("MinDistance")]
		[LubanName("MinDistance")]
		private FP __MinDistance;

		[fsSerializeAs("MaxDistance")]
		[LubanName("MaxDistance")]
		private FP __MaxDistance;

		[fsSerializeAs("InputList")]
		[LubanName("InputList")]
		private string __InputList;

		[fsSerializeAs("SpChapterList")]
		[LubanName("SpChapterList")]
		private int[] __SpChapterList;

		public const int __ID__ = 1192482485;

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

		public cfg.attackCombo.EMoveSkillType Type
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

		public float Cd
		{
			get
			{
				return __cd;
			}
			set
			{
				__cd = value;
			}
		}

		public FP MinDistance
		{
			get
			{
				return __MinDistance;
			}
			set
			{
				__MinDistance = value;
			}
		}

		public FP MaxDistance
		{
			get
			{
				return __MaxDistance;
			}
			set
			{
				__MaxDistance = value;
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

		public CMoveSkill(ByteBuf _buf)
		{
			int num3 = default;
			int num4 = default;
						goto __obf_state_1884_default;
			__obf_state_1884_1:
				if (num3 < num4)
				{
					goto __obf_state_1884_0;
				}
				return;
			__obf_state_1884_default:
				base..ctor();
				((CMoveSkill)(this)).OwnerID = (((ByteBuf)(_buf)).ReadInt());
				((CMoveSkill)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
				((CMoveSkill)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
				((CMoveSkill)(this)).Type = (cfg.attackCombo.EMoveSkillType)(((ByteBuf)(_buf)).ReadInt());
				((CMoveSkill)(this)).Cd = (((ByteBuf)(_buf)).ReadFloat());
				((CMoveSkill)(this)).MinDistance = (((ByteBuf)(_buf)).ReadFP64());
				((CMoveSkill)(this)).MaxDistance = (((ByteBuf)(_buf)).ReadFP64());
				((CMoveSkill)(this)).InputList = (string)(((ByteBuf)(_buf)).ReadString());
				num4 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((CMoveSkill)(this)).SpChapterList = (new int[num4]);
				num3 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_001a;
			__obf_state_1884_0:
				{
					int num2 = ((ByteBuf)(_buf)).ReadInt();
					((CMoveSkill)(this)).SpChapterList[num3] = num2;
					num3 += 1;
					goto IL_001a;
				}
			IL_001a:
				goto __obf_state_1884_1;


		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1885_default;
			__obf_state_1885_1:
				if (num3 < num2)
				{
					goto __obf_state_1885_0;
				}
				return;
			__obf_state_1885_0:
				{
					int num4 = ((ByteBuf)(_buf)).ReadInt();
					((CMoveSkill)(this)).SpChapterList[num3] = num4;
					num3 = ExprUtility.Add((num3), (1));
					goto IL_0022;
				}
			__obf_state_1885_default:
				{
					((CMoveSkill)(this)).OwnerID = (((ByteBuf)(_buf)).ReadInt());
					((CMoveSkill)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
					((CMoveSkill)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
					((CMoveSkill)(this)).Type = (cfg.attackCombo.EMoveSkillType)(((ByteBuf)(_buf)).ReadInt());
					((CMoveSkill)(this)).Cd = (((ByteBuf)(_buf)).ReadFloat());
					((CMoveSkill)(this)).MinDistance = (((ByteBuf)(_buf)).ReadFP64());
					((CMoveSkill)(this)).MaxDistance = (((ByteBuf)(_buf)).ReadFP64());
					((CMoveSkill)(this)).InputList = (string)(((ByteBuf)(_buf)).ReadString());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CMoveSkill)(this)).SpChapterList = (new int[num2]);
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0022;
				}
			IL_0022:
				goto __obf_state_1885_1;


		}

		public static CMoveSkill DeserializeCMoveSkill(ByteBuf _buf)
		{
			return new CMoveSkill(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Xor((1398058814), (340228491));
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[19];
			array[0] = "{ OwnerID:";
			array[1] = ((CMoveSkill)(this)).OwnerID.ToString();
			array[2] = ",Id:";
			array[3] = ((CMoveSkill)(this)).Id.ToString();
			array[4] = ",Name:";
			array[5] = ((CMoveSkill)(this)).Name;
			array[6] = ",Type:";
			array[7] = ((CMoveSkill)(this)).Type.ToString();
			array[8] = ",Cd:";
			array[9] = ((CMoveSkill)(this)).Cd.ToString();
			array[10] = ",MinDistance:";
			array[ExprUtility.Multiply((-1698596379), (-1555418321))] = ((CMoveSkill)(this)).MinDistance.ToString();
			array[12] = ",MaxDistance:";
			array[13] = ((CMoveSkill)(this)).MaxDistance.ToString();
			array[14] = ",InputList:";
			array[0x7FE0CA88 ^ 2145438343] = ((CMoveSkill)(this)).InputList;
			array[16] = ",SpChapterList:";
			array[17] = StringUtil.CollectionToString((IEnumerable<int>)(((CMoveSkill)(this)).SpChapterList));
			array[18] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((CMoveSkill)(this)).Name.ToString();
		}
	}
}
