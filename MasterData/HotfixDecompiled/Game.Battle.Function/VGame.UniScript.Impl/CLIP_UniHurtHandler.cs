namespace VGame.UniScript.Impl
{
	public class CLIP_UniHurtHandler : AActionClipHandler<CLIP_UniHurt>
	{
		public override void OnEnter(CLIP_UniHurt clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 9;
				goto IL_000b;
			}
			goto IL_038d;
			IL_038d:
			num = 7;
			goto IL_000b;
			IL_000b:
			int num7 = default;
			CLIP_UniHurt cLIP_UniHurt6 = default;
			CLIP_UniHurt cLIP_UniHurt13 = default;
			int num14 = default;
			CLIP_UniHurt cLIP_UniHurt2 = default;
			int num3 = default;
			CLIP_UniHurt cLIP_UniHurt12 = default;
			int num13 = default;
			Unit unit = default;
			CLIP_UniHurt cLIP_UniHurt3 = default;
			int num4 = default;
			CLIP_UniHurt cLIP_UniHurt14 = default;
			int num15 = default;
			CLIP_UniHurt cLIP_UniHurt5 = default;
			int num6 = default;
			CLIP_UniHurt cLIP_UniHurt16 = default;
			int num17 = default;
			int num9 = default;
			CLIP_UniHurt cLIP_UniHurt8 = default;
			while (true)
			{
				CLIP_UniHurt cLIP_UniHurt7;
				int num8;
				CLIP_UniHurt cLIP_UniHurt17;
				int num18;
				CLIP_UniHurt cLIP_UniHurt;
				int num2;
				CLIP_UniHurt cLIP_UniHurt9;
				int num10;
				CLIP_UniHurt cLIP_UniHurt18;
				int num19;
				CLIP_UniHurt cLIP_UniHurt4;
				int num5;
				CLIP_UniHurt cLIP_UniHurt11;
				int num12;
				CLIP_UniHurt cLIP_UniHurt15;
				int num16;
				CLIP_UniHurt cLIP_UniHurt10;
				int num11;
				switch (num)
				{
				case 7:
					cLIP_UniHurt7 = clip;
					num8 = 1;
					if (TraceRt.On)
					{
						num7 = num8;
						cLIP_UniHurt6 = cLIP_UniHurt7;
						num = 15;
						continue;
					}
					goto IL_0423;
				case 14:
					cLIP_UniHurt17 = cLIP_UniHurt13;
					num18 = TraceRt.WI((num14), (265101557));
					goto IL_0499;
				case 3:
					cLIP_UniHurt = cLIP_UniHurt2;
					num2 = TraceRt.WI((num3), (480735981));
					goto IL_043f;
				case 23:
					cLIP_UniHurt12.bpTag = (byte)num13 != 0;
					BattleUtil.BattleEvent((Unit)(unit), (EStateTag)((int)clip.stateTag), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((CLIP_UniHurtHandler)(this)).EnterSetHurtState((CLIP_UniHurt)(clip));
					return;
				case 19:
					cLIP_UniHurt9 = cLIP_UniHurt3;
					num10 = TraceRt.WI((num4), (439367946));
					goto IL_04d5;
				case 21:
					if (!((Entity)(unit)).IsDisposed)
					{
						num = 12;
						continue;
					}
					return;
				case 4:
					BattleUtil.RotationCorrection((Unit)(unit), (AT_RotationCorrection.ERotateTarget)(0), (ExprUtility.Multiply((1183583639), (-1468365972))), (0), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					goto IL_03a3;
				case 17:
					cLIP_UniHurt18 = cLIP_UniHurt14;
					num19 = TraceRt.WI((num15), (ExprUtility.Add((-780381426), (879412759))));
					goto IL_045d;
				case 8:
					cLIP_UniHurt5.bpDefenderRecovery = (byte)num6 != 0;
					((CLIP_UniHurtHandler)(this)).InitClipStartTime((CLIP_UniHurt)(clip));
					if (clip.hurtType != EHurtType.Stiff)
					{
						num = 4;
						continue;
					}
					goto IL_03a3;
				case 1:
					cLIP_UniHurt2.bFinish = (byte)num3 != 0;
					unit = ((Unit)(unit)).RootUnit;
					cLIP_UniHurt18 = clip;
					num19 = 0;
					if (TraceRt.On)
					{
						num15 = num19;
						cLIP_UniHurt14 = cLIP_UniHurt18;
						num = 17;
						continue;
					}
					goto IL_045d;
				case 5:
					cLIP_UniHurt4 = cLIP_UniHurt5;
					num5 = TraceRt.WI((num6), (254540823));
					goto IL_04f3;
				case 13:
					cLIP_UniHurt16.bSetInputAbortMove = (byte)num17 != 0;
					cLIP_UniHurt17 = clip;
					num18 = 0;
					if (TraceRt.On)
					{
						num14 = num18;
						cLIP_UniHurt13 = cLIP_UniHurt17;
						num = 14;
						continue;
					}
					goto IL_0499;
				case 18:
					cLIP_UniHurt11 = clip;
					num12 = 1;
					if (TraceRt.On)
					{
						num13 = num12;
						cLIP_UniHurt12 = cLIP_UniHurt11;
						num = 20;
						continue;
					}
					goto IL_0511;
				case 15:
					cLIP_UniHurt7 = cLIP_UniHurt6;
					num8 = TraceRt.WI((num7), (373282767));
					goto IL_0423;
				case 6:
					cLIP_UniHurt6.bEnter = (byte)num7 != 0;
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit != null)
					{
						num = 21;
						continue;
					}
					return;
				case 22:
					cLIP_UniHurt15 = cLIP_UniHurt16;
					num16 = TraceRt.WI((num17), (ExprUtility.Multiply((-1733057339), (1460588271))));
					goto IL_047b;
				case 2:
					cLIP_UniHurt14.bSetInputAbort = (byte)num15 != 0;
					cLIP_UniHurt15 = clip;
					num16 = 0;
					if (TraceRt.On)
					{
						num17 = num16;
						cLIP_UniHurt16 = cLIP_UniHurt15;
						num = 22;
						continue;
					}
					goto IL_047b;
				case 11:
					cLIP_UniHurt13.bSetInputAbortChangeAtkInput = (byte)num14 != 0;
					cLIP_UniHurt10 = clip;
					num11 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num9 = num11;
						cLIP_UniHurt8 = cLIP_UniHurt10;
						num = 10;
						continue;
					}
					goto IL_04b7;
				case 20:
					cLIP_UniHurt11 = cLIP_UniHurt12;
					num12 = TraceRt.WI((num13), (92153711));
					goto IL_0511;
				case 10:
					cLIP_UniHurt10 = cLIP_UniHurt8;
					num11 = TraceRt.WI((num9), (127930572));
					goto IL_04b7;
				case 16:
					cLIP_UniHurt8.bSetHurtPerformInput = (byte)num9 != 0;
					cLIP_UniHurt9 = clip;
					num10 = 0;
					if (TraceRt.On)
					{
						num4 = num10;
						cLIP_UniHurt3 = cLIP_UniHurt9;
						num = 19;
						continue;
					}
					goto IL_04d5;
				case 0:
					cLIP_UniHurt3.bpTag = (byte)num4 != 0;
					cLIP_UniHurt4 = clip;
					num5 = 0;
					if (TraceRt.On)
					{
						num6 = num5;
						cLIP_UniHurt5 = cLIP_UniHurt4;
						num = 5;
						continue;
					}
					goto IL_04f3;
				case 12:
					{
						cLIP_UniHurt = clip;
						num2 = 0;
						if (TraceRt.On)
						{
							num3 = num2;
							cLIP_UniHurt2 = cLIP_UniHurt;
							num = 3;
							continue;
						}
						goto IL_043f;
					}
					IL_0423:
					num7 = num8;
					cLIP_UniHurt6 = cLIP_UniHurt7;
					num = 6;
					continue;
					IL_04d5:
					num4 = num10;
					cLIP_UniHurt3 = cLIP_UniHurt9;
					num = 0;
					continue;
					IL_04b7:
					num9 = num11;
					cLIP_UniHurt8 = cLIP_UniHurt10;
					num = 16;
					continue;
					IL_047b:
					num17 = num16;
					cLIP_UniHurt16 = cLIP_UniHurt15;
					num = 13;
					continue;
					IL_043f:
					num3 = num2;
					cLIP_UniHurt2 = cLIP_UniHurt;
					num = 1;
					continue;
					IL_0511:
					num13 = num12;
					cLIP_UniHurt12 = cLIP_UniHurt11;
					num = 23;
					continue;
					IL_04f3:
					num6 = num5;
					cLIP_UniHurt5 = cLIP_UniHurt4;
					num = 8;
					continue;
					IL_0499:
					num14 = num18;
					cLIP_UniHurt13 = cLIP_UniHurt17;
					num = 11;
					continue;
					IL_045d:
					num15 = num19;
					cLIP_UniHurt14 = cLIP_UniHurt18;
					num = 2;
					continue;
					IL_03a3:
					num = 18;
					continue;
				}
				break;
			}
			TraceRt.E0((260599572));
			goto IL_038d;
		}

		public unsafe override void OnUpdate(CLIP_UniHurt clip, FP time)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0281;
			IL_0281:
			num = 3;
			goto IL_0008;
			IL_0008:
			Unit unit = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (((Entity)(unit)).IsDisposed)
					{
						return;
					}
					num = 5;
					continue;
				case 2:
					((CLIP_UniHurtHandler)(this)).EnterAtkBreak((CLIP_UniHurt)(clip));
					goto IL_013a;
				case 11:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit != null)
					{
						num = 6;
						continue;
					}
					return;
				case 8:
					if (((IDirector)(((ActionClip)(clip)).root)).currentFrame == clip.hurtAtkTime)
					{
						num = 2;
						continue;
					}
					goto IL_013a;
				case 5:
					if (((IDirector)(((ActionClip)(clip)).root)).currentFrame == clip.hurtPerformTime)
					{
						num = 4;
						continue;
					}
					goto IL_023d;
				case 4:
					((CLIP_UniHurtHandler)(this)).EnterHurtPerformBreak((CLIP_UniHurt)(clip));
					goto IL_023d;
				case 3:
					if (clip.bFinish)
					{
						return;
					}
					num = 11;
					continue;
				case 12:
					if (((IDirector)(((ActionClip)(clip)).root)).currentFrame == clip.hurtEffectTime)
					{
						num = 10;
						continue;
					}
					return;
				case 7:
					if (((IDirector)(((ActionClip)(clip)).root)).currentFrame == clip.moveBreakTime)
					{
						num = 9;
						continue;
					}
					goto IL_0124;
				case 1:
				{
					EventSystem eventSystem = Singleton<EventSystem>.Instance;
					Scene scene = ((Entity)(unit)).DomainScene();
					Evt_DefaultHurtEffect evt_DefaultHurtEffect = new Evt_DefaultHurtEffect
					{
						unit = unit,
						UnitId = ((Unit)(unit)).LogicId,
						material = TbEffect.DodgeMaterialEffect,
						effect = TbEffect.DodgeEffect
					};
					((EventSystem)(eventSystem)).PublishPresentation((Scene)(scene), in *(Evt_DefaultHurtEffect*)((UIntPtr)(&evt_DefaultHurtEffect)));
					return;
				}
				case 9:
					((CLIP_UniHurtHandler)(this)).EnterMoveBreak((CLIP_UniHurt)(clip));
					goto IL_0124;
				case 10:
					{
						if (clip.hurtType == (EHurtType)3)
						{
							num = 1;
							continue;
						}
						return;
					}
					IL_013a:
					num = 7;
					continue;
					IL_0124:
					num = 12;
					continue;
					IL_023d:
					num = 8;
					continue;
				}
				break;
			}
			int num2 = 54377814;
			long serializedValue = time._serializedValue;
			TraceRt.E1((num2), ((int)(serializedValue ^ (serializedValue >> 32))));
			goto IL_0281;
		}

		public override void OnExit(CLIP_UniHurt clip)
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
				((CLIP_UniHurtHandler)(this)).Clear((CLIP_UniHurt)(clip));
				return;
			}
			TraceRt.E0((45735838));
			goto IL_0020;
		}

		public override void OnRootDestroyed(CLIP_UniHurt clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0040;
			IL_0040:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((CLIP_UniHurtHandler)(this)).Clear((CLIP_UniHurt)(clip));
				return;
			}
			TraceRt.E0((216210527));
			goto IL_0040;
		}

		public void Clear(CLIP_UniHurt clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 11;
				goto IL_000b;
			}
			goto IL_01af;
			IL_01af:
			num = 12;
			goto IL_000b;
			IL_000b:
			CLIP_UniHurt cLIP_UniHurt6 = default;
			int num7 = default;
			Unit unit = default;
			CLIP_UniHurt cLIP_UniHurt8 = default;
			int num9 = default;
			CLIP_UniHurt cLIP_UniHurt2 = default;
			int num3 = default;
			CLIP_UniHurt cLIP_UniHurt = default;
			int num2 = default;
			while (true)
			{
				CLIP_UniHurt cLIP_UniHurt7;
				int num8;
				CLIP_UniHurt cLIP_UniHurt5;
				int num6;
				CLIP_UniHurt cLIP_UniHurt3;
				int num4;
				CLIP_UniHurt cLIP_UniHurt4;
				int num5;
				switch (num)
				{
				case 10:
					cLIP_UniHurt6.bpDefenderRecovery = (byte)num7 != 0;
					((Unit)(unit)).SetDefRecovery((((byte)(0))) != 0);
					goto IL_01e1;
				case 3:
					cLIP_UniHurt7 = cLIP_UniHurt8;
					num8 = TraceRt.WI((num9), (159464181));
					goto IL_02cb;
				case 8:
					cLIP_UniHurt5 = cLIP_UniHurt6;
					num6 = TraceRt.WI((num7), (182906676));
					goto IL_0305;
				case 4:
					cLIP_UniHurt2.bpTag = (byte)num3 != 0;
					BattleUtil.BattleEvent((Unit)(unit), (EStateTag)((int)clip.stateTag), (((byte)(0))) != 0);
					goto IL_01ed;
				case 16:
					cLIP_UniHurt3 = clip;
					num4 = 0;
					if (TraceRt.On)
					{
						num3 = num4;
						cLIP_UniHurt2 = cLIP_UniHurt3;
						num = 1;
						continue;
					}
					goto IL_02e7;
				case 15:
					cLIP_UniHurt4 = cLIP_UniHurt;
					num5 = TraceRt.WI((num2), (483457184));
					goto IL_0323;
				case 12:
					if (!clip.bEnter)
					{
						return;
					}
					num = 2;
					continue;
				case 7:
					cLIP_UniHurt8.bEnter = (byte)num9 != 0;
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit != null)
					{
						num = 14;
						continue;
					}
					return;
				case 2:
					cLIP_UniHurt7 = clip;
					num8 = 0;
					if (TraceRt.On)
					{
						num9 = num8;
						cLIP_UniHurt8 = cLIP_UniHurt7;
						num = 3;
						continue;
					}
					goto IL_02cb;
				case 1:
					cLIP_UniHurt3 = cLIP_UniHurt2;
					num4 = TraceRt.WI((num3), (ExprUtility.Xor((504991713), (485513199))));
					goto IL_02e7;
				case 13:
					cLIP_UniHurt5 = clip;
					num6 = 0;
					if (TraceRt.On)
					{
						num7 = num6;
						cLIP_UniHurt6 = cLIP_UniHurt5;
						num = 8;
						continue;
					}
					goto IL_0305;
				case 0:
					((CLIP_UniHurtHandler)(this)).ExitSetHurtState((CLIP_UniHurt)(clip));
					((CLIP_UniHurtHandler)(this)).ExitHurtPerformBreak((CLIP_UniHurt)(clip));
					((CLIP_UniHurtHandler)(this)).ExitAtkBreak((CLIP_UniHurt)(clip));
					((CLIP_UniHurtHandler)(this)).ExitMoveBreak((CLIP_UniHurt)(clip));
					((CLIP_UniHurtHandler)(this)).ExitChangeAtkInput((CLIP_UniHurt)(clip));
					cLIP_UniHurt4 = clip;
					num5 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (TraceRt.On)
					{
						num2 = num5;
						cLIP_UniHurt = cLIP_UniHurt4;
						num = 15;
						continue;
					}
					goto IL_0323;
				case 6:
					if (clip.bpDefenderRecovery)
					{
						num = 13;
						continue;
					}
					goto IL_01e1;
				case 14:
					if (!((Entity)(unit)).IsDisposed)
					{
						num = 9;
						continue;
					}
					return;
				case 9:
					if (clip.bpTag)
					{
						num = 16;
						continue;
					}
					goto IL_01ed;
				case 5:
					{
						cLIP_UniHurt.bFinish = (byte)num2 != 0;
						return;
					}
					IL_02e7:
					num3 = num4;
					cLIP_UniHurt2 = cLIP_UniHurt3;
					num = 4;
					continue;
					IL_01ed:
					num = 6;
					continue;
					IL_0305:
					num7 = num6;
					cLIP_UniHurt6 = cLIP_UniHurt5;
					num = 10;
					continue;
					IL_02cb:
					num9 = num8;
					cLIP_UniHurt8 = cLIP_UniHurt7;
					num = 7;
					continue;
					IL_0323:
					num2 = num5;
					cLIP_UniHurt = cLIP_UniHurt4;
					num = 5;
					continue;
					IL_01e1:
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((271343864));
			goto IL_01af;
		}

		private void InitClipStartTime(CLIP_UniHurt clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000c;
			}
			goto IL_0161;
			IL_0161:
			num = 4;
			goto IL_000c;
			IL_000c:
			CLIP_UniHurt cLIP_UniHurt9 = default;
			int num11 = default;
			int num5 = default;
			CLIP_UniHurt cLIP_UniHurt6 = default;
			int num8 = default;
			int num3 = default;
			CLIP_UniHurt cLIP_UniHurt2 = default;
			CLIP_UniHurt cLIP_UniHurt4 = default;
			int num6 = default;
			CLIP_UniHurt cLIP_UniHurt = default;
			int num2 = default;
			while (true)
			{
				CLIP_UniHurt cLIP_UniHurt7;
				int num9;
				CLIP_UniHurt cLIP_UniHurt5;
				int num7;
				CLIP_UniHurt cLIP_UniHurt8;
				int num10;
				CLIP_UniHurt cLIP_UniHurt3;
				int num4;
				switch (num)
				{
				case 4:
					cLIP_UniHurt9 = clip;
					num11 = ((ActionClip)(clip)).startFrameIndex;
					switch (clip.hurtType)
					{
					case EHurtType.Parry:
					case EHurtType.CrushHurt:
						num = 3;
						continue;
					case EHurtType.Stiff:
					case EHurtType.Dodge:
					case EHurtType.BreakDefence:
						num = 6;
						continue;
					}
					num5 = -1;
					goto IL_0180;
				case 0:
					cLIP_UniHurt6.hurtPerformTime = num8;
					cLIP_UniHurt7 = clip;
					num9 = ((ActionClip)(clip)).startFrameIndex + clip.hurtAtkDelayFrames;
					if (TraceRt.On)
					{
						num3 = num9;
						cLIP_UniHurt2 = cLIP_UniHurt7;
						num = 12;
						continue;
					}
					goto IL_0255;
				case 11:
					cLIP_UniHurt5 = cLIP_UniHurt6;
					num7 = TraceRt.WI((num8), (1884427626 ^ 0x71526B4B));
					goto IL_0235;
				case 8:
					cLIP_UniHurt8 = cLIP_UniHurt4;
					num10 = TraceRt.WI((num6), (101022038));
					goto IL_0215;
				case 3:
					num5 = 4;
					goto IL_0180;
				case 12:
					cLIP_UniHurt7 = cLIP_UniHurt2;
					num9 = TraceRt.WI((num3), (39023207));
					goto IL_0255;
				case 10:
					cLIP_UniHurt8 = cLIP_UniHurt9;
					num10 = num11 + num5;
					if (TraceRt.On)
					{
						num6 = num10;
						cLIP_UniHurt4 = cLIP_UniHurt8;
						num = 8;
						continue;
					}
					goto IL_0215;
				case 2:
					cLIP_UniHurt3 = cLIP_UniHurt;
					num4 = TraceRt.WI((num2), (184352837));
					goto IL_0275;
				case 1:
					cLIP_UniHurt4.hurtEffectTime = num6;
					cLIP_UniHurt5 = clip;
					num7 = ((ActionClip)(clip)).startFrameIndex + clip.hurtPerfomBreakDelayFrames;
					if (TraceRt.On)
					{
						num8 = num7;
						cLIP_UniHurt6 = cLIP_UniHurt5;
						num = 11;
						continue;
					}
					goto IL_0235;
				case 6:
					num5 = 0;
					goto IL_0180;
				case 9:
					cLIP_UniHurt2.hurtAtkTime = num3;
					cLIP_UniHurt3 = clip;
					num4 = ExprUtility.Add((((ActionClip)(clip)).startFrameIndex), (clip.hurtMoveDelayFrames));
					if (TraceRt.On)
					{
						num2 = num4;
						cLIP_UniHurt = cLIP_UniHurt3;
						num = 2;
						continue;
					}
					goto IL_0275;
				case 7:
					{
						cLIP_UniHurt.moveBreakTime = num2;
						return;
					}
					IL_0180:
					num = 10;
					continue;
					IL_0255:
					num3 = num9;
					cLIP_UniHurt2 = cLIP_UniHurt7;
					num = 9;
					continue;
					IL_0275:
					num2 = num4;
					cLIP_UniHurt = cLIP_UniHurt3;
					num = 7;
					continue;
					IL_0215:
					num6 = num10;
					cLIP_UniHurt4 = cLIP_UniHurt8;
					num = 1;
					continue;
					IL_0235:
					num8 = num7;
					cLIP_UniHurt6 = cLIP_UniHurt5;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((252158220));
			goto IL_0161;
		}

		public void EnterSetHurtState(CLIP_UniHurt clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0008;
			}
			goto IL_00be;
			IL_00be:
			num = 2;
			goto IL_0008;
			IL_0008:
			SkillComponent skillComponent = default;
			Unit unit = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (clip.hurtType == (EHurtType)3)
					{
						num = 0;
						continue;
					}
					return;
				case 1:
					skillComponent = ((Entity)(unit)).GetComponent<SkillComponent>();
					if (skillComponent != null)
					{
						num = 4;
						continue;
					}
					return;
				case 2:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit != null)
					{
						num = 3;
						continue;
					}
					return;
				case 3:
					if (!((Entity)(unit)).IsDisposed)
					{
						num = 1;
						continue;
					}
					return;
				case 0:
					((SkillComponent)(skillComponent)).bInDodge = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
					return;
				}
				break;
			}
			TraceRt.E0((419871835));
			goto IL_00be;
		}

		public void ExitSetHurtState(CLIP_UniHurt clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0069;
			IL_0069:
			num = 2;
			goto IL_0008;
			IL_0008:
			SkillComponent skillComponent = default;
			Unit unit = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					skillComponent = ((Entity)(unit)).GetComponent<SkillComponent>();
					if (skillComponent != null)
					{
						num = 3;
						continue;
					}
					return;
				case 2:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit == null)
					{
						return;
					}
					num = 4;
					continue;
				case 4:
					if (((Entity)(unit)).IsDisposed)
					{
						return;
					}
					num = 0;
					continue;
				case 3:
					((SkillComponent)(skillComponent)).bInDodge = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					return;
				}
				break;
			}
			TraceRt.E0((93945371));
			goto IL_0069;
		}

		public void EnterAtkBreak(CLIP_UniHurt clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 10;
				goto IL_0009;
			}
			goto IL_0278;
			IL_0278:
			num = 8;
			goto IL_0009;
			IL_0009:
			int num2 = default;
			CVKeyTemplate cVKeyTemplate = default;
			CLIP_UniHurt cLIP_UniHurt2 = default;
			int num4 = default;
			Unit unit = default;
			List<EInputKey> list = default;
			int num7 = default;
			CLIP_UniHurt cLIP_UniHurt4 = default;
			int num11 = default;
			SkillComponent skillComponent = default;
			List<EInputKey> list3 = default;
			int num5 = default;
			List<EInputKey> list6 = default;
			int num9 = default;
			while (true)
			{
				List<EInputKey> list2;
				List<EInputKey> list4;
				int num6;
				CLIP_UniHurt cLIP_UniHurt3;
				int num10;
				CLIP_UniHurt cLIP_UniHurt;
				int num3;
				List<EInputKey> list5;
				int num8;
				switch (num)
				{
				case 14:
					num = ((num2 >= ((CVKeyTemplate)(cVKeyTemplate)).VkeyElements.Length) ? 11 : 4);
					continue;
				case 11:
					cVKeyTemplate = ((TbVKeyTemplate)(((Tables)(CfgManager.tables)).TbVKeyTemplate)).GetOrDefault((2));
					if (cVKeyTemplate == null)
					{
						return;
					}
					num = 0;
					continue;
				case 2:
					cLIP_UniHurt2.bpDefenderRecovery = (byte)num4 != 0;
					((Unit)(unit)).SetDefRecovery((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					cVKeyTemplate = ((TbVKeyTemplate)(((Tables)(CfgManager.tables)).TbVKeyTemplate)).GetOrDefault((1));
					if (cVKeyTemplate == null)
					{
						return;
					}
					num = 17;
					continue;
				case 17:
					list2 = clip.atkInputKeyInfos;
					if (TraceRt.On)
					{
						list = list2;
						num = 19;
						continue;
					}
					goto IL_040c;
				case 18:
					num = ((num7 < ((CVKeyTemplate)(cVKeyTemplate)).VkeyElements.Length) ? 1 : 20);
					continue;
				case 0:
					num7 = 0;
					goto IL_03d2;
				case 13:
					cLIP_UniHurt4.bSetInputAbort = (byte)num11 != 0;
					skillComponent = ((Entity)(unit)).GetComponent<SkillComponent>();
					if (skillComponent != null)
					{
						num = 7;
						continue;
					}
					goto IL_053e;
				case 21:
					list4 = list3;
					num6 = num5;
					TraceRt.WS((87524));
					goto IL_042a;
				case 20:
					cLIP_UniHurt3 = clip;
					num10 = 1;
					if (TraceRt.On)
					{
						num11 = num10;
						cLIP_UniHurt4 = cLIP_UniHurt3;
						num = 12;
						continue;
					}
					goto IL_046a;
				case 6:
					list6.Add((EInputKey)num9);
					num7 += 1;
					goto IL_03d2;
				case 12:
					cLIP_UniHurt3 = cLIP_UniHurt4;
					num10 = TraceRt.WI((num11), (ExprUtility.Xor((-1320675008), (-1569799609))));
					goto IL_046a;
				case 23:
					if (!clip.bSetInputAbort)
					{
						num = 5;
						continue;
					}
					return;
				case 8:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit == null)
					{
						return;
					}
					num = 15;
					continue;
				case 19:
					list2 = list;
					TraceRt.WS((4544606));
					goto IL_040c;
				case 15:
					if (!((Entity)(unit)).IsDisposed)
					{
						num = 23;
						continue;
					}
					return;
				case 9:
					cLIP_UniHurt = cLIP_UniHurt2;
					num3 = TraceRt.WI((num4), (258489292));
					goto IL_03ee;
				case 22:
					list5 = list6;
					num8 = num9;
					TraceRt.WS((207867275));
					goto IL_044a;
				case 1:
				{
					EInputKey eInputKey2 = ((CVKeyTemplate)(cVKeyTemplate)).VkeyElements[num7];
					list5 = clip.atkInputKeyInfos;
					num8 = (int)eInputKey2;
					if (TraceRt.On)
					{
						num9 = num8;
						list6 = list5;
						num = 22;
						continue;
					}
					goto IL_044a;
				}
				case 4:
				{
					EInputKey eInputKey = ((CVKeyTemplate)(cVKeyTemplate)).VkeyElements[num2];
					list4 = clip.atkInputKeyInfos;
					num6 = (int)eInputKey;
					if (TraceRt.On)
					{
						num5 = num6;
						list3 = list4;
						num = 21;
						continue;
					}
					goto IL_042a;
				}
				case 16:
					list3.Add((EInputKey)num5);
					num2 += 1;
					goto IL_036e;
				case 5:
					cLIP_UniHurt = clip;
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (TraceRt.On)
					{
						num4 = num3;
						cLIP_UniHurt2 = cLIP_UniHurt;
						num = 9;
						continue;
					}
					goto IL_03ee;
				case 3:
					list.Clear();
					num2 = 0;
					goto IL_036e;
				case 7:
					{
						List<EInputKey>.Enumerator enumerator = clip.atkInputKeyInfos.GetEnumerator();
						try
						{
							while (true)
							{
								IL_04b5:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0490;
										}
										num = 0;
										continue;
									}
									EInputKey current = enumerator.Current;
									((SkillComponent)(skillComponent)).AddAbortInput((EInputKey)((int)current));
									goto IL_04b5;
									continue;
									end_IL_0490:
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
						num = 1;
						goto IL_050c;
					}
					IL_050c:
					switch (num)
					{
					case 0:
						((CLIP_UniHurtHandler)(this)).EnterChangeAtkInput((CLIP_UniHurt)(clip));
						((EventDispatcherComponent)(((Entity)(unit)).GetComponent<EventDispatcherComponent>())).RegisterLogicEvent((Action<Evt_OnCheckInput>)(new Action<Evt_OnCheckInput>(clip.OnCheckAtkInput)), (((byte)(0))) != 0);
						return;
					}
					((SkillComponent)(skillComponent)).bInDodge = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					goto IL_053e;
					IL_040c:
					list = list2;
					num = 3;
					continue;
					IL_036e:
					num = 14;
					continue;
					IL_03d2:
					num = 18;
					continue;
					IL_044a:
					num9 = num8;
					list6 = list5;
					num = 6;
					continue;
					IL_03ee:
					num4 = num3;
					cLIP_UniHurt2 = cLIP_UniHurt;
					num = 2;
					continue;
					IL_046a:
					num11 = num10;
					cLIP_UniHurt4 = cLIP_UniHurt3;
					num = 13;
					continue;
					IL_042a:
					num5 = num6;
					list3 = list4;
					num = 16;
					continue;
					IL_053e:
					num = 0;
					goto IL_050c;
				}
				break;
			}
			TraceRt.E0((406086178));
			goto IL_0278;
		}

		public void ExitAtkBreak(CLIP_UniHurt clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000c;
			}
			goto IL_0038;
			IL_0038:
			num = 6;
			goto IL_000c;
			IL_000c:
			int num2 = default;
			CLIP_UniHurt cLIP_UniHurt = default;
			Unit unit = default;
			SkillComponent skillComponent = default;
			while (true)
			{
				CLIP_UniHurt cLIP_UniHurt2;
				int num3;
				switch (num)
				{
				case 5:
					if (clip.bSetInputAbort)
					{
						num = 2;
						continue;
					}
					goto IL_01f9;
				case 2:
					cLIP_UniHurt2 = clip;
					num3 = 0;
					if (TraceRt.On)
					{
						num2 = num3;
						cLIP_UniHurt = cLIP_UniHurt2;
						num = 7;
						continue;
					}
					goto IL_014d;
				case 6:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit != null)
					{
						num = 0;
						continue;
					}
					return;
				case 7:
					cLIP_UniHurt2 = cLIP_UniHurt;
					num3 = TraceRt.WI((num2), (63292987));
					goto IL_014d;
				case 1:
					cLIP_UniHurt.bSetInputAbort = (byte)num2 != 0;
					skillComponent = ((Entity)(unit)).GetComponent<SkillComponent>();
					if (skillComponent != null)
					{
						num = 4;
						continue;
					}
					goto IL_01f9;
				case 0:
					if (!((Entity)(unit)).IsDisposed)
					{
						num = 5;
						continue;
					}
					return;
				case 4:
					{
						List<EInputKey>.Enumerator enumerator = clip.atkInputKeyInfos.GetEnumerator();
						try
						{
							while (true)
							{
								IL_018c:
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
										goto end_IL_0172;
									}
									EInputKey current = enumerator.Current;
									((SkillComponent)(skillComponent)).RemoveAbortInput((EInputKey)((int)current));
									goto IL_018c;
									continue;
									end_IL_0172:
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
						goto IL_01f9;
					}
					IL_01f9:
					switch (0)
					{
					}
					((EventDispatcherComponent)(((Entity)(unit)).GetComponent<EventDispatcherComponent>())).UnRegisterLogicEvent((Action<Evt_OnCheckInput>)(new Action<Evt_OnCheckInput>(clip.OnCheckAtkInput)));
					return;
					IL_014d:
					num2 = num3;
					cLIP_UniHurt = cLIP_UniHurt2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((107261666));
			goto IL_0038;
		}

		public void EnterHurtPerformBreak(CLIP_UniHurt clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000c;
			}
			goto IL_00f0;
			IL_00f0:
			num = 13;
			goto IL_000c;
			IL_000c:
			CVKeyTemplate cVKeyTemplate = default;
			int num4 = default;
			int num2 = default;
			List<EInputKey> list = default;
			List<EInputKey> list4 = default;
			CLIP_UniHurt cLIP_UniHurt2 = default;
			int num6 = default;
			SkillComponent skillComponent = default;
			Unit unit = default;
			while (true)
			{
				List<EInputKey> list2;
				int num3;
				List<EInputKey> list3;
				CLIP_UniHurt cLIP_UniHurt;
				int num5;
				switch (num)
				{
				case 8:
				{
					EInputKey eInputKey = ((CVKeyTemplate)(cVKeyTemplate)).VkeyElements[num4];
					list2 = clip.hurtPerformInputKeyInfos;
					num3 = (int)eInputKey;
					if (TraceRt.On)
					{
						num2 = num3;
						list = list2;
						num = 10;
						continue;
					}
					goto IL_02aa;
				}
				case 2:
					if (clip.bSetHurtPerformInput)
					{
						return;
					}
					num = 14;
					continue;
				case 10:
					list2 = list;
					num3 = num2;
					TraceRt.WS((95987282));
					goto IL_02aa;
				case 14:
					list3 = clip.hurtPerformInputKeyInfos;
					if (TraceRt.On)
					{
						list4 = list3;
						num = 12;
						continue;
					}
					goto IL_028c;
				case 3:
					num = ((num4 < ((CVKeyTemplate)(cVKeyTemplate)).VkeyElements.Length) ? 8 : 0);
					continue;
				case 1:
					cLIP_UniHurt2.bSetHurtPerformInput = (byte)num6 != 0;
					skillComponent = ((Entity)(unit)).GetComponent<SkillComponent>();
					if (skillComponent != null)
					{
						num = 6;
						continue;
					}
					goto IL_0379;
				case 9:
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0240;
				case 0:
					cLIP_UniHurt = clip;
					num5 = 1;
					if (TraceRt.On)
					{
						num6 = num5;
						cLIP_UniHurt2 = cLIP_UniHurt;
						num = 15;
						continue;
					}
					goto IL_02ca;
				case 4:
					list4.Clear();
					cVKeyTemplate = ((TbVKeyTemplate)(((Tables)(CfgManager.tables)).TbVKeyTemplate)).GetOrDefault((23));
					if (cVKeyTemplate == null)
					{
						return;
					}
					num = 9;
					continue;
				case 15:
					cLIP_UniHurt = cLIP_UniHurt2;
					num5 = TraceRt.WI((num6), (453518280));
					goto IL_02ca;
				case 7:
					list.Add((EInputKey)num2);
					num4 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0240;
				case 13:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit != null)
					{
						num = 11;
						continue;
					}
					return;
				case 12:
					list3 = list4;
					TraceRt.WS((ExprUtility.Xor((-1423385409), (-1588484829))));
					goto IL_028c;
				case 11:
					if (!((Entity)(unit)).IsDisposed)
					{
						num = 2;
						continue;
					}
					return;
				case 6:
					{
						List<EInputKey>.Enumerator enumerator = clip.hurtPerformInputKeyInfos.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0324:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_02f0;
										}
										num = 0;
										continue;
									}
									EInputKey current = enumerator.Current;
									((SkillComponent)(skillComponent)).AddAbortInput((EInputKey)((int)current));
									goto IL_0324;
									continue;
									end_IL_02f0:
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
						goto IL_0379;
					}
					IL_02aa:
					num2 = num3;
					list = list2;
					num = 7;
					continue;
					IL_028c:
					list4 = list3;
					num = 4;
					continue;
					IL_02ca:
					num6 = num5;
					cLIP_UniHurt2 = cLIP_UniHurt;
					num = 1;
					continue;
					IL_0240:
					num = 3;
					continue;
					IL_0379:
					switch (0)
					{
					}
					((EventDispatcherComponent)(((Entity)(unit)).GetComponent<EventDispatcherComponent>())).RegisterLogicEvent((Action<Evt_OnCheckInput>)(new Action<Evt_OnCheckInput>(clip.OnCheckHurtPerformInput)), (((byte)(0))) != 0);
					return;
				}
				break;
			}
			TraceRt.E0((488233630));
			goto IL_00f0;
		}

		public void ExitHurtPerformBreak(CLIP_UniHurt clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0009;
			}
			goto IL_00f5;
			IL_00f5:
			num = 7;
			goto IL_0009;
			IL_0009:
			Unit unit = default;
			CLIP_UniHurt cLIP_UniHurt = default;
			int num2 = default;
			SkillComponent skillComponent = default;
			while (true)
			{
				CLIP_UniHurt cLIP_UniHurt2;
				int num3;
				switch (num)
				{
				case 6:
					if (((Entity)(unit)).IsDisposed)
					{
						return;
					}
					num = 0;
					continue;
				case 4:
					cLIP_UniHurt2 = cLIP_UniHurt;
					num3 = TraceRt.WI((num2), (413982959));
					goto IL_0144;
				case 1:
					cLIP_UniHurt2 = clip;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num2 = num3;
						cLIP_UniHurt = cLIP_UniHurt2;
						num = 4;
						continue;
					}
					goto IL_0144;
				case 0:
					if (clip.bSetHurtPerformInput)
					{
						num = 1;
						continue;
					}
					goto IL_01f0;
				case 2:
					cLIP_UniHurt.bSetHurtPerformInput = (byte)num2 != 0;
					skillComponent = ((Entity)(unit)).GetComponent<SkillComponent>();
					if (skillComponent != null)
					{
						num = 5;
						continue;
					}
					goto IL_01f0;
				case 7:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit == null)
					{
						return;
					}
					num = 6;
					continue;
				case 5:
					{
						List<EInputKey>.Enumerator enumerator = clip.hurtPerformInputKeyInfos.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0185:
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
										goto end_IL_0169;
									}
									EInputKey current = enumerator.Current;
									((SkillComponent)(skillComponent)).RemoveAbortInput((EInputKey)((int)current));
									goto IL_0185;
									continue;
									end_IL_0169:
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
						goto IL_01f0;
					}
					IL_0144:
					num2 = num3;
					cLIP_UniHurt = cLIP_UniHurt2;
					num = 2;
					continue;
					IL_01f0:
					switch (0)
					{
					}
					((EventDispatcherComponent)(((Entity)(unit)).GetComponent<EventDispatcherComponent>())).UnRegisterLogicEvent((Action<Evt_OnCheckInput>)(new Action<Evt_OnCheckInput>(clip.OnCheckHurtPerformInput)));
					return;
				}
				break;
			}
			TraceRt.E0((234529630));
			goto IL_00f5;
		}

		public void EnterMoveBreak(CLIP_UniHurt clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000c;
			}
			goto IL_0137;
			IL_0137:
			num = 2;
			goto IL_000c;
			IL_000c:
			Unit unit = default;
			List<EInputKey> list5 = default;
			List<EInputKey> list2 = default;
			int num4 = default;
			CLIP_UniHurt cLIP_UniHurt2 = default;
			int num8 = default;
			List<EInputKey> list3 = default;
			int num5 = default;
			int num2 = default;
			CVKeyTemplate cVKeyTemplate = default;
			SkillComponent skillComponent = default;
			while (true)
			{
				List<EInputKey> list6;
				List<EInputKey> list;
				int num3;
				CLIP_UniHurt cLIP_UniHurt;
				int num7;
				List<EInputKey> list4;
				int num6;
				switch (num)
				{
				case 11:
					if (((Entity)(unit)).IsDisposed)
					{
						return;
					}
					num = 0;
					continue;
				case 13:
					list6 = list5;
					TraceRt.WS((343739875));
					goto IL_02db;
				case 9:
					list6 = clip.moveInputKeyInfos;
					if (TraceRt.On)
					{
						list5 = list6;
						num = 13;
						continue;
					}
					goto IL_02db;
				case 8:
					list = list2;
					num3 = num4;
					TraceRt.WS((ExprUtility.Xor((966526049), (630675439))));
					goto IL_02f9;
				case 1:
					cLIP_UniHurt = cLIP_UniHurt2;
					num7 = TraceRt.WI((num8), (ExprUtility.Xor((1467821406), (1606761099))));
					goto IL_0339;
				case 5:
					list4 = list3;
					num6 = num5;
					TraceRt.WS((437853602));
					goto IL_0319;
				case 15:
					num = ((num2 >= ((CVKeyTemplate)(cVKeyTemplate)).VkeyElements.Length) ? 16 : 10);
					continue;
				case 4:
					list3.Add((EInputKey)num5);
					cLIP_UniHurt = clip;
					num7 = 1;
					if (TraceRt.On)
					{
						num8 = num7;
						cLIP_UniHurt2 = cLIP_UniHurt;
						num = 1;
						continue;
					}
					goto IL_0339;
				case 17:
					cLIP_UniHurt2.bSetInputAbortMove = (byte)num8 != 0;
					skillComponent = ((Entity)(unit)).GetComponent<SkillComponent>();
					if (skillComponent != null)
					{
						num = 6;
						continue;
					}
					return;
				case 0:
					if (clip.bSetInputAbortMove)
					{
						return;
					}
					num = 12;
					continue;
				case 12:
					cVKeyTemplate = ((TbVKeyTemplate)(((Tables)(CfgManager.tables)).TbVKeyTemplate)).GetOrDefault((2));
					if (cVKeyTemplate == null)
					{
						return;
					}
					num = 9;
					continue;
				case 7:
					list5.Clear();
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_012b;
				case 2:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit == null)
					{
						return;
					}
					num = 11;
					continue;
				case 16:
					list4 = clip.moveInputKeyInfos;
					num6 = 18;
					if (TraceRt.On)
					{
						num5 = num6;
						list3 = list4;
						num = 5;
						continue;
					}
					goto IL_0319;
				case 14:
					list2.Add((EInputKey)num4);
					num2 += 1;
					goto IL_012b;
				case 10:
				{
					EInputKey eInputKey = ((CVKeyTemplate)(cVKeyTemplate)).VkeyElements[num2];
					list = clip.moveInputKeyInfos;
					num3 = (int)eInputKey;
					if (TraceRt.On)
					{
						num4 = num3;
						list2 = list;
						num = 8;
						continue;
					}
					goto IL_02f9;
				}
				case 6:
					{
						List<EInputKey>.Enumerator enumerator = clip.moveInputKeyInfos.GetEnumerator();
						try
						{
							while (true)
							{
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
										return;
									}
									break;
								}
								EInputKey current = enumerator.Current;
								((SkillComponent)(skillComponent)).AddAbortInput((EInputKey)((int)current));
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
					IL_0319:
					num5 = num6;
					list3 = list4;
					num = 4;
					continue;
					IL_0339:
					num8 = num7;
					cLIP_UniHurt2 = cLIP_UniHurt;
					num = 17;
					continue;
					IL_012b:
					num = 15;
					continue;
					IL_02f9:
					num4 = num3;
					list2 = list;
					num = 14;
					continue;
					IL_02db:
					list5 = list6;
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E0((331563247));
			goto IL_0137;
		}

		public void ExitMoveBreak(CLIP_UniHurt clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 7;
				goto IL_0009;
			}
			goto IL_0076;
			IL_0076:
			num = 3;
			goto IL_0009;
			IL_0009:
			CLIP_UniHurt cLIP_UniHurt2 = default;
			int num3 = default;
			SkillComponent skillComponent = default;
			Unit unit = default;
			while (true)
			{
				CLIP_UniHurt cLIP_UniHurt;
				int num2;
				switch (num)
				{
				case 5:
					cLIP_UniHurt2.bSetInputAbortMove = (byte)num3 != 0;
					skillComponent = ((Entity)(unit)).GetComponent<SkillComponent>();
					if (skillComponent != null)
					{
						num = 4;
						continue;
					}
					goto IL_01f0;
				case 2:
					if (((Entity)(unit)).IsDisposed)
					{
						return;
					}
					num = 0;
					continue;
				case 3:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit != null)
					{
						num = 2;
						continue;
					}
					return;
				case 1:
					cLIP_UniHurt = cLIP_UniHurt2;
					num2 = TraceRt.WI((num3), (354026745));
					goto IL_0144;
				case 6:
					cLIP_UniHurt = clip;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num3 = num2;
						cLIP_UniHurt2 = cLIP_UniHurt;
						num = 1;
						continue;
					}
					goto IL_0144;
				case 0:
					if (clip.bSetInputAbortMove)
					{
						num = 6;
						continue;
					}
					goto IL_01f0;
				case 4:
					{
						List<EInputKey>.Enumerator enumerator = clip.moveInputKeyInfos.GetEnumerator();
						try
						{
							while (true)
							{
								IL_019d:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0169;
										}
										num = 0;
										continue;
									}
									EInputKey current = enumerator.Current;
									((SkillComponent)(skillComponent)).RemoveAbortInput((EInputKey)((int)current));
									goto IL_019d;
									continue;
									end_IL_0169:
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
						goto IL_01f0;
					}
					IL_01f0:
					switch (0)
					{
					}
					((EventDispatcherComponent)(((Entity)(unit)).GetComponent<EventDispatcherComponent>())).UnRegisterLogicEvent((Action<Evt_OnCheckInput>)(new Action<Evt_OnCheckInput>(clip.OnCheckMoveInput)));
					return;
					IL_0144:
					num3 = num2;
					cLIP_UniHurt2 = cLIP_UniHurt;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((1322571305), (429024791))));
			goto IL_0076;
		}

		public void EnterChangeAtkInput(CLIP_UniHurt clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_0046;
			IL_0046:
			num = 5;
			goto IL_000b;
			IL_000b:
			CLIP_UniHurt cLIP_UniHurt = default;
			int num2 = default;
			Unit unit = default;
			SkillComponent skillComponent = default;
			while (true)
			{
				CLIP_UniHurt cLIP_UniHurt2;
				int num3;
				switch (num)
				{
				case 6:
					cLIP_UniHurt2 = cLIP_UniHurt;
					num3 = TraceRt.WI((num2), (57272740));
					goto IL_0141;
				case 5:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit != null)
					{
						num = 7;
						continue;
					}
					return;
				case 4:
					if (clip.bSetInputAbortChangeAtkInput)
					{
						return;
					}
					num = 0;
					continue;
				case 2:
					((SkillComponent)(skillComponent)).AddAbortInput((EInputKey)(19));
					cLIP_UniHurt2 = clip;
					num3 = 1;
					if (TraceRt.On)
					{
						num2 = num3;
						cLIP_UniHurt = cLIP_UniHurt2;
						num = 6;
						continue;
					}
					goto IL_0141;
				case 7:
					if (!((Entity)(unit)).IsDisposed)
					{
						num = 4;
						continue;
					}
					return;
				case 0:
					skillComponent = ((Entity)(unit)).GetComponent<SkillComponent>();
					if (skillComponent != null)
					{
						num = 2;
						continue;
					}
					return;
				case 3:
					{
						cLIP_UniHurt.bSetInputAbortChangeAtkInput = (byte)num2 != 0;
						return;
					}
					IL_0141:
					num2 = num3;
					cLIP_UniHurt = cLIP_UniHurt2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((0x5EEA97EC ^ 1257956671));
			goto IL_0046;
		}

		public void ExitChangeAtkInput(CLIP_UniHurt clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_00b3;
			IL_00b3:
			num = 1;
			goto IL_000b;
			IL_000b:
			CLIP_UniHurt cLIP_UniHurt2 = default;
			int num3 = default;
			Unit unit = default;
			while (true)
			{
				CLIP_UniHurt cLIP_UniHurt;
				int num2;
				switch (num)
				{
				case 0:
					cLIP_UniHurt = cLIP_UniHurt2;
					num2 = TraceRt.WI((num3), (ExprUtility.Xor((351785610), (126850507))));
					goto IL_0131;
				case 2:
					((SkillComponent)(((Entity)(unit)).GetComponent<SkillComponent>())).RemoveAbortInput((EInputKey)(19));
					cLIP_UniHurt = clip;
					num2 = 0;
					if (TraceRt.On)
					{
						num3 = num2;
						cLIP_UniHurt2 = cLIP_UniHurt;
						num = 0;
						continue;
					}
					goto IL_0131;
				case 4:
					cLIP_UniHurt2.bSetInputAbortChangeAtkInput = (byte)num3 != 0;
					return;
				case 6:
					if (clip.bSetInputAbortChangeAtkInput)
					{
						num = 2;
						continue;
					}
					return;
				case 1:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit != null)
					{
						num = 3;
						continue;
					}
					return;
				case 3:
					{
						if (!((Entity)(unit)).IsDisposed)
						{
							num = 6;
							continue;
						}
						return;
					}
					IL_0131:
					num3 = num2;
					cLIP_UniHurt2 = cLIP_UniHurt;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((24323731));
			goto IL_00b3;
		}
	}
}
