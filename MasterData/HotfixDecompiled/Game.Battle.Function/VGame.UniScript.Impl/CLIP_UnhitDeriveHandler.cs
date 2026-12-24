namespace VGame.UniScript.Impl
{
	public class CLIP_UnhitDeriveHandler : EventClipHandler<CLIP_UnhitDerive>
	{
		public override void OnEnter(CLIP_UnhitDerive clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_016e;
			IL_016e:
			num = 3;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			CLIP_UnhitDerive cLIP_UnhitDerive = default;
			CLIP_UnhitDerive cLIP_UnhitDerive6 = default;
			int num7 = default;
			Unit unit = default;
			int num5 = default;
			CLIP_UnhitDerive cLIP_UnhitDerive4 = default;
			while (true)
			{
				CLIP_UnhitDerive cLIP_UnhitDerive2;
				int num3;
				CLIP_UnhitDerive cLIP_UnhitDerive5;
				int num6;
				CLIP_UnhitDerive cLIP_UnhitDerive3;
				int num4;
				switch (num)
				{
				case 6:
					cLIP_UnhitDerive2 = clip;
					num3 = 0;
					if (TraceRt.On)
					{
						num2 = num3;
						cLIP_UnhitDerive = cLIP_UnhitDerive2;
						num = 5;
						continue;
					}
					goto IL_01f9;
				case 7:
					cLIP_UnhitDerive5 = cLIP_UnhitDerive6;
					num6 = TraceRt.WI((num7), (275610458));
					goto IL_01bf;
				case 2:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit != null)
					{
						num = 1;
						continue;
					}
					return;
				case 3:
					((AActionClipHandler<CLIP_UnhitDerive>)(this)).OnEnter((CLIP_UnhitDerive)(clip));
					cLIP_UnhitDerive5 = clip;
					num6 = 0;
					if (TraceRt.On)
					{
						num7 = num6;
						cLIP_UnhitDerive6 = cLIP_UnhitDerive5;
						num = 7;
						continue;
					}
					goto IL_01bf;
				case 5:
					cLIP_UnhitDerive2 = cLIP_UnhitDerive;
					num3 = TraceRt.WI((num2), (402397580));
					goto IL_01f9;
				case 10:
					cLIP_UnhitDerive6.Triggered = (byte)num7 != 0;
					cLIP_UnhitDerive3 = clip;
					num4 = 0;
					if (TraceRt.On)
					{
						num5 = num4;
						cLIP_UnhitDerive4 = cLIP_UnhitDerive3;
						num = 8;
						continue;
					}
					goto IL_01db;
				case 9:
					cLIP_UnhitDerive4.bNeedCancel_t = (byte)num5 != 0;
					if (((Timeline)((ActionClip)(clip)).root).Fail)
					{
						return;
					}
					num = 2;
					continue;
				case 8:
					cLIP_UnhitDerive3 = cLIP_UnhitDerive4;
					num4 = TraceRt.WI((num5), (ExprUtility.Multiply((1159772675), (-1355653037))));
					goto IL_01db;
				case 1:
					if (!((Entity)(unit)).IsDisposed)
					{
						num = 6;
						continue;
					}
					return;
				case 4:
					{
						cLIP_UnhitDerive.bNeedCancel_t = (byte)num2 != 0;
						return;
					}
					IL_01f9:
					num2 = num3;
					cLIP_UnhitDerive = cLIP_UnhitDerive2;
					num = 4;
					continue;
					IL_01bf:
					num7 = num6;
					cLIP_UnhitDerive6 = cLIP_UnhitDerive5;
					num = 10;
					continue;
					IL_01db:
					num5 = num4;
					cLIP_UnhitDerive4 = cLIP_UnhitDerive3;
					num = 9;
					continue;
				}
				break;
			}
			TraceRt.E0((410464528));
			goto IL_016e;
		}

		public unsafe void GetRandomExitPort(CLIP_UnhitDerive clip, FP time)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000c;
			}
			goto IL_01b2;
			IL_01b2:
			num = 19;
			goto IL_000c;
			IL_000c:
			CLIP_UnhitDerive cLIP_UnhitDerive = default;
			int num4 = default;
			int num2 = default;
			int num7 = default;
			CancelInputGroup cancelInputGroup = default;
			int num3 = default;
			CancelInput cancelInput = default;
			FP fP3 = default;
			CancelInputGroup cancelInputGroup2 = default;
			CLIP_UnhitDerive cLIP_UnhitDerive4 = default;
			FP fP2 = default;
			FP fP4 = default;
			int num6 = default;
			while (true)
			{
				CLIP_UnhitDerive cLIP_UnhitDerive2;
				int num5;
				CLIP_UnhitDerive cLIP_UnhitDerive3;
				FP fP;
				switch (num)
				{
				case 18:
					cLIP_UnhitDerive2 = cLIP_UnhitDerive;
					num5 = TraceRt.WI((num4), (170389041));
					goto IL_050f;
				case 1:
					if (num2 >= clip.cancelInputGroups.Count)
					{
						return;
					}
					num = 2;
					continue;
				case 13:
					num7 = 0;
					goto IL_00f9;
				case 7:
					if (num7 >= cancelInputGroup.keyList.Count)
					{
						goto IL_00ed;
					}
					num = 5;
					continue;
				case 12:
					num3 += 1;
					goto IL_01e8;
				case 5:
					cancelInput = cancelInputGroup.keyList[num7];
					fP3 = (fP3) - (cancelInput.randWeight);
					num = ((!(fP3) < ((ExprUtility.Multiply((-1691519837), (0))))) ? 4 : 17);
					continue;
				case 4:
					num7 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00f9;
				case 16:
					cancelInputGroup2 = clip.cancelInputGroups[num3];
					if ((cancelInputGroup2.time) >= (time))
					{
						num = 15;
						continue;
					}
					goto IL_0404;
				case 2:
					cancelInputGroup = clip.cancelInputGroups[num2];
					if ((cancelInputGroup.time) >= (time))
					{
						num = 13;
						continue;
					}
					goto IL_00ed;
				case 21:
					cLIP_UnhitDerive3 = cLIP_UnhitDerive4;
					fP = __TraceHelpers.W_FP((fP2), (514246786));
					goto IL_04ef;
				case 20:
				{
					TSRandom tSRandom = ((EngineRuntime)(((BattleScriptComponent)(((Entity)(((Entity)(((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit)).Domain)).GetComponent<BattleScriptComponent>())).Engine)).random;
					FP zero = FP.Zero;
					FP fP6 = fP4;
					TraceRt.Rand((15424323));
					fP3 = (((TSRandom)(tSRandom)).Range((zero), (fP6)));
					num2 = 0;
					goto IL_00b4;
				}
				case 10:
					cLIP_UnhitDerive.targetKey = (EInputKey)num4;
					goto IL_00ed;
				case 14:
					cLIP_UnhitDerive4.targetTime = fP2;
					cLIP_UnhitDerive2 = clip;
					num5 = (int)cancelInput.key;
					if (TraceRt.On)
					{
						num4 = num5;
						cLIP_UnhitDerive = cLIP_UnhitDerive2;
						num = 18;
						continue;
					}
					goto IL_050f;
				case 19:
				{
					fP4 = (0);
					FP fP5 = (time) / (EngineTime.fixedDeltaTime_Orignal);
					time = ((TSMath.FloorToInt(((((FP*)((nint)(&fP5)))->AsInt()))))) * (EngineTime.fixedDeltaTime_Orignal);
					num3 = 0;
					goto IL_01e8;
				}
				case 3:
					fP4 = (fP4) + (cancelInputGroup2.keyList[num6].randWeight);
					num6 = ExprUtility.Add((num6), (1));
					goto IL_00e1;
				case 8:
					if (num6 < cancelInputGroup2.keyList.Count)
					{
						num = 3;
						continue;
					}
					goto IL_0404;
				case 11:
					if (!(fP3) < ((ExprUtility.Multiply((-1691519837), (0)))))
					{
						num = 0;
						continue;
					}
					return;
				case 15:
					num6 = 0;
					goto IL_00e1;
				case 17:
					cLIP_UnhitDerive3 = clip;
					fP = cancelInputGroup.time;
					if (TraceRt.On)
					{
						fP2 = fP;
						cLIP_UnhitDerive4 = cLIP_UnhitDerive3;
						num = 21;
						continue;
					}
					goto IL_04ef;
				case 9:
					num = ((num3 < clip.cancelInputGroups.Count) ? 16 : 20);
					continue;
				case 0:
					{
						num2 = ExprUtility.Add((num2), (1));
						goto IL_00b4;
					}
					IL_050f:
					num4 = num5;
					cLIP_UnhitDerive = cLIP_UnhitDerive2;
					num = 10;
					continue;
					IL_01e8:
					num = 9;
					continue;
					IL_00ed:
					num = 11;
					continue;
					IL_00e1:
					num = 8;
					continue;
					IL_00b4:
					num = 1;
					continue;
					IL_04ef:
					fP2 = fP;
					cLIP_UnhitDerive4 = cLIP_UnhitDerive3;
					num = 14;
					continue;
					IL_00f9:
					num = 7;
					continue;
					IL_0404:
					num = 12;
					continue;
				}
				break;
			}
			int num8 = ExprUtility.Xor((1854510371), (2134263459));
			long serializedValue = time._serializedValue;
			TraceRt.E1((num8), ((int)(serializedValue ^ ExprUtility.ShiftRight((serializedValue), (32)))));
			goto IL_01b2;
		}

		public override void OnUpdate(CLIP_UnhitDerive clip, FP time)
		{
			int num;
			if (TraceRt.On)
			{
				num = 17;
				goto IL_000c;
			}
			goto IL_02ee;
			IL_02ee:
			num = 15;
			goto IL_000c;
			IL_000c:
			CLIP_UnhitDerive cLIP_UnhitDerive6 = default;
			int num4 = default;
			CLIP_UnhitDerive cLIP_UnhitDerive9 = default;
			int num6 = default;
			CLIP_UnhitDerive cLIP_UnhitDerive2 = default;
			Action<EventClip> action = default;
			CLIP_UnhitDerive cLIP_UnhitDerive3 = default;
			ColliderComponent colliderComponent = default;
			cfg.action.EActionType eActionType = default;
			Unit unit = default;
			CLIP_UnhitDerive cLIP_UnhitDerive5 = default;
			int num3 = default;
			while (true)
			{
				CLIP_UnhitDerive cLIP_UnhitDerive10;
				int num7;
				CLIP_UnhitDerive cLIP_UnhitDerive8;
				int num5;
				CLIP_UnhitDerive cLIP_UnhitDerive;
				CLIP_UnhitDerive cLIP_UnhitDerive7;
				CLIP_UnhitDerive cLIP_UnhitDerive4;
				int num2;
				switch (num)
				{
				case 23:
					if ((time) >= (clip.targetTime))
					{
						num = 14;
						continue;
					}
					return;
				case 27:
					cLIP_UnhitDerive6.bNeedCancel_t = (byte)num4 != 0;
					if (clip.bNeedCancel_t)
					{
						num = 16;
						continue;
					}
					goto IL_03cc;
				case 5:
					cLIP_UnhitDerive10 = cLIP_UnhitDerive9;
					num7 = num6;
					if (TraceRt.On)
					{
						num4 = num7;
						cLIP_UnhitDerive6 = cLIP_UnhitDerive10;
						num = 8;
						continue;
					}
					goto IL_04ae;
				case 15:
					((AActionClipHandler<CLIP_UnhitDerive>)(this)).OnUpdate((CLIP_UnhitDerive)(clip), (time));
					if (!clip.Triggered)
					{
						num = 6;
						continue;
					}
					return;
				case 12:
					cLIP_UnhitDerive8 = cLIP_UnhitDerive2;
					num5 = 0;
					goto IL_048e;
				case 26:
					action(clip);
					return;
				case 22:
					cLIP_UnhitDerive8 = cLIP_UnhitDerive3;
					num5 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_048e;
				case 24:
					cLIP_UnhitDerive = cLIP_UnhitDerive3;
					if (((ColliderComponent)(colliderComponent)).GetLastCollideHitResult((EColliderCheckType)(1)))
					{
						cLIP_UnhitDerive2 = cLIP_UnhitDerive;
						num = 0;
						continue;
					}
					goto IL_0472;
				case 8:
					cLIP_UnhitDerive10 = cLIP_UnhitDerive6;
					num7 = TraceRt.WI((num4), (0x59860E91 ^ 1483116687));
					goto IL_04ae;
				case 18:
					cLIP_UnhitDerive7 = cLIP_UnhitDerive3;
					if (eActionType == (cfg.action.EActionType)9)
					{
						cLIP_UnhitDerive3 = cLIP_UnhitDerive7;
						num = 10;
						continue;
					}
					goto IL_0448;
				case 9:
					cLIP_UnhitDerive8 = cLIP_UnhitDerive2;
					num5 = (clip.bBlock ? 1 : 0);
					goto IL_048e;
				case 13:
					return;
				case 4:
				{
					Action<EventClip> onTriggerEvent = clip.OnTriggerEvent;
					if (onTriggerEvent == null)
					{
						action = onTriggerEvent;
						num = 13;
					}
					else
					{
						action = onTriggerEvent;
						num = 26;
					}
					continue;
				}
				case 16:
					((CLIP_UnhitDeriveHandler)(this)).GetRandomExitPort((CLIP_UnhitDerive)(clip), (time));
					goto IL_03cc;
				case 19:
					Log.LogBattleInfo((BattleLogTag)(23), (string)("未命中派生输入为空！ Unhit Derive Target Key == None"));
					goto IL_0228;
				case 1:
					cLIP_UnhitDerive7 = cLIP_UnhitDerive3;
					if (!clip.bParry)
					{
						goto IL_041e;
					}
					goto IL_0480;
				case 21:
					cLIP_UnhitDerive7 = cLIP_UnhitDerive3;
					if (((ColliderComponent)(colliderComponent)).GetLastCollideHitResult((EColliderCheckType)(2)))
					{
						cLIP_UnhitDerive3 = cLIP_UnhitDerive7;
						num = 18;
						continue;
					}
					goto IL_0448;
				case 10:
					cLIP_UnhitDerive7 = cLIP_UnhitDerive3;
					if (!clip.bDodge)
					{
						goto IL_0448;
					}
					goto IL_0480;
				case 3:
				{
					FSMComponent fSMComponent = ((Entity)(((Entity)(unit)).GetRelativeEntity((((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).GetComponent<FSMComponent>();
					colliderComponent = ((Entity)(unit)).GetComponent<ColliderComponent>();
					eActionType = ((FSMComponent)(fSMComponent)).CurrentLeafStateTag();
					cLIP_UnhitDerive7 = clip;
					if (((ColliderComponent)(colliderComponent)).GetLastCollideHitResult((EColliderCheckType)(1)))
					{
						cLIP_UnhitDerive3 = cLIP_UnhitDerive7;
						num = 20;
						continue;
					}
					goto IL_041e;
				}
				case 6:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (!clip.bNeedCancel_t)
					{
						num = 3;
						continue;
					}
					goto IL_03cc;
				case 11:
					((FSMComponent)(((Entity)(unit)).GetComponent<FSMComponent>())).TryManualCondition((EInputKey)((int)clip.targetKey));
					goto IL_0228;
				case 2:
					cLIP_UnhitDerive5.Triggered = (byte)num3 != 0;
					num = ((clip.targetKey == EInputKey.None) ? 19 : 11);
					continue;
				case 25:
					cLIP_UnhitDerive4 = cLIP_UnhitDerive5;
					num2 = TraceRt.WI((num3), (499335196));
					goto IL_04ce;
				case 7:
					if (clip.bNeedCancel_t)
					{
						num = 23;
						continue;
					}
					return;
				case 20:
					cLIP_UnhitDerive7 = cLIP_UnhitDerive3;
					if (eActionType == (cfg.action.EActionType)ExprUtility.Add((-201418147), (201418157)))
					{
						cLIP_UnhitDerive3 = cLIP_UnhitDerive7;
						num = 1;
						continue;
					}
					goto IL_041e;
				case 14:
					cLIP_UnhitDerive4 = clip;
					num2 = 1;
					if (TraceRt.On)
					{
						num3 = num2;
						cLIP_UnhitDerive5 = cLIP_UnhitDerive4;
						num = 25;
						continue;
					}
					goto IL_04ce;
				case 0:
					{
						cLIP_UnhitDerive = cLIP_UnhitDerive2;
						if (eActionType == (cfg.action.EActionType)(21))
						{
							cLIP_UnhitDerive2 = cLIP_UnhitDerive;
							num = 9;
							continue;
						}
						goto IL_0472;
					}
					IL_0472:
					cLIP_UnhitDerive2 = cLIP_UnhitDerive;
					num = 12;
					continue;
					IL_04ce:
					num3 = num2;
					cLIP_UnhitDerive5 = cLIP_UnhitDerive4;
					num = 2;
					continue;
					IL_048e:
					num6 = num5;
					cLIP_UnhitDerive9 = cLIP_UnhitDerive8;
					num = 5;
					continue;
					IL_041e:
					cLIP_UnhitDerive3 = cLIP_UnhitDerive7;
					num = 21;
					continue;
					IL_0480:
					cLIP_UnhitDerive3 = cLIP_UnhitDerive7;
					num = 22;
					continue;
					IL_0228:
					num = 4;
					continue;
					IL_03cc:
					num = 7;
					continue;
					IL_04ae:
					num4 = num7;
					cLIP_UnhitDerive6 = cLIP_UnhitDerive10;
					num = 27;
					continue;
					IL_0448:
					cLIP_UnhitDerive3 = cLIP_UnhitDerive7;
					num = 24;
					continue;
				}
				break;
			}
			int num8 = 110147610;
			long serializedValue = time._serializedValue;
			TraceRt.E1((num8), ((int)ExprUtility.Xor((serializedValue), (serializedValue >> 32))));
			goto IL_02ee;
		}

		public override void OnExit(CLIP_UnhitDerive clip)
		{
			((AActionClipHandler<CLIP_UnhitDerive>)(this)).OnExit((CLIP_UnhitDerive)(clip));
		}

		public override void OnRootDestroyed(CLIP_UnhitDerive clip)
		{
			((AActionClipHandler<CLIP_UnhitDerive>)(this)).OnRootDestroyed((CLIP_UnhitDerive)(clip));
		}
	}
}
