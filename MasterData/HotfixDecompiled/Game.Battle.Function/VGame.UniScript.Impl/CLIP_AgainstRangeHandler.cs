namespace VGame.UniScript.Impl
{
	public class CLIP_AgainstRangeHandler : AActionClipHandler<CLIP_AgainstRange>
	{
		public override void OnEnter(CLIP_AgainstRange clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 10;
				goto IL_0008;
			}
			goto IL_0048;
			IL_0048:
			num = 12;
			goto IL_0008;
			IL_0008:
			IActor actor2 = default;
			Unit unit = default;
			object obj = default;
			int num5 = default;
			CLIP_AgainstRange cLIP_AgainstRange4 = default;
			ColliderComponent colliderComponent = default;
			SkillComponent skillComponent = default;
			CSubSkill cSubSkill = default;
			int num3 = default;
			CLIP_AgainstRange cLIP_AgainstRange2 = default;
			while (true)
			{
				object obj2;
				CLIP_AgainstRange cLIP_AgainstRange3;
				int num4;
				CLIP_AgainstRange cLIP_AgainstRange;
				int num2;
				switch (num)
				{
				case 12:
				{
					IActor actor = ((ActionClip)(clip)).actor;
					if (actor == null)
					{
						actor2 = actor;
						num = 7;
					}
					else
					{
						actor2 = actor;
						num = 5;
					}
					continue;
				}
				case 7:
					obj2 = null;
					goto IL_0208;
				case 8:
					unit = obj as Unit;
					cLIP_AgainstRange3 = clip;
					num4 = 1;
					if (TraceRt.On)
					{
						num5 = num4;
						cLIP_AgainstRange4 = cLIP_AgainstRange3;
						num = 3;
						continue;
					}
					goto IL_0224;
				case 2:
					colliderComponent = ((Entity)(unit)).GetComponent<ColliderComponent>();
					skillComponent = ((Entity)(((Unit)(unit)).RootUnit)).GetComponent<SkillComponent>();
					if (colliderComponent != null)
					{
						num = 9;
						continue;
					}
					return;
				case 11:
					((CSubSkill)(((SkillComponent)(skillComponent)).SubSkillConfigClone)).Copy((CSubSkill)(clip.subSkill));
					((ColliderComponent)(colliderComponent)).SetAgainstCollider((clip.range));
					return;
				case 5:
					obj2 = ((IActor)(actor2)).Parent();
					goto IL_0208;
				case 4:
					((CSubSkill)(cSubSkill)).Copy((CSubSkill)(((SkillComponent)(skillComponent)).SubSkillConfigClone));
					goto case 13;
				case 6:
					cLIP_AgainstRange4.bStart = (byte)num5 != 0;
					cLIP_AgainstRange = clip;
					num2 = 0;
					if (TraceRt.On)
					{
						num3 = num2;
						cLIP_AgainstRange2 = cLIP_AgainstRange;
						num = 1;
						continue;
					}
					goto IL_0242;
				case 3:
					cLIP_AgainstRange3 = cLIP_AgainstRange4;
					num4 = TraceRt.WI((num5), (4376632));
					goto IL_0224;
				case 0:
					cLIP_AgainstRange2.Triggered = (byte)num3 != 0;
					if (unit != null)
					{
						num = 2;
						continue;
					}
					return;
				case 13:
					num = 11;
					continue;
				case 9:
				{
					CSubSkill oldSkill = clip.oldSkill;
					if (oldSkill == null)
					{
						cSubSkill = oldSkill;
						num = 13;
					}
					else
					{
						cSubSkill = oldSkill;
						num = 4;
					}
					continue;
				}
				case 1:
					{
						cLIP_AgainstRange = cLIP_AgainstRange2;
						num2 = TraceRt.WI((num3), (226428056));
						goto IL_0242;
					}
					IL_0224:
					num5 = num4;
					cLIP_AgainstRange4 = cLIP_AgainstRange3;
					num = 6;
					continue;
					IL_0242:
					num3 = num2;
					cLIP_AgainstRange2 = cLIP_AgainstRange;
					num = 0;
					continue;
					IL_0208:
					obj = obj2;
					num = 8;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((1832783121), (1860932239))));
			goto IL_0048;
		}

		public override void OnUpdate(CLIP_AgainstRange clip, FP time)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000b;
			}
			goto IL_00a7;
			IL_00a7:
			num = 5;
			goto IL_000b;
			IL_000b:
			CLIP_AgainstRange cLIP_AgainstRange2 = default;
			int num3 = default;
			Action<EventClip> action = default;
			while (true)
			{
				CLIP_AgainstRange cLIP_AgainstRange;
				int num2;
				switch (num)
				{
				case 3:
					cLIP_AgainstRange = cLIP_AgainstRange2;
					num2 = TraceRt.WI((num3), (508839557));
					goto IL_0154;
				case 0:
				{
					cLIP_AgainstRange2.Triggered = (byte)num3 != 0;
					Action<EventClip> onTriggerEvent = clip.OnTriggerEvent;
					if (onTriggerEvent == null)
					{
						action = onTriggerEvent;
						num = 2;
					}
					else
					{
						action = onTriggerEvent;
						num = 4;
					}
					continue;
				}
				case 5:
					((AActionClipHandler<CLIP_AgainstRange>)(this)).OnUpdate((CLIP_AgainstRange)(clip), (time));
					if (!clip.Triggered)
					{
						num = 1;
						continue;
					}
					return;
				case 2:
					return;
				case 1:
					if (((ColliderComponent)(((Entity)(((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit)).GetComponent<ColliderComponent>())).GetLastCollideHitResult((EColliderCheckType)(3)))
					{
						num = 7;
						continue;
					}
					return;
				case 4:
					action(clip);
					return;
				case 7:
					{
						cLIP_AgainstRange = clip;
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						if (TraceRt.On)
						{
							num3 = num2;
							cLIP_AgainstRange2 = cLIP_AgainstRange;
							num = 3;
							continue;
						}
						goto IL_0154;
					}
					IL_0154:
					num3 = num2;
					cLIP_AgainstRange2 = cLIP_AgainstRange;
					num = 0;
					continue;
				}
				break;
			}
			int num4 = 225178332;
			long serializedValue = time._serializedValue;
			TraceRt.E1((num4), ((int)(serializedValue ^ ExprUtility.ShiftRight((serializedValue), (32)))));
			goto IL_00a7;
		}

		public override void OnExit(CLIP_AgainstRange clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_015f;
			IL_015f:
			num = 9;
			goto IL_000b;
			IL_000b:
			SkillComponent skillComponent = default;
			int num3 = default;
			CLIP_AgainstRange cLIP_AgainstRange2 = default;
			IActor actor = default;
			ColliderComponent colliderComponent = default;
			Unit unit = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				CLIP_AgainstRange cLIP_AgainstRange;
				int num2;
				switch (num)
				{
				case 11:
					obj = null;
					goto IL_01df;
				case 3:
					((CSubSkill)(((SkillComponent)(skillComponent)).SubSkillConfigClone)).Copy((CSubSkill)(clip.oldSkill));
					goto IL_016a;
				case 8:
					cLIP_AgainstRange = clip;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num3 = num2;
						cLIP_AgainstRange2 = cLIP_AgainstRange;
						num = 7;
						continue;
					}
					goto IL_01fb;
				case 12:
					obj = ((IActor)(actor)).Parent();
					goto IL_01df;
				case 10:
					cLIP_AgainstRange2.bStart = (byte)num3 != 0;
					colliderComponent = ((Entity)(unit)).GetComponent<ColliderComponent>();
					if (colliderComponent != null)
					{
						num = 6;
						continue;
					}
					goto IL_009b;
				case 7:
					cLIP_AgainstRange = cLIP_AgainstRange2;
					num2 = TraceRt.WI((num3), (155971872));
					goto IL_01fb;
				case 13:
					unit = obj2 as Unit;
					if (unit != null)
					{
						num = 0;
						continue;
					}
					goto IL_016a;
				case 0:
					if (clip.bStart)
					{
						num = 8;
						continue;
					}
					goto IL_016a;
				case 4:
					skillComponent = ((Entity)(((Unit)(unit)).RootUnit)).GetComponent<SkillComponent>();
					if (skillComponent == null)
					{
						return;
					}
					num = 5;
					continue;
				case 6:
					((ColliderComponent)(colliderComponent)).ClearPerformAttackColliders();
					goto IL_009b;
				case 9:
				{
					IActor actor2 = ((ActionClip)(clip)).actor;
					if (actor2 == null)
					{
						actor = actor2;
						num = 11;
					}
					else
					{
						actor = actor2;
						num = 12;
					}
					continue;
				}
				case 5:
					if (clip.oldSkill != null)
					{
						num = 3;
						continue;
					}
					return;
				case 1:
					{
						((AActionClipHandler<CLIP_AgainstRange>)(this)).OnExit((CLIP_AgainstRange)(clip));
						return;
					}
					IL_01df:
					obj2 = obj;
					num = 13;
					continue;
					IL_01fb:
					num3 = num2;
					cLIP_AgainstRange2 = cLIP_AgainstRange;
					num = 10;
					continue;
					IL_016a:
					num = 1;
					continue;
					IL_009b:
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((481870006));
			goto IL_015f;
		}

		public override void OnRootDestroyed(CLIP_AgainstRange clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_0139;
			IL_0139:
			num = 2;
			goto IL_000b;
			IL_000b:
			IActor actor = default;
			Unit unit = default;
			object obj = default;
			SkillComponent skillComponent = default;
			CLIP_AgainstRange cLIP_AgainstRange2 = default;
			int num3 = default;
			ColliderComponent colliderComponent = default;
			while (true)
			{
				object obj2;
				CLIP_AgainstRange cLIP_AgainstRange;
				int num2;
				switch (num)
				{
				case 10:
					obj2 = null;
					goto IL_01ee;
				case 2:
				{
					IActor actor2 = ((ActionClip)(clip)).actor;
					if (actor2 == null)
					{
						actor = actor2;
						num = 10;
					}
					else
					{
						actor = actor2;
						num = 4;
					}
					continue;
				}
				case 5:
					if (clip.bStart)
					{
						num = 8;
						continue;
					}
					goto IL_00eb;
				case 9:
					unit = obj as Unit;
					if (unit != null)
					{
						num = 5;
						continue;
					}
					goto IL_00eb;
				case 0:
					skillComponent = ((Entity)(((Unit)(unit)).RootUnit)).GetComponent<SkillComponent>();
					if (skillComponent == null)
					{
						return;
					}
					num = 7;
					continue;
				case 13:
					cLIP_AgainstRange = cLIP_AgainstRange2;
					num2 = TraceRt.WI((num3), (ExprUtility.Add((-1074319306), (1407380663))));
					goto IL_020a;
				case 12:
					((ColliderComponent)(colliderComponent)).ClearPerformAttackColliders();
					goto IL_017b;
				case 1:
					cLIP_AgainstRange2.bStart = (byte)num3 != 0;
					colliderComponent = ((Entity)(unit)).GetComponent<ColliderComponent>();
					if (colliderComponent != null)
					{
						num = 12;
						continue;
					}
					goto IL_017b;
				case 4:
					obj2 = ((IActor)(actor)).Parent();
					goto IL_01ee;
				case 11:
					((CSubSkill)(((SkillComponent)(skillComponent)).SubSkillConfigClone)).Copy((CSubSkill)(clip.oldSkill));
					goto IL_00eb;
				case 7:
					if (clip.oldSkill != null)
					{
						num = 11;
						continue;
					}
					return;
				case 8:
					cLIP_AgainstRange = clip;
					num2 = 0;
					if (TraceRt.On)
					{
						num3 = num2;
						cLIP_AgainstRange2 = cLIP_AgainstRange;
						num = 13;
						continue;
					}
					goto IL_020a;
				case 6:
					{
						((AActionClipHandler<CLIP_AgainstRange>)(this)).OnRootDestroyed((CLIP_AgainstRange)(clip));
						return;
					}
					IL_01ee:
					obj = obj2;
					num = 9;
					continue;
					IL_00eb:
					num = 6;
					continue;
					IL_017b:
					num = 0;
					continue;
					IL_020a:
					num3 = num2;
					cLIP_AgainstRange2 = cLIP_AgainstRange;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((-927466332), (-626642321))));
			goto IL_0139;
		}
	}
}
