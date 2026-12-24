namespace cfg.character
{
	[Serializable]
	[Name("", 0)]
	public sealed class CSkillBind : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private int __id;

		[fsSerializeAs("skill_map")]
		[LubanName("skill_map")]
		private Dictionary<cfg.skill.ESkillBindType, int> __skill_map;

		public const int __ID__ = 1032752400;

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

		public cfg.unit.CUnit Id_Ref { get; private set; }

		public Dictionary<cfg.skill.ESkillBindType, int> SkillMap
		{
			get
			{
				return __skill_map;
			}
			set
			{
				__skill_map = value;
			}
		}

		public CSkillBind(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1915_default;
			__obf_state_1915_default:
				base..ctor();
				((CSkillBind)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((CSkillBind)(this)).SkillMap = (Dictionary<cfg.skill.ESkillBindType, int>)(new Dictionary<cfg.skill.ESkillBindType, int>(ExprUtility.Divide((ExprUtility.Multiply((num3), (3))), (2))));
				num2 = 0;
				goto IL_001c;
			__obf_state_1915_1:
				{
					cfg.skill.ESkillBindType key = (cfg.skill.ESkillBindType)((ByteBuf)(_buf)).ReadInt();
					int value = ((ByteBuf)(_buf)).ReadInt();
					((CSkillBind)(this)).SkillMap.Add(key, value);
					num2 = ExprUtility.Add((num2), (1));
					goto IL_001c;
				}
			__obf_state_1915_2:
				{
					if (num2 >= num3)
					{
						return;
					}
					goto __obf_state_1915_1;
				}
			IL_001c:
				goto __obf_state_1915_2;


		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
						goto __obf_state_1916_default;
			__obf_state_1916_1:
				{
					cfg.skill.ESkillBindType key = (cfg.skill.ESkillBindType)((ByteBuf)(_buf)).ReadInt();
					int value = ((ByteBuf)(_buf)).ReadInt();
					((CSkillBind)(this)).SkillMap.Add(key, value);
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00cb;
				}
			__obf_state_1916_default:
				((CSkillBind)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((CSkillBind)(this)).SkillMap = (Dictionary<cfg.skill.ESkillBindType, int>)(new Dictionary<cfg.skill.ESkillBindType, int>(ExprUtility.Multiply((num3), (3)) / 2));
				num2 = 0;
				goto IL_00cb;
			__obf_state_1916_0:
				{
					if (num2 >= num3)
					{
						return;
					}
					goto __obf_state_1916_1;
				}
			IL_00cb:
				goto __obf_state_1916_0;


		}

		public static CSkillBind DeserializeCSkillBind(ByteBuf _buf)
		{
			return new CSkillBind(_buf);
		}

		public override int GetTypeId()
		{
			return 1032752400;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			((CSkillBind)(this)).Id_Ref = (cfg.unit.CUnit)(((TbCharacter)(_tables["character.TbCharacter"] as TbCharacter)).GetOrDefault((((CSkillBind)(this)).Id)));
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[5];
			array[0] = "{ Id:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((CSkillBind)(this)).Id.ToString();
			array[2] = ",SkillMap:";
			array[3] = StringUtil.CollectionToString((IDictionary<cfg.skill.ESkillBindType, int>)(((CSkillBind)(this)).SkillMap));
			array[4] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
