namespace VGame.UniScript.Impl
{
	public class CLIP_UniAttackEndHandler : AActionClipHandler<CLIP_UniAttackEnd>
	{
		public static EInputKey KillEndKey = (EInputKey)305;

		public static EInputKey TimeOutKey = (EInputKey)ExprUtility.Add((527993000), (-527992697));

		public override void OnEnter(CLIP_UniAttackEnd clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000b;
			}
			goto IL_0292;
			IL_0292:
			num = 13;
			goto IL_000b;
			IL_000b:
			int num8 = default;
			CLIP_UniAttackEnd cLIP_UniAttackEnd7 = default;
			int num7 = default;
			CLIP_UniAttackEnd cLIP_UniAttackEnd6 = default;
			int num4 = default;
			CLIP_UniAttackEnd cLIP_UniAttackEnd3 = default;
			Unit unit = default;
			CLIP_UniAttackEnd cLIP_UniAttackEnd2 = default;
			int num3 = default;
			List<EInputKey> list = default;
			while (true)
			{
				CLIP_UniAttackEnd cLIP_UniAttackEnd8;
				int num9;
				CLIP_UniAttackEnd cLIP_UniAttackEnd5;
				int num6;
				CLIP_UniAttackEnd cLIP_UniAttackEnd4;
				int num5;
				CLIP_UniAttackEnd cLIP_UniAttackEnd;
				int num2;
				List<EInputKey> list2;
				switch (num)
				{
				case 5:
					cLIP_UniAttackEnd8 = clip;
					num9 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num8 = num9;
						cLIP_UniAttackEnd7 = cLIP_UniAttackEnd8;
						num = 11;
						continue;
					}
					goto IL_0344;
				case 13:
					cLIP_UniAttackEnd5 = clip;
					num6 = 1;
					if (TraceRt.On)
					{
						num7 = num6;
						cLIP_UniAttackEnd6 = cLIP_UniAttackEnd5;
						num = 8;
						continue;
					}
					goto IL_0309;
				case 7:
					cLIP_UniAttackEnd6.bEnter = (byte)num7 != 0;
					cLIP_UniAttackEnd4 = clip;
					num5 = 0;
					if (TraceRt.On)
					{
						num4 = num5;
						cLIP_UniAttackEnd3 = cLIP_UniAttackEnd4;
						num = 4;
						continue;
					}
					goto IL_0326;
				case 3:
					if (!((Entity)(unit)).IsDisposed)
					{
						num = 5;
						continue;
					}
					return;
				case 0:
					cLIP_UniAttackEnd = cLIP_UniAttackEnd2;
					num2 = TraceRt.WI((num3), (338435219));
					goto IL_037c;
				case 1:
					cLIP_UniAttackEnd3.bRoundEnd = (byte)num4 != 0;
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit != null)
					{
						num = 3;
						continue;
					}
					return;
				case 4:
					cLIP_UniAttackEnd4 = cLIP_UniAttackEnd3;
					num5 = TraceRt.WI((num4), (316336366));
					goto IL_0326;
				case 10:
					list2 = list;
					TraceRt.WS((ExprUtility.Xor((1613515316), (2047339919))));
					goto IL_0360;
				case 11:
					cLIP_UniAttackEnd8 = cLIP_UniAttackEnd7;
					num9 = TraceRt.WI((num8), (261957884));
					goto IL_0344;
				case 12:
					cLIP_UniAttackEnd7.bFinish = (byte)num8 != 0;
					((Unit)(((Unit)(unit)).RootUnit)).ResetAttackResult((EAttackResult)(ExprUtility.Multiply((-1691519837), (0))), (List<EActionTag>)(null));
					((CLIP_UniAttackEndHandler)(this)).InitClipStartTime((CLIP_UniAttackEnd)(clip));
					list2 = clip.endKeyInfos;
					if (TraceRt.On)
					{
						list = list2;
						num = 10;
						continue;
					}
					goto IL_0360;
				case 9:
					cLIP_UniAttackEnd2.bpPerformAtk = (byte)num3 != 0;
					((Unit)(CLIP_UniAttackEndHandler.GetRecoveryUnit((Unit)(unit)))).SetAttackRecovery((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((Entity)(unit)).FireBattlePoint((new Evt_PointEvent
					{
						Unit = unit,
						Team = (((Entity)(unit)).GetRelativeEntity((((byte)(1))) != 0, (((byte)(0))) != 0) as TeamEntity),
						UnitId = ((Unit)(unit)).LogicId,
						TeamId = ((Entity)(unit)).BelongTeamId(),
						EventID = BPDef.PreAttackEndEvtID
					}));
					return;
				case 8:
					cLIP_UniAttackEnd5 = cLIP_UniAttackEnd6;
					num6 = TraceRt.WI((num7), (ExprUtility.Add((-1895580327), (-1986194099))));
					goto IL_0309;
				case 2:
					{
						list.Clear();
						cLIP_UniAttackEnd = clip;
						num2 = 1;
						if (TraceRt.On)
						{
							num3 = num2;
							cLIP_UniAttackEnd2 = cLIP_UniAttackEnd;
							num = 0;
							continue;
						}
						goto IL_037c;
					}
					IL_0326:
					num4 = num5;
					cLIP_UniAttackEnd3 = cLIP_UniAttackEnd4;
					num = 1;
					continue;
					IL_0360:
					list = list2;
					num = 2;
					continue;
					IL_0344:
					num8 = num9;
					cLIP_UniAttackEnd7 = cLIP_UniAttackEnd8;
					num = 12;
					continue;
					IL_037c:
					num3 = num2;
					cLIP_UniAttackEnd2 = cLIP_UniAttackEnd;
					num = 9;
					continue;
					IL_0309:
					num7 = num6;
					cLIP_UniAttackEnd6 = cLIP_UniAttackEnd5;
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E0((355109856));
			goto IL_0292;
		}

		public unsafe override void OnUpdate(CLIP_UniAttackEnd clip, FP time)
		{
			int num;
			if (TraceRt.On)
			{
				num = 9;
				goto IL_000c;
			}
			goto IL_045b;
			IL_045b:
			num = 6;
			goto IL_000c;
			IL_000c:
			Unit unit = default;
			CLIP_UniAttackEnd cLIP_UniAttackEnd = default;
			int num2 = default;
			Unit unit2 = default;
			SkillComponent skillComponent = default;
			EventSystem eventSystem4 = default;
			Scene scene4 = default;
			ref Evt_DelaySwitchCameraTemplate reference2 = default;
			Evt_DelaySwitchCameraTemplate evt_DelaySwitchCameraTemplate = default;
			EventSystem eventSystem2 = default;
			Scene scene2 = default;
			ref Evt_DelaySwitchCameraTemplate reference = default;
			int unitId = default;
			while (true)
			{
				CLIP_UniAttackEnd cLIP_UniAttackEnd2;
				int num3;
				EventSystem eventSystem5;
				Scene scene5;
				ref Evt_DelaySwitchCameraTemplate reference3;
				int num4;
				switch (num)
				{
				case 6:
					_ = clip.bFinish;
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit == null)
					{
						return;
					}
					num = 14;
					continue;
				case 23:
					cLIP_UniAttackEnd.bRoundEnd = (byte)num2 != 0;
					goto IL_0163;
				case 3:
					BattleUtil.RoundEnd((Unit)(unit));
					cLIP_UniAttackEnd2 = clip;
					num3 = 1;
					if (TraceRt.On)
					{
						num2 = num3;
						cLIP_UniAttackEnd = cLIP_UniAttackEnd2;
						num = 0;
						continue;
					}
					goto IL_05b3;
				case 16:
					unit2 = ((Unit)(unit)).RootUnit;
					if (((Unit)(unit)).FollowUnit != null)
					{
						num = 28;
						continue;
					}
					goto IL_0187;
				case 22:
					if (((IDirector)(((ActionClip)(clip)).root)).currentFrame == clip.delaySwitchCameraTime)
					{
						num = 24;
						continue;
					}
					goto IL_044f;
				case 15:
					((CLIP_UniAttackEndHandler)(this)).EnterMoveBreak((CLIP_UniAttackEnd)(clip));
					return;
				case 29:
					((CLIP_UniAttackEndHandler)(this)).EnterTimeOutBreak((CLIP_UniAttackEnd)(clip));
					goto IL_0473;
				case 7:
					if (((Unit)(unit)).Type == (EEntityType)(1))
					{
						num = 4;
						continue;
					}
					return;
				case 11:
					if (!clip.bMoveSkill)
					{
						num = 19;
						continue;
					}
					goto IL_0473;
				case 10:
					if (!clip.ignorePoseVkey)
					{
						num = 27;
						continue;
					}
					goto IL_00e9;
				case 0:
					cLIP_UniAttackEnd2 = cLIP_UniAttackEnd;
					num3 = TraceRt.WI((num2), (150257738));
					goto IL_05b3;
				case 24:
					if (!clip.disableDelayCamera)
					{
						num = 16;
						continue;
					}
					goto IL_0241;
				case 13:
					if (((SkillComponent)(skillComponent)).PoseDirection != clip.curPose)
					{
						num = 8;
						continue;
					}
					goto IL_00e9;
				case 31:
					((CLIP_UniAttackEndHandler)(this)).EnterKillEndBreak((CLIP_UniAttackEnd)(clip));
					goto IL_02e0;
				case 28:
					unit2 = ((Unit)(unit)).FollowUnit;
					goto IL_0187;
				case 25:
					eventSystem5 = eventSystem4;
					scene5 = scene4;
					reference3 = ref reference2;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_05e7;
				case 1:
					if (((IDirector)(((ActionClip)(clip)).root)).currentFrame == clip.killEndTime)
					{
						num = 31;
						continue;
					}
					goto IL_02e0;
				case 8:
					((CLIP_UniAttackEndHandler)(this)).ExitAtkBreak((CLIP_UniAttackEnd)(clip));
					((CLIP_UniAttackEndHandler)(this)).EnterAtkBreak((CLIP_UniAttackEnd)(clip));
					goto IL_00e9;
				case 19:
					if (clip.bSeparateBattleEnd)
					{
						num = 1;
						continue;
					}
					goto IL_0473;
				case 17:
					skillComponent = ((Entity)(unit)).GetComponent<SkillComponent>();
					if (((IDirector)(((ActionClip)(clip)).root)).currentFrame >= clip.roundEndTime)
					{
						num = 12;
						continue;
					}
					goto IL_0163;
				case 2:
					BattleUtil.AttackEnd((Unit)(unit));
					goto IL_044f;
				case 26:
					if (((IDirector)(((ActionClip)(clip)).root)).currentFrame == clip.timeOutTime)
					{
						num = 29;
						continue;
					}
					goto IL_0473;
				case 30:
					eventSystem5 = eventSystem4;
					scene5 = scene4;
					reference3 = ref reference2;
					num4 = ((Unit)(unit2)).LogicId;
					goto IL_05e7;
				case 12:
					if (!clip.bRoundEnd)
					{
						num = 3;
						continue;
					}
					goto IL_0163;
				case 4:
					if (((IDirector)(((ActionClip)(clip)).root)).currentFrame == clip.moveBreakTime)
					{
						num = 15;
						continue;
					}
					return;
				case 21:
					((CLIP_UniAttackEndHandler)(this)).EnterAtkBreak((CLIP_UniAttackEnd)(clip));
					((CLIP_UniAttackEndHandler)(this)).EnterChangeAtkInput((CLIP_UniAttackEnd)(clip));
					goto IL_0157;
				case 5:
				{
					EventSystem eventSystem3 = Singleton<EventSystem>.Instance;
					Scene scene3 = ((Entity)(unit)).CurrentScene();
					evt_DelaySwitchCameraTemplate = default;
					if (unit2 == null)
					{
						reference2 = ref evt_DelaySwitchCameraTemplate;
						scene4 = scene3;
						eventSystem4 = eventSystem3;
						num = 25;
					}
					else
					{
						reference2 = ref evt_DelaySwitchCameraTemplate;
						scene4 = scene3;
						eventSystem4 = eventSystem3;
						num = 30;
					}
					continue;
				}
				case 20:
				{
					EventSystem eventSystem = eventSystem2;
					Scene scene = scene2;
					reference.UnitId = unitId;
					evt_DelaySwitchCameraTemplate.delayframe = 0x23965891 ^ 597055631;
					evt_DelaySwitchCameraTemplate.templateType = (ECameraTemplateType)(0);
					evt_DelaySwitchCameraTemplate.targetType = (ECameraTargetType)(0);
					evt_DelaySwitchCameraTemplate.bLockPriority = (byte)(0) != 0;
					evt_DelaySwitchCameraTemplate.priority = 999;
					((EventSystem)(eventSystem)).PublishPresentation((Scene)(scene), in *(Evt_DelaySwitchCameraTemplate*)((UIntPtr)(&evt_DelaySwitchCameraTemplate)));
					goto IL_0241;
				}
				case 14:
					if (((Entity)(unit)).IsDisposed)
					{
						return;
					}
					num = 17;
					continue;
				case 18:
					if (((IDirector)(((ActionClip)(clip)).root)).currentFrame == clip.atkBreakTime)
					{
						num = 21;
						continue;
					}
					goto IL_0157;
				case 27:
					{
						if (((IDirector)(((ActionClip)(clip)).root)).currentFrame > clip.atkBreakTime)
						{
							num = 13;
							continue;
						}
						goto IL_00e9;
					}
					IL_05b3:
					num2 = num3;
					cLIP_UniAttackEnd = cLIP_UniAttackEnd2;
					num = 23;
					continue;
					IL_0157:
					num = 10;
					continue;
					IL_0473:
					num = 7;
					continue;
					IL_044f:
					num = 18;
					continue;
					IL_05e7:
					unitId = num4;
					reference = ref reference3;
					scene2 = scene5;
					eventSystem2 = eventSystem5;
					num = 20;
					continue;
					IL_02e0:
					num = 26;
					continue;
					IL_0163:
					num = 22;
					continue;
					IL_0187:
					num = 5;
					continue;
					IL_0241:
					num = 2;
					continue;
					IL_00e9:
					num = 11;
					continue;
				}
				break;
			}
			int num5 = 215075956;
			long serializedValue = time._serializedValue;
			TraceRt.E1((num5), ((int)ExprUtility.Xor((serializedValue), (serializedValue >> 32))));
			goto IL_045b;
		}

