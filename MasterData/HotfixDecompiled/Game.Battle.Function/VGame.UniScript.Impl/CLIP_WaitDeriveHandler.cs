namespace VGame.UniScript.Impl
{
	public class CLIP_WaitDeriveHandler : AActionClipHandler<CLIP_WaitDerive>
	{
		public override void OnEnter(CLIP_WaitDerive clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_0067;
			IL_0067:
			num = 6;
			goto IL_000b;
			IL_000b:
			BattleScriptComponent battleScriptComponent = default;
			Unit unit = default;
			CLIP_WaitDerive cLIP_WaitDerive2 = default;
			int num3 = default;
			while (true)
			{
				CLIP_WaitDerive cLIP_WaitDerive;
				int num2;
				switch (num)
				{
				case 2:
					((BattleScriptComponent)(battleScriptComponent)).SetWaitDerive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((Unit)(unit)).Id), (EPerformType)((int)clip.PerformStandard));
					return;
				case 5:
					cLIP_WaitDerive2.bEnter = (byte)num3 != 0;
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit == null)
					{
						return;
					}
					num = 0;
					continue;
				case 3:
					battleScriptComponent = ((Entity)(((Entity)(unit)).Domain)).GetComponent<BattleScriptComponent>();
					if (battleScriptComponent != null)
					{
						num = 2;
						continue;
					}
					return;
				case 6:
					cLIP_WaitDerive = clip;
					num2 = 1;
					if (TraceRt.On)
					{
						num3 = num2;
						cLIP_WaitDerive2 = cLIP_WaitDerive;
						num = 4;
						continue;
					}
					goto IL_014f;
				case 4:
					cLIP_WaitDerive = cLIP_WaitDerive2;
					num2 = TraceRt.WI((num3), (227870110));
					goto IL_014f;
				case 0:
					{
						if (!((Entity)(unit)).IsDisposed)
						{
							num = 3;
							continue;
						}
						return;
					}
					IL_014f:
					num3 = num2;
					cLIP_WaitDerive2 = cLIP_WaitDerive;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((125224690));
			goto IL_0067;
		}

		public override void OnExit(CLIP_WaitDerive clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_015e;
			IL_015e:
			num = 5;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			CLIP_WaitDerive cLIP_WaitDerive = default;
			BattleScriptComponent battleScriptComponent = default;
			Unit unit = default;
			while (true)
			{
				CLIP_WaitDerive cLIP_WaitDerive2;
				int num3;
				switch (num)
				{
				case 1:
					cLIP_WaitDerive2 = clip;
					num3 = 0;
					if (TraceRt.On)
					{
						num2 = num3;
						cLIP_WaitDerive = cLIP_WaitDerive2;
						num = 0;
						continue;
					}
					goto IL_018e;
				case 5:
					if (clip.bEnter)
					{
						num = 1;
						continue;
					}
					goto IL_0037;
				case 7:
					battleScriptComponent = ((Entity)(((Entity)(unit)).Domain)).GetComponent<BattleScriptComponent>();
					if (battleScriptComponent != null)
					{
						num = 2;
						continue;
					}
					goto IL_0037;
				case 2:
					((BattleScriptComponent)(battleScriptComponent)).SetWaitDerive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((Unit)(unit)).Id), (EPerformType)(0));
					goto IL_0037;
				case 0:
					cLIP_WaitDerive2 = cLIP_WaitDerive;
					num3 = TraceRt.WI((num2), (339442423));
					goto IL_018e;
				case 6:
					cLIP_WaitDerive.bEnter = (byte)num2 != 0;
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit == null)
					{
						return;
					}
					num = 3;
					continue;
				case 3:
					if (((Entity)(unit)).IsDisposed)
					{
						return;
					}
					num = 7;
					continue;
				case 8:
					{
						((AActionClipHandler<CLIP_WaitDerive>)(this)).OnExit((CLIP_WaitDerive)(clip));
						return;
					}
					IL_018e:
					num2 = num3;
					cLIP_WaitDerive = cLIP_WaitDerive2;
					num = 6;
					continue;
					IL_0037:
					num = 8;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((-1026215839), (-565741585))));
			goto IL_015e;
		}

		public override void OnRootDestroyed(CLIP_WaitDerive clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_0163;
			IL_0163:
			num = 7;
			goto IL_000b;
			IL_000b:
			CLIP_WaitDerive cLIP_WaitDerive = default;
			int num2 = default;
			Unit unit = default;
			BattleScriptComponent battleScriptComponent = default;
			while (true)
			{
				CLIP_WaitDerive cLIP_WaitDerive2;
				int num3;
				switch (num)
				{
				case 4:
					cLIP_WaitDerive2 = cLIP_WaitDerive;
					num3 = TraceRt.WI((num2), (480699446));
					goto IL_019d;
				case 1:
					cLIP_WaitDerive.bEnter = (byte)num2 != 0;
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit == null)
					{
						return;
					}
					num = 6;
					continue;
				case 2:
					((BattleScriptComponent)(battleScriptComponent)).SetWaitDerive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((Unit)(unit)).Id), (EPerformType)(ExprUtility.Multiply((-1691519837), (0))));
					goto IL_00c8;
				case 5:
					cLIP_WaitDerive2 = clip;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num2 = num3;
						cLIP_WaitDerive = cLIP_WaitDerive2;
						num = 4;
						continue;
					}
					goto IL_019d;
				case 6:
					if (((Entity)(unit)).IsDisposed)
					{
						return;
					}
					num = 3;
					continue;
				case 7:
					if (clip.bEnter)
					{
						num = 5;
						continue;
					}
					goto IL_00c8;
				case 3:
					battleScriptComponent = ((Entity)(((Entity)(unit)).Domain)).GetComponent<BattleScriptComponent>();
					if (battleScriptComponent != null)
					{
						num = 2;
						continue;
					}
					goto IL_00c8;
				case 8:
					{
						((AActionClipHandler<CLIP_WaitDerive>)(this)).OnRootDestroyed((CLIP_WaitDerive)(clip));
						return;
					}
					IL_00c8:
					num = 8;
					continue;
					IL_019d:
					num2 = num3;
					cLIP_WaitDerive = cLIP_WaitDerive2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((202073571));
			goto IL_0163;
		}
	}
}
