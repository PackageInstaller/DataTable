namespace VGame.UniScript.Impl
{
	public class CLIP_TriggerPerformHurtHandler : AActionClipHandler<CLIP_TriggerPerformHurt>
	{
		public override void OnEnter(CLIP_TriggerPerformHurt clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_0059;
			IL_0059:
			num = 4;
			goto IL_000b;
			IL_000b:
			IActor actor2 = default;
			Unit unit = default;
			object obj = default;
			int num5 = default;
			CLIP_TriggerPerformHurt cLIP_TriggerPerformHurt4 = default;
			ColliderComponent colliderComponent = default;
			SkillComponent skillComponent = default;
			int num3 = default;
			CLIP_TriggerPerformHurt cLIP_TriggerPerformHurt2 = default;
			while (true)
			{
				CLIP_TriggerPerformHurt cLIP_TriggerPerformHurt3;
				int num4;
				object obj2;
				CLIP_TriggerPerformHurt cLIP_TriggerPerformHurt;
				int num2;
				switch (num)
				{
				case 4:
				{
					IActor actor = ((ActionClip)(clip)).actor;
					if (actor == null)
					{
						actor2 = actor;
						num = 3;
					}
					else
					{
						actor2 = actor;
						num = 9;
					}
					continue;
				}
				case 7:
					unit = obj as Unit;
					cLIP_TriggerPerformHurt3 = clip;
					num4 = 1;
					if (TraceRt.On)
					{
						num5 = num4;
						cLIP_TriggerPerformHurt4 = cLIP_TriggerPerformHurt3;
						num = 8;
						continue;
					}
					goto IL_0211;
				case 9:
					obj2 = ((IActor)(actor2)).Parent();
					goto IL_01f5;
				case 3:
					obj2 = null;
					goto IL_01f5;
				case 5:
					colliderComponent = ((Entity)(unit)).GetComponent<ColliderComponent>();
					skillComponent = ((Entity)(((Unit)(unit)).RootUnit)).GetComponent<SkillComponent>();
					if (colliderComponent != null)
					{
						num = 2;
						continue;
					}
					return;
				case 8:
					cLIP_TriggerPerformHurt3 = cLIP_TriggerPerformHurt4;
					num4 = TraceRt.WI((num5), (57277388));
					goto IL_0211;
				case 0:
					cLIP_TriggerPerformHurt4.bStart = (byte)num5 != 0;
					cLIP_TriggerPerformHurt = clip;
					num2 = 0;
					if (TraceRt.On)
					{
						num3 = num2;
						cLIP_TriggerPerformHurt2 = cLIP_TriggerPerformHurt;
						num = 6;
						continue;
					}
					goto IL_022f;
				case 10:
					cLIP_TriggerPerformHurt2.Triggered = (byte)num3 != 0;
					if (unit != null)
					{
						num = 5;
						continue;
					}
					return;
				case 2:
					((CSubSkill)(clip.oldSkill)).Copy((CSubSkill)(((SkillComponent)(skillComponent)).SubSkillConfigClone));
					((CSubSkill)(((SkillComponent)(skillComponent)).SubSkillConfigClone)).Copy((CSubSkill)(clip.subSkill));
					((ColliderComponent)(colliderComponent)).SetAgainstCollider(((ExprUtility.Xor((797234520), (797677415)))));
					return;
				case 6:
					{
						cLIP_TriggerPerformHurt = cLIP_TriggerPerformHurt2;
						num2 = TraceRt.WI((num3), (1133393207 ^ 0x42632D63));
						goto IL_022f;
					}
					IL_022f:
					num3 = num2;
					cLIP_TriggerPerformHurt2 = cLIP_TriggerPerformHurt;
					num = 10;
					continue;
					IL_0211:
					num5 = num4;
					cLIP_TriggerPerformHurt4 = cLIP_TriggerPerformHurt3;
					num = 0;
					continue;
					IL_01f5:
					obj = obj2;
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E0((488991134));
			goto IL_0059;
		}

		public override void OnUpdate(CLIP_TriggerPerformHurt clip, FP time)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_00ff;
			IL_00ff:
			num = 5;
			goto IL_0008;
			IL_0008:
			CLIP_TriggerPerformHurt cLIP_TriggerPerformHurt2 = default;
			int num3 = default;
			Action<EventClip> action = default;
			while (true)
			{
				CLIP_TriggerPerformHurt cLIP_TriggerPerformHurt;
				int num2;
				switch (num)
				{
				case 5:
					((AActionClipHandler<CLIP_TriggerPerformHurt>)(this)).OnUpdate((CLIP_TriggerPerformHurt)(clip), (time));
					if (!clip.Triggered)
					{
						num = 6;
						continue;
					}
					return;
				case 4:
				{
					cLIP_TriggerPerformHurt2.Triggered = (byte)num3 != 0;
					Action<EventClip> onTriggerEvent = clip.OnTriggerEvent;
					if (onTriggerEvent == null)
					{
						action = onTriggerEvent;
						num = 1;
					}
					else
					{
						action = onTriggerEvent;
						num = 7;
					}
					continue;
				}
				case 6:
					if (((ColliderComponent)(((Entity)(((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit)).GetComponent<ColliderComponent>())).GetLastCollideHitResult((EColliderCheckType)(3)))
					{
						num = 3;
						continue;
					}
					return;
				case 7:
					action(clip);
					return;
				case 0:
					cLIP_TriggerPerformHurt = cLIP_TriggerPerformHurt2;
					num2 = TraceRt.WI((num3), (231526073));
					goto IL_014b;
				case 3:
					cLIP_TriggerPerformHurt = clip;
					num2 = 1;
					if (TraceRt.On)
					{
						num3 = num2;
						cLIP_TriggerPerformHurt2 = cLIP_TriggerPerformHurt;
						num = 0;
						continue;
					}
					goto IL_014b;
				case 1:
					return;
					IL_014b:
					num3 = num2;
					cLIP_TriggerPerformHurt2 = cLIP_TriggerPerformHurt;
					num = 4;
					continue;
				}
				break;
			}
			int num4 = ExprUtility.Xor((-389314137), (-1910589));
			long serializedValue = time._serializedValue;
			TraceRt.E1((num4), ((int)(serializedValue ^ (serializedValue >> 32))));
			goto IL_00ff;
		}

		public override void OnExit(CLIP_TriggerPerformHurt clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000b;
			}
			goto IL_0172;
			IL_0172:
			num = 1;
			goto IL_000b;
			IL_000b:
			ColliderComponent colliderComponent = default;
			SkillComponent skillComponent = default;
			Unit unit = default;
			int num2 = default;
			CLIP_TriggerPerformHurt cLIP_TriggerPerformHurt = default;
			IActor actor = default;
			object obj2 = default;
			while (true)
			{
				CLIP_TriggerPerformHurt cLIP_TriggerPerformHurt2;
				int num3;
				object obj;
				switch (num)
				{
				case 3:
					((ColliderComponent)(colliderComponent)).ClearPerformAttackColliders();
					goto IL_0060;
				case 4:
					skillComponent = ((Entity)(((Unit)(unit)).RootUnit)).GetComponent<SkillComponent>();
					if (skillComponent != null)
					{
						num = 5;
						continue;
					}
					return;
				case 5:
					if (clip.oldSkill == null)
					{
						return;
					}
					num = 13;
					continue;
				case 13:
					((CSubSkill)(((SkillComponent)(skillComponent)).SubSkillConfigClone)).Copy((CSubSkill)(clip.oldSkill));
					goto IL_019b;
				case 11:
					cLIP_TriggerPerformHurt2 = clip;
					num3 = 0;
					if (TraceRt.On)
					{
						num2 = num3;
						cLIP_TriggerPerformHurt = cLIP_TriggerPerformHurt2;
						num = 9;
						continue;
					}
					goto IL_01f2;
				case 8:
					if (clip.bStart)
					{
						num = 11;
						continue;
					}
					goto IL_019b;
				case 9:
					cLIP_TriggerPerformHurt2 = cLIP_TriggerPerformHurt;
					num3 = TraceRt.WI((num2), (2080244831 ^ 0x70325563));
					goto IL_01f2;
				case 2:
					cLIP_TriggerPerformHurt.bStart = (byte)num2 != 0;
					colliderComponent = ((Entity)(unit)).GetComponent<ColliderComponent>();
					if (colliderComponent != null)
					{
						num = 3;
						continue;
					}
					goto IL_0060;
				case 1:
				{
					IActor actor2 = ((ActionClip)(clip)).actor;
					if (actor2 == null)
					{
						actor = actor2;
						num = 0;
					}
					else
					{
						actor = actor2;
						num = 7;
					}
					continue;
				}
				case 7:
					obj = ((IActor)(actor)).Parent();
					goto IL_01d6;
				case 12:
					unit = obj2 as Unit;
					if (unit != null)
					{
						num = 8;
						continue;
					}
					goto IL_019b;
				case 0:
					obj = null;
					goto IL_01d6;
				case 10:
					{
						((AActionClipHandler<CLIP_TriggerPerformHurt>)(this)).OnExit((CLIP_TriggerPerformHurt)(clip));
						return;
					}
					IL_01d6:
					obj2 = obj;
					num = 12;
					continue;
					IL_019b:
					num = 10;
					continue;
					IL_0060:
					num = 4;
					continue;
					IL_01f2:
					num2 = num3;
					cLIP_TriggerPerformHurt = cLIP_TriggerPerformHurt2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((258441694));
			goto IL_0172;
		}

		public override void OnRootDestroyed(CLIP_TriggerPerformHurt clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 9;
				goto IL_0008;
			}
			goto IL_0054;
			IL_0054:
			num = 8;
			goto IL_0008;
			IL_0008:
			int num3 = default;
			CLIP_TriggerPerformHurt cLIP_TriggerPerformHurt2 = default;
			SkillComponent skillComponent = default;
			Unit unit = default;
			IActor actor = default;
			ColliderComponent colliderComponent = default;
			object obj = default;
			while (true)
			{
				object obj2;
				CLIP_TriggerPerformHurt cLIP_TriggerPerformHurt;
				int num2;
				switch (num)
				{
				case 7:
					if (clip.oldSkill == null)
					{
						return;
					}
					num = 4;
					continue;
				case 10:
					obj2 = null;
					goto IL_01e2;
				case 2:
					cLIP_TriggerPerformHurt = clip;
					num2 = 0;
					if (TraceRt.On)
					{
						num3 = num2;
						cLIP_TriggerPerformHurt2 = cLIP_TriggerPerformHurt;
						num = 13;
						continue;
					}
					goto IL_01fe;
				case 13:
					cLIP_TriggerPerformHurt = cLIP_TriggerPerformHurt2;
					num2 = TraceRt.WI((num3), (ExprUtility.Multiply((244475647), (673274763))));
					goto IL_01fe;
				case 6:
					skillComponent = ((Entity)(((Unit)(unit)).RootUnit)).GetComponent<SkillComponent>();
					if (skillComponent != null)
					{
						num = 7;
						continue;
					}
					return;
				case 8:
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
						num = 12;
					}
					continue;
				}
				case 11:
					((ColliderComponent)(colliderComponent)).ClearPerformAttackColliders();
					goto IL_00cf;
				case 0:
					if (clip.bStart)
					{
						num = 2;
						continue;
					}
					goto IL_01a2;
				case 5:
					cLIP_TriggerPerformHurt2.bStart = (byte)num3 != 0;
					colliderComponent = ((Entity)(unit)).GetComponent<ColliderComponent>();
					if (colliderComponent != null)
					{
						num = 11;
						continue;
					}
					goto IL_00cf;
				case 4:
					((CSubSkill)(((SkillComponent)(skillComponent)).SubSkillConfigClone)).Copy((CSubSkill)(clip.oldSkill));
					goto IL_01a2;
				case 12:
					obj2 = ((IActor)(actor)).Parent();
					goto IL_01e2;
				case 1:
					unit = obj as Unit;
					if (unit != null)
					{
						num = 0;
						continue;
					}
					goto IL_01a2;
				case 3:
					{
						((AActionClipHandler<CLIP_TriggerPerformHurt>)(this)).OnRootDestroyed((CLIP_TriggerPerformHurt)(clip));
						return;
					}
					IL_01a2:
					num = 3;
					continue;
					IL_00cf:
					num = 6;
					continue;
					IL_01fe:
					num3 = num2;
					cLIP_TriggerPerformHurt2 = cLIP_TriggerPerformHurt;
					num = 5;
					continue;
					IL_01e2:
					obj = obj2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((532802755));
			goto IL_0054;
		}
	}
}
