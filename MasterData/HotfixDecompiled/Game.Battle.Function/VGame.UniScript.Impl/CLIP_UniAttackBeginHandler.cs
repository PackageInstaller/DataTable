namespace VGame.UniScript.Impl
{
	public class CLIP_UniAttackBeginHandler : AActionClipHandler<CLIP_UniAttackBegin>
	{
		public unsafe override void OnEnter(CLIP_UniAttackBegin clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 13;
				goto IL_000c;
			}
			goto IL_0594;
			IL_0594:
			num = 10;
			goto IL_000c;
			IL_000c:
			CLIP_UniAttackBegin cLIP_UniAttackBegin11 = default;
			int num14 = default;
			CLIP_UniAttackBegin cLIP_UniAttackBegin19 = default;
			int num28 = default;
			FP fP6 = default;
			int num15 = default;
			FP fP4 = default;
			int num7 = default;
			CLIP_UniAttackBegin cLIP_UniAttackBegin25 = default;
			int num33 = default;
			Unit unit2 = default;
			Evt_TryAutoSwitchNormal evt_TryAutoSwitchNormal = default;
			Unit unit9 = default;
			ref Evt_TryAutoSwitchNormal reference2 = default;
			Scene scene2 = default;
			EventSystem eventSystem2 = default;
			CLIP_UniAttackBegin cLIP_UniAttackBegin16 = default;
			int num24 = default;
			CLIP_UniAttackBegin cLIP_UniAttackBegin7 = default;
			int num6 = default;
			int num17 = default;
			Unit unit5 = default;
			BattleScriptComponent battleScriptComponent = default;
			FP fP7 = default;
			Unit unit8 = default;
			int num26 = default;
			CLIP_UniAttackBegin cLIP_UniAttackBegin15 = default;
			int num22 = default;
			FP fP3 = default;
			int num2 = default;
			CLIP_UniAttackBegin cLIP_UniAttackBegin18 = default;
			TeamEntity teamEntity3 = default;
			int num20 = default;
			CLIP_UniAttackBegin cLIP_UniAttackBegin5 = default;
			int num4 = default;
			FP fP5 = default;
			int num8 = default;
			Action<EventClip> action = default;
			int num19 = default;
			CLIP_UniAttackBegin cLIP_UniAttackBegin13 = default;
			int num12 = default;
			CLIP_UniAttackBegin cLIP_UniAttackBegin9 = default;
			CLIP_UniAttackBegin cLIP_UniAttackBegin3 = default;
			SkillComponent skillComponent2 = default;
			Action<EventClip> action2 = default;
			Unit unit = default;
			BattleScriptComponent battleScriptComponent3 = default;
			CLIP_UniAttackBegin cLIP_UniAttackBegin23 = default;
			Unit unit6 = default;
			int num23 = default;
			object obj3 = default;
			int num9 = default;
			Action<EventClip> action3 = default;
			CLIP_UniAttackBegin cLIP_UniAttackBegin = default;
			TeamEntity teamEntity = default;
			EventSystem eventSystem4 = default;
			Scene scene4 = default;
			ref Evt_TryAutoSwitchNormal reference3 = default;
			int unitId = default;
			FP fP2 = default;
			Unit unit3 = default;
			int num10 = default;
			object obj = default;
			while (true)
			{
				CLIP_UniAttackBegin cLIP_UniAttackBegin10;
				int num13;
				CLIP_UniAttackBegin cLIP_UniAttackBegin20;
				int num29;
				CLIP_UniAttackBegin cLIP_UniAttackBegin21;
				int num30;
				CLIP_UniAttackBegin cLIP_UniAttackBegin6;
				int num5;
				Unit unit10;
				int num31;
				object obj4;
				CLIP_UniAttackBegin cLIP_UniAttackBegin14;
				int num21;
				CLIP_UniAttackBegin cLIP_UniAttackBegin17;
				TeamEntity teamEntity2;
				CLIP_UniAttackBegin cLIP_UniAttackBegin26;
				int num34;
				CLIP_UniAttackBegin cLIP_UniAttackBegin12;
				int num18;
				CLIP_UniAttackBegin cLIP_UniAttackBegin8;
				int num11;
				CLIP_UniAttackBegin cLIP_UniAttackBegin2;
				SkillComponent skillComponent;
				CLIP_UniAttackBegin cLIP_UniAttackBegin22;
				BattleScriptComponent battleScriptComponent2;
				EventSystem eventSystem;
				Scene scene;
				ref Evt_TryAutoSwitchNormal reference;
				int num27;
				CLIP_UniAttackBegin cLIP_UniAttackBegin24;
				TeamEntity teamEntity4;
				CLIP_UniAttackBegin cLIP_UniAttackBegin4;
				int num3;
				Unit unit4;
				int num16;
				object obj2;
				switch (num)
				{
				case 41:
					cLIP_UniAttackBegin10 = cLIP_UniAttackBegin11;
					num13 = TraceRt.WI((num14), (ExprUtility.Multiply((-1898339179), (-1562556433))));
					goto IL_1356;
				case 70:
					cLIP_UniAttackBegin19.bEnter = (byte)num28 != 0;
					cLIP_UniAttackBegin10 = clip;
					num13 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num14 = num13;
						cLIP_UniAttackBegin11 = cLIP_UniAttackBegin10;
						num = 41;
						continue;
					}
					goto IL_1356;
				case 51:
					num = ((fP6) >= (clip.cancelInputs_Block[num15].randWeight) ? 55 : 17);
					continue;
				case 37:
					num = ((fP4) >= (clip.cancelInputs_Parry[num7].randWeight) ? 60 : 64);
					continue;
				case 57:
					cLIP_UniAttackBegin25.bpCounterAtk = (byte)num33 != 0;
					if (((CLIP_UniAttackBegin)(clip)).HasCounter)
					{
						num = 0;
						continue;
					}
					goto IL_0aef;
				case 10:
					cLIP_UniAttackBegin20 = clip;
					num29 = 1;
					if (TraceRt.On)
					{
						num28 = num29;
						cLIP_UniAttackBegin19 = cLIP_UniAttackBegin20;
						num = 95;
						continue;
					}
					goto IL_1336;
				case 64:
					((VirtualInputComponent)(((Entity)(unit2)).GetComponent<VirtualInputComponent>())).Clear();
					((FSMComponent)(((Entity)(unit2)).GetComponent<FSMComponent>())).TryManualCondition((EInputKey)((int)clip.cancelInputs_Parry[num7].key));
					return;
				case 89:
					return;
				case 9:
					if (((Unit)(unit2)).GetAttackResult() != (EAttackResult)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 54;
						continue;
					}
					goto IL_0204;
				case 47:
					if (!clip.changeDefTriggered)
					{
						num = 36;
						continue;
					}
					goto IL_0a19;
				case 74:
				{
					EventSystem eventSystem5 = Singleton<EventSystem>.Instance;
					Scene scene5 = ((Entity)(unit2)).CurrentScene();
					evt_TryAutoSwitchNormal = default;
					if (unit9 == null)
					{
						reference2 = ref evt_TryAutoSwitchNormal;
						scene2 = scene5;
						eventSystem2 = eventSystem5;
						num = 24;
					}
					else
					{
						reference2 = ref evt_TryAutoSwitchNormal;
						scene2 = scene5;
						eventSystem2 = eventSystem5;
						num = 5;
					}
					continue;
				}
				case 22:
					num = ((!((BattleScriptComponent)(clip.bsComp)).bFake) ? 82 : 81);
					continue;
				case 98:
					cLIP_UniAttackBegin21 = cLIP_UniAttackBegin16;
					num30 = TraceRt.WI((num24), (506724573));
					goto IL_144e;
				case 68:
					return;
				case 30:
				{
					cLIP_UniAttackBegin7.changeDefTriggered = (byte)num6 != 0;
					Unit unit11 = unit2;
					int num32 = 3;
					if (clip.useLastAtkResult)
					{
						num17 = num32;
						unit5 = unit11;
						num = 93;
					}
					else
					{
						num17 = num32;
						unit5 = unit11;
						num = 12;
					}
					continue;
				}
				case 62:
					cLIP_UniAttackBegin6 = cLIP_UniAttackBegin7;
					num5 = TraceRt.WI((num6), (306846110));
					goto IL_14a0;
				case 26:
				{
					bool flag = (((NumericComponent)(((Entity)(((TeamEntity)(((BattleScriptComponent)(battleScriptComponent)).GetOtherTeam((Unit)(unit2)))).GetCurMainMember())).GetComponent<NumericComponent>())).GetFinalValue((ENumericId)(2))) > ((ExprUtility.Multiply((-1691519837), (0))));
					if (clip.bExitOnParry & flag)
					{
						num = 9;
						continue;
					}
					goto IL_11a2;
				}
				case 29:
				{
					TSRandom tSRandom3 = ((EngineRuntime)(((BattleScriptComponent)(battleScriptComponent)).Engine)).random;
					FP zero3 = FP.Zero;
					FP fP9 = fP7;
					TraceRt.Rand((ExprUtility.Xor((477537372), (306007551))));
					fP4 = (((TSRandom)(tSRandom3)).Range((zero3), (fP9)));
					num7 = 0;
					goto IL_0a01;
				}
				case 27:
					unit10 = unit8;
					num31 = num26;
					obj4 = clip.actionTags;
					goto IL_147e;
				case 96:
					cLIP_UniAttackBegin14 = cLIP_UniAttackBegin15;
					num21 = TraceRt.WI((num22), (249953462));
					goto IL_14f2;
				case 35:
					if (((Unit)(unit2)).GetAttackResult() == (EAttackResult)3)
					{
						num = 15;
						continue;
					}
					goto IL_0296;
				case 44:
					num = ((fP3) >= (clip.cancelInputs_Dodge[num2].randWeight) ? 31 : 39);
					continue;
				case 23:
					cLIP_UniAttackBegin11.Triggered = (byte)num14 != 0;
					((CLIP_UniAttackBeginHandler)(this)).InitClipStartTime((CLIP_UniAttackBegin)(clip));
					unit2 = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit2 != null)
					{
						num = 90;
						continue;
					}
					return;
				case 2:
					cLIP_UniAttackBegin17 = cLIP_UniAttackBegin18;
					teamEntity2 = teamEntity3;
					TraceRt.WO((teamEntity2), (ExprUtility.Add((-226462309), (698073469))));
					goto IL_1376;
				case 38:
					((Unit)(unit2)).GetAttackResult();
					goto IL_0a19;
				case 1:
					cLIP_UniAttackBegin14 = clip;
					num21 = 1;
					if (TraceRt.On)
					{
						num22 = num21;
						cLIP_UniAttackBegin15 = cLIP_UniAttackBegin14;
						num = 96;
						continue;
					}
					goto IL_14f2;
				case 8:
					fP7 = (fP7) + (clip.cancelInputs_Parry[num20].randWeight);
					num20 = ExprUtility.Add((num20), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0260;
				case 66:
					cLIP_UniAttackBegin5.Triggered = (byte)num4 != 0;
					((Unit)(unit2)).SetHoldAttackResult(((clip.changeDefTriggered ? ((byte)1) : ((byte)0))) != 0, (List<Unit>)(clip.changeDefs));
					num = ((clip.cancelInputs_Parry.Count <= 0) ? 43 : 99);
					continue;
				case 50:
					fP5 = (fP5) + (clip.cancelInputs_Block[num8].randWeight);
					num8 += 1;
					goto IL_10ef;
				case 97:
				{
					Action<EventClip> onTriggerEvent = clip.OnTriggerEvent;
					if (onTriggerEvent == null)
					{
						action = onTriggerEvent;
						num = 68;
					}
					else
					{
						action = onTriggerEvent;
						num = 92;
					}
					continue;
				}
				case 76:
					cLIP_UniAttackBegin26 = cLIP_UniAttackBegin25;
					num34 = TraceRt.WI((num33), (149504815));
					goto IL_15a6;
				case 75:
					if (((CLIP_UniAttackBegin)(clip)).HasCamera)
					{
						num = 74;
						continue;
					}
					goto IL_0db1;
				case 25:
					unit10 = unit8;
					num31 = num26;
					obj4 = null;
					goto IL_147e;
				case 4:
					cLIP_UniAttackBegin26 = clip;
					num34 = 0;
					if (TraceRt.On)
					{
						num33 = num34;
						cLIP_UniAttackBegin25 = cLIP_UniAttackBegin26;
						num = 76;
						continue;
					}
					goto IL_15a6;
				case 15:
					cLIP_UniAttackBegin12 = clip;
					num18 = 1;
					if (TraceRt.On)
					{
						num19 = num18;
						cLIP_UniAttackBegin13 = cLIP_UniAttackBegin12;
						num = 91;
						continue;
					}
					goto IL_152e;
				case 53:
					BattleUtil.RotationCorrection((Unit)(unit2), (AT_RotationCorrection.ERotateTarget)(0), (180), (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (((byte)(0))) != 0);
					return;
				case 79:
					cLIP_UniAttackBegin8 = clip;
					num11 = 0;
					if (TraceRt.On)
					{
						num12 = num11;
						cLIP_UniAttackBegin9 = cLIP_UniAttackBegin8;
						num = 40;
						continue;
					}
					goto IL_142e;
				case 81:
					if (((TeamEntity)(clip.team)).IsFakeAtkChangeDef())
					{
						num = 34;
						continue;
					}
					goto IL_0bbb;
				case 48:
					cLIP_UniAttackBegin3.skillComp = skillComponent2;
					battleScriptComponent = ((Entity)(((Entity)(unit2)).Domain)).GetComponent<BattleScriptComponent>();
					num = (((Unit)(unit2)).IsHoldAttackResult() ? 63 : 79);
					continue;
				case 80:
					num = ((num20 < clip.cancelInputs_Parry.Count) ? 8 : 29);
					continue;
				case 49:
					cLIP_UniAttackBegin2 = cLIP_UniAttackBegin3;
					skillComponent = skillComponent2;
					TraceRt.WO((skillComponent), (245004824));
					goto IL_140e;
				case 88:
					if (!clip.disableRotation)
					{
						num = 53;
						continue;
					}
					return;
				case 101:
					fP5 = (0);
					num8 = 0;
					goto IL_10ef;
				case 90:
					if (!((Entity)(unit2)).IsDisposed)
					{
						num = 14;
						continue;
					}
					return;
				case 99:
					fP7 = (0);
					num20 = 0;
					goto IL_0260;
				case 83:
					if (((Unit)(unit2)).GetAttackResult() == (EAttackResult)6)
					{
						goto IL_0204;
					}
					goto IL_11a2;
				case 16:
					action2(clip);
					return;
				case 92:
					action(clip);
					return;
				case 84:
					unit = unit2;
					unit2 = ((Unit)(unit2)).RootUnit;
					cLIP_UniAttackBegin22 = clip;
					battleScriptComponent2 = ((Entity)(((Entity)(unit2)).CurrentScene())).GetComponent<BattleScriptComponent>();
					if (TraceRt.On)
					{
						battleScriptComponent3 = battleScriptComponent2;
						cLIP_UniAttackBegin23 = cLIP_UniAttackBegin22;
						num = 3;
						continue;
					}
					goto IL_13ce;
				case 63:
					((Unit)(unit2)).ActiveHoldAttackResult(ref *(bool*)((UIntPtr)Unsafe.AsPointer(ref clip.changeDefTriggered)), (List<Unit>)(clip.changeDefs));
					goto IL_0a19;
				case 94:
					((Unit)(unit6)).ResetAttackResult((EAttackResult)(num23), (List<EActionTag>)(obj3));
					goto IL_0bbb;
				case 5:
					eventSystem = eventSystem2;
					scene = scene2;
					reference = ref reference2;
					num27 = ((Unit)(unit9)).LogicId;
					goto IL_13aa;
				case 59:
					if (clip.triggerChangeDefEndTime >= clip.triggerChangeDefTime)
					{
						num = 22;
						continue;
					}
					goto IL_0bbb;
				case 31:
					fP3 = (fP3) - (clip.cancelInputs_Dodge[num2].randWeight);
					num2 += 1;
					goto IL_07d9;
				case 20:
					num = ((num9 < clip.cancelInputs_Dodge.Count) ? 46 : 78);
					continue;
				case 11:
					cLIP_UniAttackBegin9.changeDefTriggered = (byte)num12 != 0;
					if (((BattleScriptComponent)(clip.bsComp)).bFake)
					{
						num = 56;
						continue;
					}
					goto IL_1107;
				case 69:
					action3(clip);
					return;
				case 52:
					cLIP_UniAttackBegin24 = cLIP_UniAttackBegin;
					teamEntity4 = teamEntity;
					TraceRt.WO((teamEntity4), (432355122));
					goto IL_13ee;
				case 21:
					cLIP_UniAttackBegin23.bsComp = battleScriptComponent3;
					cLIP_UniAttackBegin24 = clip;
					teamEntity4 = ((BattleScriptComponent)(clip.bsComp)).GetOtherTeam((Unit)(unit2));
					if (TraceRt.On)
					{
						teamEntity = teamEntity4;
						cLIP_UniAttackBegin = cLIP_UniAttackBegin24;
						num = 52;
						continue;
					}
					goto IL_13ee;
				case 3:
					cLIP_UniAttackBegin22 = cLIP_UniAttackBegin23;
					battleScriptComponent2 = battleScriptComponent3;
					TraceRt.WO((battleScriptComponent2), (0x7A9F9F3E ^ 2024257931));
					goto IL_13ce;
				case 18:
					if (clip.bExitOnBlock)
					{
						num = 35;
						continue;
					}
					goto IL_0296;
				case 14:
					cLIP_UniAttackBegin17 = clip;
					teamEntity2 = ((Entity)(unit2)).获取队伍();
					if (TraceRt.On)
					{
						teamEntity3 = teamEntity2;
						cLIP_UniAttackBegin18 = cLIP_UniAttackBegin17;
						num = 2;
						continue;
					}
					goto IL_1376;
				case 56:
					((TeamEntity)(clip.team)).UseFakeAtkResult();
					goto IL_1107;
				case 45:
				{
					EventSystem eventSystem3 = eventSystem4;
					Scene scene3 = scene4;
					reference3.UnitId = unitId;
					evt_TryAutoSwitchNormal.bGoBack = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					evt_TryAutoSwitchNormal.bLockPriority = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					evt_TryAutoSwitchNormal.priority = 99;
					((EventSystem)(eventSystem3)).PublishPresentation((Scene)(scene3), in *(Evt_TryAutoSwitchNormal*)((UIntPtr)(&evt_TryAutoSwitchNormal)));
					goto IL_0db1;
				}
				case 34:
					cLIP_UniAttackBegin21 = clip;
					num30 = 1;
					if (TraceRt.On)
					{
						num24 = num30;
						cLIP_UniAttackBegin16 = cLIP_UniAttackBegin21;
						num = 98;
						continue;
					}
					goto IL_144e;
				case 19:
					cLIP_UniAttackBegin4 = cLIP_UniAttackBegin5;
					num3 = TraceRt.WI((num4), (531496385));
					goto IL_156a;
				case 73:
					cLIP_UniAttackBegin18.team = teamEntity3;
					((TeamEntity)(clip.team)).AppendSkillOwner((Unit)(unit2));
					unit9 = ((Unit)(unit2)).RootUnit;
					if (((Unit)(unit2)).FollowUnit != null)
					{
						num = 33;
						continue;
					}
					goto IL_095a;
				case 60:
					fP4 = (fP4) - (clip.cancelInputs_Parry[num7].randWeight);
					num7 += 1;
					goto IL_0a01;
				case 65:
				{
					TSRandom tSRandom2 = ((EngineRuntime)(((BattleScriptComponent)(battleScriptComponent)).Engine)).random;
					FP zero2 = FP.Zero;
					FP fP8 = fP5;
					TraceRt.Rand((529468242));
					fP6 = (((TSRandom)(tSRandom2)).Range((zero2), (fP8)));
					num15 = 0;
					goto IL_026c;
				}
				case 87:
					fP2 = (0);
					num9 = 0;
					goto IL_0a0d;
				case 0:
					BattleUtil.BattleEvent((Unit)(unit2), (EStateTag)(ExprUtility.Xor((597055633), (597055631))), (((byte)(1))) != 0);
					goto IL_0aef;
				case 100:
					cLIP_UniAttackBegin13.Triggered = (byte)num19 != 0;
					((Unit)(unit2)).SetHoldAttackResult(((clip.changeDefTriggered ? ((byte)1) : ((byte)0))) != 0, (List<Unit>)(clip.changeDefs));
					num = ((clip.cancelInputs_Block.Count > 0) ? 101 : 97);
					continue;
				case 95:
					cLIP_UniAttackBegin20 = cLIP_UniAttackBegin19;
					num29 = TraceRt.WI((num28), (148885383));
					goto IL_1336;
				case 82:
					if (((BattleScriptComponent)(clip.bsComp)).CheckChangeDefProb((TeamEntity)(clip.otherTeam), ((((clip.bForceSuccessChangeDef ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0, (List<Unit>)(clip.changeDefs)))
					{
						num = 28;
						continue;
					}
					goto IL_0bbb;
				case 54:
					if (((Unit)(unit2)).GetAttackResult() != (EAttackResult)(4))
					{
						num = 83;
						continue;
					}
					goto IL_0204;
				case 72:
					cLIP_UniAttackBegin15.Triggered = (byte)num22 != 0;
					((Unit)(unit2)).SetHoldAttackResult(((clip.changeDefTriggered ? ((byte)1) : ((byte)0))) != 0, (List<Unit>)(clip.changeDefs));
					num = ((clip.cancelInputs_Dodge.Count <= 0) ? 32 : 87);
					continue;
				case 24:
					eventSystem = eventSystem2;
					scene = scene2;
					reference = ref reference2;
					num27 = 0;
					goto IL_13aa;
				case 33:
					unit9 = ((Unit)(unit2)).FollowUnit;
					goto IL_095a;
				case 61:
					num = ((num8 >= clip.cancelInputs_Block.Count) ? 65 : 50);
					continue;
				case 71:
				{
					cLIP_UniAttackBegin16.changeDefTriggered = (byte)num24 != 0;
					Unit unit7 = unit2;
					int num25 = 3;
					if (clip.useLastAtkResult)
					{
						num26 = num25;
						unit8 = unit7;
						num = 25;
					}
					else
					{
						num26 = num25;
						unit8 = unit7;
						num = 27;
					}
					continue;
				}
				case 86:
					if (clip.bExitOnDodge)
					{
						num = 7;
						continue;
					}
					goto IL_0314;
				case 12:
					unit4 = unit5;
					num16 = num17;
					obj2 = clip.actionTags;
					goto IL_14d0;
				case 58:
					if (((CLIP_UniAttackBegin)(clip)).HasChangeDef)
					{
						num = 59;
						continue;
					}
					goto IL_0bbb;
				case 32:
				{
					Action<EventClip> onTriggerEvent3 = clip.OnTriggerEvent;
					if (onTriggerEvent3 == null)
					{
						action3 = onTriggerEvent3;
						num = 85;
					}
					else
					{
						action3 = onTriggerEvent3;
						num = 69;
					}
					continue;
				}
				case 91:
					cLIP_UniAttackBegin12 = cLIP_UniAttackBegin13;
					num18 = TraceRt.WI((num19), (ExprUtility.Multiply((-1726086453), (-326624413))));
					goto IL_152e;
				case 93:
					unit4 = unit5;
					num16 = num17;
					obj2 = null;
					goto IL_14d0;
				case 39:
					((VirtualInputComponent)(((Entity)(unit2)).GetComponent<VirtualInputComponent>())).Clear();
					((FSMComponent)(((Entity)(unit2)).GetComponent<FSMComponent>())).TryManualCondition((EInputKey)((int)clip.cancelInputs_Dodge[num2].key));
					return;
				case 85:
					return;
				case 17:
					((VirtualInputComponent)(((Entity)(unit2)).GetComponent<VirtualInputComponent>())).Clear();
					((FSMComponent)(((Entity)(unit2)).GetComponent<FSMComponent>())).TryManualCondition((EInputKey)((int)clip.cancelInputs_Block[num15].key));
					return;
				case 55:
					fP6 = (fP6) - (clip.cancelInputs_Block[num15].randWeight);
					num15 += 1;
					goto IL_026c;
				case 43:
				{
					Action<EventClip> onTriggerEvent2 = clip.OnTriggerEvent;
					if (onTriggerEvent2 == null)
					{
						action2 = onTriggerEvent2;
						num = 89;
					}
					else
					{
						action2 = onTriggerEvent2;
						num = 16;
					}
					continue;
				}
				case 36:
					num = ((!clip.useLastAtkResult) ? 67 : 38);
					continue;
				case 40:
					cLIP_UniAttackBegin8 = cLIP_UniAttackBegin9;
					num11 = TraceRt.WI((num12), (433281059));
					goto IL_142e;
				case 6:
					((Unit)(unit3)).ResetAttackResult((EAttackResult)(num10), (List<EActionTag>)(obj));
					goto IL_0bbb;
				case 46:
					fP2 = (fP2) + (clip.cancelInputs_Dodge[num9].randWeight);
					num9 += 1;
					goto IL_0a0d;
				case 7:
					if (((Unit)(unit2)).GetAttackResult() == (EAttackResult)2)
					{
						num = 1;
						continue;
					}
					goto IL_0314;
				case 28:
					cLIP_UniAttackBegin6 = clip;
					num5 = 1;
					if (TraceRt.On)
					{
						num6 = num5;
						cLIP_UniAttackBegin7 = cLIP_UniAttackBegin6;
						num = 62;
						continue;
					}
					goto IL_14a0;
				case 42:
					cLIP_UniAttackBegin4 = clip;
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (TraceRt.On)
					{
						num4 = num3;
						cLIP_UniAttackBegin5 = cLIP_UniAttackBegin4;
						num = 19;
						continue;
					}
					goto IL_156a;
				case 67:
				{
					BattleTestHooks.BindAttack((Unit)(unit));
					EAttackResult eAttackResult = ((Unit)(unit2)).CheckNewAttackResult((Unit)(((Entity)(unit2)).GetRelativeEntity((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0) as Unit), ((clip.unAvoidDamage ? ((byte)1) : ((byte)0))) != 0, (List<EActionTag>)(clip.actionTags));
					((BattleScriptComponent)(battleScriptComponent)).BattleInfo((EBattleInfoType)(1), (string)(ZString.Format((string)("{1}-{2} 生成新判定 {0}"), (EAttackResult)((int)eAttackResult), (string)(((Unit)(((Unit)(unit2)).RootUnit)).Name()), (string)(((Unit)(unit)).Name()))));
					goto IL_0a19;
				}
				case 78:
				{
					TSRandom tSRandom = ((EngineRuntime)(((BattleScriptComponent)(battleScriptComponent)).Engine)).random;
					FP zero = FP.Zero;
					FP fP = fP2;
					TraceRt.Rand((394363235));
					fP3 = (((TSRandom)(tSRandom)).Range((zero), (fP)));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_07d9;
				}
				case 77:
					{
						cLIP_UniAttackBegin.otherTeam = teamEntity;
						cLIP_UniAttackBegin2 = clip;
						skillComponent = ((Entity)(unit)).GetComponent<SkillComponent>();
						if (TraceRt.On)
						{
							skillComponent2 = skillComponent;
							cLIP_UniAttackBegin3 = cLIP_UniAttackBegin2;
							num = 49;
							continue;
						}
						goto IL_140e;
					}
					IL_0aef:
					num = 88;
					continue;
					IL_10ef:
					num = 61;
					continue;
					IL_0260:
					num = 80;
					continue;
					IL_14d0:
					obj3 = obj2;
					num23 = num16;
					unit6 = unit4;
					num = 94;
					continue;
					IL_0a19:
					num = 86;
					continue;
					IL_0314:
					num = 18;
					continue;
					IL_1376:
					teamEntity3 = teamEntity2;
					cLIP_UniAttackBegin18 = cLIP_UniAttackBegin17;
					num = 73;
					continue;
					IL_0204:
					num = 42;
					continue;
					IL_0a0d:
					num = 20;
					continue;
					IL_026c:
					num = 51;
					continue;
					IL_0296:
					num = 26;
					continue;
					IL_095a:
					num = 75;
					continue;
					IL_156a:
					num4 = num3;
					cLIP_UniAttackBegin5 = cLIP_UniAttackBegin4;
					num = 66;
					continue;
					IL_14f2:
					num22 = num21;
					cLIP_UniAttackBegin15 = cLIP_UniAttackBegin14;
					num = 72;
					continue;
					IL_147e:
					obj = obj4;
					num10 = num31;
					unit3 = unit10;
					num = 6;
					continue;
					IL_13ee:
					teamEntity = teamEntity4;
					cLIP_UniAttackBegin = cLIP_UniAttackBegin24;
					num = 77;
					continue;
					IL_1107:
					num = 58;
					continue;
					IL_0a01:
					num = 37;
					continue;
					IL_07d9:
					num = 44;
					continue;
					IL_13aa:
					unitId = num27;
					reference3 = ref reference;
					scene4 = scene;
					eventSystem4 = eventSystem;
					num = 45;
					continue;
					IL_11a2:
					num = 4;
					continue;
					IL_13ce:
					battleScriptComponent3 = battleScriptComponent2;
					cLIP_UniAttackBegin23 = cLIP_UniAttackBegin22;
					num = 21;
					continue;
					IL_14a0:
					num6 = num5;
					cLIP_UniAttackBegin7 = cLIP_UniAttackBegin6;
					num = 30;
					continue;
					IL_140e:
					skillComponent2 = skillComponent;
					cLIP_UniAttackBegin3 = cLIP_UniAttackBegin2;
					num = 48;
					continue;
					IL_1336:
					num28 = num29;
					cLIP_UniAttackBegin19 = cLIP_UniAttackBegin20;
					num = 70;
					continue;
					IL_144e:
					num24 = num30;
					cLIP_UniAttackBegin16 = cLIP_UniAttackBegin21;
					num = 71;
					continue;
					IL_0bbb:
					num = 47;
					continue;
					IL_142e:
					num12 = num11;
					cLIP_UniAttackBegin9 = cLIP_UniAttackBegin8;
					num = 11;
					continue;
					IL_152e:
					num19 = num18;
					cLIP_UniAttackBegin13 = cLIP_UniAttackBegin12;
					num = 100;
					continue;
					IL_1356:
					num14 = num13;
					cLIP_UniAttackBegin11 = cLIP_UniAttackBegin10;
					num = 23;
					continue;
					IL_0db1:
					num = 84;
					continue;
					IL_15a6:
					num33 = num34;
					cLIP_UniAttackBegin25 = cLIP_UniAttackBegin26;
					num = 57;
					continue;
				}
				break;
			}
			TraceRt.E0((274115416));
			goto IL_0594;
		}

		public unsafe override void OnUpdate(CLIP_UniAttackBegin clip, FP time)
		{
			int num;
			if (TraceRt.On)
			{
				num = 9;
				goto IL_000c;
			}
			goto IL_022b;
			IL_022b:
			num = 36;
			goto IL_000c;
			IL_000c:
			Unit unit3 = default;
			Unit unit2 = default;
			EventSystem eventSystem3 = default;
			Scene scene3 = default;
			ref Evt_TryAutoSwitchNormal reference3 = default;
			int unitId = default;
			Evt_TryAutoSwitchNormal evt_TryAutoSwitchNormal = default;
			CLIP_UniAttackBegin cLIP_UniAttackBegin2 = default;
			int num3 = default;
			CLIP_UniAttackBegin cLIP_UniAttackBegin3 = default;
			int num5 = default;
			EventSystem eventSystem2 = default;
			Scene scene2 = default;
			ref Evt_TryAutoSwitchNormal reference2 = default;
			Unit unit = default;
			while (true)
			{
				CLIP_UniAttackBegin cLIP_UniAttackBegin4;
				int num6;
				EventSystem eventSystem;
				Scene scene;
				ref Evt_TryAutoSwitchNormal reference;
				int num4;
				CLIP_UniAttackBegin cLIP_UniAttackBegin;
				int num2;
				switch (num)
				{
				case 23:
					unit3 = ((Unit)(unit2)).FollowUnit;
					goto IL_03d3;
				case 35:
					unit3 = ((Unit)(unit2)).RootUnit;
					if (((Unit)(unit2)).FollowUnit != null)
					{
						num = 23;
						continue;
					}
					goto IL_03d3;
				case 5:
				{
					EventSystem eventSystem5 = eventSystem3;
					Scene scene5 = scene3;
					reference3.UnitId = unitId;
					evt_TryAutoSwitchNormal.bGoBack = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					evt_TryAutoSwitchNormal.bLockPriority = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					evt_TryAutoSwitchNormal.priority = ExprUtility.Multiply((-1637440739), (-1612686977));
					((EventSystem)(eventSystem5)).PublishPresentation((Scene)(scene5), in *(Evt_TryAutoSwitchNormal*)((UIntPtr)(&evt_TryAutoSwitchNormal)));
					return;
				}
				case 21:
					if (!clip.disableAttackCollider)
					{
						num = 34;
						continue;
					}
					goto IL_072f;
				case 0:
					if (((CLIP_UniAttackBegin)(clip)).HasCounter)
					{
						num = 26;
						continue;
					}
					goto IL_0535;
				case 13:
					if (((IDirector)(((ActionClip)(clip)).root)).currentFrame == clip.counterAttackTime)
					{
						num = 38;
						continue;
					}
					goto IL_0371;
				case 27:
					if (((Entity)(unit2)).IsDisposed)
					{
						return;
					}
					num = 15;
					continue;
				case 32:
					if (clip.otherTeam != null)
					{
						num = 8;
						continue;
					}
					goto IL_05cb;
				case 17:
					cLIP_UniAttackBegin2.bpCounterAtk = (byte)num3 != 0;
					BattleUtil.BattleEvent((Unit)(unit2), (EStateTag)(2), (((byte)(0))) != 0);
					goto IL_0535;
				case 19:
					cLIP_UniAttackBegin4 = cLIP_UniAttackBegin3;
					num6 = TraceRt.WI((num5), (ExprUtility.Add((-1011814411), (1185311981))));
					goto IL_0b38;
				case 6:
					((BattleScriptComponent)(clip.bsComp)).ForceGenerateChangeDef((Unit)(unit2), (TeamEntity)(clip.otherTeam), (((TeamEntity)(clip.team)).GetFakeChangeDefID()), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((TeamEntity)(clip.team)).GetFakeChangeDefTarget()));
					goto IL_05cb;
				case 22:
					cLIP_UniAttackBegin3.bpCounterAtk = (byte)num5 != 0;
					BattleUtil.BattleEvent((Unit)(unit2), (EStateTag)(2), (((byte)(1))) != 0);
					goto IL_0371;
				case 29:
					if (clip.bpCounterAtk)
					{
						num = 40;
						continue;
					}
					goto IL_0535;
				case 1:
					eventSystem = eventSystem2;
					scene = scene2;
					reference = ref reference2;
					num4 = 0;
					goto IL_0b8c;
				case 40:
					cLIP_UniAttackBegin = clip;
					num2 = 0;
					if (TraceRt.On)
					{
						num3 = num2;
						cLIP_UniAttackBegin2 = cLIP_UniAttackBegin;
						num = 20;
						continue;
					}
					goto IL_0b58;
				case 45:
					if (((IDirector)(((ActionClip)(clip)).root)).currentFrame == clip.setParryDodgeColliderTime)
					{
						num = 18;
						continue;
					}
					goto IL_02f3;
				case 44:
					if (!clip.unAvoidDamage)
					{
						num = 45;
						continue;
					}
					goto IL_02f3;
				case 7:
					if (((CLIP_UniAttackBegin)(clip)).IsAttackFrameTime((((IDirector)(((ActionClip)(clip)).root)).currentFrame)))
					{
						num = 21;
						continue;
					}
					return;
				case 31:
					if (!clip.noDmgSkill)
					{
						num = 44;
						continue;
					}
					goto IL_02f3;
				case 37:
					if (!((BattleScriptComponent)(clip.bsComp)).GenerateChangeDef((Unit)(unit2), (List<Unit>)(clip.changeDefs), (List<int>)(((CSubSkill)(((SkillComponent)(clip.skillComp)).SubSkillConfigClone)).ChangeDefTypes), ((clip.bForceChangeID ? ((byte)1) : ((byte)0))) != 0, (clip.ChangeID)))
					{
						num = 33;
						continue;
					}
					goto IL_05cb;
				case 36:
					unit2 = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit2 != null)
					{
						num = 27;
						continue;
					}
					return;
				case 10:
					num = (((BattleScriptComponent)(clip.bsComp)).bFake ? 32 : 37);
					continue;
				case 38:
					cLIP_UniAttackBegin4 = clip;
					num6 = 1;
					if (TraceRt.On)
					{
						num5 = num6;
						cLIP_UniAttackBegin3 = cLIP_UniAttackBegin4;
						num = 19;
						continue;
					}
					goto IL_0b38;
				case 11:
					if (!clip.noDmgSkill)
					{
						num = 7;
						continue;
					}
					return;
				case 30:
					if (((CLIP_UniAttackBegin)(clip)).HasCounter)
					{
						num = 13;
						continue;
					}
					goto IL_0371;
				case 8:
					if (((TeamEntity)(clip.team)).IsFakeAtkChangeDef())
					{
						num = 6;
						continue;
					}
					goto IL_05cb;
				case 33:
					Log.LogBattleInfo((BattleLogTag)(23), (string)("未找到保底换人防御！"));
					goto IL_05cb;
				case 20:
					cLIP_UniAttackBegin = cLIP_UniAttackBegin2;
					num2 = TraceRt.WI((num3), (155696758));
					goto IL_0b58;
				case 18:
				{
					ColliderComponent colliderComponent = ((Entity)(unit2)).GetComponent<ColliderComponent>();
					((ColliderComponent)(colliderComponent)).SetPreParryAttackColliders((ColliderInfo)(clip.parryCollider));
					((ColliderComponent)(colliderComponent)).SetPreDodgeAttackColliders((ColliderInfo)(clip.dodgeCollider));
					goto IL_02f3;
				}
				case 15:
					if (!clip.Triggered)
					{
						num = 14;
						continue;
					}
					return;
				case 41:
					if (((IDirector)(((ActionClip)(clip)).root)).currentFrame == clip.setParryDodgeColliderTime)
					{
						num = 4;
						continue;
					}
					goto IL_0237;
				case 12:
				{
					EventSystem eventSystem4 = Singleton<EventSystem>.Instance;
					Scene scene4 = ((Entity)(unit2)).CurrentScene();
					evt_TryAutoSwitchNormal = default;
					if (unit3 == null)
					{
						reference2 = ref evt_TryAutoSwitchNormal;
						scene2 = scene4;
						eventSystem2 = eventSystem4;
						num = 1;
					}
					else
					{
						reference2 = ref evt_TryAutoSwitchNormal;
						scene2 = scene4;
						eventSystem2 = eventSystem4;
						num = 24;
					}
					continue;
				}
				case 34:
					((ColliderComponent)(((Entity)(unit2)).GetComponent<ColliderComponent>())).SetAttackColliders((ColliderInfo)(clip.attackCollider));
					goto IL_072f;
				case 26:
					if (((IDirector)(((ActionClip)(clip)).root)).currentFrame == clip.counterAttackEndTime)
					{
						num = 29;
						continue;
					}
					goto IL_0535;
				case 4:
				{
					EAttackResult eAttackResult = ((Unit)(unit)).GetAttackResult();
					switch (eAttackResult - (4))
					{
					case EAttackResult.Dodge:
						num = 2;
						continue;
					case EAttackResult.Hit:
						num = 28;
						continue;
					case EAttackResult.None:
						num = 39;
						continue;
					}
					goto IL_0237;
				}
				case 43:
					if (!clip.disableAutoSwitchNoraml)
					{
						num = 16;
						continue;
					}
					return;
				case 24:
					eventSystem = eventSystem2;
					scene = scene2;
					reference = ref reference2;
					num4 = ((Unit)(unit3)).LogicId;
					goto IL_0b8c;
				case 39:
					((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(((Entity)(unit)).DomainScene()), (new Evt_PointEvent
					{
						Unit = unit,
						Team = ((Entity)(unit)).获取队伍(),
						UnitId = ((Unit)(unit)).LogicId,
						TeamId = ((Entity)(unit)).BelongTeamId(),
						EventID = BPDef.OnFocus,
						IsTeam = ((byte)(0) != 0)
					}));
					((Entity)(unit)).FireBattlePoint((new Evt_PointEvent
					{
						Unit = unit,
						Team = ((Entity)(unit)).获取队伍(),
						UnitId = ((Unit)(unit)).LogicId,
						TeamId = ((Entity)(unit)).BelongTeamId(),
						EventID = BPDef.OnFocus,
						IsTeam = ((byte)(0) != 0)
					}));
					goto IL_0237;
				case 16:
					if (((CLIP_UniAttackBegin)(clip)).IsFirstAttackColliderFrame((((IDirector)(((ActionClip)(clip)).root)).currentFrame)))
					{
						num = 35;
						continue;
					}
					return;
				case 14:
					unit = ((Unit)(unit2)).RootUnit;
					if (clip.changeDefTriggered)
					{
						num = 3;
						continue;
					}
					goto IL_05cb;
				case 28:
					((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(((Entity)(unit)).DomainScene()), (new Evt_PointEvent
					{
						Unit = unit,
						Team = ((Entity)(unit)).获取队伍(),
						UnitId = ((Unit)(unit)).LogicId,
						TeamId = ((Entity)(unit)).BelongTeamId(),
						EventID = BPDef.OnCrush,
						IsTeam = ((byte)(0) != 0)
					}));
					((Entity)(unit)).FireBattlePoint((new Evt_PointEvent
					{
						Unit = unit,
						Team = ((Entity)(unit)).获取队伍(),
						UnitId = ((Unit)(unit)).LogicId,
						TeamId = ((Entity)(unit)).BelongTeamId(),
						EventID = BPDef.OnCrush,
						IsTeam = ((byte)(0) != 0)
					}));
					goto IL_0237;
				case 25:
					if (((IDirector)(((ActionClip)(clip)).root)).currentFrame <= clip.triggerChangeDefEndTime)
					{
						num = 10;
						continue;
					}
					goto IL_05cb;
				case 42:
					if (!clip.noDmgSkill)
					{
						num = 41;
						continue;
					}
					goto IL_0237;
				case 2:
					((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(((Entity)(unit)).DomainScene()), (new Evt_PointEvent
					{
						Unit = unit,
						Team = ((Entity)(unit)).获取队伍(),
						UnitId = ((Unit)(unit)).LogicId,
						TeamId = ((Entity)(unit)).BelongTeamId(),
						EventID = BPDef.OnUnAvoid,
						IsTeam = ((byte)(0) != 0)
					}));
					((Entity)(unit)).FireBattlePoint((new Evt_PointEvent
					{
						Unit = unit,
						Team = ((Entity)(unit)).获取队伍(),
						UnitId = ((Unit)(unit)).LogicId,
						TeamId = ((Entity)(unit)).BelongTeamId(),
						EventID = BPDef.OnUnAvoid,
						IsTeam = ((byte)(0) != 0)
					}));
					goto IL_0237;
				case 3:
					{
						if (((IDirector)(((ActionClip)(clip)).root)).currentFrame >= clip.triggerChangeDefTime)
						{
							num = 25;
							continue;
						}
						goto IL_05cb;
					}
					IL_0b58:
					num3 = num2;
					cLIP_UniAttackBegin2 = cLIP_UniAttackBegin;
					num = 17;
					continue;
					IL_0b8c:
					unitId = num4;
					reference3 = ref reference;
					scene3 = scene;
					eventSystem3 = eventSystem;
					num = 5;
					continue;
					IL_0237:
					num = 31;
					continue;
					IL_0b38:
					num5 = num6;
					cLIP_UniAttackBegin3 = cLIP_UniAttackBegin4;
					num = 22;
					continue;
					IL_072f:
					num = 43;
					continue;
					IL_05cb:
					num = 42;
					continue;
					IL_0371:
					num = 0;
					continue;
					IL_03d3:
					num = 12;
					continue;
					IL_0535:
					num = 11;
					continue;
					IL_02f3:
					num = 30;
					continue;
				}
				break;
			}
			int num7 = 474148768;
			long serializedValue = time._serializedValue;
			TraceRt.E1((num7), ((int)ExprUtility.Xor((serializedValue), (serializedValue >> 32))));
			goto IL_022b;
		}

		public override void OnExit(CLIP_UniAttackBegin clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0032;
			IL_0032:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((CLIP_UniAttackBeginHandler)(this)).Clear((CLIP_UniAttackBegin)(clip));
				return;
			}
			TraceRt.E0((425730350));
			goto IL_0032;
		}

		public override void OnRootDestroyed(CLIP_UniAttackBegin clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((CLIP_UniAttackBeginHandler)(this)).Clear((CLIP_UniAttackBegin)(clip));
				return;
			}
			TraceRt.E0((342612734 ^ 0x1EE2278B));
			goto IL_0020;
		}

		public void Clear(CLIP_UniAttackBegin clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_0121;
			IL_0121:
			num = 2;
			goto IL_000b;
			IL_000b:
			CLIP_UniAttackBegin cLIP_UniAttackBegin = default;
			int num2 = default;
			Unit unit = default;
			CLIP_UniAttackBegin cLIP_UniAttackBegin4 = default;
			int num5 = default;
			while (true)
			{
				CLIP_UniAttackBegin cLIP_UniAttackBegin2;
				int num3;
				CLIP_UniAttackBegin cLIP_UniAttackBegin3;
				int num4;
				switch (num)
				{
				case 10:
					cLIP_UniAttackBegin2 = cLIP_UniAttackBegin;
					num3 = TraceRt.WI((num2), (17847985));
					goto IL_01e0;
				case 8:
					cLIP_UniAttackBegin.bEnter = (byte)num2 != 0;
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit == null)
					{
						return;
					}
					num = 11;
					continue;
				case 1:
					cLIP_UniAttackBegin2 = clip;
					num3 = 0;
					if (TraceRt.On)
					{
						num2 = num3;
						cLIP_UniAttackBegin = cLIP_UniAttackBegin2;
						num = 10;
						continue;
					}
					goto IL_01e0;
				case 0:
					if (((CLIP_UniAttackBegin)(clip)).HasCounter)
					{
						num = 3;
						continue;
					}
					return;
				case 6:
					if (clip.bpCounterAtk)
					{
						num = 9;
						continue;
					}
					goto IL_00f5;
				case 7:
					cLIP_UniAttackBegin4.bpCounterAtk = (byte)num5 != 0;
					BattleUtil.BattleEvent((Unit)(unit), (EStateTag)(2), (((byte)(0))) != 0);
					goto IL_00f5;
				case 4:
					cLIP_UniAttackBegin3 = cLIP_UniAttackBegin4;
					num4 = TraceRt.WI((num5), (462921981));
					goto IL_01fc;
				case 11:
					if (((Entity)(unit)).IsDisposed)
					{
						return;
					}
					num = 6;
					continue;
				case 9:
					cLIP_UniAttackBegin3 = clip;
					num4 = 0;
					if (TraceRt.On)
					{
						num5 = num4;
						cLIP_UniAttackBegin4 = cLIP_UniAttackBegin3;
						num = 4;
						continue;
					}
					goto IL_01fc;
				case 3:
					BattleUtil.BattleEvent((Unit)(unit), (EStateTag)(0x23965891 ^ 597055631), (((byte)(0))) != 0);
					return;
				case 2:
					{
						if (clip.bEnter)
						{
							num = 1;
							continue;
						}
						return;
					}
					IL_01e0:
					num2 = num3;
					cLIP_UniAttackBegin = cLIP_UniAttackBegin2;
					num = 8;
					continue;
					IL_01fc:
					num5 = num4;
					cLIP_UniAttackBegin4 = cLIP_UniAttackBegin3;
					num = 7;
					continue;
					IL_00f5:
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((457847356));
			goto IL_0121;
		}

		private void InitClipStartTime(CLIP_UniAttackBegin clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_002f;
			IL_002f:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((CLIP_UniAttackBegin)(clip)).InitConstFrame();
				return;
			}
			TraceRt.E0((35193504));
			goto IL_002f;
		}
	}
}
