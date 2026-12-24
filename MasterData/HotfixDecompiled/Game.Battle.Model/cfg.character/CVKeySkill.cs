namespace cfg.character
{
	[Serializable]
	[Name("", 0)]
	public sealed class CVKeySkill : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private int __id;

		[fsSerializeAs("skill_map")]
		[LubanName("skill_map")]
		private Dictionary<EInputKey, int> __skill_map;

		public const int __ID__ = 1065265322;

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

		public Dictionary<EInputKey, int> SkillMap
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

		public CVKeySkill(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (num2 >= num3)
					{
						return;
					}
					num = 1;
					continue;
				default:
					base..ctor();
					((CVKeySkill)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CVKeySkill)(this)).SkillMap = (Dictionary<EInputKey, int>)(new Dictionary<EInputKey, int>(num3 * 3 / 2));
					num2 = 0;
					break;
				case 1:
				{
					EInputKey key = (EInputKey)((ByteBuf)(_buf)).ReadInt();
					int value = ((ByteBuf)(_buf)).ReadInt();
					((CVKeySkill)(this)).SkillMap.Add(key, value);
					num2 += 1;
					break;
				}
				}
				num = 0;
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
				case 1:
					if (num3 < num2)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
				{
					EInputKey key = (EInputKey)((ByteBuf)(_buf)).ReadInt();
					int value = ((ByteBuf)(_buf)).ReadInt();
					((CVKeySkill)(this)).SkillMap.Add(key, value);
					num3 += 1;
					break;
				}
				default:
					((CVKeySkill)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CVKeySkill)(this)).SkillMap = (Dictionary<EInputKey, int>)(new Dictionary<EInputKey, int>(num2 * 3 / 2));
					num3 = ExprUtility.Multiply((-1691519837), (0));
					break;
				}
				num = 1;
			}
		}

		public static CVKeySkill DeserializeCVKeySkill(ByteBuf _buf)
		{
			return new CVKeySkill(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Multiply((1036502269), (972533874));
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			((CVKeySkill)(this)).Id_Ref = (cfg.unit.CUnit)(((TbCharacter)(_tables["character.TbCharacter"] as TbCharacter)).GetOrDefault((((CVKeySkill)(this)).Id)));
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[5];
			array[0] = "{ Id:";
			array[1] = ((CVKeySkill)(this)).Id.ToString();
			array[2] = ",SkillMap:";
			array[3] = StringUtil.CollectionToString((IDictionary<EInputKey, int>)(((CVKeySkill)(this)).SkillMap));
			array[4] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
