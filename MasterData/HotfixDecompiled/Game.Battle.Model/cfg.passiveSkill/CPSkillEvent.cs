namespace cfg.passiveSkill
{
	[Serializable]
	[Name("", 0)]
	public sealed class CPSkillEvent : BeanBase
	{
		[fsSerializeAs("evt")]
		[LubanName("evt")]
		private cfg.passive.EPSkillEvent __evt;

		[fsSerializeAs("name")]
		[LubanName("name")]
		private string __name;

		[fsSerializeAs("tags")]
		[LubanName("tags")]
		private List<cfg.passive.EPSkillEventTag> __tags;

		public const int __ID__ = -1936048358;

		public cfg.passive.EPSkillEvent Evt
		{
			get
			{
				return __evt;
			}
			set
			{
				__evt = value;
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

		public List<cfg.passive.EPSkillEventTag> Tags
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

		public CPSkillEvent(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
						goto __obf_state_1971_default;
			__obf_state_1971_1:
				{
					cfg.passive.EPSkillEventTag item = (cfg.passive.EPSkillEventTag)((ByteBuf)(_buf)).ReadInt();
					((cfg.passiveSkill.CPSkillEvent)(this)).Tags.Add(item);
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_00ce;
				}
			__obf_state_1971_default:
				base..ctor();
				((cfg.passiveSkill.CPSkillEvent)(this)).Evt = (cfg.passive.EPSkillEvent)(((ByteBuf)(_buf)).ReadInt());
				((cfg.passiveSkill.CPSkillEvent)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((cfg.passiveSkill.CPSkillEvent)(this)).Tags = (List<cfg.passive.EPSkillEventTag>)(new List<cfg.passive.EPSkillEventTag>(num3));
				num2 = 0;
				goto IL_00ce;
			__obf_state_1971_2:
				{
					if (num2 >= num3)
					{
						return;
					}
					goto __obf_state_1971_1;
				}
			IL_00ce:
				goto __obf_state_1971_2;


		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
						goto __obf_state_1972_default;
			__obf_state_1972_1:
				{
					cfg.passive.EPSkillEventTag item = (cfg.passive.EPSkillEventTag)((ByteBuf)(_buf)).ReadInt();
					((cfg.passiveSkill.CPSkillEvent)(this)).Tags.Add(item);
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00c2;
				}
			__obf_state_1972_default:
				((cfg.passiveSkill.CPSkillEvent)(this)).Evt = (cfg.passive.EPSkillEvent)(((ByteBuf)(_buf)).ReadInt());
				((cfg.passiveSkill.CPSkillEvent)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((cfg.passiveSkill.CPSkillEvent)(this)).Tags = (List<cfg.passive.EPSkillEventTag>)(new List<cfg.passive.EPSkillEventTag>(num3));
				num2 = 0;
				goto IL_00c2;
			__obf_state_1972_2:
				{
					if (num2 >= num3)
					{
						return;
					}
					goto __obf_state_1972_1;
				}
			IL_00c2:
				goto __obf_state_1972_2;


		}

		public static CPSkillEvent DeserializeCPSkillEvent(ByteBuf _buf)
		{
			return new CPSkillEvent(_buf);
		}

		public override int GetTypeId()
		{
			return -1936048358;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[7];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ Evt:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.passiveSkill.CPSkillEvent)(this)).Evt.ToString();
			array[2] = ",Name:";
			array[3] = ((cfg.passiveSkill.CPSkillEvent)(this)).Name;
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",Tags:";
			array[5] = StringUtil.CollectionToString((IEnumerable<cfg.passive.EPSkillEventTag>)(((cfg.passiveSkill.CPSkillEvent)(this)).Tags));
			array[6] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((cfg.passiveSkill.CPSkillEvent)(this)).Name.ToString();
		}
	}
}
