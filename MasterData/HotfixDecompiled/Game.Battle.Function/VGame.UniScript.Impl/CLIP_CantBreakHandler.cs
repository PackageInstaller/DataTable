namespace VGame.UniScript.Impl
{
	public class CLIP_CantBreakHandler : AActionClipHandler<CLIP_CantBreak>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass1_0
		{
			public CLIP_CantBreakHandler <>4__this;

			public Unit unit;

			internal void <OnExit>b__0()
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
					((CLIP_CantBreakHandler)(<>4__this)).ExitCantBreak((Unit)(unit));
					return;
				}
				TraceRt.E0((157601922));
				goto IL_0020;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass2_0
		{
			public CLIP_CantBreakHandler <>4__this;

			public Unit unit;

			internal void <OnRootDestroyed>b__0()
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
					((CLIP_CantBreakHandler)(<>4__this)).ExitCantBreak((Unit)(unit));
					return;
				}
				TraceRt.E0((32829328));
				goto IL_0020;
			}
		}

		public override void OnEnter(CLIP_CantBreak clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0063;
			IL_0063:
			num = 4;
			goto IL_0008;
			IL_0008:
			CLIP_CantBreak cLIP_CantBreak2 = default;
			int num3 = default;
			while (true)
			{
				CLIP_CantBreak cLIP_CantBreak;
				int num2;
				switch (num)
				{
				case 0:
					cLIP_CantBreak2.bEnter = (byte)num3 != 0;
					((CLIP_CantBreakHandler)(this)).SetCantBreak((CLIP_CantBreak)(clip));
					return;
				case 3:
					cLIP_CantBreak = cLIP_CantBreak2;
					num2 = TraceRt.WI((num3), (192612668));
					goto IL_00dd;
				case 4:
					((AActionClipHandler<CLIP_CantBreak>)(this)).OnEnter((CLIP_CantBreak)(clip));
					if (((IActor)(((ActionClip)(clip)).actor)).Parent() is Unit)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					{
						cLIP_CantBreak = clip;
						num2 = 1;
						if (TraceRt.On)
						{
							num3 = num2;
							cLIP_CantBreak2 = cLIP_CantBreak;
							num = 3;
							continue;
						}
						goto IL_00dd;
					}
					IL_00dd:
					num3 = num2;
					cLIP_CantBreak2 = cLIP_CantBreak;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((0x6B0BC2FF ^ 1930661667));
			goto IL_0063;
		}

		public override void OnExit(CLIP_CantBreak clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_00a4;
			IL_00a4:
			num = 5;
			goto IL_0008;
			IL_0008:
			CLIP_CantBreak cLIP_CantBreak2 = default;
			int num3 = default;
			<>c__DisplayClass1_0 obj = default;
			while (true)
			{
				CLIP_CantBreak cLIP_CantBreak;
				int num2;
				switch (num)
				{
				case 0:
					cLIP_CantBreak2.bEnter = (byte)num3 != 0;
					obj.unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					((TimelineComponent)(((Entity)(obj.unit)).GetComponent<TimelineComponent>())).AddExitActions((System.Action)(new System.Action(obj.<OnExit>b__0)));
					goto IL_0088;
				case 5:
					obj = new <>c__DisplayClass1_0();
					obj.<>4__this = this;
					if (clip.bEnter)
					{
						num = 1;
						continue;
					}
					goto IL_0088;
				case 4:
					cLIP_CantBreak = cLIP_CantBreak2;
					num2 = TraceRt.WI((num3), (0x7376A790 ^ 1872483111));
					goto IL_0110;
				case 1:
					cLIP_CantBreak = clip;
					num2 = 0;
					if (TraceRt.On)
					{
						num3 = num2;
						cLIP_CantBreak2 = cLIP_CantBreak;
						num = 4;
						continue;
					}
					goto IL_0110;
				case 2:
					{
						((AActionClipHandler<CLIP_CantBreak>)(this)).OnExit((CLIP_CantBreak)(clip));
						return;
					}
					IL_0110:
					num3 = num2;
					cLIP_CantBreak2 = cLIP_CantBreak;
					num = 0;
					continue;
					IL_0088:
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((352510086));
			goto IL_00a4;
		}

		public override void OnRootDestroyed(CLIP_CantBreak clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_002b;
			IL_002b:
			num = 4;
			goto IL_000b;
			IL_000b:
			<>c__DisplayClass2_0 obj = default;
			CLIP_CantBreak cLIP_CantBreak2 = default;
			int num3 = default;
			while (true)
			{
				CLIP_CantBreak cLIP_CantBreak;
				int num2;
				switch (num)
				{
				case 4:
					obj = new <>c__DisplayClass2_0();
					obj.<>4__this = this;
					if (clip.bEnter)
					{
						num = 0;
						continue;
					}
					goto IL_00e3;
				case 5:
					cLIP_CantBreak2.bEnter = (byte)num3 != 0;
					obj.unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					((TimelineComponent)(((Entity)(obj.unit)).GetComponent<TimelineComponent>())).AddExitActions((System.Action)(new System.Action(obj.<OnRootDestroyed>b__0)));
					goto IL_00e3;
				case 0:
					cLIP_CantBreak = clip;
					num2 = 0;
					if (TraceRt.On)
					{
						num3 = num2;
						cLIP_CantBreak2 = cLIP_CantBreak;
						num = 3;
						continue;
					}
					goto IL_0128;
				case 3:
					cLIP_CantBreak = cLIP_CantBreak2;
					num2 = TraceRt.WI((num3), (ExprUtility.Multiply((1869468263), (-1372556996))));
					goto IL_0128;
				case 2:
					{
						((AActionClipHandler<CLIP_CantBreak>)(this)).OnRootDestroyed((CLIP_CantBreak)(clip));
						return;
					}
					IL_00e3:
					num = 2;
					continue;
					IL_0128:
					num3 = num2;
					cLIP_CantBreak2 = cLIP_CantBreak;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((485017631));
			goto IL_002b;
		}

		private void SetCantBreak(CLIP_CantBreak clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_010a;
			IL_010a:
			num = 4;
			goto IL_000b;
			IL_000b:
			Unit unit = default;
			HurtComponent hurtComponent = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((NumericComponent)(((Entity)(unit)).GetComponent<NumericComponent>())).ModifyPart((ENumericId)(105), (ENumericPart)(2), ((-1)), (null));
					((NumericComponent)(((Entity)(unit)).GetComponent<NumericComponent>())).ModifyPart((ENumericId)(104), (ENumericPart)(2), ((-1)), (null));
					((FSMComponent)(((Entity)(unit)).GetComponent<FSMComponent>())).CantBreak = (((byte)(1))) != 0;
					hurtComponent = ((Entity)(unit)).GetComponent<HurtComponent>();
					if (hurtComponent != null)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					((HurtComponent)(hurtComponent)).enableEffect = ((clip.enableEffect ? ((byte)1) : ((byte)0))) != 0;
					((HurtComponent)(hurtComponent)).enableFreeze = ((clip.enableFreeze ? ((byte)1) : ((byte)0))) != 0;
					((HurtComponent)(hurtComponent)).enableHitPower = ((clip.enableHitPower ? ((byte)1) : ((byte)0))) != 0;
					((HurtComponent)(hurtComponent)).overrideAtkResult = (EAttackResult)((int)clip.attackResult);
					return;
				case 0:
					if (((Entity)(unit)).IsDisposed)
					{
						return;
					}
					num = 3;
					continue;
				case 4:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit != null)
					{
						num = 0;
						continue;
					}
					return;
				}
				break;
			}
			TraceRt.E0((521253362));
			goto IL_010a;
		}

		private void ExitCantBreak(Unit unit)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_002a;
			IL_002a:
			num = 0;
			goto IL_000b;
			IL_000b:
			HurtComponent hurtComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((HurtComponent)(hurtComponent)).enableEffect = (((byte)(1))) != 0;
					((HurtComponent)(hurtComponent)).enableFreeze = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
					((HurtComponent)(hurtComponent)).enableHitPower = (((byte)(1))) != 0;
					((HurtComponent)(hurtComponent)).overrideAtkResult = (EAttackResult)(ExprUtility.Multiply((-1691519837), (0)));
					return;
				case 4:
					((NumericComponent)(((Entity)(unit)).GetComponent<NumericComponent>())).ModifyPart((ENumericId)(105), (ENumericPart)(2), ((1)), (null));
					((NumericComponent)(((Entity)(unit)).GetComponent<NumericComponent>())).ModifyPart((ENumericId)(104), (ENumericPart)(2), ((1)), (null));
					((FSMComponent)(((Entity)(unit)).GetComponent<FSMComponent>())).CantBreak = (((byte)(0))) != 0;
					hurtComponent = ((Entity)(unit)).GetComponent<HurtComponent>();
					if (hurtComponent != null)
					{
						num = 2;
						continue;
					}
					return;
				case 1:
					if (!((Entity)(unit)).IsDisposed)
					{
						num = 4;
						continue;
					}
					return;
				case 0:
					if (unit != null)
					{
						num = 1;
						continue;
					}
					return;
				}
				break;
			}
			TraceRt.E0((44087540));
			goto IL_002a;
		}
	}
}
