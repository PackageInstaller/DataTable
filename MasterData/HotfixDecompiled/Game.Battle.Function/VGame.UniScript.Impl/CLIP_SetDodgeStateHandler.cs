namespace VGame.UniScript.Impl
{
	public class CLIP_SetDodgeStateHandler : AActionClipHandler<CLIP_SetDodgeState>
	{
		public override void OnEnter(CLIP_SetDodgeState clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_0008;
			}
			goto IL_00a8;
			IL_00a8:
			num = 0;
			goto IL_0008;
			IL_0008:
			SkillComponent skillComponent = default;
			Unit unit = default;
			CLIP_SetDodgeState cLIP_SetDodgeState2 = default;
			int num3 = default;
			while (true)
			{
				CLIP_SetDodgeState cLIP_SetDodgeState;
				int num2;
				switch (num)
				{
				case 4:
					skillComponent = ((Entity)(unit)).GetComponent<SkillComponent>();
					if (skillComponent != null)
					{
						num = 3;
						continue;
					}
					goto IL_0043;
				case 1:
					cLIP_SetDodgeState2.bEnter = (byte)num3 != 0;
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit != null)
					{
						num = 4;
						continue;
					}
					goto IL_0043;
				case 3:
					((SkillComponent)(skillComponent)).bInDodge = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
					goto IL_0043;
				case 2:
					cLIP_SetDodgeState = cLIP_SetDodgeState2;
					num2 = TraceRt.WI((num3), (285211689));
					goto IL_0121;
				case 0:
					cLIP_SetDodgeState = clip;
					num2 = 1;
					if (TraceRt.On)
					{
						num3 = num2;
						cLIP_SetDodgeState2 = cLIP_SetDodgeState;
						num = 2;
						continue;
					}
					goto IL_0121;
				case 5:
					{
						((CLIP_SetDodgeStateHandler)(this)).ClearCollider((CLIP_SetDodgeState)(clip));
						return;
					}
					IL_0121:
					num3 = num2;
					cLIP_SetDodgeState2 = cLIP_SetDodgeState;
					num = 1;
					continue;
					IL_0043:
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((-121697477), (95871656))));
			goto IL_00a8;
		}

		public override void OnExit(CLIP_SetDodgeState clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_011a;
			IL_011a:
			num = 1;
			goto IL_000b;
			IL_000b:
			CLIP_SetDodgeState cLIP_SetDodgeState2 = default;
			int num3 = default;
			Unit unit = default;
			SkillComponent skillComponent = default;
			while (true)
			{
				CLIP_SetDodgeState cLIP_SetDodgeState;
				int num2;
				switch (num)
				{
				case 7:
					cLIP_SetDodgeState2.bEnter = (byte)num3 != 0;
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit != null)
					{
						num = 8;
						continue;
					}
					goto IL_0130;
				case 5:
					cLIP_SetDodgeState = cLIP_SetDodgeState2;
					num2 = TraceRt.WI((num3), (434946822));
					goto IL_0154;
				case 1:
					if (clip.bEnter)
					{
						num = 3;
						continue;
					}
					goto IL_013b;
				case 6:
					((CLIP_SetDodgeStateHandler)(this)).RestoreCollider((CLIP_SetDodgeState)(clip));
					goto IL_013b;
				case 4:
					((SkillComponent)(skillComponent)).bInDodge = (((byte)(0))) != 0;
					goto IL_0130;
				case 8:
					skillComponent = ((Entity)(unit)).GetComponent<SkillComponent>();
					if (skillComponent != null)
					{
						num = 4;
						continue;
					}
					goto IL_0130;
				case 3:
					cLIP_SetDodgeState = clip;
					num2 = 0;
					if (TraceRt.On)
					{
						num3 = num2;
						cLIP_SetDodgeState2 = cLIP_SetDodgeState;
						num = 5;
						continue;
					}
					goto IL_0154;
				case 2:
					{
						((AActionClipHandler<CLIP_SetDodgeState>)(this)).OnExit((CLIP_SetDodgeState)(clip));
						return;
					}
					IL_0154:
					num3 = num2;
					cLIP_SetDodgeState2 = cLIP_SetDodgeState;
					num = 7;
					continue;
					IL_0130:
					num = 6;
					continue;
					IL_013b:
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((495519392));
			goto IL_011a;
		}

		public override void OnRootDestroyed(CLIP_SetDodgeState clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 8;
				goto IL_000b;
			}
			goto IL_00a2;
			IL_00a2:
			num = 3;
			goto IL_000b;
			IL_000b:
			SkillComponent skillComponent = default;
			Unit unit = default;
			CLIP_SetDodgeState cLIP_SetDodgeState = default;
			int num2 = default;
			while (true)
			{
				CLIP_SetDodgeState cLIP_SetDodgeState2;
				int num3;
				switch (num)
				{
				case 2:
					skillComponent = ((Entity)(unit)).GetComponent<SkillComponent>();
					if (skillComponent != null)
					{
						num = 0;
						continue;
					}
					goto IL_00f6;
				case 4:
					cLIP_SetDodgeState2 = cLIP_SetDodgeState;
					num3 = TraceRt.WI((num2), (ExprUtility.Add((525742819), (-140342947))));
					goto IL_015a;
				case 0:
					((SkillComponent)(skillComponent)).bInDodge = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					goto IL_00f6;
				case 7:
					((CLIP_SetDodgeStateHandler)(this)).RestoreCollider((CLIP_SetDodgeState)(clip));
					goto IL_00e0;
				case 5:
					cLIP_SetDodgeState2 = clip;
					num3 = 0;
					if (TraceRt.On)
					{
						num2 = num3;
						cLIP_SetDodgeState = cLIP_SetDodgeState2;
						num = 4;
						continue;
					}
					goto IL_015a;
				case 6:
					cLIP_SetDodgeState.bEnter = (byte)num2 != 0;
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit != null)
					{
						num = 2;
						continue;
					}
					goto IL_00f6;
				case 3:
					if (clip.bEnter)
					{
						num = 5;
						continue;
					}
					goto IL_00e0;
				case 1:
					{
						((AActionClipHandler<CLIP_SetDodgeState>)(this)).OnRootDestroyed((CLIP_SetDodgeState)(clip));
						return;
					}
					IL_015a:
					num2 = num3;
					cLIP_SetDodgeState = cLIP_SetDodgeState2;
					num = 6;
					continue;
					IL_00f6:
					num = 7;
					continue;
					IL_00e0:
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((99307443));
			goto IL_00a2;
		}

		private void ClearCollider(CLIP_SetDodgeState clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0021;
			IL_0021:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				ColliderComponent colliderComponent = ((Entity)(((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit)).GetComponent<ColliderComponent>();
				((ColliderComponent)(colliderComponent)).GetHurtColliders((List<ColliderInfo>)(clip.tempColliders));
				((ColliderComponent)(colliderComponent)).ClearHurtColliders();
				return;
			}
			}
			TraceRt.E0((510466420));
			goto IL_0021;
		}

		private void RestoreCollider(CLIP_SetDodgeState clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0065;
			IL_0065:
			num = 3;
			goto IL_0008;
			IL_0008:
			List<ColliderInfo> list2 = default;
			while (true)
			{
				List<ColliderInfo> list;
				switch (num)
				{
				case 0:
					list2.Clear();
					return;
				case 3:
					if (clip.tempColliders.Count > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 2;
						continue;
					}
					return;
				case 4:
					list = list2;
					TraceRt.WS((51752591));
					goto IL_0104;
				case 2:
					{
						((ColliderComponent)(((Entity)(((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit)).GetComponent<ColliderComponent>())).SetHurtColliders((List<ColliderInfo>)(clip.tempColliders));
						list = clip.tempColliders;
						if (TraceRt.On)
						{
							list2 = list;
							num = 4;
							continue;
						}
						goto IL_0104;
					}
					IL_0104:
					list2 = list;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((692550046), (-372015241))));
			goto IL_0065;
		}
	}
}
