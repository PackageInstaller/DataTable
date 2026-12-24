namespace VGame.UniScript.Impl
{
	public class CLIP_ModifySubSkillParamHandler : AActionClipHandler<CLIP_ModifySubSkillParam>
	{
		public override void OnEnter(CLIP_ModifySubSkillParam clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_006f;
			IL_006f:
			num = 2;
			goto IL_0008;
			IL_0008:
			Unit unit = default;
			CLIP_ModifySubSkillParam cLIP_ModifySubSkillParam2 = default;
			int num3 = default;
			SkillComponent skillComponent = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				CLIP_ModifySubSkillParam cLIP_ModifySubSkillParam;
				int num2;
				switch (num)
				{
				case 0:
					obj = ((Entity)(unit)).GetComponent<SkillComponent>();
					goto IL_0116;
				case 6:
					cLIP_ModifySubSkillParam = cLIP_ModifySubSkillParam2;
					num2 = TraceRt.WI((num3), (5054036));
					goto IL_0108;
				case 5:
					skillComponent = (SkillComponent)obj2;
					if (skillComponent != null)
					{
						num = 4;
						continue;
					}
					return;
				case 3:
					cLIP_ModifySubSkillParam2.bEnter = (byte)num3 != 0;
					((CLIP_ModifySubSkillParam)(clip)).EnsureRuntimeState();
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit != null)
					{
						num = 0;
						continue;
					}
					obj = null;
					goto IL_0116;
				case 2:
					cLIP_ModifySubSkillParam = clip;
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (TraceRt.On)
					{
						num3 = num2;
						cLIP_ModifySubSkillParam2 = cLIP_ModifySubSkillParam;
						num = 6;
						continue;
					}
					goto IL_0108;
				case 4:
					{
						((CLIP_ModifySubSkillParam)(clip)).CalculateHitTime((Dictionary<int, bool>)(clip.hitTimeList));
						((CSubSkill)(clip.oldSkill)).Copy((CSubSkill)(((SkillComponent)(skillComponent)).SubSkillConfigClone));
						((CLIP_ModifySubSkillParam)(clip)).CopyEffectiveSubSkillTo((CSubSkill)(((SkillComponent)(skillComponent)).SubSkillConfigClone));
						CLIP_ModifySubSkillParamHandler.TrySetJumpText((CLIP_ModifySubSkillParam)(clip), (Unit)(unit));
						((Unit)(unit)).SetDmgType((((CSubSkill)(((SkillComponent)(skillComponent)).SubSkillConfigClone)).DmgType), (((byte)(1))) != 0);
						return;
					}
					IL_0108:
					num3 = num2;
					cLIP_ModifySubSkillParam2 = cLIP_ModifySubSkillParam;
					num = 3;
					continue;
					IL_0116:
					obj2 = obj;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((372935768));
			goto IL_006f;
		}

		public override void OnUpdate(CLIP_ModifySubSkillParam clip, FP time)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0092;
			IL_0092:
			num = 6;
			goto IL_0008;
			IL_0008:
			Dictionary<int, bool> dictionary2 = default;
			int num5 = default;
			int num4 = default;
			while (true)
			{
				Dictionary<int, bool> dictionary;
				int num2;
				int num3;
				switch (num)
				{
				case 0:
					if (clip.hitTimeList == null)
					{
						return;
					}
					num = 1;
					continue;
				case 6:
					if (clip.useAtkCollider)
					{
						num = 0;
						continue;
					}
					return;
				case 7:
					if (!clip.hitTimeList[((ActionClip)(clip)).frameIndex])
					{
						num = 5;
						continue;
					}
					return;
				case 4:
					dictionary2[num5] = (byte)num4 != 0;
					((CLIP_ModifySubSkillParamHandler)(this)).AddAtkBox((CLIP_ModifySubSkillParam)(clip));
					return;
				case 1:
					if (clip.hitTimeList.ContainsKey(((ActionClip)(clip)).frameIndex))
					{
						num = 7;
						continue;
					}
					return;
				case 2:
					dictionary = dictionary2;
					num2 = num5;
					num3 = num4;
					TraceRt.WS((463725179));
					goto IL_0170;
				case 5:
					{
						((IActor)(((ActionClip)(clip)).actor)).Parent();
						dictionary = clip.hitTimeList;
						num2 = ((ActionClip)(clip)).frameIndex;
						num3 = 1;
						if (TraceRt.On)
						{
							num4 = num3;
							num5 = num2;
							dictionary2 = dictionary;
							num = 2;
							continue;
						}
						goto IL_0170;
					}
					IL_0170:
					num4 = num3;
					num5 = num2;
					dictionary2 = dictionary;
					num = 4;
					continue;
				}
				break;
			}
			int num6 = 408674804;
			long serializedValue = time._serializedValue;
			TraceRt.E1((num6), ((int)(serializedValue ^ (serializedValue >> 32))));
			goto IL_0092;
		}

		public override void OnExit(CLIP_ModifySubSkillParam clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_0099;
			IL_0099:
			num = 4;
			goto IL_000b;
			IL_000b:
			CLIP_ModifySubSkillParam cLIP_ModifySubSkillParam = default;
			int num2 = default;
			while (true)
			{
				CLIP_ModifySubSkillParam cLIP_ModifySubSkillParam2;
				int num3;
				switch (num)
				{
				case 2:
					cLIP_ModifySubSkillParam.bEnter = (byte)num2 != 0;
					((CLIP_ModifySubSkillParamHandler)(this)).Clear((CLIP_ModifySubSkillParam)(clip));
					return;
				case 3:
					cLIP_ModifySubSkillParam2 = cLIP_ModifySubSkillParam;
					num3 = TraceRt.WI((num2), (106680228));
					goto IL_00b1;
				case 0:
					cLIP_ModifySubSkillParam2 = clip;
					num3 = 0;
					if (TraceRt.On)
					{
						num2 = num3;
						cLIP_ModifySubSkillParam = cLIP_ModifySubSkillParam2;
						num = 3;
						continue;
					}
					goto IL_00b1;
				case 4:
					{
						if (clip.bEnter)
						{
							num = 0;
							continue;
						}
						return;
					}
					IL_00b1:
					num2 = num3;
					cLIP_ModifySubSkillParam = cLIP_ModifySubSkillParam2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((468115316));
			goto IL_0099;
		}

		public override void OnRootDestroyed(CLIP_ModifySubSkillParam clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0032;
			IL_0032:
			num = 1;
			goto IL_0008;
			IL_0008:
			int num3 = default;
			CLIP_ModifySubSkillParam cLIP_ModifySubSkillParam2 = default;
			while (true)
			{
				CLIP_ModifySubSkillParam cLIP_ModifySubSkillParam;
				int num2;
				switch (num)
				{
				case 1:
					if (clip.bEnter)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					cLIP_ModifySubSkillParam = clip;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num3 = num2;
						cLIP_ModifySubSkillParam2 = cLIP_ModifySubSkillParam;
						num = 4;
						continue;
					}
					goto IL_00c6;
				case 2:
					cLIP_ModifySubSkillParam2.bEnter = (byte)num3 != 0;
					((CLIP_ModifySubSkillParamHandler)(this)).Clear((CLIP_ModifySubSkillParam)(clip));
					return;
				case 4:
					{
						cLIP_ModifySubSkillParam = cLIP_ModifySubSkillParam2;
						num2 = TraceRt.WI((num3), (ExprUtility.Xor((2028495078), (1838637275))));
						goto IL_00c6;
					}
					IL_00c6:
					num3 = num2;
					cLIP_ModifySubSkillParam2 = cLIP_ModifySubSkillParam;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((117501055));
			goto IL_0032;
		}

		private void Clear(CLIP_ModifySubSkillParam clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_00d8;
			IL_00d8:
			num = 6;
			goto IL_000b;
			IL_000b:
			Unit unit = default;
			SkillComponent skillComponent = default;
			object obj4 = default;
			object obj = default;
			while (true)
			{
				object obj2;
				object obj3;
				switch (num)
				{
				case 6:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit == null)
					{
						obj2 = null;
						goto IL_0105;
					}
					num = 7;
					continue;
				case 0:
					skillComponent = (SkillComponent)obj4;
					if (unit != null)
					{
						num = 3;
						continue;
					}
					obj3 = null;
					goto IL_0112;
				case 7:
					obj2 = ((Entity)(unit)).GetComponent<SkillComponent>();
					goto IL_0105;
				case 3:
					obj3 = ((Entity)(unit)).GetComponent<NumericComponent>();
					goto IL_0112;
				case 4:
					if (clip.oldSkill != null)
					{
						num = 2;
						continue;
					}
					return;
				case 5:
				{
					NumericComponent numericComponent = (NumericComponent)obj;
					if (skillComponent != null && numericComponent != null)
					{
						num = 4;
						continue;
					}
					return;
				}
				case 2:
					{
						((CSubSkill)(((SkillComponent)(skillComponent)).SubSkillConfigClone)).Copy((CSubSkill)(clip.oldSkill));
						((Unit)(unit)).SetDmgType((((CSubSkill)(((SkillComponent)(skillComponent)).SubSkillConfigClone)).DmgType), (((byte)(1))) != 0);
						CLIP_ModifySubSkillParamHandler.TryCancelJumpText((CLIP_ModifySubSkillParam)(clip), (Unit)(unit));
						return;
					}
					IL_0112:
					obj = obj3;
					num = 5;
					continue;
					IL_0105:
					obj4 = obj2;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((370594975), (-949844988))));
			goto IL_00d8;
		}

		private void AddAtkBox(CLIP_ModifySubSkillParam clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_007a;
			IL_007a:
			num = 2;
			goto IL_0008;
			IL_0008:
			Unit unit = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit != null)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					if (((Entity)(unit)).IsDisposed)
					{
						return;
					}
					num = 3;
					continue;
				case 3:
					((ColliderComponent)(((Entity)(unit)).GetComponent<ColliderComponent>())).SetAttackColliders((ColliderInfo)(clip.atkCollider));
					return;
				}
				break;
			}
			TraceRt.E0((85782691));
			goto IL_007a;
		}

		private static void TrySetJumpText(CLIP_ModifySubSkillParam clip, Unit unit)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!clip.enableSetJumpText || unit == null)
					{
						return;
					}
					num = 2;
					continue;
				case 2:
					if (((Entity)(unit)).IsDisposed)
					{
						return;
					}
					num = 0;
					continue;
				case 0:
					((AttackComponent)(((Entity)(unit)).GetComponent<AttackComponent>())).SetDamageJumpTextInfo((new DamageJumpTextInfo
					{
						JumpTextDurationType = clip.JumpTextDurationType,
						jumpTextDuration = clip.jumpTextDuration,
						jumpTextScale = clip.jumpTextScale,
						FollowTargetDuration = clip.FollowTargetDuration
					}));
					return;
				}
				break;
			}
			TraceRt.E0((450492828));
			goto IL_0020;
		}

		private static void TryCancelJumpText(CLIP_ModifySubSkillParam clip, Unit unit)
		{
						goto __obf_state_0_default;
			__obf_state_0_2:
				if (!((Entity)(unit)).IsDisposed)
				{
					goto __obf_state_0_0;
				}
				return;
			__obf_state_0_default:
				if (clip.enableSetJumpText && unit != null)
				{
					goto __obf_state_0_2;
				}
				return;
			__obf_state_0_0:
				((AttackComponent)(((Entity)(unit)).GetComponent<AttackComponent>())).CancelDamageJumpTextInfo();
				return;


		}
	}
}
