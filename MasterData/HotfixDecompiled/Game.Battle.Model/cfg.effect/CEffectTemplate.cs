namespace cfg.effect
{
	[Serializable]
	[Name("", 0)]
	public sealed class CEffectTemplate : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private int __id;

		[fsSerializeAs("battle_point_id")]
		[LubanName("battle_point_id")]
		private int __battle_point_id;

		[fsSerializeAs("sub_skill_effect_map")]
		[LubanName("sub_skill_effect_map")]
		private Dictionary<cfg.skill.ESubSkillType, int> __sub_skill_effect_map;

		public const int __ID__ = 954907121;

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

		public int BattlePointId
		{
			get
			{
				return __battle_point_id;
			}
			set
			{
				__battle_point_id = value;
			}
		}

		public Dictionary<cfg.skill.ESubSkillType, int> SubSkillEffectMap
		{
			get
			{
				return __sub_skill_effect_map;
			}
			set
			{
				__sub_skill_effect_map = value;
			}
		}

		public Dictionary<cfg.skill.ESubSkillType, Effect> SubSkillEffectMap_Ref { get; private set; }

		public CEffectTemplate(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1836_default;
			__obf_state_1836_default:
				base..ctor();
				((CEffectTemplate)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
				((CEffectTemplate)(this)).BattlePointId = (((ByteBuf)(_buf)).ReadInt());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((CEffectTemplate)(this)).SubSkillEffectMap = (Dictionary<cfg.skill.ESubSkillType, int>)(new Dictionary<cfg.skill.ESubSkillType, int>(ExprUtility.Multiply((num3), (3)) / 2));
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_00bf;
			__obf_state_1836_0:
				{
					cfg.skill.ESubSkillType key = (cfg.skill.ESubSkillType)((ByteBuf)(_buf)).ReadInt();
					int value = ((ByteBuf)(_buf)).ReadInt();
					((CEffectTemplate)(this)).SubSkillEffectMap.Add(key, value);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00bf;
				}
			__obf_state_1836_2:
				{
					if (num2 < num3)
					{
						goto __obf_state_1836_0;
					}
					return;
				}
			IL_00bf:
				goto __obf_state_1836_2;


		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1837_default;
			__obf_state_1837_default:
				((CEffectTemplate)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
				((CEffectTemplate)(this)).BattlePointId = (((ByteBuf)(_buf)).ReadInt());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((CEffectTemplate)(this)).SubSkillEffectMap = (Dictionary<cfg.skill.ESubSkillType, int>)(new Dictionary<cfg.skill.ESubSkillType, int>(ExprUtility.Divide((ExprUtility.Multiply((num3), (3))), (2))));
				num2 = 0;
				goto IL_001c;
			__obf_state_1837_0:
				{
					cfg.skill.ESubSkillType key = (cfg.skill.ESubSkillType)((ByteBuf)(_buf)).ReadInt();
					int value = ((ByteBuf)(_buf)).ReadInt();
					((CEffectTemplate)(this)).SubSkillEffectMap.Add(key, value);
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_001c;
				}
			__obf_state_1837_2:
				{
					if (num2 < num3)
					{
						goto __obf_state_1837_0;
					}
					return;
				}
			IL_001c:
				goto __obf_state_1837_2;


		}

		public static CEffectTemplate DeserializeCEffectTemplate(ByteBuf _buf)
		{
			return new CEffectTemplate(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Xor((1421007066), (1817731371));
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				TbEffect tbEffect = (TbEffect)_tables["effect.TbEffect"];
				((CEffectTemplate)(this)).SubSkillEffectMap_Ref = (Dictionary<cfg.skill.ESubSkillType, Effect>)(new Dictionary<cfg.skill.ESubSkillType, Effect>());
				Dictionary<cfg.skill.ESubSkillType, int>.Enumerator enumerator = ((CEffectTemplate)(this)).SubSkillEffectMap.GetEnumerator();
				try
				{
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 0;
								continue;
							}
							break;
						}
						KeyValuePair<cfg.skill.ESubSkillType, int> current = enumerator.Current;
						((CEffectTemplate)(this)).SubSkillEffectMap_Ref.Add(current.Key, ((TbEffect)(tbEffect)).GetOrDefault((current.Value)));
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
		}

		public override string ToString()
		{
			string[] array = new string[7];
			array[0] = "{ Id:";
			array[1] = ((CEffectTemplate)(this)).Id.ToString();
			array[2] = ",BattlePointId:";
			array[3] = ((CEffectTemplate)(this)).BattlePointId.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",SubSkillEffectMap:";
			array[5] = StringUtil.CollectionToString((IDictionary<cfg.skill.ESubSkillType, int>)(((CEffectTemplate)(this)).SubSkillEffectMap));
			array[6] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
