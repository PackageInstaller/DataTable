namespace VGame.UniScript.Impl
{
	public class AT_ModifySubSkillParamsHandler : ASimpleTaskHandler<AT_ModifySubSkillParams>
	{
		protected override void OnExecute(AT_ModifySubSkillParams task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_00f7;
			IL_00f7:
			num = 3;
			goto IL_000b;
			IL_000b:
			Entity entity3 = default;
			Entity entity = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					entity3 = ((Task)(task)).Agent<Entity>();
					entity = entity3;
					if (task.isDefender)
					{
						num = 1;
						continue;
					}
					goto IL_00ec;
				case 1:
					entity = ((HurtComponent)(((Entity)(entity3)).GetComponent<HurtComponent>())).AttackInfo.Attacker;
					goto IL_00ec;
				case 2:
				{
					Entity entity2 = entity3;
					((AT_ModifySubSkillParamsHandler)(this)).ModifySkillParams((AT_ModifySubSkillParams)(task), (CSubSkill)(((HurtComponent)(((Entity)(entity2)).GetComponent<HurtComponent>())).AttackInfo.SubSkillConfigClone), (Entity)(entity2));
					return;
				}
				case 0:
					{
						((AT_ModifySubSkillParamsHandler)(this)).ModifySkillParams((AT_ModifySubSkillParams)(task), (CSubSkill)(((SkillComponent)(((Entity)(entity)).GetComponent<SkillComponent>())).SubSkillConfigClone), (Entity)(entity));
						if (task.isDefender)
						{
							num = 2;
							continue;
						}
						return;
					}
					IL_00ec:
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((504806067));
			goto IL_00f7;
		}

		private void ModifySkillParams(AT_ModifySubSkillParams task, CSubSkill conf, Entity owner)
		{
			int num;
			if (TraceRt.On)
			{
				num = 38;
				goto IL_000b;
			}
			goto IL_049c;
			IL_049c:
			num = 40;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 27:
					if (task.modifyDefenderFrictionAcceleration2)
					{
						num = 67;
						continue;
					}
					goto IL_0d24;
				case 6:
					((CSubSkill)(conf)).SetDmgPerHit((task.DmgPerHit));
					goto IL_01cd;
				case 83:
					((CSubSkillParam)(((CSubSkill)(conf)).Param0)).SubSkillType = (ESubSkillType)((int)task.SubSkillType);
					goto IL_0b84;
				case 75:
					if (task.modifyAttackDir2)
					{
						num = 11;
						continue;
					}
					goto IL_0657;
				case 71:
					if (task.modifyHurtPosCorrect2)
					{
						num = 73;
						continue;
					}
					goto IL_026d;
				case 50:
					if (task.modifyHurtFreezeFrames3)
					{
						num = 23;
						continue;
					}
					goto IL_0ced;
				case 21:
					((CSubSkillParam)(((CSubSkill)(conf)).Param0)).CameraShakeId = (task.CameraShakeId);
					goto IL_0cd2;
				case 78:
					((CSubSkill)(conf)).SetEffectAngleY((task.EffectAngleY));
					goto IL_0cbc;
				case 4:
					if (task.modifyAttackPoint2)
					{
						num = 39;
						continue;
					}
					goto IL_02f5;
				case 52:
					((CSubSkillParam)(((CSubSkill)(conf)).Param2)).AttackDir = (EAttackDirType)((int)task.AttackDir3);
					goto IL_0ca6;
				case 79:
					if (task.modifyCameraShakeId2)
					{
						num = 84;
						continue;
					}
					goto IL_01c2;
				case 57:
					((CSubSkill)(conf)).SetDodgeTypes((task.DodgeTypes));
					goto IL_04fe;
				case 70:
					if (task.modifyEffectAngleX)
					{
						num = 15;
						continue;
					}
					goto IL_0d03;
				case 72:
					if (task.modifyChangeDefTypes)
					{
						num = 85;
						continue;
					}
					goto IL_0868;
				case 49:
					((CSubSkill)(conf)).SetSkillTag((ESkillBindType)((int)task.SkillTag));
					goto IL_0486;
				case 59:
					((CSubSkillParam)(((CSubSkill)(conf)).Param2)).PowerXz = ((task.PowerXz3));
					goto IL_0b5f;
				case 14:
					((CSubSkillParam)(((CSubSkill)(conf)).Param1)).SubSkillType = (ESubSkillType)((int)task.SubSkillType2);
					goto IL_02c9;
				case 84:
					((CSubSkillParam)(((CSubSkill)(conf)).Param1)).CameraShakeId = (task.CameraShakeId2);
					goto IL_01c2;
				case 69:
					if (task.enableModify2)
					{
						num = 18;
						continue;
					}
					return;
				case 58:
					((CSubSkill)(conf)).SetEffectAngleZ((task.EffectAngleZ));
					goto IL_05d4;
				case 11:
					((CSubSkillParam)(((CSubSkill)(conf)).Param1)).AttackDir = (EAttackDirType)((int)task.AttackDir2);
					goto IL_0657;
				case 63:
					if (task.modifyEffectAngleY)
					{
						num = 78;
						continue;
					}
					goto IL_0cbc;
				case 32:
					((CSubSkill)(conf)).SetMoveType((EMoveType)((int)task.MoveType));
					goto IL_05c9;
				case 2:
					if (task.modifyDefenderFrictionAcceleration3)
					{
						num = 60;
						continue;
					}
					goto IL_06aa;
				case 87:
					if (task.modifyHurtFreezeFrames)
					{
						num = 55;
						continue;
					}
					goto IL_08d4;
				case 60:
					((CSubSkillParam)(((CSubSkill)(conf)).Param2)).DefenderFrictionAcceleration = ((task.DefenderFrictionAcceleration3));
					goto IL_06aa;
				case 18:
					if (task.modifySubSkillType3)
					{
						num = 54;
						continue;
					}
					goto IL_0450;
				case 8:
					if (task.modifyAttackType2)
					{
						num = 20;
						continue;
					}
					goto IL_0bcf;
				case 22:
					((CSubSkillParam)(((CSubSkill)(conf)).Param0)).AttackFreezeFrames = (task.AttackFreezeFrames);
					goto IL_0224;
				case 15:
					((CSubSkill)(conf)).SetEffectAngleX((task.EffectAngleX));
					goto IL_0d03;
				case 61:
					if (task.modifyAttackType3)
					{
						num = 76;
						continue;
					}
					goto IL_0873;
				case 86:
					((CSubSkillParam)(((CSubSkill)(conf)).Param1)).AttackFreezeFrames = (task.AttackFreezeFrames2);
					goto IL_04d8;
				case 47:
					((CSubSkillParam)(((CSubSkill)(conf)).Param0)).HurtPosCorrect = (task.HurtPosCorrect);
					goto IL_02ea;
				case 5:
					if (task.modifyDmgType)
					{
						num = 82;
						continue;
					}
					goto IL_0c7b;
				case 40:
					if (task.modifyskillTag)
					{
						num = 49;
						continue;
					}
					goto IL_0486;
				case 53:
					((CSubSkillParam)(((CSubSkill)(conf)).Param2)).AttackPoint = (task.AttackPoint3);
					goto IL_04b7;
				case 10:
					if (task.modifyPowerY2)
					{
						num = 46;
						continue;
					}
					goto IL_0cb1;
				case 66:
					if (task.modifyAttackFreezeFrames)
					{
						num = 22;
						continue;
					}
					goto IL_0224;
				case 67:
					((CSubSkillParam)(((CSubSkill)(conf)).Param1)).DefenderFrictionAcceleration = ((task.DefenderFrictionAcceleration2));
					goto IL_0d24;
				case 0:
					((CSubSkillParam)(((CSubSkill)(conf)).Param2)).CameraShakeId = (task.CameraShakeId3);
					return;
				case 81:
					((CSubSkill)(conf)).SetBreakParryHitTimes((task.BreakParryTimes));
					goto IL_01e3;
				case 29:
					if (task.modifyHurtFreezeFrames2)
					{
						num = 7;
						continue;
					}
					goto IL_0817;
				case 55:
					((CSubSkillParam)(((CSubSkill)(conf)).Param0)).HurtFreezeFrames = (task.HurtFreezeFrames);
					goto IL_08d4;
				case 13:
					if (task.enableModify1)
					{
						num = 3;
						continue;
					}
					goto IL_01c2;
				case 80:
					if (task.modifyAttackFreezeFrames2)
					{
						num = 86;
						continue;
					}
					goto IL_04d8;
				case 35:
					if (task.modifyDefenderFrictionAcceleration)
					{
						num = 19;
						continue;
					}
					goto IL_0954;
				case 37:
					if (task.modifyPowerY3)
					{
						num = 41;
						continue;
					}
					goto IL_0c70;
				case 24:
					((CSubSkillParam)(((CSubSkill)(conf)).Param0)).PowerY = ((task.PowerY));
					goto IL_0a0a;
				case 51:
					((CSubSkillParam)(((CSubSkill)(conf)).Param0)).PowerXz = ((task.PowerXz));
					goto IL_089e;
				case 7:
					((CSubSkillParam)(((CSubSkill)(conf)).Param1)).HurtFreezeFrames = (task.HurtFreezeFrames2);
					goto IL_0817;
				case 9:
					if (task.modifyPowerXz2)
					{
						num = 48;
						continue;
					}
					goto IL_0c55;
				case 56:
					((CSubSkillParam)(((CSubSkill)(conf)).Param0)).AttackPoint = (task.AttackPoint);
					goto IL_09ff;
				case 1:
					if (task.modifyHurtPosCorrect)
					{
						num = 47;
						continue;
					}
					goto IL_02ea;
				case 43:
					if (task.modifyBreakParryTimes)
					{
						num = 81;
						continue;
					}
					goto IL_01e3;
				case 23:
					((CSubSkillParam)(((CSubSkill)(conf)).Param2)).HurtFreezeFrames = (task.HurtFreezeFrames3);
					goto IL_0ced;
				case 62:
					if (task.enableModify0)
					{
						num = 68;
						continue;
					}
					goto IL_0cd2;
				case 45:
					((CSubSkillParam)(((CSubSkill)(conf)).Param0)).AttackType = (EAttackType)((int)task.AttackType);
					goto IL_033d;
				case 30:
					if (task.modifyAttackType)
					{
						num = 45;
						continue;
					}
					goto IL_033d;
				case 64:
					if (task.modifyCameraShakeId3)
					{
						num = 0;
						continue;
					}
					return;
				case 19:
					((CSubSkillParam)(((CSubSkill)(conf)).Param0)).DefenderFrictionAcceleration = ((task.DefenderFrictionAcceleration));
					goto IL_0954;
				case 31:
					((CSubSkillParam)(((CSubSkill)(conf)).Param0)).AttackDir = (EAttackDirType)((int)task.AttackDir);
					goto IL_01d8;
				case 34:
					((CSubSkillParam)(((CSubSkill)(conf)).Param2)).AttackFreezeFrames = (task.AttackFreezeFrames3);
					goto IL_0257;
				case 28:
					if (task.modifyPowerY)
					{
						num = 24;
						continue;
					}
					goto IL_0a0a;
				case 54:
					((CSubSkillParam)(((CSubSkill)(conf)).Param2)).SubSkillType = (ESubSkillType)((int)task.SubSkillType3);
					goto IL_0450;
				case 33:
					if (task.modifyAttackFreezeFrames3)
					{
						num = 34;
						continue;
					}
					goto IL_0257;
				case 25:
					((CSubSkillParam)(((CSubSkill)(conf)).Param2)).HurtPosCorrect = (task.HurtPosCorrect3);
					goto IL_0d19;
				case 26:
					if (task.modifyMoveType)
					{
						num = 32;
						continue;
					}
					goto IL_05c9;
				case 85:
					((CSubSkill)(conf)).SetChangeDefTypes((task.ChangeDefTypes));
					goto IL_0868;
				case 88:
					if (task.modifyCameraShakeId)
					{
						num = 21;
						continue;
					}
					goto IL_0cd2;
				case 65:
					if (task.modifyDodgeTypes)
					{
						num = 57;
						continue;
					}
					goto IL_04fe;
				case 77:
					if (task.modifyDmgPerHit)
					{
						num = 6;
						continue;
					}
					goto IL_01cd;
				case 73:
					((CSubSkillParam)(((CSubSkill)(conf)).Param1)).HurtPosCorrect = (task.HurtPosCorrect2);
					goto IL_026d;
				case 74:
					if (task.modifyHurtPosCorrect3)
					{
						num = 25;
						continue;
					}
					goto IL_0d19;
				case 44:
					if (task.modifyEffectAngleZ)
					{
						num = 58;
						continue;
					}
					goto IL_05d4;
				case 17:
					if (task.modifyPowerXz3)
					{
						num = 59;
						continue;
					}
					goto IL_0b5f;
				case 68:
					if (task.modifySubSkillType)
					{
						num = 83;
						continue;
					}
					goto IL_0b84;
				case 48:
					((CSubSkillParam)(((CSubSkill)(conf)).Param1)).PowerXz = ((task.PowerXz2));
					goto IL_0c55;
				case 36:
					if (task.modifyPowerXz)
					{
						num = 51;
						continue;
					}
					goto IL_089e;
				case 82:
					((CSubSkill)(conf)).SetDmgType((task.DmgType));
					((Unit)(owner as Unit)).SetDmgType((task.DmgType), (((byte)(1))) != 0);
					goto IL_0c7b;
				case 16:
					if (task.modifyAttackPoint)
					{
						num = 56;
						continue;
					}
					goto IL_09ff;
				case 41:
					((CSubSkillParam)(((CSubSkill)(conf)).Param2)).PowerY = ((task.PowerY3));
					goto IL_0c70;
				case 12:
					if (task.modifyAttackDir)
					{
						num = 31;
						continue;
					}
					goto IL_01d8;
				case 76:
					((CSubSkillParam)(((CSubSkill)(conf)).Param2)).AttackType = (EAttackType)((int)task.AttackType3);
					goto IL_0873;
				case 42:
					if (task.modifyAttackPoint3)
					{
						num = 53;
						continue;
					}
					goto IL_04b7;
				case 3:
					if (task.modifySubSkillType2)
					{
						num = 14;
						continue;
					}
					goto IL_02c9;
				case 20:
					((CSubSkillParam)(((CSubSkill)(conf)).Param1)).AttackType = (EAttackType)((int)task.AttackType2);
					goto IL_0bcf;
				case 39:
					((CSubSkillParam)(((CSubSkill)(conf)).Param1)).AttackPoint = (task.AttackPoint2);
					goto IL_02f5;
				case 89:
					if (task.modifyAttackDir3)
					{
						num = 52;
						continue;
					}
					goto IL_0ca6;
				case 46:
					{
						((CSubSkillParam)(((CSubSkill)(conf)).Param1)).PowerY = ((task.PowerY2));
						goto IL_0cb1;
					}
					IL_05d4:
					num = 77;
					continue;
					IL_0d24:
					num = 79;
					continue;
					IL_02c9:
					num = 71;
					continue;
					IL_0b5f:
					num = 37;
					continue;
					IL_0486:
					num = 65;
					continue;
					IL_0657:
					num = 4;
					continue;
					IL_0868:
					num = 43;
					continue;
					IL_0d19:
					num = 61;
					continue;
					IL_0d03:
					num = 63;
					continue;
					IL_0257:
					num = 50;
					continue;
					IL_01d8:
					num = 16;
					continue;
					IL_04fe:
					num = 72;
					continue;
					IL_033d:
					num = 12;
					continue;
					IL_0b84:
					num = 1;
					continue;
					IL_01c2:
					num = 69;
					continue;
					IL_09ff:
					num = 36;
					continue;
					IL_0c55:
					num = 10;
					continue;
					IL_089e:
					num = 28;
					continue;
					IL_0a0a:
					num = 66;
					continue;
					IL_0ca6:
					num = 42;
					continue;
					IL_0c70:
					num = 33;
					continue;
					IL_0954:
					num = 88;
					continue;
					IL_02f5:
					num = 9;
					continue;
					IL_0817:
					num = 27;
					continue;
					IL_01e3:
					num = 26;
					continue;
					IL_0cbc:
					num = 44;
					continue;
					IL_0cb1:
					num = 80;
					continue;
					IL_04b7:
					num = 17;
					continue;
					IL_0cd2:
					num = 13;
					continue;
					IL_0c7b:
					num = 62;
					continue;
					IL_02ea:
					num = 30;
					continue;
					IL_04d8:
					num = 29;
					continue;
					IL_01cd:
					num = 5;
					continue;
					IL_0873:
					num = 89;
					continue;
					IL_0224:
					num = 87;
					continue;
					IL_0ced:
					num = 2;
					continue;
					IL_0bcf:
					num = 75;
					continue;
					IL_0450:
					num = 74;
					continue;
					IL_08d4:
					num = 35;
					continue;
					IL_026d:
					num = 8;
					continue;
					IL_06aa:
					num = 64;
					continue;
					IL_05c9:
					num = 70;
					continue;
				}
				break;
			}
			TraceRt.E0((386618499));
			goto IL_049c;
		}
	}
}
