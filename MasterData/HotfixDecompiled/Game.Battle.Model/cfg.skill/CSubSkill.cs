namespace cfg.skill
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	public sealed class CSubSkill : BeanBase, IMemoryPackable<CSubSkill>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CSubSkillFormatter : MemoryPackFormatter<CSubSkill>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CSubSkill value)
			{
				CSubSkill.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CSubSkill value)
			{
				CSubSkill.Deserialize(ref reader, ref value);
			}
		}

		[UnityEngine.Header("基础信息")]
		[MemoryPackOrder(0)]
		[fsSerializeAs("name")]
		[LubanName("name")]
		private string __name;

		[MemoryPackOrder(1)]
		[fsSerializeAs("skillTag")]
		[LubanName("skillTag")]
		private ESkillBindType __skillTag;

		[MemoryPackOrder(2)]
		[fsSerializeAs("move_type")]
		[LubanName("move_type")]
		private EMoveType __move_type;

		[MemoryPackOrder(19)]
		[fsSerializeAs("dmg_type")]
		[LubanName("dmg_type")]
		private int __dmg_type;

		[MemoryPackOrder(3)]
		[fsSerializeAs("break_parry_hit_times")]
		[LubanName("break_parry_hit_times")]
		private int __break_parry_hit_times;

		[MemoryPackOrder(4)]
		[fsSerializeAs("dmg_per_hit")]
		[LubanName("dmg_per_hit")]
		private int __dmg_per_hit;

		[ExcelCellLength(3)]
		[MemoryPackOrder(18)]
		[fsSerializeAs("args")]
		[LubanName("args")]
		private List<cfg.common.BParam> __args;

		[MemoryPackOrder(17)]
		[fsSerializeAs("effect_ignore_hitbox")]
		[LubanName("effect_ignore_hitbox")]
		private bool __effect_ignore_hitbox;

		[MemoryPackOrder(6)]
		[fsSerializeAs("effect_angle_x")]
		[LubanName("effect_angle_x")]
		private int __effect_angle_x;

		[MemoryPackOrder(7)]
		[fsSerializeAs("effect_angle_y")]
		[LubanName("effect_angle_y")]
		private int __effect_angle_y;

		[MemoryPackOrder(8)]
		[fsSerializeAs("effect_angle_z")]
		[LubanName("effect_angle_z")]
		private int __effect_angle_z;

		[MemoryPackOrder(14)]
		[fsSerializeAs("effect_offset_x")]
		[LubanName("effect_offset_x")]
		private FP __effect_offset_x;

		[MemoryPackOrder(15)]
		[fsSerializeAs("effect_offset_y")]
		[LubanName("effect_offset_y")]
		private FP __effect_offset_y;

		[MemoryPackOrder(16)]
		[fsSerializeAs("effect_offset_z")]
		[LubanName("effect_offset_z")]
		private FP __effect_offset_z;

		[ExcelInLine(";")]
		[UnityEngine.Header("受击行为")]
		[MemoryPackOrder(9)]
		[fsSerializeAs("doge_types")]
		[LubanName("dodge_types")]
		private List<EDodgeType> __dodge_types;

		[ExcelInLine(";")]
		[MemoryPackOrder(10)]
		[fsSerializeAs("change_def_types")]
		[LubanName("change_def_types")]
		private List<int> __change_def_types;

		[SerializeField]
		[MemoryPackOrder(11)]
		[fsSerializeAs("param0")]
		[LubanName("param0")]
		private CSubSkillParam __param0;

		[SerializeField]
		[MemoryPackOrder(12)]
		[fsSerializeAs("param1")]
		[LubanName("param1")]
		private CSubSkillParam __param1;

		[SerializeField]
		[MemoryPackOrder(13)]
		[fsSerializeAs("param2")]
		[LubanName("param2")]
		private CSubSkillParam __param2;

		public const int __ID__ = -490495497;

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

		public ESkillBindType SkillTag
		{
			get
			{
				return __skillTag;
			}
			set
			{
				__skillTag = value;
			}
		}

		public EMoveType MoveType
		{
			get
			{
				return __move_type;
			}
			set
			{
				__move_type = value;
			}
		}

		public int DmgType
		{
			get
			{
				return __dmg_type;
			}
			set
			{
				__dmg_type = value;
			}
		}

		public int BreakParryHitTimes
		{
			get
			{
				return __break_parry_hit_times;
			}
			set
			{
				__break_parry_hit_times = value;
			}
		}

		public int DmgPerHit
		{
			get
			{
				return __dmg_per_hit;
			}
			set
			{
				__dmg_per_hit = value;
			}
		}

		public List<cfg.common.BParam> Args
		{
			get
			{
				return __args;
			}
			set
			{
				__args = value;
			}
		}

		public bool EffectIgnoreHitbox
		{
			get
			{
				return __effect_ignore_hitbox;
			}
			set
			{
				__effect_ignore_hitbox = value;
			}
		}

		public int EffectAngleX
		{
			get
			{
				return __effect_angle_x;
			}
			set
			{
				__effect_angle_x = value;
			}
		}

		public int EffectAngleY
		{
			get
			{
				return __effect_angle_y;
			}
			set
			{
				__effect_angle_y = value;
			}
		}

		public int EffectAngleZ
		{
			get
			{
				return __effect_angle_z;
			}
			set
			{
				__effect_angle_z = value;
			}
		}

		public FP EffectOffsetX
		{
			get
			{
				return __effect_offset_x;
			}
			set
			{
				__effect_offset_x = value;
			}
		}

		public FP EffectOffsetY
		{
			get
			{
				return __effect_offset_y;
			}
			set
			{
				__effect_offset_y = value;
			}
		}

		public FP EffectOffsetZ
		{
			get
			{
				return __effect_offset_z;
			}
			set
			{
				__effect_offset_z = value;
			}
		}

		public List<EDodgeType> DodgeTypes
		{
			get
			{
				return __dodge_types;
			}
			set
			{
				__dodge_types = value;
			}
		}

		public List<int> ChangeDefTypes
		{
			get
			{
				return __change_def_types;
			}
			set
			{
				__change_def_types = value;
			}
		}

		public CSubSkillParam Param0
		{
			get
			{
				return __param0;
			}
			set
			{
				__param0 = value;
			}
		}

		public CSubSkillParam Param1
		{
			get
			{
				return __param1;
			}
			set
			{
				__param1 = value;
			}
		}

		public CSubSkillParam Param2
		{
			get
			{
				return __param2;
			}
			set
			{
				__param2 = value;
			}
		}

		[MemoryPackConstructor]
		public CSubSkill()
		{
			((CSubSkill)(this)).Init();
		}

		public static bool IsBindingIdType(ESkillBindType type, out int skillId)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					skillId = (int)type % 100000000;
					return (byte)(1) != 0;
				default:
					num = ((ExprUtility.Divide(((int)type), (100000000)) <= ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					break;
				case 1:
					skillId = 0;
					return (byte)(0) != 0;
				}
			}
		}

		public CSubSkillParam GetSubSkillParam(EAttackResult attackResult, bool bHasGuard, bool bPerformHurt, bool changeState, EInputKey stateEventName)
		{
			int num = 10;
			while (true)
			{
				switch (num)
				{
				case 5:
					return ((CSubSkill)(this)).Param1;
				case 4:
					return ((CSubSkill)(this)).Param0;
				case 11:
					return ((CSubSkill)(this)).Param0;
				case 9:
					if (stateEventName == (EInputKey)34)
					{
						num = 16;
						break;
					}
					goto IL_020d;
				case 15:
					return ((CSubSkill)(this)).Param2;
				case 7:
					if (stateEventName == (EInputKey)ExprUtility.Add((211491680), (-211491641)))
					{
						num = 14;
						break;
					}
					goto IL_00d6;
				case 6:
					return ((CSubSkill)(this)).Param1;
				case 1:
					return ((CSubSkill)(this)).Param0;
				default:
					if (attackResult == (EAttackResult)2)
					{
						return null;
					}
					num = 8;
					break;
				case 13:
					if (stateEventName == (EInputKey)(29))
					{
						num = 11;
						break;
					}
					goto IL_010f;
				case 8:
					num = ((attackResult != (EAttackResult)3) ? 0 : 15);
					break;
				case 2:
					return ((CSubSkill)(this)).Param1;
				case 12:
					if (stateEventName == (EInputKey)(26))
					{
						num = 5;
						break;
					}
					goto IL_0079;
				case 0:
					if (attackResult == (EAttackResult)5)
					{
						num = (bHasGuard ? 2 : 4);
						break;
					}
					if (changeState)
					{
						num = 9;
						break;
					}
					goto IL_020d;
				case 16:
					Log.Warning((string)("Attack Result != Block but changeTo SwordPlay"));
					return ((CSubSkill)(this)).Param2;
				case 14:
					if (((CSubSkillParam)(((CSubSkill)(this)).Param0)).AttackType != (EAttackType)(26))
					{
						num = 1;
						break;
					}
					goto IL_00d6;
				case 3:
					{
						return ((CSubSkill)(this)).Param0;
					}
					IL_00d6:
					num = ((bHasGuard && !bPerformHurt) ? 6 : 3);
					break;
					IL_020d:
					if (changeState)
					{
						num = 12;
						break;
					}
					goto IL_0079;
					IL_0079:
					if (changeState)
					{
						num = 13;
						break;
					}
					goto IL_010f;
					IL_010f:
					if (changeState)
					{
						num = 7;
						break;
					}
					goto IL_00d6;
				}
			}
		}

		public CSubSkill(ByteBuf _buf)
		{
			int num = 7;
			int num7 = default;
			int num6 = default;
			int num2 = default;
			int num5 = default;
			int num3 = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					((CSubSkill)(this)).EffectIgnoreHitbox = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					((CSubSkill)(this)).EffectAngleX = (((ByteBuf)(_buf)).ReadInt());
					((CSubSkill)(this)).EffectAngleY = (((ByteBuf)(_buf)).ReadInt());
					((CSubSkill)(this)).EffectAngleZ = (((ByteBuf)(_buf)).ReadInt());
					((CSubSkill)(this)).EffectOffsetX = (((ByteBuf)(_buf)).ReadFP64());
					((CSubSkill)(this)).EffectOffsetY = (((ByteBuf)(_buf)).ReadFP64());
					((CSubSkill)(this)).EffectOffsetZ = (((ByteBuf)(_buf)).ReadFP64());
					num7 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CSubSkill)(this)).DodgeTypes = (List<cfg.skill.EDodgeType>)(new List<EDodgeType>(num7));
					num6 = 0;
					goto IL_026b;
				case 6:
					num = ((num2 >= num5) ? 5 : 2);
					break;
				case 0:
				{
					int item3 = ((ByteBuf)(_buf)).ReadInt();
					((CSubSkill)(this)).ChangeDefTypes.Add(item3);
					num3 = ExprUtility.Add((num3), (1));
					goto IL_025f;
				}
				default:
					base..ctor();
					((CSubSkill)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
					((CSubSkill)(this)).SkillTag = (cfg.skill.ESkillBindType)(((ByteBuf)(_buf)).ReadInt());
					((CSubSkill)(this)).MoveType = (cfg.skill.EMoveType)(((ByteBuf)(_buf)).ReadInt());
					((CSubSkill)(this)).DmgType = (((ByteBuf)(_buf)).ReadInt());
					((CSubSkill)(this)).BreakParryHitTimes = (((ByteBuf)(_buf)).ReadInt());
					((CSubSkill)(this)).DmgPerHit = (((ByteBuf)(_buf)).ReadInt());
					num5 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CSubSkill)(this)).Args = (List<cfg.common.BParam>)(new List<cfg.common.BParam>(num5));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0114;
				case 9:
					num = ((num6 < num7) ? 4 : 8);
					break;
				case 8:
					num4 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CSubSkill)(this)).ChangeDefTypes = (List<int>)(new List<int>(num4));
					num3 = 0;
					goto IL_025f;
				case 4:
				{
					EDodgeType item2 = (EDodgeType)((ByteBuf)(_buf)).ReadInt();
					((CSubSkill)(this)).DodgeTypes.Add(item2);
					num6 = ExprUtility.Add((num6), (1));
					goto IL_026b;
				}
				case 1:
					num = ((num3 < num4) ? 0 : 3);
					break;
				case 2:
				{
					cfg.common.BParam item = cfg.common.BParam.DeserializeBParam((ByteBuf)(_buf));
					((CSubSkill)(this)).Args.Add(item);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0114;
				}
				case 3:
					{
						((CSubSkill)(this)).Param0 = (CSubSkillParam)(CSubSkillParam.DeserializeCSubSkillParam((ByteBuf)(_buf)));
						((CSubSkill)(this)).Param1 = (CSubSkillParam)(CSubSkillParam.DeserializeCSubSkillParam((ByteBuf)(_buf)));
						((CSubSkill)(this)).Param2 = (CSubSkillParam)(CSubSkillParam.DeserializeCSubSkillParam((ByteBuf)(_buf)));
						return;
					}
					IL_025f:
					num = 1;
					break;
					IL_026b:
					num = 9;
					break;
					IL_0114:
					num = 6;
					break;
				}
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 7;
			int num4 = default;
			int num5 = default;
			int num3 = default;
			int num2 = default;
			int num6 = default;
			int num7 = default;
			while (true)
			{
				switch (num)
				{
				default:
					((CSubSkill)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
					((CSubSkill)(this)).SkillTag = (cfg.skill.ESkillBindType)(((ByteBuf)(_buf)).ReadInt());
					((CSubSkill)(this)).MoveType = (cfg.skill.EMoveType)(((ByteBuf)(_buf)).ReadInt());
					((CSubSkill)(this)).DmgType = (((ByteBuf)(_buf)).ReadInt());
					((CSubSkill)(this)).BreakParryHitTimes = (((ByteBuf)(_buf)).ReadInt());
					((CSubSkill)(this)).DmgPerHit = (((ByteBuf)(_buf)).ReadInt());
					num4 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CSubSkill)(this)).Args = (List<cfg.common.BParam>)(new List<cfg.common.BParam>(num4));
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0264;
				case 3:
					((CSubSkill)(this)).EffectIgnoreHitbox = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					((CSubSkill)(this)).EffectAngleX = (((ByteBuf)(_buf)).ReadInt());
					((CSubSkill)(this)).EffectAngleY = (((ByteBuf)(_buf)).ReadInt());
					((CSubSkill)(this)).EffectAngleZ = (((ByteBuf)(_buf)).ReadInt());
					((CSubSkill)(this)).EffectOffsetX = (((ByteBuf)(_buf)).ReadFP64());
					((CSubSkill)(this)).EffectOffsetY = (((ByteBuf)(_buf)).ReadFP64());
					((CSubSkill)(this)).EffectOffsetZ = (((ByteBuf)(_buf)).ReadFP64());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CSubSkill)(this)).DodgeTypes = (List<cfg.skill.EDodgeType>)(new List<EDodgeType>(num3));
					num2 = 0;
					goto IL_0288;
				case 2:
					num = ((num6 < num7) ? 9 : 8);
					break;
				case 6:
					num7 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CSubSkill)(this)).ChangeDefTypes = (List<int>)(new List<int>(num7));
					num6 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0270;
				case 5:
				{
					cfg.common.BParam item3 = cfg.common.BParam.DeserializeBParam((ByteBuf)(_buf));
					((CSubSkill)(this)).Args.Add(item3);
					num5 = ExprUtility.Add((num5), (1));
					goto IL_0264;
				}
				case 1:
				{
					EDodgeType item2 = (EDodgeType)((ByteBuf)(_buf)).ReadInt();
					((CSubSkill)(this)).DodgeTypes.Add(item2);
					num2 += 1;
					goto IL_0288;
				}
				case 9:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((CSubSkill)(this)).ChangeDefTypes.Add(item);
					num6 += 1;
					goto IL_0270;
				}
				case 0:
					num = ((num5 >= num4) ? 3 : 5);
					break;
				case 4:
					num = ((num2 < num3) ? 1 : 6);
					break;
				case 8:
					{
						((CSubSkill)(this)).Param0 = (CSubSkillParam)(CSubSkillParam.DeserializeCSubSkillParam((ByteBuf)(_buf)));
						((CSubSkill)(this)).Param1 = (CSubSkillParam)(CSubSkillParam.DeserializeCSubSkillParam((ByteBuf)(_buf)));
						((CSubSkill)(this)).Param2 = (CSubSkillParam)(CSubSkillParam.DeserializeCSubSkillParam((ByteBuf)(_buf)));
						return;
					}
					IL_0264:
					num = 0;
					break;
					IL_0288:
					num = 4;
					break;
					IL_0270:
					num = 2;
					break;
				}
			}
		}

		public static CSubSkill DeserializeCSubSkill(ByteBuf _buf)
		{
			return new CSubSkill(_buf);
		}

		public override int GetTypeId()
		{
			return -490495497;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<cfg.common.BParam>.Enumerator enumerator = ((CSubSkill)(this)).Args.GetEnumerator();
				int num;
				try
				{
					cfg.common.BParam bParam = default;
					while (true)
					{
						IL_005e:
						num = 3;
						while (true)
						{
							switch (num)
							{
							case 3:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0033;
								}
								num = 1;
								continue;
							case 0:
								break;
							default:
							{
								cfg.common.BParam current = enumerator.Current;
								if (current == null)
								{
									bParam = current;
									num = 0;
								}
								else
								{
									bParam = current;
									num = 2;
								}
								continue;
							}
							case 2:
								((cfg.common.BParam)(bParam)).Resolve((Dictionary<string, object>)(_tables));
								break;
							}
							goto IL_005e;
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
				num = 6;
				CSubSkillParam cSubSkillParam4 = default;
				CSubSkillParam cSubSkillParam3 = default;
				CSubSkillParam cSubSkillParam = default;
				while (true)
				{
					switch (num)
					{
					case 1:
					{
						CSubSkillParam cSubSkillParam6 = ((CSubSkill)(this)).Param1;
						if (cSubSkillParam6 == null)
						{
							cSubSkillParam4 = cSubSkillParam6;
							num = 5;
						}
						else
						{
							cSubSkillParam4 = cSubSkillParam6;
							num = 0;
						}
						break;
					}
					case 2:
						num = 1;
						break;
					case 5:
						num = 3;
						break;
					case 8:
						((CSubSkillParam)(cSubSkillParam3)).Resolve((Dictionary<string, object>)(_tables));
						goto case 2;
					case 3:
					{
						CSubSkillParam cSubSkillParam5 = ((CSubSkill)(this)).Param2;
						if (cSubSkillParam5 == null)
						{
							cSubSkillParam = cSubSkillParam5;
							num = 7;
						}
						else
						{
							cSubSkillParam = cSubSkillParam5;
							num = 4;
						}
						break;
					}
					case 0:
						((CSubSkillParam)(cSubSkillParam4)).Resolve((Dictionary<string, object>)(_tables));
						goto case 5;
					default:
					{
						CSubSkillParam cSubSkillParam2 = ((CSubSkill)(this)).Param0;
						if (cSubSkillParam2 == null)
						{
							cSubSkillParam3 = cSubSkillParam2;
							num = 2;
						}
						else
						{
							cSubSkillParam3 = cSubSkillParam2;
							num = 8;
						}
						break;
					}
					case 7:
						return;
					case 4:
						((CSubSkillParam)(cSubSkillParam)).Resolve((Dictionary<string, object>)(_tables));
						return;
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
				List<cfg.common.BParam>.Enumerator enumerator = ((CSubSkill)(this)).Args.GetEnumerator();
				int num;
				try
				{
					cfg.common.BParam bParam = default;
					while (true)
					{
						IL_004b:
						num = 3;
						while (true)
						{
							switch (num)
							{
							case 0:
								break;
							case 2:
								((cfg.common.BParam)(bParam)).TranslateText((Func<string, string, string>)(translator));
								break;
							case 3:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0033;
								}
								num = 1;
								continue;
							default:
							{
								cfg.common.BParam current = enumerator.Current;
								if (current == null)
								{
									bParam = current;
									num = 0;
								}
								else
								{
									bParam = current;
									num = 2;
								}
								continue;
							}
							}
							goto IL_004b;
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
				num = 8;
				CSubSkillParam cSubSkillParam3 = default;
				CSubSkillParam cSubSkillParam = default;
				CSubSkillParam cSubSkillParam5 = default;
				while (true)
				{
					switch (num)
					{
					case 6:
						num = 2;
						break;
					case 0:
						num = 4;
						break;
					case 1:
						((CSubSkillParam)(cSubSkillParam3)).TranslateText((Func<string, string, string>)(translator));
						goto case 0;
					case 7:
						return;
					case 4:
					{
						CSubSkillParam cSubSkillParam4 = ((CSubSkill)(this)).Param2;
						if (cSubSkillParam4 == null)
						{
							cSubSkillParam = cSubSkillParam4;
							num = 7;
						}
						else
						{
							cSubSkillParam = cSubSkillParam4;
							num = 3;
						}
						break;
					}
					default:
					{
						CSubSkillParam cSubSkillParam6 = ((CSubSkill)(this)).Param0;
						if (cSubSkillParam6 == null)
						{
							cSubSkillParam5 = cSubSkillParam6;
							num = 6;
						}
						else
						{
							cSubSkillParam5 = cSubSkillParam6;
							num = 5;
						}
						break;
					}
					case 5:
						((CSubSkillParam)(cSubSkillParam5)).TranslateText((Func<string, string, string>)(translator));
						goto case 6;
					case 2:
					{
						CSubSkillParam cSubSkillParam2 = ((CSubSkill)(this)).Param1;
						if (cSubSkillParam2 == null)
						{
							cSubSkillParam3 = cSubSkillParam2;
							num = 0;
						}
						else
						{
							cSubSkillParam3 = cSubSkillParam2;
							num = 1;
						}
						break;
					}
					case 3:
						((CSubSkillParam)(cSubSkillParam)).TranslateText((Func<string, string, string>)(translator));
						return;
					}
				}
			}
			}
		}

		public override string ToString()
		{
			int num = 6;
			string[] array19 = default;
			string[] array20 = default;
			int num11 = default;
			CSubSkillParam cSubSkillParam5 = default;
			string[] array8 = default;
			string[] array7 = default;
			int num5 = default;
			CSubSkillParam cSubSkillParam2 = default;
			string[] array18 = default;
			string[] array17 = default;
			int num10 = default;
			object obj6 = default;
			string[] array14 = default;
			string[] array16 = default;
			int num9 = default;
			CSubSkillParam cSubSkillParam3 = default;
			string[] array5 = default;
			string[] array6 = default;
			int num3 = default;
			object obj2 = default;
			string[] array2 = default;
			string[] array3 = default;
			int num2 = default;
			object obj = default;
			while (true)
			{
				string[] array10;
				string[] array9;
				int num6;
				object obj3;
				string[] array11;
				string[] array12;
				int num7;
				object obj4;
				string[] array13;
				string[] array15;
				int num8;
				object obj5;
				switch (num)
				{
				case 8:
					array10 = array19;
					array9 = array20;
					num6 = num11;
					obj3 = cSubSkillParam5.ToString();
					goto IL_0508;
				case 0:
					array11 = array8;
					array12 = array7;
					num7 = num5;
					obj4 = cSubSkillParam2.ToString();
					goto IL_04cc;
				case 4:
					array11 = array8;
					array12 = array7;
					num7 = num5;
					obj4 = null;
					goto IL_04cc;
				case 1:
				{
					string[] array21 = array18;
					array17[num10] = (string)obj6;
					array21[36] = ",Param2:";
					int num12 = 37;
					CSubSkillParam cSubSkillParam4 = ((CSubSkill)(this)).Param2;
					if (cSubSkillParam4 == null)
					{
						cSubSkillParam5 = cSubSkillParam4;
						num11 = num12;
						array20 = array21;
						array19 = array21;
						num = 9;
					}
					else
					{
						cSubSkillParam5 = cSubSkillParam4;
						num11 = num12;
						array20 = array21;
						array19 = array21;
						num = 8;
					}
					continue;
				}
				case 9:
					array10 = array19;
					array9 = array20;
					num6 = num11;
					obj3 = null;
					goto IL_0508;
				case 3:
					array13 = array14;
					array15 = array16;
					num8 = num9;
					obj5 = null;
					goto IL_0490;
				case 7:
					array13 = array14;
					array15 = array16;
					num8 = num9;
					obj5 = cSubSkillParam3.ToString();
					goto IL_0490;
				case 5:
				{
					string[] array4 = array5;
					array6[num3] = (string)obj2;
					array4[34] = ",Param1:";
					int num4 = 35;
					CSubSkillParam cSubSkillParam = ((CSubSkill)(this)).Param1;
					if (cSubSkillParam == null)
					{
						cSubSkillParam2 = cSubSkillParam;
						num5 = num4;
						array7 = array4;
						array8 = array4;
						num = 4;
					}
					else
					{
						cSubSkillParam2 = cSubSkillParam;
						num5 = num4;
						array7 = array4;
						array8 = array4;
						num = 0;
					}
					continue;
				}
				case 2:
					{
						string[] array = array2;
						array3[num2] = (string)obj;
						array[38] = ",}";
						return string.Concat(array);
					}
					IL_0508:
					obj = obj3;
					num2 = num6;
					array3 = array9;
					array2 = array10;
					num = 2;
					continue;
					IL_0490:
					obj2 = obj5;
					num3 = num8;
					array6 = array15;
					array5 = array13;
					num = 5;
					continue;
					IL_04cc:
					obj6 = obj4;
					num10 = num7;
					array17 = array12;
					array18 = array11;
					num = 1;
					continue;
				}
				string[] array22 = new string[39];
				array22[ExprUtility.Multiply((-1691519837), (0))] = "{ Name:";
				array22[1] = ((CSubSkill)(this)).Name;
				array22[2] = ",SkillTag:";
				array22[3] = ((CSubSkill)(this)).SkillTag.ToString();
				array22[ExprUtility.Add((2018297415), (-2018297411))] = ",MoveType:";
				array22[5] = ((CSubSkill)(this)).MoveType.ToString();
				array22[6] = ",DmgType:";
				array22[7] = ((CSubSkill)(this)).DmgType.ToString();
				array22[8] = ",BreakParryHitTimes:";
				array22[9] = ((CSubSkill)(this)).BreakParryHitTimes.ToString();
				array22[10] = ",DmgPerHit:";
				array22[ExprUtility.Multiply((-1698596379), (-1555418321))] = ((CSubSkill)(this)).DmgPerHit.ToString();
				array22[12] = ",Args:";
				array22[13] = StringUtil.CollectionToString((IEnumerable<cfg.common.BParam>)(((CSubSkill)(this)).Args));
				array22[14] = ",EffectIgnoreHitbox:";
				array22[0x7FE0CA88 ^ 2145438343] = ((CSubSkill)(this)).EffectIgnoreHitbox.ToString();
				array22[16] = ",EffectAngleX:";
				array22[17] = ((CSubSkill)(this)).EffectAngleX.ToString();
				array22[18] = ",EffectAngleY:";
				array22[ExprUtility.Add((-603827156), (603827175))] = ((CSubSkill)(this)).EffectAngleY.ToString();
				array22[20] = ",EffectAngleZ:";
				array22[ExprUtility.Add((-225272162), (225272183))] = ((CSubSkill)(this)).EffectAngleZ.ToString();
				array22[22] = ",EffectOffsetX:";
				array22[23] = ((CSubSkill)(this)).EffectOffsetX.ToString();
				array22[ExprUtility.Xor((-1461353317), (-1461353341))] = ",EffectOffsetY:";
				array22[25] = ((CSubSkill)(this)).EffectOffsetY.ToString();
				array22[26] = ",EffectOffsetZ:";
				array22[0x663CB294 ^ 1715253903] = ((CSubSkill)(this)).EffectOffsetZ.ToString();
				array22[28] = ",DodgeTypes:";
				array22[29] = StringUtil.CollectionToString((IEnumerable<cfg.skill.EDodgeType>)(((CSubSkill)(this)).DodgeTypes));
				array22[0x23965891 ^ 597055631] = ",ChangeDefTypes:";
				array22[ExprUtility.Add((-883016648), (883016679))] = StringUtil.CollectionToString((IEnumerable<int>)(((CSubSkill)(this)).ChangeDefTypes));
				array22[32] = ",Param0:";
				int num13 = 33;
				CSubSkillParam cSubSkillParam6 = ((CSubSkill)(this)).Param0;
				if (cSubSkillParam6 == null)
				{
					cSubSkillParam3 = cSubSkillParam6;
					num9 = num13;
					array16 = array22;
					array14 = array22;
					num = 3;
				}
				else
				{
					cSubSkillParam3 = cSubSkillParam6;
					num9 = num13;
					array16 = array22;
					array14 = array22;
					num = 7;
				}
			}
		}

		public string DisplayName()
		{
			return ((CSubSkill)(this)).Name.ToString();
		}

		static CSubSkill()
		{
			CSubSkill.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1839_default;
			__obf_state_1839_4:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.skill.EMoveType>())
				{
					goto __obf_state_1839_14;
				}
				goto IL_017c;
			__obf_state_1839_14:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.skill.EMoveType>)(new UnmanagedFormatter<EMoveType>()));
				goto IL_017c;
			__obf_state_1839_13:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CSubSkill[]>)(new ArrayFormatter<CSubSkill>()));
				goto IL_00da;
			__obf_state_1839_11:
				if (!MemoryPackFormatterProvider.IsRegistered<List<int>>())
				{
					goto __obf_state_1839_5;
				}
				goto IL_006a;
			__obf_state_1839_6:
				if (!MemoryPackFormatterProvider.IsRegistered<List<cfg.common.BParam>>())
				{
					goto __obf_state_1839_3;
				}
				return;
			__obf_state_1839_15:
				if (!MemoryPackFormatterProvider.IsRegistered<List<cfg.skill.EDodgeType>>())
				{
					goto __obf_state_1839_7;
				}
				goto IL_0144;
			__obf_state_1839_12:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.skill.ESkillBindType>)(new UnmanagedFormatter<ESkillBindType>()));
				goto IL_0192;
			__obf_state_1839_2:
				if (!MemoryPackFormatterProvider.IsRegistered<CSubSkill[]>())
				{
					goto __obf_state_1839_13;
				}
				goto IL_00da;
			__obf_state_1839_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CSubSkill>())
				{
					goto __obf_state_1839_0;
				}
				goto IL_00f6;
			__obf_state_1839_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CSubSkill>)(new CSubSkillFormatter()));
				goto IL_00f6;
			__obf_state_1839_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<cfg.skill.EDodgeType>>)(new ListFormatter<EDodgeType>()));
				goto IL_0144;
			__obf_state_1839_9:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.skill.EDodgeType>())
				{
					goto __obf_state_1839_8;
				}
				goto IL_01fd;
			__obf_state_1839_10:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.skill.ESkillBindType>())
				{
					goto __obf_state_1839_12;
				}
				goto IL_0192;
			__obf_state_1839_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<int>>)(new ListFormatter<int>()));
				goto IL_006a;
			__obf_state_1839_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<cfg.common.BParam>>)(new ListFormatter<cfg.common.BParam>()));
				return;
			__obf_state_1839_8:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.skill.EDodgeType>)(new UnmanagedFormatter<EDodgeType>()));
					goto IL_01fd;
				}
			IL_017c:
				goto __obf_state_1839_15;
			IL_006a:
				goto __obf_state_1839_6;
			IL_01fd:
				goto __obf_state_1839_11;
			IL_00f6:
				goto __obf_state_1839_2;
			IL_00da:
				goto __obf_state_1839_10;
			IL_0192:
				goto __obf_state_1839_4;
			IL_0144:
				goto __obf_state_1839_9;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CSubSkill? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? (19) : (19));
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value.__name);
			writer.WriteUnmanaged(in value.__skillTag, in value.__move_type, in value.__break_parry_hit_times, in value.__dmg_per_hit, in value.__effect_angle_x, in value.__effect_angle_y, in value.__effect_angle_z);
			writer.WriteValue(in value.__dodge_types);
			writer.WriteValue(in value.__change_def_types);
			writer.WritePackable(in value.__param0);
			writer.WritePackable(in value.__param1);
			writer.WritePackable(in value.__param2);
			writer.WriteUnmanaged(in value.__effect_offset_x, in value.__effect_offset_y, in value.__effect_offset_z, in value.__effect_ignore_hitbox);
			writer.WriteValue(in value.__args);
			writer.WriteUnmanaged(in value.__dmg_type);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CSubSkill? value)
		{
			int num = 29;
			int _effect_angle_z = default;
			FP _effect_offset_z = default;
			byte b = default;
			EMoveType _move_type = default;
			int _effect_angle_y = default;
			int _dmg_per_hit = default;
			bool _effect_ignore_hitbox = default;
			List<EDodgeType> _dodge_types = default;
			FP _effect_offset_x = default;
			List<int> _change_def_types = default;
			int _break_parry_hit_times = default;
			ESkillBindType _skillTag = default;
			CSubSkillParam _param2 = default;
			FP _effect_offset_y = default;
			CSubSkillParam _param3 = default;
			int _dmg_type = default;
			byte b2 = default;
			int _effect_angle_x = default;
			CSubSkillParam _param = default;
			List<cfg.common.BParam> _args = default;
			int num3 = default;
			string _name = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 69:
					value.__effect_angle_z = _effect_angle_z;
					goto IL_15b3;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out _effect_offset_z);
					if (b != 16)
					{
						num = 10;
						break;
					}
					goto IL_07b7;
				case 121:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out _effect_angle_z);
					if (b != 8)
					{
						num = 88;
						break;
					}
					goto IL_07b7;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.skill.EMoveType>(out _move_type);
					if (b != 3)
					{
						num = 119;
						break;
					}
					goto IL_07b7;
				case 44:
					value.__effect_angle_y = _effect_angle_y;
					goto IL_0e4c;
				case 6:
					if (5 <= b)
					{
						num = 41;
						break;
					}
					goto IL_0e72;
				case 81:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out _dmg_per_hit);
					if (b != 5)
					{
						num = 47;
						break;
					}
					goto IL_07b7;
				case 66:
					value.__effect_ignore_hitbox = _effect_ignore_hitbox;
					goto IL_0c3f;
				case 1:
					value.__dodge_types = _dodge_types;
					goto IL_1042;
				case 15:
					if (19 <= b)
					{
						num = 33;
						break;
					}
					return;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out _effect_offset_x);
					if (b != 14)
					{
						num = 67;
						break;
					}
					goto IL_07b7;
				case 22:
					if (value == null)
					{
						goto IL_063b;
					}
					goto IL_104e;
				case 91:
					value.__change_def_types = _change_def_types;
					goto IL_1288;
				case 122:
					value.__break_parry_hit_times = _break_parry_hit_times;
					goto IL_0e58;
				case 0:
					if (6 <= b)
					{
						num = 108;
						break;
					}
					goto IL_0795;
				case 49:
					if (17 <= b)
					{
						num = 66;
						break;
					}
					goto IL_0c3f;
				case 50:
					if ((0x7FE0CA88 ^ 2145438343) <= b)
					{
						num = 106;
						break;
					}
					goto IL_1006;
				case 62:
					if (13 <= b)
					{
						num = 23;
						break;
					}
					goto IL_0380;
				case 25:
					value.__skillTag = _skillTag;
					goto IL_0252;
				case 60:
					if (ExprUtility.Xor((-2121671537), (-2121671549)) <= b)
					{
						num = 24;
						break;
					}
					goto IL_116a;
				case 86:
					if (2 <= b)
					{
						num = 70;
						break;
					}
					goto IL_1146;
				case 24:
					value.__param1 = _param2;
					goto IL_116a;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out _effect_ignore_hitbox);
					if (b != 17)
					{
						num = 32;
						break;
					}
					goto IL_07b7;
				case 16:
					_name = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 99;
						break;
					}
					goto IL_07b7;
				case 53:
					value.__change_def_types = _change_def_types;
					goto IL_0f8c;
				case 119:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out _break_parry_hit_times);
					if (b != 4)
					{
						num = 90;
						break;
					}
					goto IL_07b7;
				case 101:
					if (3 <= b)
					{
						num = 52;
						break;
					}
					goto IL_1558;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out _effect_angle_z);
					if (b != 8)
					{
						num = 48;
						break;
					}
					goto IL_07b7;
				case 11:
					if (9 <= b)
					{
						num = 1;
						break;
					}
					goto IL_1042;
				case 83:
					value.__effect_ignore_hitbox = _effect_ignore_hitbox;
					goto IL_0b7b;
				case 123:
					value.__effect_offset_x = _effect_offset_x;
					goto IL_0daa;
				case 67:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out _effect_offset_y);
					if (b != (0x7FE0CA88 ^ 2145438343))
					{
						num = 97;
						break;
					}
					goto IL_07b7;
				case 23:
					value.__param2 = _param3;
					goto IL_0380;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref _dodge_types);
					if (b != 9)
					{
						num = 68;
						break;
					}
					goto IL_07b7;
				case 17:
					value.__dmg_per_hit = _dmg_per_hit;
					goto IL_1242;
				case 52:
					value.__move_type = _move_type;
					goto IL_1558;
				case 19:
					value.__effect_angle_z = _effect_angle_z;
					goto IL_0461;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out _break_parry_hit_times);
					if (b != 4)
					{
						num = 81;
						break;
					}
					goto IL_07b7;
				case 105:
					value.__effect_offset_z = _effect_offset_z;
					goto IL_0b87;
				case 57:
					value.__effect_offset_x = _effect_offset_x;
					goto IL_09f0;
				case 58:
					if (10 <= b)
					{
						num = 53;
						break;
					}
					goto IL_0f8c;
				case 30:
					if (17 <= b)
					{
						num = 83;
						break;
					}
					goto IL_0b7b;
				case 21:
					value.__move_type = _move_type;
					goto IL_06f1;
				case 116:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out _dmg_type);
					if (b != 19)
					{
					}
					goto IL_07b7;
				case 33:
					value.__dmg_type = _dmg_type;
					return;
				case 113:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out _effect_offset_y);
					if (b != (0x7FE0CA88 ^ 2145438343))
					{
						num = 46;
						break;
					}
					goto IL_07b7;
				case 92:
					num = ((b > b2) ? 61 : 111);
					break;
				case 106:
					value.__effect_offset_y = _effect_offset_y;
					goto IL_1006;
				case 110:
					if (5 <= b)
					{
						num = 17;
						break;
					}
					goto IL_1242;
				case 87:
					if (4 <= b)
					{
						num = 122;
						break;
					}
					goto IL_0e58;
				case 34:
					if (16 <= b)
					{
						num = 82;
						break;
					}
					goto IL_0d9e;
				case 7:
					value.__name = _name;
					goto IL_0dda;
				case 74:
					if (11 <= b)
					{
						num = 98;
						break;
					}
					goto IL_0e1e;
				case 127:
					if (10 <= b)
					{
						num = 91;
						break;
					}
					goto IL_1288;
				case 79:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out _effect_angle_x);
					if (b != 6)
					{
						num = 114;
						break;
					}
					goto IL_07b7;
				case 37:
					if (2 <= b)
					{
						num = 25;
						break;
					}
					goto IL_0252;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out _dmg_type);
					ExprUtility.Add((-603827156), (603827175));
					goto IL_07b7;
				case 111:
					num = ((value == null) ? 118 : 71);
					break;
				case 102:
					if (9 <= b)
					{
						num = 65;
						break;
					}
					goto IL_0ca7;
				case 39:
					if (14 <= b)
					{
						num = 123;
						break;
					}
					goto IL_0daa;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref _param3);
					if (b != 13)
					{
						num = 95;
						break;
					}
					goto IL_07b7;
				case 93:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref _param3);
					if (b != 13)
					{
						num = 36;
						break;
					}
					goto IL_07b7;
				case 118:
					_name = null;
					_skillTag = (ESkillBindType)(0);
					_move_type = (EMoveType)(0);
					_break_parry_hit_times = ExprUtility.Multiply((-1691519837), (0));
					_dmg_per_hit = 0;
					_effect_angle_x = ExprUtility.Multiply((-1691519837), (0));
					_effect_angle_y = ExprUtility.Multiply((-1691519837), (0));
					_effect_angle_z = ExprUtility.Multiply((-1691519837), (0));
					_dodge_types = null;
					_change_def_types = null;
					_param = null;
					_param2 = null;
					_param3 = null;
					_effect_offset_x = default;
					_effect_offset_y = default;
					_effect_offset_z = default;
					_effect_ignore_hitbox = (byte)(0) != 0;
					_args = null;
					_dmg_type = 0;
					goto IL_0efe;
				case 98:
					value.__param0 = _param;
					goto IL_0e1e;
				case 5:
					value = null;
					return;
				case 89:
					value.__name = _name;
					goto IL_0d70;
				case 117:
					b2 = (byte)num3;
					num = ((b != b2) ? 92 : 20);
					break;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref _param);
					if (b != ExprUtility.Multiply((-1698596379), (-1555418321)))
					{
						num = 56;
						break;
					}
					goto IL_07b7;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out _effect_angle_x);
					if (b != 6)
					{
						num = 78;
						break;
					}
					goto IL_07b7;
				case 75:
					value.__break_parry_hit_times = _break_parry_hit_times;
					goto IL_0a87;
				case 71:
					_name = value.__name;
					_skillTag = value.__skillTag;
					_move_type = value.__move_type;
					_break_parry_hit_times = value.__break_parry_hit_times;
					_dmg_per_hit = value.__dmg_per_hit;
					_effect_angle_x = value.__effect_angle_x;
					_effect_angle_y = value.__effect_angle_y;
					_effect_angle_z = value.__effect_angle_z;
					_dodge_types = value.__dodge_types;
					_change_def_types = value.__change_def_types;
					_param = value.__param0;
					_param2 = value.__param1;
					_param3 = value.__param2;
					_effect_offset_x = value.__effect_offset_x;
					_effect_offset_y = value.__effect_offset_y;
					_effect_offset_z = value.__effect_offset_z;
					_effect_ignore_hitbox = value.__effect_ignore_hitbox;
					_args = value.__args;
					_dmg_type = value.__dmg_type;
					goto IL_0efe;
				case 55:
					value.__effect_angle_y = _effect_angle_y;
					goto IL_166a;
				case 85:
					value.__args = _args;
					goto IL_02eb;
				case 14:
					value.__dmg_type = _dmg_type;
					return;
				case 125:
					value = new CSubSkill();
					num = ((!MemoryPackSerializer.release) ? 8 : 128);
					break;
				case 64:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.skill.ESkillBindType>(out _skillTag);
					if (b != 2)
					{
						num = 3;
						break;
					}
					goto IL_07b7;
				case 73:
					if (4 <= b)
					{
						num = 75;
						break;
					}
					goto IL_0a87;
				case 96:
					if (3 <= b)
					{
						num = 21;
						break;
					}
					goto IL_06f1;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = ((!MemoryPackSerializer.release) ? 77 : 80);
					}
					else
					{
						num = 5;
					}
					break;
				case 103:
					if (13 <= b)
					{
						num = 84;
						break;
					}
					goto IL_0f98;
				case 38:
					if (6 <= b)
					{
						num = 9;
						break;
					}
					goto IL_0ce4;
				case 99:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.skill.ESkillBindType>(out _skillTag);
					if (b != 2)
					{
						num = 51;
						break;
					}
					goto IL_07b7;
				case 80:
					num2 = ExprUtility.Add((-603827156), (603827175));
					goto IL_16fa;
				case 76:
					value.__args = _args;
					goto IL_07f8;
				case 31:
					if ((12) <= b)
					{
						num = 107;
						break;
					}
					goto IL_1587;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref _param2);
					if (b != ExprUtility.Xor((-2121671537), (-2121671549)))
					{
						num = 12;
						break;
					}
					goto IL_07b7;
				case 112:
					_name = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 64;
						break;
					}
					goto IL_07b7;
				case 108:
					value.__effect_angle_x = _effect_angle_x;
					goto IL_0795;
				case 94:
					value.__param0 = _param;
					goto IL_0a9f;
				case 128:
					if ((1) <= b)
					{
						num = 89;
						break;
					}
					goto IL_0d70;
				case 54:
					if (14 <= b)
					{
						num = 57;
						break;
					}
					goto IL_09f0;
				case 120:
					value.__effect_offset_y = _effect_offset_y;
					goto IL_1447;
				case 115:
					if (16 <= b)
					{
						num = 105;
						break;
					}
					goto IL_0b87;
				case 18:
					if (18 <= b)
					{
						num = 85;
						break;
					}
					goto IL_02eb;
				case 77:
					num2 = 19;
					goto IL_16fa;
				case 8:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 7;
						break;
					}
					goto IL_0dda;
				case 82:
					value.__effect_offset_z = _effect_offset_z;
					goto IL_0d9e;
				case 114:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out _effect_angle_y);
					if (b != 7)
					{
						num = 121;
						break;
					}
					goto IL_07b7;
				case 51:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.skill.EMoveType>(out _move_type);
					if (b != 3)
					{
						num = 40;
						break;
					}
					goto IL_07b7;
				case 84:
					value.__param2 = _param3;
					goto IL_0f98;
				case 13:
					if (18 <= b)
					{
						num = 76;
						break;
					}
					goto IL_07f8;
				case 129:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref _change_def_types);
					if (b != 10)
					{
						num = 45;
						break;
					}
					goto IL_07b7;
				case 20:
					num = ((value == null) ? 124 : 104);
					break;
				case 65:
					value.__dodge_types = _dodge_types;
					goto IL_0ca7;
				case 124:
					_name = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.skill.ESkillBindType, cfg.skill.EMoveType, int, int, int, int, int>(out _skillTag, out _move_type, out _break_parry_hit_times, out _dmg_per_hit, out _effect_angle_x, out _effect_angle_y, out _effect_angle_z);
					_dodge_types = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<cfg.skill.EDodgeType>>();
					_change_def_types = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<int>>();
					_param = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable<CSubSkillParam>();
					_param2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable<CSubSkillParam>();
					_param3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable<CSubSkillParam>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP, FP, FP, bool>(out _effect_offset_x, out _effect_offset_y, out _effect_offset_z, out _effect_ignore_hitbox);
					_args = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<cfg.common.BParam>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out _dmg_type);
					goto IL_063b;
				case 43:
					if (11 <= b)
					{
						num = 94;
						break;
					}
					goto IL_0a9f;
				case 61:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CSubSkill)), ((b2)), ((b)));
					return;
				case 90:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out _dmg_per_hit);
					if (b != 5)
					{
						num = 79;
						break;
					}
					goto IL_07b7;
				case 78:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out _effect_angle_y);
					if (b != 7)
					{
						num = 2;
						break;
					}
					goto IL_07b7;
				case 88:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref _dodge_types);
					if (b != 9)
					{
						num = 129;
						break;
					}
					goto IL_07b7;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref _args);
					if (b != 18)
					{
						num = 116;
						break;
					}
					goto IL_07b7;
				case 107:
					value.__param1 = _param2;
					goto IL_1587;
				case 104:
					_name = value.__name;
					_skillTag = value.__skillTag;
					_move_type = value.__move_type;
					_break_parry_hit_times = value.__break_parry_hit_times;
					_dmg_per_hit = value.__dmg_per_hit;
					_effect_angle_x = value.__effect_angle_x;
					_effect_angle_y = value.__effect_angle_y;
					_effect_angle_z = value.__effect_angle_z;
					_dodge_types = value.__dodge_types;
					_change_def_types = value.__change_def_types;
					_param = value.__param0;
					_param2 = value.__param1;
					_param3 = value.__param2;
					_effect_offset_x = value.__effect_offset_x;
					_effect_offset_y = value.__effect_offset_y;
					_effect_offset_z = value.__effect_offset_z;
					_effect_ignore_hitbox = value.__effect_ignore_hitbox;
					_args = value.__args;
					_dmg_type = value.__dmg_type;
					_name = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.skill.ESkillBindType>(out _skillTag);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.skill.EMoveType>(out _move_type);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out _break_parry_hit_times);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out _dmg_per_hit);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out _effect_angle_x);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out _effect_angle_y);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out _effect_angle_z);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref _dodge_types);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref _change_def_types);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref _param);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref _param2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref _param3);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out _effect_offset_x);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out _effect_offset_y);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out _effect_offset_z);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out _effect_ignore_hitbox);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref _args);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out _dmg_type);
					goto IL_104e;
				case 100:
					if (8 <= b)
					{
						num = 19;
						break;
					}
					goto IL_0461;
				case 72:
					value.__name = _name;
					value.__skillTag = _skillTag;
					value.__move_type = _move_type;
					value.__break_parry_hit_times = _break_parry_hit_times;
					value.__dmg_per_hit = _dmg_per_hit;
					value.__effect_angle_x = _effect_angle_x;
					value.__effect_angle_y = _effect_angle_y;
					value.__effect_angle_z = _effect_angle_z;
					value.__dodge_types = _dodge_types;
					value.__change_def_types = _change_def_types;
					value.__param0 = _param;
					value.__param1 = _param2;
					value.__param2 = _param3;
					value.__effect_offset_x = _effect_offset_x;
					value.__effect_offset_y = _effect_offset_y;
					value.__effect_offset_z = _effect_offset_z;
					value.__effect_ignore_hitbox = _effect_ignore_hitbox;
					value.__args = _args;
					value.__dmg_type = _dmg_type;
					return;
				case 63:
					if ((0x7FE0CA88 ^ 2145438343) <= b)
					{
						num = 120;
						break;
					}
					goto IL_1447;
				case 97:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out _effect_offset_z);
					if (b != 16)
					{
						num = 126;
						break;
					}
					goto IL_07b7;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref _args);
					if (b != 18)
					{
						num = 4;
						break;
					}
					goto IL_07b7;
				case 68:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref _change_def_types);
					if (b != 10)
					{
						num = 35;
						break;
					}
					goto IL_07b7;
				case 59:
					if (7 <= b)
					{
						num = 44;
						break;
					}
					goto IL_0e4c;
				case 109:
					if (7 <= b)
					{
						num = 55;
						break;
					}
					goto IL_166a;
				case 56:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref _param2);
					if (b != ExprUtility.Xor((-2121671537), (-2121671549)))
					{
						num = 93;
						break;
					}
					goto IL_07b7;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref _param);
					if (b != ExprUtility.Multiply((-1698596379), (-1555418321)))
					{
						num = 27;
						break;
					}
					goto IL_07b7;
				case 41:
					value.__dmg_per_hit = _dmg_per_hit;
					goto IL_0e72;
				case 28:
					if (19 <= b)
					{
						num = 14;
						break;
					}
					return;
				case 95:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out _effect_offset_x);
					if (b != 14)
					{
						num = 113;
						break;
					}
					goto IL_07b7;
				case 42:
					if (8 <= b)
					{
						num = 69;
						break;
					}
					goto IL_15b3;
				case 126:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out _effect_ignore_hitbox);
					if (b != 17)
					{
						num = 26;
						break;
					}
					goto IL_07b7;
				case 70:
					value.__skillTag = _skillTag;
					goto IL_1146;
				case 9:
					{
						value.__effect_angle_x = _effect_angle_x;
						goto IL_0ce4;
					}
					IL_06f1:
					num = 87;
					break;
					IL_09f0:
					num = 63;
					break;
					IL_0b87:
					num = 30;
					break;
					IL_0461:
					num = 102;
					break;
					IL_1242:
					num = 38;
					break;
					IL_0daa:
					num = 50;
					break;
					IL_0b7b:
					num = 13;
					break;
					IL_1042:
					num = 58;
					break;
					IL_1447:
					num = 34;
					break;
					IL_0a9f:
					num = 60;
					break;
					IL_0c3f:
					num = 18;
					break;
					IL_1558:
					num = 73;
					break;
					IL_1587:
					num = 62;
					break;
					IL_07f8:
					num = 15;
					break;
					IL_16fa:
					num3 = num2;
					num = 117;
					break;
					IL_0ce4:
					num = 109;
					break;
					IL_0f98:
					num = 54;
					break;
					IL_0f8c:
					num = 43;
					break;
					IL_15b3:
					num = 11;
					break;
					IL_1146:
					num = 96;
					break;
					IL_02eb:
					num = 28;
					break;
					IL_166a:
					num = 42;
					break;
					IL_0a87:
					num = 6;
					break;
					IL_0e72:
					num = 0;
					break;
					IL_116a:
					num = 103;
					break;
					IL_0d70:
					num = 37;
					break;
					IL_0efe:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 112 : 16);
						break;
					}
					goto IL_07b7;
					IL_0252:
					num = 101;
					break;
					IL_0380:
					num = 39;
					break;
					IL_0e4c:
					num = 100;
					break;
					IL_1006:
					num = 115;
					break;
					IL_0ca7:
					num = 127;
					break;
					IL_07b7:
					num = 22;
					break;
					IL_0795:
					num = 59;
					break;
					IL_0e1e:
					num = 31;
					break;
					IL_0dda:
					num = 86;
					break;
					IL_0e58:
					num = 110;
					break;
					IL_0d9e:
					num = 49;
					break;
					IL_1288:
					num = 74;
					break;
					IL_104e:
					num = 72;
					break;
					IL_063b:
					num = 125;
					break;
				}
			}
		}

		public void Init()
		{
			((CSubSkill)(this)).DodgeTypes = (List<cfg.skill.EDodgeType>)(new List<EDodgeType>(8));
			((CSubSkill)(this)).ChangeDefTypes = (List<int>)(new List<int>(8));
			((CSubSkill)(this)).Param0 = (CSubSkillParam)(new CSubSkillParam());
			((CSubSkill)(this)).Param1 = (CSubSkillParam)(new CSubSkillParam());
			((CSubSkill)(this)).Param2 = (CSubSkillParam)(new CSubSkillParam());
			((CSubSkill)(this)).Args = (List<cfg.common.BParam>)(new List<cfg.common.BParam>(8));
		}

		public void Copy(CSubSkill other)
		{
			if (other == null)
			{
				return;
			}
			int num = 17;
			while (true)
			{
				switch (num)
				{
				default:
					((CSubSkill)(this)).Name = (string)(((CSubSkill)(other)).Name);
					((CSubSkill)(this)).SkillTag = (cfg.skill.ESkillBindType)((int)((CSubSkill)(other)).SkillTag);
					((CSubSkill)(this)).MoveType = (cfg.skill.EMoveType)((int)((CSubSkill)(other)).MoveType);
					((CSubSkill)(this)).BreakParryHitTimes = (((CSubSkill)(other)).BreakParryHitTimes);
					((CSubSkill)(this)).DmgPerHit = (((CSubSkill)(other)).DmgPerHit);
					((CSubSkill)(this)).EffectAngleX = (((CSubSkill)(other)).EffectAngleX);
					((CSubSkill)(this)).EffectAngleY = (((CSubSkill)(other)).EffectAngleY);
					((CSubSkill)(this)).EffectAngleZ = (((CSubSkill)(other)).EffectAngleZ);
					((CSubSkill)(this)).DodgeTypes.Clear();
					if (((CSubSkill)(other)).DodgeTypes != null)
					{
						num = 13;
						continue;
					}
					goto IL_01d1;
				case 9:
					if (((CSubSkill)(other)).Param1 != null)
					{
						num = 5;
						continue;
					}
					goto IL_005b;
				case 14:
					((CSubSkillParam)(((CSubSkill)(this)).Param2)).Copy((CSubSkillParam)(((CSubSkill)(other)).Param2));
					goto IL_01bb;
				case 12:
				{
					CSubSkillParam cSubSkillParam;
					((CSubSkill)(this)).Param0 = (CSubSkillParam)(cSubSkillParam = new CSubSkillParam());
					goto IL_01ee;
				}
				case 0:
					if (((CSubSkill)(this)).Param0 == null)
					{
						num = 12;
						continue;
					}
					goto IL_01ee;
				case 11:
					if (((CSubSkill)(this)).Param2 == null)
					{
						num = 2;
						continue;
					}
					goto IL_03d1;
				case 10:
					((CSubSkillParam)(((CSubSkill)(this)).Param1)).Copy((CSubSkillParam)(((CSubSkill)(other)).Param1));
					goto IL_005b;
				case 8:
					if (((CSubSkill)(other)).Param0 != null)
					{
						num = 0;
						continue;
					}
					goto IL_01af;
				case 5:
					if (((CSubSkill)(this)).Param1 == null)
					{
						num = 3;
						continue;
					}
					goto IL_023e;
				case 7:
					((CSubSkillParam)(((CSubSkill)(this)).Param0)).Copy((CSubSkillParam)(((CSubSkill)(other)).Param0));
					goto IL_01af;
				case 15:
					if (((CSubSkill)(other)).Param2 != null)
					{
						num = 11;
						continue;
					}
					goto IL_01bb;
				case 3:
				{
					CSubSkillParam cSubSkillParam;
					((CSubSkill)(this)).Param1 = (CSubSkillParam)(cSubSkillParam = new CSubSkillParam());
					goto IL_023e;
				}
				case 16:
					((CSubSkill)(this)).ChangeDefTypes.AddRange(((CSubSkill)(other)).ChangeDefTypes);
					goto IL_02aa;
				case 1:
					((CSubSkill)(this)).EffectOffsetX = (((CSubSkill)(other)).EffectOffsetX);
					((CSubSkill)(this)).EffectOffsetY = (((CSubSkill)(other)).EffectOffsetY);
					((CSubSkill)(this)).EffectOffsetZ = (((CSubSkill)(other)).EffectOffsetZ);
					((CSubSkill)(this)).EffectIgnoreHitbox = ((((CSubSkill)(other)).EffectIgnoreHitbox ? ((byte)1) : ((byte)0))) != 0;
					((CSubSkill)(this)).Args.Clear();
					if (((CSubSkill)(other)).Args != null)
					{
						num = 4;
						continue;
					}
					break;
				case 13:
					((CSubSkill)(this)).DodgeTypes.AddRange(((CSubSkill)(other)).DodgeTypes);
					goto IL_01d1;
				case 2:
				{
					CSubSkillParam cSubSkillParam;
					((CSubSkill)(this)).Param2 = (CSubSkillParam)(cSubSkillParam = new CSubSkillParam());
					goto IL_03d1;
				}
				case 6:
					((CSubSkill)(this)).ChangeDefTypes.Clear();
					if (((CSubSkill)(other)).ChangeDefTypes != null)
					{
						num = 16;
						continue;
					}
					goto IL_02aa;
				case 4:
					{
						List<cfg.common.BParam>.Enumerator enumerator = ((CSubSkill)(other)).Args.GetEnumerator();
						try
						{
							while (true)
							{
								IL_043f:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_041a;
										}
										num = 0;
										continue;
									}
									cfg.common.BParam current = enumerator.Current;
									((CSubSkill)(this)).Args.Add(((cfg.common.BParam)(current)).DeepClone());
									goto IL_043f;
									continue;
									end_IL_041a:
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
						break;
					}
					IL_01ee:
					num = 7;
					continue;
					IL_02aa:
					num = 8;
					continue;
					IL_01bb:
					num = 1;
					continue;
					IL_023e:
					num = 10;
					continue;
					IL_01d1:
					num = 6;
					continue;
					IL_01af:
					num = 9;
					continue;
					IL_005b:
					num = 15;
					continue;
					IL_03d1:
					num = 14;
					continue;
				}
				break;
			}
			switch (0)
			{
			}
			((CSubSkill)(this)).DmgType = (((CSubSkill)(other)).DmgType);
		}

		public void SetName(string value)
		{
			((CSubSkill)(this)).Name = (string)(value);
		}

		public void SetSkillTag(ESkillBindType value)
		{
			((CSubSkill)(this)).SkillTag = (cfg.skill.ESkillBindType)((int)value);
		}

		public void SetMoveType(EMoveType value)
		{
			((CSubSkill)(this)).MoveType = (cfg.skill.EMoveType)((int)value);
		}

		public void SetBreakParryHitTimes(int value)
		{
			((CSubSkill)(this)).BreakParryHitTimes = (value);
		}

		public void SetDmgPerHit(int value)
		{
			((CSubSkill)(this)).DmgPerHit = (value);
		}

		public void SetEffectAngleX(int value)
		{
			((CSubSkill)(this)).EffectAngleX = (value);
		}

		public void SetEffectAngleY(int value)
		{
			((CSubSkill)(this)).EffectAngleY = (value);
		}

		public void SetEffectAngleZ(int value)
		{
			((CSubSkill)(this)).EffectAngleZ = (value);
		}

		public void SetDodgeTypes(EDodgeType[] value)
		{
			((CSubSkill)(this)).DodgeTypes.Clear();
			((CSubSkill)(this)).DodgeTypes.AddRange(value);
		}

		public void SetChangeDefTypes(int[] value)
		{
			((CSubSkill)(this)).ChangeDefTypes.Clear();
			((CSubSkill)(this)).ChangeDefTypes.AddRange(value);
		}

		public void SetParam0(CSubSkillParam value)
		{
			((CSubSkill)(this)).Param0 = (CSubSkillParam)(value);
		}

		public void SetParam1(CSubSkillParam value)
		{
			((CSubSkill)(this)).Param1 = (CSubSkillParam)(value);
		}

		public void SetParam2(CSubSkillParam value)
		{
			((CSubSkill)(this)).Param2 = (CSubSkillParam)(value);
		}

		public void SetEffectOffsetX(FP value)
		{
			((CSubSkill)(this)).EffectOffsetX = (value);
		}

		public void SetEffectOffsetY(FP value)
		{
			((CSubSkill)(this)).EffectOffsetY = (value);
		}

		public void SetEffectOffsetZ(FP value)
		{
			((CSubSkill)(this)).EffectOffsetZ = (value);
		}

		public void SetEffectIgnoreHitbox(bool value)
		{
			((CSubSkill)(this)).EffectIgnoreHitbox = ((value ? ((byte)1) : ((byte)0))) != 0;
		}

		public void SetArgs(cfg.common.BParam[] value)
		{
			((CSubSkill)(this)).Args.Clear();
			((CSubSkill)(this)).Args.AddRange(value);
		}

		public void SetDmgType(int value)
		{
			((CSubSkill)(this)).DmgType = (value);
		}
	}
}