		public override void OnExit(CLIP_UniAttackEnd clip)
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
				((CLIP_UniAttackEndHandler)(this)).Clear((CLIP_UniAttackEnd)(clip));
				return;
			}
			TraceRt.E0((1419715153 ^ 0x42DCBE8F));
			goto IL_002f;
		}

		public override void OnRootDestroyed(CLIP_UniAttackEnd clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((CLIP_UniAttackEndHandler)(this)).Clear((CLIP_UniAttackEnd)(clip));
				return;
			}
			TraceRt.E0((ExprUtility.Multiply((-200872821), (-216477981))));
			goto IL_0029;
		}

		public void Clear(CLIP_UniAttackEnd clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 8;
				goto IL_0008;
			}
			goto IL_01ab;
			IL_01ab:
			num = 1;
			goto IL_0008;
			IL_0008:
			CLIP_UniAttackEnd cLIP_UniAttackEnd3 = default;
			int num4 = default;
			int num2 = default;
			CLIP_UniAttackEnd cLIP_UniAttackEnd = default;
			Unit unit = default;
			int num5 = default;
			CLIP_UniAttackEnd cLIP_UniAttackEnd4 = default;
			while (true)
			{
				CLIP_UniAttackEnd cLIP_UniAttackEnd5;
				int num6;
				CLIP_UniAttackEnd cLIP_UniAttackEnd2;
				int num3;
				CLIP_UniAttackEnd cLIP_UniAttackEnd6;
				int num7;
				switch (num)
				{
				case 3:
					cLIP_UniAttackEnd5 = cLIP_UniAttackEnd3;
					num6 = TraceRt.WI((num4), (ExprUtility.Add((-1529445712), (1894433319))));
					goto IL_0255;
				case 6:
					((CLIP_UniAttackEndHandler)(this)).ExitAtkBreak((CLIP_UniAttackEnd)(clip));
					((CLIP_UniAttackEndHandler)(this)).ExitMoveBreak((CLIP_UniAttackEnd)(clip));
					((CLIP_UniAttackEndHandler)(this)).ExitChangeAtkInput((CLIP_UniAttackEnd)(clip));
					((CLIP_UniAttackEndHandler)(this)).ExitEndBreak((CLIP_UniAttackEnd)(clip));
					cLIP_UniAttackEnd2 = clip;
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (TraceRt.On)
					{
						num2 = num3;
						cLIP_UniAttackEnd = cLIP_UniAttackEnd2;
						num = 4;
						continue;
					}
					goto IL_0273;
				case 2:
					if (((Entity)(unit)).IsDisposed)
					{
						return;
					}
					num = 0;
					continue;
				case 0:
					if (clip.bpPerformAtk)
					{
						num = 9;
						continue;
					}
					goto IL_00fb;
				case 10:
					cLIP_UniAttackEnd6 = clip;
					num7 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num5 = num7;
						cLIP_UniAttackEnd4 = cLIP_UniAttackEnd6;
						num = 7;
						continue;
					}
					goto IL_0239;
				case 1:
					if (clip.bEnter)
					{
						num = 10;
						continue;
					}
					return;
				case 7:
					cLIP_UniAttackEnd6 = cLIP_UniAttackEnd4;
					num7 = TraceRt.WI((num5), (94277331));
					goto IL_0239;
				case 9:
					cLIP_UniAttackEnd5 = clip;
					num6 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num4 = num6;
						cLIP_UniAttackEnd3 = cLIP_UniAttackEnd5;
						num = 3;
						continue;
					}
					goto IL_0255;
				case 12:
					cLIP_UniAttackEnd4.bEnter = (byte)num5 != 0;
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit != null)
					{
						num = 2;
						continue;
					}
					return;
				case 11:
					cLIP_UniAttackEnd3.bpPerformAtk = (byte)num4 != 0;
					((Unit)(CLIP_UniAttackEndHandler.GetRecoveryUnit((Unit)(unit)))).SetAttackRecovery((((byte)(0))) != 0);
					goto IL_00fb;
				case 4:
					cLIP_UniAttackEnd2 = cLIP_UniAttackEnd;
					num3 = TraceRt.WI((num2), (451495325));
					goto IL_0273;
				case 5:
					{
						cLIP_UniAttackEnd.bFinish = (byte)num2 != 0;
						return;
					}
					IL_0255:
					num4 = num6;
					cLIP_UniAttackEnd3 = cLIP_UniAttackEnd5;
					num = 11;
					continue;
					IL_0239:
					num5 = num7;
					cLIP_UniAttackEnd4 = cLIP_UniAttackEnd6;
					num = 12;
					continue;
					IL_0273:
					num2 = num3;
					cLIP_UniAttackEnd = cLIP_UniAttackEnd2;
					num = 5;
					continue;
					IL_00fb:
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((500570948));
			goto IL_01ab;
		}

		private static Unit GetRecoveryUnit(Unit unit)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (((Unit)(unit)).Type != (EEntityType)3)
					{
						break;
					}
					return unit;
				case 1:
					return ((Unit)(unit)).RootUnit;
				}
				num = 1;
			}
		}

		private void InitClipStartTime(CLIP_UniAttackEnd clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_02dd;
			IL_02dd:
			num = 14;
			goto IL_000b;
			IL_000b:
			CLIP_UniAttackEnd cLIP_UniAttackEnd8 = default;
			int num9 = default;
			CLIP_UniAttackEnd cLIP_UniAttackEnd6 = default;
			int num7 = default;
			CLIP_UniAttackEnd cLIP_UniAttackEnd9 = default;
			int num10 = default;
			int num5 = default;
			CLIP_UniAttackEnd cLIP_UniAttackEnd4 = default;
			int num14 = default;
			CLIP_UniAttackEnd cLIP_UniAttackEnd13 = default;
			int num13 = default;
			CLIP_UniAttackEnd cLIP_UniAttackEnd12 = default;
			CLIP_UniAttackEnd cLIP_UniAttackEnd = default;
			int num2 = default;
			while (true)
			{
				CLIP_UniAttackEnd cLIP_UniAttackEnd5;
				int num6;
				CLIP_UniAttackEnd cLIP_UniAttackEnd3;
				int num4;
				CLIP_UniAttackEnd cLIP_UniAttackEnd7;
				int num8;
				CLIP_UniAttackEnd cLIP_UniAttackEnd10;
				int num11;
				CLIP_UniAttackEnd cLIP_UniAttackEnd14;
				int num15;
				CLIP_UniAttackEnd cLIP_UniAttackEnd11;
				int num12;
				CLIP_UniAttackEnd cLIP_UniAttackEnd2;
				int num3;
				switch (num)
				{
				case 13:
					cLIP_UniAttackEnd8.timeOutTime = num9;
					goto IL_00a6;
				case 11:
					cLIP_UniAttackEnd5 = cLIP_UniAttackEnd6;
					num6 = TraceRt.WI((num7), (321688221));
					goto IL_034b;
				case 0:
					cLIP_UniAttackEnd9.delaySwitchCameraTime = num10;
					cLIP_UniAttackEnd3 = clip;
					num4 = ((ActionClip)(clip)).startFrameIndex + clip.roundEndFrames;
					if (TraceRt.On)
					{
						num5 = num4;
						cLIP_UniAttackEnd4 = cLIP_UniAttackEnd3;
						num = 8;
						continue;
					}
					goto IL_0310;
				case 2:
					cLIP_UniAttackEnd7 = cLIP_UniAttackEnd8;
					num8 = TraceRt.WI((num9), (50518223));
					goto IL_0387;
				case 8:
					cLIP_UniAttackEnd3 = cLIP_UniAttackEnd4;
					num4 = TraceRt.WI((num5), (ExprUtility.Add((219292046), (265480471))));
					goto IL_0310;
				case 14:
					cLIP_UniAttackEnd10 = clip;
					num11 = ExprUtility.Add((((ActionClip)(clip)).startFrameIndex), (clip.delaySwitchCameraDelayFrames));
					if (TraceRt.On)
					{
						num10 = num11;
						cLIP_UniAttackEnd9 = cLIP_UniAttackEnd10;
						num = 17;
						continue;
					}
					goto IL_02f5;
				case 6:
					cLIP_UniAttackEnd14 = clip;
					num15 = ExprUtility.Add((((ActionClip)(clip)).startFrameIndex), (clip.killEndFrames));
					if (TraceRt.On)
					{
						num14 = num15;
						cLIP_UniAttackEnd13 = cLIP_UniAttackEnd14;
						num = 3;
						continue;
					}
					goto IL_0369;
				case 15:
					cLIP_UniAttackEnd11 = clip;
					num12 = ((ActionClip)(clip)).startFrameIndex;
					if (TraceRt.On)
					{
						num13 = num12;
						cLIP_UniAttackEnd12 = cLIP_UniAttackEnd11;
						num = 12;
						continue;
					}
					goto IL_032d;
				case 3:
					cLIP_UniAttackEnd14 = cLIP_UniAttackEnd13;
					num15 = TraceRt.WI((num14), (143513768));
					goto IL_0369;
				case 5:
					cLIP_UniAttackEnd13.killEndTime = num14;
					cLIP_UniAttackEnd7 = clip;
					num8 = ExprUtility.Add((((ActionClip)(clip)).startFrameIndex), (clip.timeOutFrames));
					if (TraceRt.On)
					{
						num9 = num8;
						cLIP_UniAttackEnd8 = cLIP_UniAttackEnd7;
						num = 2;
						continue;
					}
					goto IL_0387;
				case 10:
					cLIP_UniAttackEnd12.atkBreakTime = num13;
					goto IL_00a6;
				case 12:
					cLIP_UniAttackEnd11 = cLIP_UniAttackEnd12;
					num12 = TraceRt.WI((num13), (117675760));
					goto IL_032d;
				case 17:
					cLIP_UniAttackEnd10 = cLIP_UniAttackEnd9;
					num11 = TraceRt.WI((num10), (472180739));
					goto IL_02f5;
				case 19:
					cLIP_UniAttackEnd6.atkBreakTime = num7;
					if (clip.bSeparateBattleEnd)
					{
						num = 6;
						continue;
					}
					goto IL_00a6;
				case 18:
					cLIP_UniAttackEnd4.roundEndTime = num5;
					num = (clip.bMoveSkill ? 15 : 16);
					continue;
				case 16:
					cLIP_UniAttackEnd5 = clip;
					num6 = clip.delaySwitchCameraTime;
					if (TraceRt.On)
					{
						num7 = num6;
						cLIP_UniAttackEnd6 = cLIP_UniAttackEnd5;
						num = 11;
						continue;
					}
					goto IL_034b;
				case 7:
					cLIP_UniAttackEnd2 = cLIP_UniAttackEnd;
					num3 = TraceRt.WI((num2), (73400865));
					goto IL_03a5;
				case 4:
					cLIP_UniAttackEnd2 = clip;
					num3 = ExprUtility.Add((((ActionClip)(clip)).startFrameIndex), (clip.moveBreakDelayFrames));
					if (TraceRt.On)
					{
						num2 = num3;
						cLIP_UniAttackEnd = cLIP_UniAttackEnd2;
						num = 7;
						continue;
					}
					goto IL_03a5;
				case 9:
					{
						cLIP_UniAttackEnd.moveBreakTime = num2;
						return;
					}
					IL_03a5:
					num2 = num3;
					cLIP_UniAttackEnd = cLIP_UniAttackEnd2;
					num = 9;
					continue;
					IL_0387:
					num9 = num8;
					cLIP_UniAttackEnd8 = cLIP_UniAttackEnd7;
					num = 13;
					continue;
					IL_00a6:
					num = 4;
					continue;
					IL_0310:
					num5 = num4;
					cLIP_UniAttackEnd4 = cLIP_UniAttackEnd3;
					num = 18;
					continue;
					IL_032d:
					num13 = num12;
					cLIP_UniAttackEnd12 = cLIP_UniAttackEnd11;
					num = 10;
					continue;
					IL_034b:
					num7 = num6;
					cLIP_UniAttackEnd6 = cLIP_UniAttackEnd5;
					num = 19;
					continue;
					IL_0369:
					num14 = num15;
					cLIP_UniAttackEnd13 = cLIP_UniAttackEnd14;
					num = 5;
					continue;
					IL_02f5:
					num10 = num11;
					cLIP_UniAttackEnd9 = cLIP_UniAttackEnd10;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((510533976));
			goto IL_02dd;
		}

		private void AddVKeyTemplate(SkillComponent skillComp, List<EInputKey> dataList, EInputKey key)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_0008;
			}
			goto IL_0051;
			IL_0051:
			num = 3;
			goto IL_0008;
			IL_0008:
			List<EInputKey> list = default;
			int num2 = default;
			while (true)
			{
				List<EInputKey> list2;
				int num3;
				switch (num)
				{
				case 1:
					list2 = list;
					num3 = num2;
					TraceRt.WS((1417812153 ^ 0x5C9968BF));
					goto IL_00b1;
				case 3:
					list2 = dataList;
					num3 = (int)key;
					if (TraceRt.On)
					{
						num2 = num3;
						list = list2;
						num = 1;
						continue;
					}
					goto IL_00b1;
				case 2:
					((SkillComponent)(skillComp)).AddAbortInput((EInputKey)((int)key));
					return;
				case 0:
					{
						list.Add((EInputKey)num2);
						if (skillComp != null)
						{
							num = 2;
							continue;
						}
						return;
					}
					IL_00b1:
					num2 = num3;
					list = list2;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((-1118634655), (1808575623))));
			goto IL_0051;
		}

		private void AddVKeyTemplate(SkillComponent skillComp, List<EInputKey> dataList, int id, bool bSeparateBattleEnd)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_00b6;
			IL_00b6:
			num = 10;
			goto IL_000b;
			IL_000b:
			int num4 = default;
			CVKeyTemplate cVKeyTemplate = default;
			EInputKey eInputKey = default;
			List<EInputKey> list2 = default;
			int num3 = default;
			while (true)
			{
				List<EInputKey> list;
				int num2;
				switch (num)
				{
				case 2:
					if (num4 >= ((CVKeyTemplate)(cVKeyTemplate)).VkeyElements.Length)
					{
						return;
					}
					num = 5;
					continue;
				case 5:
					eInputKey = ((CVKeyTemplate)(cVKeyTemplate)).VkeyElements[num4];
					if (bSeparateBattleEnd)
					{
						num = 3;
						continue;
					}
					goto IL_0083;
				case 8:
					list2.Add((EInputKey)num3);
					if (skillComp != null)
					{
						num = 1;
						continue;
					}
					goto IL_018d;
				case 10:
					cVKeyTemplate = ((TbVKeyTemplate)(((Tables)(CfgManager.tables)).TbVKeyTemplate)).GetOrDefault((id));
					if (cVKeyTemplate == null)
					{
						return;
					}
					num = 11;
					continue;
				case 11:
					num4 = 0;
					goto IL_00cc;
				case 6:
					num4 = ExprUtility.Add((num4), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_00cc;
				case 1:
					((SkillComponent)(skillComp)).AddAbortInput((EInputKey)((int)eInputKey));
					goto IL_018d;
				case 9:
					list = dataList;
					num2 = (int)eInputKey;
					if (TraceRt.On)
					{
						num3 = num2;
						list2 = list;
						num = 7;
						continue;
					}
					goto IL_01bc;
				case 3:
					if (eInputKey != KillEndKey)
					{
						num = 0;
						continue;
					}
					goto IL_018d;
				case 0:
					if (eInputKey != TimeOutKey)
					{
						goto IL_0083;
					}
					goto IL_018d;
				case 7:
					{
						list = list2;
						num2 = num3;
						TraceRt.WS((154295252));
						goto IL_01bc;
					}
					IL_018d:
					num = 6;
					continue;
					IL_01bc:
					num3 = num2;
					list2 = list;
					num = 8;
					continue;
					IL_00cc:
					num = 2;
					continue;
					IL_0083:
					num = 9;
					continue;
				}
				break;
			}
			TraceRt.E2((166890326), (id), (bSeparateBattleEnd ? 1 : 0));
			goto IL_00b6;
		}

		private void RemoveVKeyTemplate(SkillComponent skillComp, List<EInputKey> dataList)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0060;
			IL_0060:
			num = 3;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			EInputKey eInputKey = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 += 1;
					goto IL_0080;
				case 3:
					num2 = 0;
					goto IL_0080;
				case 1:
					((SkillComponent)(skillComp)).RemoveAbortInput((EInputKey)((int)eInputKey));
					goto IL_0050;
				case 4:
					eInputKey = dataList[num2];
					if (skillComp != null)
					{
						num = 1;
						continue;
					}
					goto IL_0050;
				case 5:
					{
						if (num2 < dataList.Count)
						{
							num = 4;
							continue;
						}
						return;
					}
					IL_0080:
					num = 5;
					continue;
					IL_0050:
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((207127759));
			goto IL_0060;
		}

		public void EnterAtkBreak(CLIP_UniAttackEnd clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_0216;
			IL_0216:
			num = 8;
			goto IL_000b;
			IL_000b:
			CLIP_UniAttackEndHandler cLIP_UniAttackEndHandler4 = default;
			SkillComponent skillComponent6 = default;
			List<EInputKey> list6 = default;
			int num10 = default;
			List<EInputKey> list = default;
			SkillComponent skillComponent5 = default;
			int num3 = default;
			CLIP_UniAttackEnd cLIP_UniAttackEnd2 = default;
			CLIP_UniAttackEndHandler cLIP_UniAttackEndHandler2 = default;
			SkillComponent skillComponent2 = default;
			List<EInputKey> list4 = default;
			int num5 = default;
			Unit unit = default;
			int num19 = default;
			CLIP_UniAttackEndHandler cLIP_UniAttackEndHandler6 = default;
			SkillComponent skillComponent8 = default;
			List<EInputKey> list8 = default;
			int num16 = default;
			int num17 = default;
			int num2 = default;
			CLIP_UniAttackEnd cLIP_UniAttackEnd = default;
			CLIP_UniAttackEndHandler cLIP_UniAttackEndHandler3 = default;
			SkillComponent skillComponent3 = default;
			List<EInputKey> list5 = default;
			int num7 = default;
			int num8 = default;
			while (true)
			{
				int num13;
				CLIP_UniAttackEndHandler cLIP_UniAttackEndHandler5;
				SkillComponent skillComponent7;
				List<EInputKey> list7;
				int num14;
				int num15;
				CLIP_UniAttackEnd cLIP_UniAttackEnd3;
				int num11;
				CLIP_UniAttackEndHandler cLIP_UniAttackEndHandler;
				SkillComponent skillComponent;
				List<EInputKey> list3;
				int num4;
				int num6;
				List<EInputKey> list2;
				CLIP_UniAttackEnd cLIP_UniAttackEnd4;
				int num12;
				switch (num)
				{
				case 13:
					num13 = 1;
					goto IL_0312;
				case 15:
					if (clip.bSetInputAbort)
					{
						return;
					}
					num = 3;
					continue;
				case 6:
					cLIP_UniAttackEndHandler5 = cLIP_UniAttackEndHandler4;
					skillComponent7 = skillComponent6;
					list7 = list6;
					num14 = num10;
					num15 = (clip.bSeparateBattleEnd ? 1 : 0);
					goto IL_0380;
				case 11:
					list.Clear();
					cLIP_UniAttackEnd3 = clip;
					num11 = (int)((SkillComponent)(skillComponent5)).PoseDirection;
					if (TraceRt.On)
					{
						num3 = num11;
						cLIP_UniAttackEnd2 = cLIP_UniAttackEnd3;
						num = 7;
						continue;
					}
					goto IL_0303;
				case 0:
					cLIP_UniAttackEndHandler = cLIP_UniAttackEndHandler2;
					skillComponent = skillComponent2;
					list3 = list4;
					num4 = num5;
					num6 = 0;
					goto IL_0345;
				case 3:
					skillComponent5 = ((Entity)(unit)).GetComponent<SkillComponent>();
					list2 = clip.atkInputKeyInfos;
					if (TraceRt.On)
					{
						list = list2;
						num = 12;
						continue;
					}
					goto IL_02e7;
				case 10:
				{
					int num18 = num19;
					SkillComponent skillComponent9 = skillComponent5;
					List<EInputKey> atkInputKeyInfos2 = clip.atkInputKeyInfos;
					if (!clip.bMoveSkill)
					{
						num5 = num18;
						list4 = atkInputKeyInfos2;
						skillComponent2 = skillComponent9;
						cLIP_UniAttackEndHandler2 = this;
						num = 19;
					}
					else
					{
						num5 = num18;
						list4 = atkInputKeyInfos2;
						skillComponent2 = skillComponent9;
						cLIP_UniAttackEndHandler2 = this;
						num = 0;
					}
					continue;
				}
				case 18:
					((CLIP_UniAttackEndHandler)(cLIP_UniAttackEndHandler6)).AddVKeyTemplate((SkillComponent)(skillComponent8), (List<EInputKey>)(list8), (num16), (((byte)num17)) != 0);
					cLIP_UniAttackEnd4 = clip;
					num12 = 1;
					if (TraceRt.On)
					{
						num2 = num12;
						cLIP_UniAttackEnd = cLIP_UniAttackEnd4;
						num = 16;
						continue;
					}
					goto IL_03a4;
				case 7:
					cLIP_UniAttackEnd3 = cLIP_UniAttackEnd2;
					num11 = TraceRt.WI((num3), (ExprUtility.Xor((-698750705), (-1066488189))));
					goto IL_0303;
				case 1:
					cLIP_UniAttackEndHandler5 = cLIP_UniAttackEndHandler4;
					skillComponent7 = skillComponent6;
					list7 = list6;
					num14 = num10;
					num15 = 0;
					goto IL_0380;
				case 14:
					num13 = ((CVKeyTemplate)(((EPoseDirection)((int)clip.curPose)).GetPoseVkeyTemplate((((Unit)(unit)).ConfigId)))).Id;
					goto IL_0312;
				case 12:
					list2 = list;
					TraceRt.WS((ExprUtility.Xor((1317011112), (1086775687))));
					goto IL_02e7;
				case 19:
					cLIP_UniAttackEndHandler = cLIP_UniAttackEndHandler2;
					skillComponent = skillComponent2;
					list3 = list4;
					num4 = num5;
					num6 = (clip.bSeparateBattleEnd ? 1 : 0);
					goto IL_0345;
				case 2:
					if (((Entity)(unit)).IsDisposed)
					{
						return;
					}
					num = 15;
					continue;
				case 8:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit == null)
					{
						return;
					}
					num = 2;
					continue;
				case 16:
					cLIP_UniAttackEnd4 = cLIP_UniAttackEnd;
					num12 = TraceRt.WI((num2), (192309275));
					goto IL_03a4;
				case 4:
				{
					((CLIP_UniAttackEndHandler)(cLIP_UniAttackEndHandler3)).AddVKeyTemplate((SkillComponent)(skillComponent3), (List<EInputKey>)(list5), (num7), (((byte)num8)) != 0);
					SkillComponent skillComponent4 = skillComponent5;
					List<EInputKey> atkInputKeyInfos = clip.atkInputKeyInfos;
					int num9 = 2;
					if (!clip.bMoveSkill)
					{
						num10 = num9;
						list6 = atkInputKeyInfos;
						skillComponent6 = skillComponent4;
						cLIP_UniAttackEndHandler4 = this;
						num = 6;
					}
					else
					{
						num10 = num9;
						list6 = atkInputKeyInfos;
						skillComponent6 = skillComponent4;
						cLIP_UniAttackEndHandler4 = this;
						num = 1;
					}
					continue;
				}
				case 17:
					cLIP_UniAttackEnd2.curPose = (EPoseDirection)num3;
					num = (clip.ignorePoseVkey ? 13 : 14);
					continue;
				case 9:
					{
						cLIP_UniAttackEnd.bSetInputAbort = (byte)num2 != 0;
						((EventDispatcherComponent)(((Entity)(unit)).GetComponent<EventDispatcherComponent>())).RegisterLogicEvent((Action<Evt_OnCheckInput>)(new Action<Evt_OnCheckInput>(clip.OnCheckAtkInput)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						return;
					}
					IL_02e7:
					list = list2;
					num = 11;
					continue;
					IL_0345:
					num8 = num6;
					num7 = num4;
					list5 = list3;
					skillComponent3 = skillComponent;
					cLIP_UniAttackEndHandler3 = cLIP_UniAttackEndHandler;
					num = 4;
					continue;
					IL_0303:
					num3 = num11;
					cLIP_UniAttackEnd2 = cLIP_UniAttackEnd3;
					num = 17;
					continue;
					IL_03a4:
					num2 = num12;
					cLIP_UniAttackEnd = cLIP_UniAttackEnd4;
					num = 9;
					continue;
					IL_0380:
					num17 = num15;
					num16 = num14;
					list8 = list7;
					skillComponent8 = skillComponent7;
					cLIP_UniAttackEndHandler6 = cLIP_UniAttackEndHandler5;
					num = 18;
					continue;
					IL_0312:
					num19 = num13;
					num = 10;
					continue;
				}
				break;
			}
			TraceRt.E0((227473098));
			goto IL_0216;
		}

		public void ExitAtkBreak(CLIP_UniAttackEnd clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_0008;
			}
			goto IL_006c;
			IL_006c:
			num = 5;
			goto IL_0008;
			IL_0008:
			CLIP_UniAttackEnd cLIP_UniAttackEnd = default;
			int num2 = default;
			Unit unit = default;
			List<EInputKey> list = default;
			while (true)
			{
				CLIP_UniAttackEnd cLIP_UniAttackEnd2;
				int num3;
				List<EInputKey> list2;
				switch (num)
				{
				case 6:
					cLIP_UniAttackEnd2 = cLIP_UniAttackEnd;
					num3 = TraceRt.WI((num2), (ExprUtility.Add((102227465), (357626605))));
					goto IL_0168;
				case 2:
					if (!((Entity)(unit)).IsDisposed)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					if (clip.bSetInputAbort)
					{
						num = 8;
						continue;
					}
					return;
				case 5:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit == null)
					{
						return;
					}
					num = 2;
					continue;
				case 0:
					list2 = list;
					TraceRt.WS((450393740));
					goto IL_014d;
				case 8:
				{
					SkillComponent skillComponent = ((Entity)(unit)).GetComponent<SkillComponent>();
					((CLIP_UniAttackEndHandler)(this)).RemoveVKeyTemplate((SkillComponent)(skillComponent), (List<EInputKey>)(clip.atkInputKeyInfos));
					list2 = clip.atkInputKeyInfos;
					if (TraceRt.On)
					{
						list = list2;
						num = 0;
						continue;
					}
					goto IL_014d;
				}
				case 3:
					list.Clear();
					cLIP_UniAttackEnd2 = clip;
					num3 = 0;
					if (TraceRt.On)
					{
						num2 = num3;
						cLIP_UniAttackEnd = cLIP_UniAttackEnd2;
						num = 6;
						continue;
					}
					goto IL_0168;
				case 7:
					{
						cLIP_UniAttackEnd.bSetInputAbort = (byte)num2 != 0;
						((EventDispatcherComponent)(((Entity)(unit)).GetComponent<EventDispatcherComponent>())).UnRegisterLogicEvent((Action<Evt_OnCheckInput>)(new Action<Evt_OnCheckInput>(clip.OnCheckAtkInput)));
						return;
					}
					IL_014d:
					list = list2;
					num = 3;
					continue;
					IL_0168:
					num2 = num3;
					cLIP_UniAttackEnd = cLIP_UniAttackEnd2;
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E0((156019090));
			goto IL_006c;
		}

		public void EnterKillEndBreak(CLIP_UniAttackEnd clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000b;
			}
			goto IL_0136;
			IL_0136:
			num = 1;
			goto IL_000b;
			IL_000b:
			Unit unit = default;
			int num3 = default;
			CLIP_UniAttackEnd cLIP_UniAttackEnd2 = default;
			while (true)
			{
				CLIP_UniAttackEnd cLIP_UniAttackEnd;
				int num2;
				switch (num)
				{
				case 2:
					if (!((Entity)(unit)).IsDisposed)
					{
						num = 3;
						continue;
					}
					return;
				case 7:
					((EventDispatcherComponent)(((Entity)(unit)).GetComponent<EventDispatcherComponent>())).RegisterLogicEvent((Action<Evt_OnCheckInput>)(new Action<Evt_OnCheckInput>(clip.OnCheckEndInput)), (((byte)(0))) != 0);
					return;
				case 5:
				{
					SkillComponent skillComponent = ((Entity)(unit)).GetComponent<SkillComponent>();
					((CLIP_UniAttackEndHandler)(this)).AddVKeyTemplate((SkillComponent)(skillComponent), (List<EInputKey>)(clip.endKeyInfos), (EInputKey)((int)KillEndKey));
					cLIP_UniAttackEnd = clip;
					num2 = 1;
					if (TraceRt.On)
					{
						num3 = num2;
						cLIP_UniAttackEnd2 = cLIP_UniAttackEnd;
						num = 4;
						continue;
					}
					goto IL_0173;
				}
				case 0:
					cLIP_UniAttackEnd2.bSetKillEndAbort = (byte)num3 != 0;
					if (!clip.bSetTimeOutAbort)
					{
						num = 7;
						continue;
					}
					return;
				case 3:
					if (clip.bSetKillEndAbort)
					{
						return;
					}
					num = 5;
					continue;
				case 4:
					cLIP_UniAttackEnd = cLIP_UniAttackEnd2;
					num2 = TraceRt.WI((num3), (45120901));
					goto IL_0173;
				case 1:
					{
						unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
						if (unit == null)
						{
							return;
						}
						num = 2;
						continue;
					}
					IL_0173:
					num3 = num2;
					cLIP_UniAttackEnd2 = cLIP_UniAttackEnd;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((407288895));
			goto IL_0136;
		}

		public void EnterTimeOutBreak(CLIP_UniAttackEnd clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000b;
			}
			goto IL_010c;
			IL_010c:
			num = 3;
			goto IL_000b;
			IL_000b:
			CLIP_UniAttackEnd cLIP_UniAttackEnd = default;
			int num2 = default;
			Unit unit = default;
			while (true)
			{
				CLIP_UniAttackEnd cLIP_UniAttackEnd2;
				int num3;
				switch (num)
				{
				case 4:
					cLIP_UniAttackEnd.bSetTimeOutAbort = (byte)num2 != 0;
					if (!clip.bSetKillEndAbort)
					{
						num = 0;
						continue;
					}
					return;
				case 3:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit == null)
					{
						return;
					}
					num = 2;
					continue;
				case 7:
					cLIP_UniAttackEnd2 = cLIP_UniAttackEnd;
					num3 = TraceRt.WI((num2), (439748912));
					goto IL_0188;
				case 5:
				{
					SkillComponent skillComponent = ((Entity)(unit)).GetComponent<SkillComponent>();
					((CLIP_UniAttackEndHandler)(this)).AddVKeyTemplate((SkillComponent)(skillComponent), (List<EInputKey>)(clip.endKeyInfos), (EInputKey)((int)TimeOutKey));
					cLIP_UniAttackEnd2 = clip;
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (TraceRt.On)
					{
						num2 = num3;
						cLIP_UniAttackEnd = cLIP_UniAttackEnd2;
						num = 7;
						continue;
					}
					goto IL_0188;
				}
				case 1:
					if (!clip.bSetTimeOutAbort)
					{
						num = 5;
						continue;
					}
					return;
				case 0:
					((EventDispatcherComponent)(((Entity)(unit)).GetComponent<EventDispatcherComponent>())).RegisterLogicEvent((Action<Evt_OnCheckInput>)(new Action<Evt_OnCheckInput>(clip.OnCheckEndInput)), (((byte)(0))) != 0);
					return;
				case 2:
					{
						if (!((Entity)(unit)).IsDisposed)
						{
							num = 1;
							continue;
						}
						return;
					}
					IL_0188:
					num2 = num3;
					cLIP_UniAttackEnd = cLIP_UniAttackEnd2;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((27170085));
			goto IL_010c;
		}

		public void ExitEndBreak(CLIP_UniAttackEnd clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0043;
			IL_0043:
			num = 4;
			goto IL_0008;
			IL_0008:
			CLIP_UniAttackEnd cLIP_UniAttackEnd = default;
			int num2 = default;
			Unit unit = default;
			CLIP_UniAttackEnd cLIP_UniAttackEnd2 = default;
			int num3 = default;
			List<EInputKey> list2 = default;
			while (true)
			{
				CLIP_UniAttackEnd cLIP_UniAttackEnd3;
				int num4;
				CLIP_UniAttackEnd cLIP_UniAttackEnd4;
				int num5;
				List<EInputKey> list;
				switch (num)
				{
				case 0:
					if (!clip.bSetKillEndAbort)
					{
						num = 5;
						continue;
					}
					goto IL_0173;
				case 6:
					cLIP_UniAttackEnd3 = cLIP_UniAttackEnd;
					num4 = TraceRt.WI((num2), (428718057));
					goto IL_0216;
				case 4:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit == null)
					{
						return;
					}
					num = 7;
					continue;
				case 11:
					cLIP_UniAttackEnd4 = cLIP_UniAttackEnd2;
					num5 = TraceRt.WI((num3), (ExprUtility.Multiply((1296623957), (-1784783046))));
					goto IL_01f8;
				case 5:
					if (!clip.bSetTimeOutAbort)
					{
						return;
					}
					goto IL_0173;
				case 8:
					list = list2;
					TraceRt.WS((366264531));
					goto IL_01dd;
				case 2:
					list2.Clear();
					cLIP_UniAttackEnd4 = clip;
					num5 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num3 = num5;
						cLIP_UniAttackEnd2 = cLIP_UniAttackEnd4;
						num = 11;
						continue;
					}
					goto IL_01f8;
				case 9:
				{
					SkillComponent skillComponent = ((Entity)(unit)).GetComponent<SkillComponent>();
					((CLIP_UniAttackEndHandler)(this)).RemoveVKeyTemplate((SkillComponent)(skillComponent), (List<EInputKey>)(clip.endKeyInfos));
					list = clip.endKeyInfos;
					if (TraceRt.On)
					{
						list2 = list;
						num = 8;
						continue;
					}
					goto IL_01dd;
				}
				case 1:
					cLIP_UniAttackEnd2.bSetTimeOutAbort = (byte)num3 != 0;
					cLIP_UniAttackEnd3 = clip;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num2 = num4;
						cLIP_UniAttackEnd = cLIP_UniAttackEnd3;
						num = 6;
						continue;
					}
					goto IL_0216;
				case 7:
					if (((Entity)(unit)).IsDisposed)
					{
						return;
					}
					num = 0;
					continue;
				case 10:
					{
						cLIP_UniAttackEnd.bSetKillEndAbort = (byte)num2 != 0;
						((EventDispatcherComponent)(((Entity)(unit)).GetComponent<EventDispatcherComponent>())).UnRegisterLogicEvent((Action<Evt_OnCheckInput>)(new Action<Evt_OnCheckInput>(clip.OnCheckEndInput)));
						return;
					}
					IL_0173:
					num = 9;
					continue;
					IL_0216:
					num2 = num4;
					cLIP_UniAttackEnd = cLIP_UniAttackEnd3;
					num = 10;
					continue;
					IL_01dd:
					list2 = list;
					num = 2;
					continue;
					IL_01f8:
					num3 = num5;
					cLIP_UniAttackEnd2 = cLIP_UniAttackEnd4;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((5924187));
			goto IL_0043;
		}

		public void EnterMoveBreak(CLIP_UniAttackEnd clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 11;
				goto IL_000b;
			}
			goto IL_018f;
			IL_018f:
			num = 3;
			goto IL_000b;
			IL_000b:
			SkillComponent skillComponent3 = default;
			List<EInputKey> list3 = default;
			int num3 = default;
			SkillComponent skillComponent6 = default;
			Unit unit = default;
			SkillComponent skillComponent2 = default;
			List<EInputKey> list = default;
			CLIP_UniAttackEnd cLIP_UniAttackEnd = default;
			int num4 = default;
			while (true)
			{
				SkillComponent skillComponent4;
				List<EInputKey> list4;
				CLIP_UniAttackEnd cLIP_UniAttackEnd2;
				int num5;
				SkillComponent skillComponent;
				List<EInputKey> list2;
				int num2;
				switch (num)
				{
				case 7:
				{
					SkillComponent skillComponent5 = skillComponent3;
					list3.Add((EInputKey)num3);
					if (skillComponent5 == null)
					{
						skillComponent6 = skillComponent5;
						num = 6;
					}
					else
					{
						skillComponent6 = skillComponent5;
						num = 1;
					}
					continue;
				}
				case 3:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit != null)
					{
						num = 8;
						continue;
					}
					return;
				case 0:
					skillComponent4 = skillComponent2;
					list4 = list;
					TraceRt.WS((180983194));
					goto IL_01e9;
				case 13:
					cLIP_UniAttackEnd2 = cLIP_UniAttackEnd;
					num5 = TraceRt.WI((num4), (427801177));
					goto IL_01cd;
				case 1:
					((SkillComponent)(skillComponent6)).AddAbortInput((EInputKey)(18));
					goto case 6;
				case 4:
					cLIP_UniAttackEnd.bSetInputAbortMove = (byte)num4 != 0;
					skillComponent4 = ((Entity)(unit)).GetComponent<SkillComponent>();
					list4 = clip.moveInputKeyInfos;
					if (TraceRt.On)
					{
						list = list4;
						skillComponent2 = skillComponent4;
						num = 0;
						continue;
					}
					goto IL_01e9;
				case 2:
					if (!clip.bSetInputAbortMove)
					{
						num = 12;
						continue;
					}
					return;
				case 10:
					skillComponent = skillComponent3;
					list2 = list3;
					num2 = num3;
					TraceRt.WS((66200735));
					goto IL_0209;
				case 6:
					num = 5;
					continue;
				case 12:
					cLIP_UniAttackEnd2 = clip;
					num5 = 1;
					if (TraceRt.On)
					{
						num4 = num5;
						cLIP_UniAttackEnd = cLIP_UniAttackEnd2;
						num = 13;
						continue;
					}
					goto IL_01cd;
				case 8:
					if (!((Entity)(unit)).IsDisposed)
					{
						num = 2;
						continue;
					}
					return;
				case 9:
					skillComponent = skillComponent2;
					list.Clear();
					list2 = clip.moveInputKeyInfos;
					num2 = 18;
					if (TraceRt.On)
					{
						num3 = num2;
						list3 = list2;
						skillComponent3 = skillComponent;
						num = 10;
						continue;
					}
					goto IL_0209;
				case 5:
					{
						((EventDispatcherComponent)(((Entity)(unit)).GetComponent<EventDispatcherComponent>())).RegisterLogicEvent((Action<Evt_OnCheckInput>)(new Action<Evt_OnCheckInput>(clip.OnCheckMoveInput)), (((byte)(0))) != 0);
						return;
					}
					IL_01cd:
					num4 = num5;
					cLIP_UniAttackEnd = cLIP_UniAttackEnd2;
					num = 4;
					continue;
					IL_01e9:
					list = list4;
					skillComponent2 = skillComponent4;
					num = 9;
					continue;
					IL_0209:
					num3 = num2;
					list3 = list2;
					skillComponent3 = skillComponent;
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E0((179531753));
			goto IL_018f;
		}

		public void ExitMoveBreak(CLIP_UniAttackEnd clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0009;
			}
			goto IL_00f2;
			IL_00f2:
			num = 7;
			goto IL_0009;
			IL_0009:
			int num3 = default;
			CLIP_UniAttackEnd cLIP_UniAttackEnd2 = default;
			Unit unit = default;
			SkillComponent skillComponent = default;
			while (true)
			{
				CLIP_UniAttackEnd cLIP_UniAttackEnd;
				int num2;
				switch (num)
				{
				case 4:
					cLIP_UniAttackEnd = clip;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num3 = num2;
						cLIP_UniAttackEnd2 = cLIP_UniAttackEnd;
						num = 2;
						continue;
					}
					goto IL_0141;
				case 7:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit != null)
					{
						num = 1;
						continue;
					}
					return;
				case 6:
					cLIP_UniAttackEnd2.bSetInputAbortMove = (byte)num3 != 0;
					skillComponent = ((Entity)(unit)).GetComponent<SkillComponent>();
					if (skillComponent != null)
					{
						num = 5;
						continue;
					}
					goto IL_01ed;
				case 0:
					if (clip.bSetInputAbortMove)
					{
						num = 4;
						continue;
					}
					goto IL_01ed;
				case 2:
					cLIP_UniAttackEnd = cLIP_UniAttackEnd2;
					num2 = TraceRt.WI((num3), (85945449));
					goto IL_0141;
				case 1:
					if (((Entity)(unit)).IsDisposed)
					{
						return;
					}
					num = 0;
					continue;
				case 5:
					{
						List<EInputKey>.Enumerator enumerator = clip.moveInputKeyInfos.GetEnumerator();
						try
						{
							while (true)
							{
								IL_01a3:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_0166;
									}
									EInputKey current = enumerator.Current;
									((SkillComponent)(skillComponent)).RemoveAbortInput((EInputKey)((int)current));
									goto IL_01a3;
									continue;
									end_IL_0166:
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
						goto IL_01ed;
					}
					IL_0141:
					num3 = num2;
					cLIP_UniAttackEnd2 = cLIP_UniAttackEnd;
					num = 6;
					continue;
					IL_01ed:
					switch (0)
					{
					}
					((EventDispatcherComponent)(((Entity)(unit)).GetComponent<EventDispatcherComponent>())).UnRegisterLogicEvent((Action<Evt_OnCheckInput>)(new Action<Evt_OnCheckInput>(clip.OnCheckMoveInput)));
					return;
				}
				break;
			}
			TraceRt.E0((467465297));
			goto IL_00f2;
		}

		public void EnterChangeAtkInput(CLIP_UniAttackEnd clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_00d4;
			IL_00d4:
			num = 6;
			goto IL_000b;
			IL_000b:
			CLIP_UniAttackEnd cLIP_UniAttackEnd2 = default;
			int num3 = default;
			SkillComponent skillComponent = default;
			Unit unit = default;
			while (true)
			{
				CLIP_UniAttackEnd cLIP_UniAttackEnd;
				int num2;
				switch (num)
				{
				case 3:
					cLIP_UniAttackEnd = cLIP_UniAttackEnd2;
					num2 = TraceRt.WI((num3), (223279193));
					goto IL_0159;
				case 0:
					cLIP_UniAttackEnd2.bSetInputAbortChangeAtkInput = (byte)num3 != 0;
					return;
				case 7:
					((SkillComponent)(skillComponent)).AddAbortInput((EInputKey)(ExprUtility.Add((-603827156), (603827175))));
					cLIP_UniAttackEnd = clip;
					num2 = 1;
					if (TraceRt.On)
					{
						num3 = num2;
						cLIP_UniAttackEnd2 = cLIP_UniAttackEnd;
						num = 3;
						continue;
					}
					goto IL_0159;
				case 1:
					if (clip.bSetInputAbortChangeAtkInput)
					{
						return;
					}
					num = 2;
					continue;
				case 6:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit == null)
					{
						return;
					}
					num = 4;
					continue;
				case 2:
					skillComponent = ((Entity)(unit)).GetComponent<SkillComponent>();
					if (skillComponent != null)
					{
						num = 7;
						continue;
					}
					return;
				case 4:
					{
						if (((Entity)(unit)).IsDisposed)
						{
							return;
						}
						num = 1;
						continue;
					}
					IL_0159:
					num3 = num2;
					cLIP_UniAttackEnd2 = cLIP_UniAttackEnd;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((465403029));
			goto IL_00d4;
		}

		public void ExitChangeAtkInput(CLIP_UniAttackEnd clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_00cc;
			IL_00cc:
			num = 0;
			goto IL_000b;
			IL_000b:
			CLIP_UniAttackEnd cLIP_UniAttackEnd2 = default;
			int num3 = default;
			Unit unit = default;
			while (true)
			{
				CLIP_UniAttackEnd cLIP_UniAttackEnd;
				int num2;
				switch (num)
				{
				case 5:
					cLIP_UniAttackEnd = cLIP_UniAttackEnd2;
					num2 = TraceRt.WI((num3), (78453597));
					goto IL_014c;
				case 6:
					((SkillComponent)(((Entity)(unit)).GetComponent<SkillComponent>())).RemoveAbortInput((EInputKey)(ExprUtility.Add((-603827156), (603827175))));
					cLIP_UniAttackEnd = clip;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num3 = num2;
						cLIP_UniAttackEnd2 = cLIP_UniAttackEnd;
						num = 5;
						continue;
					}
					goto IL_014c;
				case 1:
					cLIP_UniAttackEnd2.bSetInputAbortChangeAtkInput = (byte)num3 != 0;
					return;
				case 3:
					if (clip.bSetInputAbortChangeAtkInput)
					{
						num = 6;
						continue;
					}
					return;
				case 2:
					if (((Entity)(unit)).IsDisposed)
					{
						return;
					}
					num = 3;
					continue;
				case 0:
					{
						unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
						if (unit == null)
						{
							return;
						}
						num = 2;
						continue;
					}
					IL_014c:
					num3 = num2;
					cLIP_UniAttackEnd2 = cLIP_UniAttackEnd;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((-416999850), (-388781989))));
			goto IL_00cc;
		}
	}
}
