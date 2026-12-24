namespace VGame.Battle.Model.UniScript.Serialization.FullSerializer.Internal.DirectConverters
{
	public sealed class CSubSkillOverride_DirectConverter : fsDirectConverter<CSubSkillOverride>
	{
		protected unsafe override fsResult DoSerialize(CSubSkillOverride model, Dictionary<string, fsData> serialized)
		{
			int num = 38;
			fsResult success = default;
			while (true)
			{
				switch (num)
				{
				case 18:
					if (((CSubSkillOverride)(model)).Has((13)))
					{
						num = 7;
						continue;
					}
					goto IL_0612;
				case 29:
					((fsResult*)((nint)(&success)))->AddMessages((((fsBaseConverter)(this)).SerializeMember<FP>((Dictionary<string, fsData>)(serialized), (System.Type)(null), (string)("effect_offset_y"), (((CSubSkill)(((CSubSkillOverride)(model)).Values)).EffectOffsetY))));
					goto IL_06eb;
				case 37:
					if (((CSubSkillOverride)(model)).Has((ExprUtility.Xor((2145438344), (2145438343)))))
					{
						num = 29;
						continue;
					}
					goto IL_06eb;
				case 3:
					((fsResult*)((nint)(&success)))->AddMessages((((fsBaseConverter)(this)).SerializeMember<CSubSkillParamOverride>((Dictionary<string, fsData>)(serialized), (System.Type)(null), (string)("param0"), (CSubSkillParamOverride)(model.Param0))));
					goto IL_0353;
				case 4:
					if (((CSubSkillOverride)(model)).Has((9)))
					{
						num = 14;
						continue;
					}
					goto IL_0522;
				case 31:
					if (((CSubSkillOverride)(model)).Has((ExprUtility.Add((2018297415), (-2018297411)))))
					{
						num = 25;
						continue;
					}
					goto IL_06a1;
				case 2:
					((fsResult*)((nint)(&success)))->AddMessages((((fsBaseConverter)(this)).SerializeMember<cfg.skill.ESkillBindType>((Dictionary<string, fsData>)(serialized), (System.Type)(null), (string)("skillTag"), (cfg.skill.ESkillBindType)((int)((CSubSkill)(((CSubSkillOverride)(model)).Values)).SkillTag))));
					goto IL_026e;
				case 14:
					((fsResult*)((nint)(&success)))->AddMessages((((fsBaseConverter)(this)).SerializeMember<List<cfg.skill.EDodgeType>>((Dictionary<string, fsData>)(serialized), (System.Type)(null), (string)("doge_types"), (List<cfg.skill.EDodgeType>)(((CSubSkill)(((CSubSkillOverride)(model)).Values)).DodgeTypes))));
					goto IL_0522;
				case 13:
					if (((CSubSkillOverride)(model)).Has((10)))
					{
						num = 32;
						continue;
					}
					goto IL_02f3;
				case 34:
					if (((CSubSkillOverride)(model)).Has((17)))
					{
						num = 0;
						continue;
					}
					goto IL_0756;
				case 33:
					if (((CSubSkillOverride)(model)).Has((0)))
					{
						num = 27;
						continue;
					}
					goto IL_0114;
				case 32:
					((fsResult*)((nint)(&success)))->AddMessages((((fsBaseConverter)(this)).SerializeMember<List<int>>((Dictionary<string, fsData>)(serialized), (System.Type)(null), (string)("change_def_types"), (List<int>)(((CSubSkill)(((CSubSkillOverride)(model)).Values)).ChangeDefTypes))));
					goto IL_02f3;
				case 16:
					if (((CSubSkillOverride)(model)).Has((7)))
					{
						num = 1;
						continue;
					}
					goto IL_00ad;
				case 10:
					((fsResult*)((nint)(&success)))->AddMessages((((fsBaseConverter)(this)).SerializeMember<int>((Dictionary<string, fsData>)(serialized), (System.Type)(null), (string)("effect_angle_x"), (((CSubSkill)(((CSubSkillOverride)(model)).Values)).EffectAngleX))));
					goto IL_0178;
				case 5:
					((fsResult*)((nint)(&success)))->AddMessages((((fsBaseConverter)(this)).SerializeMember<CSubSkillParamOverride>((Dictionary<string, fsData>)(serialized), (System.Type)(null), (string)("param1"), (CSubSkillParamOverride)(model.Param1))));
					goto IL_081f;
				case 20:
					if (((CSubSkillOverride)(model)).Has((ExprUtility.Xor((-2121671537), (-2121671549)))))
					{
						num = 5;
						continue;
					}
					goto IL_081f;
				case 11:
					if (((CSubSkillOverride)(model)).Has((14)))
					{
						num = 24;
						continue;
					}
					goto IL_085e;
				case 36:
					if (((CSubSkillOverride)(model)).Has((3)))
					{
						num = 8;
						continue;
					}
					goto IL_0109;
				case 28:
					((fsResult*)((nint)(&success)))->AddMessages((((fsBaseConverter)(this)).SerializeMember<cfg.skill.EMoveType>((Dictionary<string, fsData>)(serialized), (System.Type)(null), (string)("move_type"), (cfg.skill.EMoveType)((int)((CSubSkill)(((CSubSkillOverride)(model)).Values)).MoveType))));
					goto IL_00e4;
				case 21:
					((fsResult*)((nint)(&success)))->AddMessages((((fsBaseConverter)(this)).SerializeMember<List<cfg.common.BParam>>((Dictionary<string, fsData>)(serialized), (System.Type)(null), (string)("args"), (List<cfg.common.BParam>)(((CSubSkill)(((CSubSkillOverride)(model)).Values)).Args))));
					goto IL_012a;
				case 23:
					if (((CSubSkillOverride)(model)).Has((2)))
					{
						num = 28;
						continue;
					}
					goto IL_00e4;
				default:
					success = fsResult.Success;
					if (model == null)
					{
						return success;
					}
					num = 33;
					continue;
				case 25:
					((fsResult*)((nint)(&success)))->AddMessages((((fsBaseConverter)(this)).SerializeMember<int>((Dictionary<string, fsData>)(serialized), (System.Type)(null), (string)("dmg_per_hit"), (((CSubSkill)(((CSubSkillOverride)(model)).Values)).DmgPerHit))));
					goto IL_06a1;
				case 7:
					((fsResult*)((nint)(&success)))->AddMessages((((fsBaseConverter)(this)).SerializeMember<CSubSkillParamOverride>((Dictionary<string, fsData>)(serialized), (System.Type)(null), (string)("param2"), (CSubSkillParamOverride)(model.Param2))));
					goto IL_0612;
				case 15:
					if (((CSubSkillOverride)(model)).Has((8)))
					{
						num = 17;
						continue;
					}
					goto IL_061d;
				case 8:
					((fsResult*)((nint)(&success)))->AddMessages((((fsBaseConverter)(this)).SerializeMember<int>((Dictionary<string, fsData>)(serialized), (System.Type)(null), (string)("break_parry_hit_times"), (((CSubSkill)(((CSubSkillOverride)(model)).Values)).BreakParryHitTimes))));
					goto IL_0109;
				case 19:
					if (((CSubSkillOverride)(model)).Has((18)))
					{
						num = 21;
						continue;
					}
					goto IL_012a;
				case 24:
					((fsResult*)((nint)(&success)))->AddMessages((((fsBaseConverter)(this)).SerializeMember<FP>((Dictionary<string, fsData>)(serialized), (System.Type)(null), (string)("effect_offset_x"), (((CSubSkill)(((CSubSkillOverride)(model)).Values)).EffectOffsetX))));
					goto IL_085e;
				case 9:
					((fsResult*)((nint)(&success)))->AddMessages((((fsBaseConverter)(this)).SerializeMember<int>((Dictionary<string, fsData>)(serialized), (System.Type)(null), (string)("dmg_type"), (((CSubSkill)(((CSubSkillOverride)(model)).Values)).DmgType))));
					break;
				case 30:
					if (((CSubSkillOverride)(model)).Has((19)))
					{
						num = 9;
						continue;
					}
					break;
				case 12:
					if (((CSubSkillOverride)(model)).Has((16)))
					{
						num = 6;
						continue;
					}
					goto IL_03b0;
				case 26:
					if (((CSubSkillOverride)(model)).Has((6)))
					{
						num = 10;
						continue;
					}
					goto IL_0178;
				case 35:
					if (((CSubSkillOverride)(model)).Has((1)))
					{
						num = 2;
						continue;
					}
					goto IL_026e;
				case 0:
					((fsResult*)((nint)(&success)))->AddMessages((((fsBaseConverter)(this)).SerializeMember<bool>((Dictionary<string, fsData>)(serialized), (System.Type)(null), (string)("effect_ignore_hitbox"), ((((CSubSkill)(((CSubSkillOverride)(model)).Values)).EffectIgnoreHitbox ? ((byte)1) : ((byte)0))) != 0)));
					goto IL_0756;
				case 27:
					((fsResult*)((nint)(&success)))->AddMessages((((fsBaseConverter)(this)).SerializeMember<string>((Dictionary<string, fsData>)(serialized), (System.Type)(null), (string)("name"), (string)(((CSubSkill)(((CSubSkillOverride)(model)).Values)).Name))));
					goto IL_0114;
				case 1:
					((fsResult*)((nint)(&success)))->AddMessages((((fsBaseConverter)(this)).SerializeMember<int>((Dictionary<string, fsData>)(serialized), (System.Type)(null), (string)("effect_angle_y"), (((CSubSkill)(((CSubSkillOverride)(model)).Values)).EffectAngleY))));
					goto IL_00ad;
				case 6:
					((fsResult*)((nint)(&success)))->AddMessages((((fsBaseConverter)(this)).SerializeMember<FP>((Dictionary<string, fsData>)(serialized), (System.Type)(null), (string)("effect_offset_z"), (((CSubSkill)(((CSubSkillOverride)(model)).Values)).EffectOffsetZ))));
					goto IL_03b0;
				case 22:
					if (((CSubSkillOverride)(model)).Has((ExprUtility.Multiply((-1698596379), (-1555418321)))))
					{
						num = 3;
						continue;
					}
					goto IL_0353;
				case 17:
					{
						((fsResult*)((nint)(&success)))->AddMessages((((fsBaseConverter)(this)).SerializeMember<int>((Dictionary<string, fsData>)(serialized), (System.Type)(null), (string)("effect_angle_z"), (((CSubSkill)(((CSubSkillOverride)(model)).Values)).EffectAngleZ))));
						goto IL_061d;
					}
					IL_02f3:
					num = 22;
					continue;
					IL_03b0:
					num = 34;
					continue;
					IL_026e:
					num = 23;
					continue;
					IL_061d:
					num = 4;
					continue;
					IL_06eb:
					num = 12;
					continue;
					IL_06a1:
					num = 26;
					continue;
					IL_012a:
					num = 30;
					continue;
					IL_00e4:
					num = 36;
					continue;
					IL_0109:
					num = 31;
					continue;
					IL_0522:
					num = 13;
					continue;
					IL_085e:
					num = 37;
					continue;
					IL_081f:
					num = 18;
					continue;
					IL_0178:
					num = 16;
					continue;
					IL_0353:
					num = 20;
					continue;
					IL_00ad:
					num = 15;
					continue;
					IL_0114:
					num = 35;
					continue;
					IL_0612:
					num = 11;
					continue;
					IL_0756:
					num = 19;
					continue;
				}
				break;
			}
			return success;
		}

		protected unsafe override fsResult DoDeserialize(Dictionary<string, fsData> data, ref CSubSkillOverride model)
		{
						goto __obf_state_2523_default;
			__obf_state_2523_default:
				if (model == null)
				{
					goto __obf_state_2523_1;
				}
				goto IL_001c;
			__obf_state_2523_1:
				model = new CSubSkillOverride();
				goto IL_001c;
			__obf_state_2523_0:
				{
					((CSubSkillOverride)(model)).Reset();
					fsResult success = fsResult.Success;
					string text = ((CSubSkill)(((CSubSkillOverride)(model)).Values)).Name;
					((CSubSkillOverride_DirectConverter)(this)).DeserializeIfPresent<string>((Dictionary<string, fsData>)(data), (string)("name"), ref text, (ExprUtility.Multiply((-1691519837), (0))), (CSubSkillOverride)(model), ref success);
					((CSubSkill)(((CSubSkillOverride)(model)).Values)).Name = (string)(text);
					cfg.skill.ESkillBindType eSkillBindType = ((CSubSkill)(((CSubSkillOverride)(model)).Values)).SkillTag;
					((CSubSkillOverride_DirectConverter)(this)).DeserializeIfPresent<cfg.skill.ESkillBindType>((Dictionary<string, fsData>)(data), (string)("skillTag"), ref eSkillBindType, (1), (CSubSkillOverride)(model), ref success);
					((CSubSkill)(((CSubSkillOverride)(model)).Values)).SkillTag = (cfg.skill.ESkillBindType)((int)eSkillBindType);
					cfg.skill.EMoveType eMoveType = ((CSubSkill)(((CSubSkillOverride)(model)).Values)).MoveType;
					((CSubSkillOverride_DirectConverter)(this)).DeserializeIfPresent<cfg.skill.EMoveType>((Dictionary<string, fsData>)(data), (string)("move_type"), ref eMoveType, (2), (CSubSkillOverride)(model), ref success);
					((CSubSkill)(((CSubSkillOverride)(model)).Values)).MoveType = (cfg.skill.EMoveType)((int)eMoveType);
					int num2 = ((CSubSkill)(((CSubSkillOverride)(model)).Values)).BreakParryHitTimes;
					((CSubSkillOverride_DirectConverter)(this)).DeserializeIfPresent<int>((Dictionary<string, fsData>)(data), (string)("break_parry_hit_times"), ref num2, (3), (CSubSkillOverride)(model), ref success);
					((CSubSkill)(((CSubSkillOverride)(model)).Values)).BreakParryHitTimes = (num2);
					int num3 = ((CSubSkill)(((CSubSkillOverride)(model)).Values)).DmgPerHit;
					((CSubSkillOverride_DirectConverter)(this)).DeserializeIfPresent<int>((Dictionary<string, fsData>)(data), (string)("dmg_per_hit"), ref num3, (ExprUtility.Add((2018297415), (-2018297411))), (CSubSkillOverride)(model), ref success);
					((CSubSkill)(((CSubSkillOverride)(model)).Values)).DmgPerHit = (num3);
					int num4 = ((CSubSkill)(((CSubSkillOverride)(model)).Values)).EffectAngleX;
					((CSubSkillOverride_DirectConverter)(this)).DeserializeIfPresent<int>((Dictionary<string, fsData>)(data), (string)("effect_angle_x"), ref num4, (6), (CSubSkillOverride)(model), ref success);
					((CSubSkill)(((CSubSkillOverride)(model)).Values)).EffectAngleX = (num4);
					int num5 = ((CSubSkill)(((CSubSkillOverride)(model)).Values)).EffectAngleY;
					((CSubSkillOverride_DirectConverter)(this)).DeserializeIfPresent<int>((Dictionary<string, fsData>)(data), (string)("effect_angle_y"), ref num5, (7), (CSubSkillOverride)(model), ref success);
					((CSubSkill)(((CSubSkillOverride)(model)).Values)).EffectAngleY = (num5);
					int num6 = ((CSubSkill)(((CSubSkillOverride)(model)).Values)).EffectAngleZ;
					((CSubSkillOverride_DirectConverter)(this)).DeserializeIfPresent<int>((Dictionary<string, fsData>)(data), (string)("effect_angle_z"), ref num6, (8), (CSubSkillOverride)(model), ref success);
					((CSubSkill)(((CSubSkillOverride)(model)).Values)).EffectAngleZ = (num6);
					List<cfg.skill.EDodgeType> list = ((CSubSkill)(((CSubSkillOverride)(model)).Values)).DodgeTypes;
					((CSubSkillOverride_DirectConverter)(this)).DeserializeIfPresent<List<cfg.skill.EDodgeType>>((Dictionary<string, fsData>)(data), (string)("doge_types"), ref list, (9), (CSubSkillOverride)(model), ref success);
					((CSubSkill)(((CSubSkillOverride)(model)).Values)).DodgeTypes = (List<cfg.skill.EDodgeType>)(list);
					List<int> list2 = ((CSubSkill)(((CSubSkillOverride)(model)).Values)).ChangeDefTypes;
					((CSubSkillOverride_DirectConverter)(this)).DeserializeIfPresent<List<int>>((Dictionary<string, fsData>)(data), (string)("change_def_types"), ref list2, (10), (CSubSkillOverride)(model), ref success);
					((CSubSkill)(((CSubSkillOverride)(model)).Values)).ChangeDefTypes = (List<int>)(list2);
					CSubSkillParamOverride param = model.Param0;
					((CSubSkillOverride_DirectConverter)(this)).DeserializeIfPresent<CSubSkillParamOverride>((Dictionary<string, fsData>)(data), (string)("param0"), ref param, (11), (CSubSkillOverride)(model), ref success);
					model.Param0 = param;
					CSubSkillParamOverride param2 = model.Param1;
					((CSubSkillOverride_DirectConverter)(this)).DeserializeIfPresent<CSubSkillParamOverride>((Dictionary<string, fsData>)(data), (string)("param1"), ref param2, (12), (CSubSkillOverride)(model), ref success);
					model.Param1 = param2;
					CSubSkillParamOverride param3 = model.Param2;
					((CSubSkillOverride_DirectConverter)(this)).DeserializeIfPresent<CSubSkillParamOverride>((Dictionary<string, fsData>)(data), (string)("param2"), ref param3, (13), (CSubSkillOverride)(model), ref success);
					model.Param2 = param3;
					FP fP = ((CSubSkill)(((CSubSkillOverride)(model)).Values)).EffectOffsetX;
					((CSubSkillOverride_DirectConverter)(this)).DeserializeIfPresent<FP>((Dictionary<string, fsData>)(data), (string)("effect_offset_x"), ref fP, (ExprUtility.Add((1343776737), (-1343776723))), (CSubSkillOverride)(model), ref success);
					((CSubSkill)(((CSubSkillOverride)(model)).Values)).EffectOffsetX = (fP);
					FP fP2 = ((CSubSkill)(((CSubSkillOverride)(model)).Values)).EffectOffsetY;
					((CSubSkillOverride_DirectConverter)(this)).DeserializeIfPresent<FP>((Dictionary<string, fsData>)(data), (string)("effect_offset_y"), ref fP2, (0x7FE0CA88 ^ 2145438343), (CSubSkillOverride)(model), ref success);
					((CSubSkill)(((CSubSkillOverride)(model)).Values)).EffectOffsetY = (fP2);
					FP fP3 = ((CSubSkill)(((CSubSkillOverride)(model)).Values)).EffectOffsetZ;
					((CSubSkillOverride_DirectConverter)(this)).DeserializeIfPresent<FP>((Dictionary<string, fsData>)(data), (string)("effect_offset_z"), ref fP3, (16), (CSubSkillOverride)(model), ref success);
					((CSubSkill)(((CSubSkillOverride)(model)).Values)).EffectOffsetZ = (fP3);
					bool flag = ((CSubSkill)(((CSubSkillOverride)(model)).Values)).EffectIgnoreHitbox;
					((CSubSkillOverride_DirectConverter)(this)).DeserializeIfPresent<bool>((Dictionary<string, fsData>)(data), (string)("effect_ignore_hitbox"), ref flag, (17), (CSubSkillOverride)(model), ref success);
					((CSubSkill)(((CSubSkillOverride)(model)).Values)).EffectIgnoreHitbox = ((flag ? ((byte)1) : ((byte)0))) != 0;
					List<cfg.common.BParam> list3 = ((CSubSkill)(((CSubSkillOverride)(model)).Values)).Args;
					((CSubSkillOverride_DirectConverter)(this)).DeserializeIfPresent<List<cfg.common.BParam>>((Dictionary<string, fsData>)(data), (string)("args"), ref list3, (18), (CSubSkillOverride)(model), ref success);
					((CSubSkill)(((CSubSkillOverride)(model)).Values)).Args = (List<cfg.common.BParam>)(list3);
					int num7 = ((CSubSkill)(((CSubSkillOverride)(model)).Values)).DmgType;
					((CSubSkillOverride_DirectConverter)(this)).DeserializeIfPresent<int>((Dictionary<string, fsData>)(data), (string)("dmg_type"), ref num7, (19), (CSubSkillOverride)(model), ref success);
					((CSubSkill)(((CSubSkillOverride)(model)).Values)).DmgType = (num7);
					return success;
				}
			IL_001c:
				goto __obf_state_2523_0;


		}

		public override object CreateInstance(fsData data, System.Type storageType)
		{
			return new CSubSkillOverride();
		}

		private unsafe void DeserializeIfPresent<T>(Dictionary<string, fsData> data, string jsonName, ref T target, int order, CSubSkillOverride model, ref fsResult result)
		{
			if (data.TryGetValue(jsonName, out var value))
			{
				object obj = target;
				fsResult fsResult2 = ((fsSerializer)(Serializer)).TryDeserialize((fsData)(value), (System.Type)(typeof(T)), ref obj, (System.Type)(null));
				((fsResult*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref result)))->AddMessages((fsResult2));
				if (((fsResult*)((nint)(&fsResult2)))->Succeeded)
				{
					target = (T)obj;
					((CSubSkillOverride)(model)).Set((order));
				}
			}
		}
	}
}
