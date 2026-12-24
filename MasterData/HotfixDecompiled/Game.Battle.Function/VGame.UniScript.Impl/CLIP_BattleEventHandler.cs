namespace VGame.UniScript.Impl
{
	public class CLIP_BattleEventHandler : AActionClipHandler<CLIP_BattleEvent>
	{
		public override void OnEnter(CLIP_BattleEvent clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_003b;
			IL_003b:
			num = 7;
			goto IL_000b;
			IL_000b:
			BattleScriptComponent battleScriptComponent = default;
			Unit unit = default;
			CLIP_BattleEvent cLIP_BattleEvent2 = default;
			int num3 = default;
			while (true)
			{
				CLIP_BattleEvent cLIP_BattleEvent;
				int num2;
				switch (num)
				{
				case 5:
					battleScriptComponent = ((Entity)(((Entity)(unit)).Domain)).GetComponent<BattleScriptComponent>();
					if (battleScriptComponent != null)
					{
						num = 2;
						continue;
					}
					return;
				case 7:
					if (((Timeline)((ActionClip)(clip)).root).Fail)
					{
						return;
					}
					num = 9;
					continue;
				case 8:
					cLIP_BattleEvent2.bInit = (byte)num3 != 0;
					num = ((((Unit)(unit)).Type != (EEntityType)3) ? 5 : 0);
					continue;
				case 9:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit != null)
					{
						num = 3;
						continue;
					}
					return;
				case 3:
					if (((Entity)(unit)).IsDisposed)
					{
						return;
					}
					num = 1;
					continue;
				case 1:
					cLIP_BattleEvent = clip;
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (TraceRt.On)
					{
						num3 = num2;
						cLIP_BattleEvent2 = cLIP_BattleEvent;
						num = 6;
						continue;
					}
					goto IL_01f6;
				case 2:
					((BattleScriptComponent)(battleScriptComponent)).SetTLState((Unit)(unit), (EStateTag)((int)clip.state), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				case 0:
					((PuppetOwnerComponent)(((Entity)(((Unit)(unit)).RootUnit)).GetComponent<PuppetOwnerComponent>())).SetPuppetState((Unit)(unit), (EStateTag)((int)clip.state), (((byte)(1))) != 0);
					return;
				case 6:
					{
						cLIP_BattleEvent = cLIP_BattleEvent2;
						num2 = TraceRt.WI((num3), (384212678));
						goto IL_01f6;
					}
					IL_01f6:
					num3 = num2;
					cLIP_BattleEvent2 = cLIP_BattleEvent;
					num = 8;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((-79922869), (468420125))));
			goto IL_003b;
		}

		public override void OnUpdate(CLIP_BattleEvent clip, FP time)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0008;
			}
			goto IL_0083;
			IL_0083:
			num = 1;
			goto IL_0008;
			IL_0008:
			BattleScriptComponent battleScriptComponent = default;
			Unit unit = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					battleScriptComponent = ((Entity)(((Entity)(unit)).Domain)).GetComponent<BattleScriptComponent>();
					if (battleScriptComponent != null)
					{
						num = 2;
						continue;
					}
					return;
				case 4:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit == null)
					{
						return;
					}
					num = 7;
					continue;
				case 7:
					if (!((Entity)(unit)).IsDisposed)
					{
						num = 6;
						continue;
					}
					return;
				case 1:
					((AActionClipHandler<CLIP_BattleEvent>)(this)).OnUpdate((CLIP_BattleEvent)(clip), (time));
					if (((time) + (((Entity)(((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit)).BattleFixedDeltaTime())) >= (((ActionClip)(clip)).length))
					{
						num = 4;
						continue;
					}
					return;
				case 2:
					((BattleScriptComponent)(battleScriptComponent)).SetTLState((Unit)(unit), (EStateTag)((int)clip.state), (((byte)(0))) != 0);
					return;
				case 3:
					((PuppetOwnerComponent)(((Entity)(((Unit)(unit)).RootUnit)).GetComponent<PuppetOwnerComponent>())).SetPuppetState((Unit)(unit), (EStateTag)((int)clip.state), (((byte)(0))) != 0);
					return;
				case 6:
					num = ((((Unit)(unit)).Type == (EEntityType)3) ? 3 : 0);
					continue;
				}
				break;
			}
			int num2 = 341074972;
			long serializedValue = time._serializedValue;
			TraceRt.E1((num2), ((int)ExprUtility.Xor((serializedValue), (serializedValue >> 32))));
			goto IL_0083;
		}
	}
}
