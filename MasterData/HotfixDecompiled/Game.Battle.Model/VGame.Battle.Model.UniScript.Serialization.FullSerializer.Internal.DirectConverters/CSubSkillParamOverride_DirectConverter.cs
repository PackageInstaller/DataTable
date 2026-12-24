namespace VGame.Battle.Model.UniScript.Serialization.FullSerializer.Internal.DirectConverters
{
	public sealed class CSubSkillParamOverride_DirectConverter : fsDirectConverter<CSubSkillParamOverride>
	{
		protected unsafe override fsResult DoSerialize(CSubSkillParamOverride model, Dictionary<string, fsData> serialized)
		{
			int num = 21;
			fsResult success = default;
			ref fsResult reference3 = default;
			CSubSkillParamOverride_DirectConverter cSubSkillParamOverride_DirectConverter3 = default;
			Dictionary<string, fsData> dictionary3 = default;
			object obj7 = default;
			object obj6 = default;
			ref fsResult reference = default;
			CSubSkillParamOverride_DirectConverter cSubSkillParamOverride_DirectConverter = default;
			Dictionary<string, fsData> dictionary = default;
			object obj4 = default;
			object obj2 = default;
			object obj = default;
			while (true)
			{
				ref fsResult reference2;
				CSubSkillParamOverride_DirectConverter cSubSkillParamOverride_DirectConverter2;
				Dictionary<string, fsData> dictionary2;
				object obj5;
				object obj3;
				string text;
				switch (num)
				{
				case 13:
					if (((CSubSkillParamOverride)(model)).Has((10)))
					{
						num = 18;
						continue;
					}
					goto IL_0324;
				case 22:
					((fsResult*)((nint)(&success)))->AddMessages((((fsBaseConverter)(this)).SerializeMember<cfg.skill.EAttackType>((Dictionary<string, fsData>)(serialized), (System.Type)(null), (string)("attack_type"), (cfg.skill.EAttackType)((int)((CSubSkillParam)(((CSubSkillParamOverride)(model)).Values)).AttackType))));
					goto IL_057c;
				case 20:
					((fsResult*)((nint)(&success)))->AddMessages((((fsBaseConverter)(this)).SerializeMember<cfg.skill.EAttackDirType>((Dictionary<string, fsData>)(serialized), (System.Type)(null), (string)("attack_dir"), (cfg.skill.EAttackDirType)((int)((CSubSkillParam)(((CSubSkillParamOverride)(model)).Values)).AttackDir))));
					goto IL_0090;
				case 5:
					if (((CSubSkillParamOverride)(model)).Has((ExprUtility.Add((2018297415), (-2018297411)))))
					{
						num = 2;
						continue;
					}
					goto IL_04a5;
				case 18:
					((fsResult*)((nint)(&success)))->AddMessages((((fsBaseConverter)(this)).SerializeMember<int>((Dictionary<string, fsData>)(serialized), (System.Type)(null), (string)("hurt_freeze_frames"), (((CSubSkillParam)(((CSubSkillParamOverride)(model)).Values)).HurtFreezeFrames))));
					goto IL_0324;
				case 3:
					((fsResult*)((nint)(&success)))->AddMessages((((fsBaseConverter)(this)).SerializeMember<FP>((Dictionary<string, fsData>)(serialized), (System.Type)(null), (string)("defender_friction_acceleration"), (((CSubSkillParam)(((CSubSkillParamOverride)(model)).Values)).DefenderFrictionAcceleration))));
					goto IL_007d;
				case 7:
					reference2 = ref reference3;
					cSubSkillParamOverride_DirectConverter2 = cSubSkillParamOverride_DirectConverter3;
					dictionary2 = dictionary3;
					obj5 = obj7;
					obj3 = obj6;
					text = "patch";
					goto IL_0615;
				case 10:
					((fsResult*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference)))->AddMessages((((fsBaseConverter)(cSubSkillParamOverride_DirectConverter)).SerializeMember<string>((Dictionary<string, fsData>)(dictionary), (System.Type)(obj4), (string)(obj2), (string)(obj))));
					if (((CSubSkillParamOverride)(model)).Has((1)))
					{
						num = 16;
						continue;
					}
					goto IL_0085;
				case 8:
					if (((CSubSkillParamOverride)(model)).Has((3)))
					{
						num = 20;
						continue;
					}
					goto IL_0090;
				case 2:
					((fsResult*)((nint)(&success)))->AddMessages((((fsBaseConverter)(this)).SerializeMember<int>((Dictionary<string, fsData>)(serialized), (System.Type)(null), (string)("attack_point"), (((CSubSkillParam)(((CSubSkillParamOverride)(model)).Values)).AttackPoint))));
					goto IL_04a5;
				case 14:
					reference2 = ref reference3;
					cSubSkillParamOverride_DirectConverter2 = cSubSkillParamOverride_DirectConverter3;
					dictionary2 = dictionary3;
					obj5 = obj7;
					obj3 = obj6;
					text = "replace";
					goto IL_0615;
				case 25:
					((fsResult*)((nint)(&success)))->AddMessages((((fsBaseConverter)(this)).SerializeMember<FP>((Dictionary<string, fsData>)(serialized), (System.Type)(null), (string)("power_xz"), (((CSubSkillParam)(((CSubSkillParamOverride)(model)).Values)).PowerXz))));
					goto IL_0405;
				case 1:
					if (((CSubSkillParamOverride)(model)).Has((9)))
					{
						num = 19;
						continue;
					}
					goto IL_03b7;
				case 26:
					((fsResult*)((nint)(&success)))->AddMessages((((fsBaseConverter)(this)).SerializeMember<FP>((Dictionary<string, fsData>)(serialized), (System.Type)(null), (string)("power_y"), (((CSubSkillParam)(((CSubSkillParamOverride)(model)).Values)).PowerY))));
					goto IL_0554;
				case 12:
					if (((CSubSkillParamOverride)(model)).Has((11)))
					{
						num = 11;
						continue;
					}
					goto IL_014c;
				default:
					success = fsResult.Success;
					if (((CSubSkillParamOverride)(model)).Mode != (1))
					{
						obj6 = "$override";
						obj7 = null;
						dictionary3 = serialized;
						cSubSkillParamOverride_DirectConverter3 = this;
						reference3 = ref success;
						num = 7;
					}
					else
					{
						obj6 = "$override";
						obj7 = null;
						dictionary3 = serialized;
						cSubSkillParamOverride_DirectConverter3 = this;
						reference3 = ref success;
						num = 14;
					}
					continue;
				case 24:
					if (((CSubSkillParamOverride)(model)).Has((5)))
					{
						num = 25;
						continue;
					}
					goto IL_0405;
				case 0:
					((fsResult*)((nint)(&success)))->AddMessages((((fsBaseConverter)(this)).SerializeMember<int>((Dictionary<string, fsData>)(serialized), (System.Type)(null), (string)("camera_shake_id"), (((CSubSkillParam)(((CSubSkillParamOverride)(model)).Values)).CameraShakeId))));
					break;
				case 15:
					if (((CSubSkillParamOverride)(model)).Has((2)))
					{
						num = 22;
						continue;
					}
					goto IL_057c;
				case 6:
					((fsResult*)((nint)(&success)))->AddMessages((((fsBaseConverter)(this)).SerializeMember<FP>((Dictionary<string, fsData>)(serialized), (System.Type)(null), (string)("hurt_pos_correct"), (((CSubSkillParam)(((CSubSkillParamOverride)(model)).Values)).HurtPosCorrect))));
					goto IL_00bb;
				case 23:
					if (((CSubSkillParamOverride)(model)).Has((6)))
					{
						num = 26;
						continue;
					}
					goto IL_0554;
				case 4:
					if (((CSubSkillParamOverride)(model)).Has((7)))
					{
						num = 3;
						continue;
					}
					goto IL_007d;
				case 11:
					((fsResult*)((nint)(&success)))->AddMessages((((fsBaseConverter)(this)).SerializeMember<FP>((Dictionary<string, fsData>)(serialized), (System.Type)(null), (string)("stiff_rate"), (((CSubSkillParam)(((CSubSkillParamOverride)(model)).Values)).StiffRate))));
					goto IL_014c;
				case 19:
					((fsResult*)((nint)(&success)))->AddMessages((((fsBaseConverter)(this)).SerializeMember<int>((Dictionary<string, fsData>)(serialized), (System.Type)(null), (string)("attack_freeze_frames"), (((CSubSkillParam)(((CSubSkillParamOverride)(model)).Values)).AttackFreezeFrames))));
					goto IL_03b7;
				case 17:
					if (((CSubSkillParamOverride)(model)).Has((12)))
					{
						num = 0;
						continue;
					}
					break;
				case 16:
					((fsResult*)((nint)(&success)))->AddMessages((((fsBaseConverter)(this)).SerializeMember<cfg.skill.ESubSkillType>((Dictionary<string, fsData>)(serialized), (System.Type)(null), (string)("sub_skill_type"), (cfg.skill.ESubSkillType)((int)((CSubSkillParam)(((CSubSkillParamOverride)(model)).Values)).SubSkillType))));
					goto IL_0085;
				case 9:
					{
						if (((CSubSkillParamOverride)(model)).Has((8)))
						{
							num = 6;
							continue;
						}
						goto IL_00bb;
					}
					IL_0615:
					obj = text;
					obj2 = obj3;
					obj4 = obj5;
					dictionary = dictionary2;
					cSubSkillParamOverride_DirectConverter = cSubSkillParamOverride_DirectConverter2;
					reference = ref reference2;
					num = 10;
					continue;
					IL_007d:
					num = 9;
					continue;
					IL_00bb:
					num = 1;
					continue;
					IL_0324:
					num = 12;
					continue;
					IL_04a5:
					num = 24;
					continue;
					IL_0090:
					num = 5;
					continue;
					IL_014c:
					num = 17;
					continue;
					IL_0554:
					num = 4;
					continue;
					IL_03b7:
					num = 13;
					continue;
					IL_0405:
					num = 23;
					continue;
					IL_057c:
					num = 8;
					continue;
					IL_0085:
					num = 15;
					continue;
				}
				break;
			}
			return success;
		}

		protected unsafe override fsResult DoDeserialize(Dictionary<string, fsData> data, ref CSubSkillParamOverride model)
		{
			fsData value = default;
			fsResult success = default;
						goto __obf_state_2524_default;
			__obf_state_2524_6:
				model = new CSubSkillParamOverride();
				goto IL_0038;
			__obf_state_2524_2:
				if (!(((fsData)(value)).AsString == "replace"))
				{
					goto IL_0063;
				}
				goto IL_00be;
			__obf_state_2524_1:
				((CSubSkillParamOverride)(model)).SetReplaceMode();
				goto IL_0063;
			__obf_state_2524_5:
				((CSubSkillParamOverride)(model)).Reset();
				success = fsResult.Success;
				if (data.TryGetValue("$override", out value))
				{
					goto __obf_state_2524_0;
				}
				goto IL_00be;
			__obf_state_2524_0:
				if (((fsData)(value)).IsString)
				{
					goto __obf_state_2524_2;
				}
				goto IL_00be;
			__obf_state_2524_default:
				if (model == null)
				{
					goto __obf_state_2524_6;
				}
				goto IL_0038;
			__obf_state_2524_4:
				{
					cfg.skill.ESubSkillType eSubSkillType = ((CSubSkillParam)(((CSubSkillParamOverride)(model)).Values)).SubSkillType;
					((CSubSkillParamOverride_DirectConverter)(this)).DeserializeIfPresent<cfg.skill.ESubSkillType>((Dictionary<string, fsData>)(data), (string)("sub_skill_type"), ref eSubSkillType, (1), (CSubSkillParamOverride)(model), ref success);
					((CSubSkillParam)(((CSubSkillParamOverride)(model)).Values)).SubSkillType = (cfg.skill.ESubSkillType)((int)eSubSkillType);
					cfg.skill.EAttackType eAttackType = ((CSubSkillParam)(((CSubSkillParamOverride)(model)).Values)).AttackType;
					((CSubSkillParamOverride_DirectConverter)(this)).DeserializeIfPresent<cfg.skill.EAttackType>((Dictionary<string, fsData>)(data), (string)("attack_type"), ref eAttackType, (2), (CSubSkillParamOverride)(model), ref success);
					((CSubSkillParam)(((CSubSkillParamOverride)(model)).Values)).AttackType = (cfg.skill.EAttackType)((int)eAttackType);
					cfg.skill.EAttackDirType eAttackDirType = ((CSubSkillParam)(((CSubSkillParamOverride)(model)).Values)).AttackDir;
					((CSubSkillParamOverride_DirectConverter)(this)).DeserializeIfPresent<cfg.skill.EAttackDirType>((Dictionary<string, fsData>)(data), (string)("attack_dir"), ref eAttackDirType, (3), (CSubSkillParamOverride)(model), ref success);
					((CSubSkillParam)(((CSubSkillParamOverride)(model)).Values)).AttackDir = (cfg.skill.EAttackDirType)((int)eAttackDirType);
					int num2 = ((CSubSkillParam)(((CSubSkillParamOverride)(model)).Values)).AttackPoint;
					((CSubSkillParamOverride_DirectConverter)(this)).DeserializeIfPresent<int>((Dictionary<string, fsData>)(data), (string)("attack_point"), ref num2, (ExprUtility.Add((2018297415), (-2018297411))), (CSubSkillParamOverride)(model), ref success);
					((CSubSkillParam)(((CSubSkillParamOverride)(model)).Values)).AttackPoint = (num2);
					FP fP = ((CSubSkillParam)(((CSubSkillParamOverride)(model)).Values)).PowerXz;
					((CSubSkillParamOverride_DirectConverter)(this)).DeserializeIfPresent<FP>((Dictionary<string, fsData>)(data), (string)("power_xz"), ref fP, (5), (CSubSkillParamOverride)(model), ref success);
					((CSubSkillParam)(((CSubSkillParamOverride)(model)).Values)).PowerXz = (fP);
					FP fP2 = ((CSubSkillParam)(((CSubSkillParamOverride)(model)).Values)).PowerY;
					((CSubSkillParamOverride_DirectConverter)(this)).DeserializeIfPresent<FP>((Dictionary<string, fsData>)(data), (string)("power_y"), ref fP2, (6), (CSubSkillParamOverride)(model), ref success);
					((CSubSkillParam)(((CSubSkillParamOverride)(model)).Values)).PowerY = (fP2);
					FP fP3 = ((CSubSkillParam)(((CSubSkillParamOverride)(model)).Values)).DefenderFrictionAcceleration;
					((CSubSkillParamOverride_DirectConverter)(this)).DeserializeIfPresent<FP>((Dictionary<string, fsData>)(data), (string)("defender_friction_acceleration"), ref fP3, (7), (CSubSkillParamOverride)(model), ref success);
					((CSubSkillParam)(((CSubSkillParamOverride)(model)).Values)).DefenderFrictionAcceleration = (fP3);
					FP fP4 = ((CSubSkillParam)(((CSubSkillParamOverride)(model)).Values)).HurtPosCorrect;
					((CSubSkillParamOverride_DirectConverter)(this)).DeserializeIfPresent<FP>((Dictionary<string, fsData>)(data), (string)("hurt_pos_correct"), ref fP4, (8), (CSubSkillParamOverride)(model), ref success);
					((CSubSkillParam)(((CSubSkillParamOverride)(model)).Values)).HurtPosCorrect = (fP4);
					int num3 = ((CSubSkillParam)(((CSubSkillParamOverride)(model)).Values)).AttackFreezeFrames;
					((CSubSkillParamOverride_DirectConverter)(this)).DeserializeIfPresent<int>((Dictionary<string, fsData>)(data), (string)("attack_freeze_frames"), ref num3, (9), (CSubSkillParamOverride)(model), ref success);
					((CSubSkillParam)(((CSubSkillParamOverride)(model)).Values)).AttackFreezeFrames = (num3);
					int num4 = ((CSubSkillParam)(((CSubSkillParamOverride)(model)).Values)).HurtFreezeFrames;
					((CSubSkillParamOverride_DirectConverter)(this)).DeserializeIfPresent<int>((Dictionary<string, fsData>)(data), (string)("hurt_freeze_frames"), ref num4, (10), (CSubSkillParamOverride)(model), ref success);
					((CSubSkillParam)(((CSubSkillParamOverride)(model)).Values)).HurtFreezeFrames = (num4);
					FP fP5 = ((CSubSkillParam)(((CSubSkillParamOverride)(model)).Values)).StiffRate;
					((CSubSkillParamOverride_DirectConverter)(this)).DeserializeIfPresent<FP>((Dictionary<string, fsData>)(data), (string)("stiff_rate"), ref fP5, (11), (CSubSkillParamOverride)(model), ref success);
					((CSubSkillParam)(((CSubSkillParamOverride)(model)).Values)).StiffRate = (fP5);
					int num5 = ((CSubSkillParam)(((CSubSkillParamOverride)(model)).Values)).CameraShakeId;
					((CSubSkillParamOverride_DirectConverter)(this)).DeserializeIfPresent<int>((Dictionary<string, fsData>)(data), (string)("camera_shake_id"), ref num5, (12), (CSubSkillParamOverride)(model), ref success);
					((CSubSkillParam)(((CSubSkillParamOverride)(model)).Values)).CameraShakeId = (num5);
					return success;
				}
			IL_0063:
				goto __obf_state_2524_4;
			IL_0038:
				goto __obf_state_2524_5;
			IL_00be:
				goto __obf_state_2524_1;


		}

		public override object CreateInstance(fsData data, System.Type storageType)
		{
			return new CSubSkillParamOverride();
		}

		private unsafe void DeserializeIfPresent<T>(Dictionary<string, fsData> data, string jsonName, ref T target, int order, CSubSkillParamOverride model, ref fsResult result)
		{
			if (data.TryGetValue(jsonName, out var value))
			{
				object obj = target;
				fsResult fsResult2 = ((fsSerializer)(Serializer)).TryDeserialize((fsData)(value), (System.Type)(typeof(T)), ref obj, (System.Type)(null));
				((fsResult*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref result)))->AddMessages((fsResult2));
				if (((fsResult*)((nint)(&fsResult2)))->Succeeded)
				{
					target = (T)obj;
					((CSubSkillParamOverride)(model)).Set((order));
				}
			}
		}
	}
}
