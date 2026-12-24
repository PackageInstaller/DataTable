namespace VGame.UniScript.Impl
{
	public class CLIP_OnChangeInputHandler : EventClipHandler<CLIP_OnChangeInput>
	{
		public override void OnEnter(CLIP_OnChangeInput clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_00e5;
			IL_00e5:
			num = 9;
			goto IL_000b;
			IL_000b:
			CLIP_OnChangeInput cLIP_OnChangeInput = default;
			int num2 = default;
			Unit unit = default;
			CLIP_OnChangeInput cLIP_OnChangeInput2 = default;
			int num3 = default;
			SkillComponent skillComponent = default;
			while (true)
			{
				CLIP_OnChangeInput cLIP_OnChangeInput4;
				int num5;
				CLIP_OnChangeInput cLIP_OnChangeInput3;
				int num4;
				switch (num)
				{
				case 9:
					if (((Timeline)((ActionClip)(clip)).root).Fail)
					{
						return;
					}
					num = 6;
					continue;
				case 2:
					cLIP_OnChangeInput4 = cLIP_OnChangeInput;
					num5 = TraceRt.WI((num2), (328695154));
					goto IL_01e2;
				case 6:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit != null)
					{
						num = 4;
						continue;
					}
					return;
				case 5:
					cLIP_OnChangeInput4 = clip;
					num5 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num2 = num5;
						cLIP_OnChangeInput = cLIP_OnChangeInput4;
						num = 2;
						continue;
					}
					goto IL_01e2;
				case 10:
					cLIP_OnChangeInput3 = cLIP_OnChangeInput2;
					num4 = TraceRt.WI((num3), (128656533));
					goto IL_01c5;
				case 7:
					skillComponent = ((Entity)(unit)).GetComponent<SkillComponent>();
					if (skillComponent != null)
					{
						num = 1;
						continue;
					}
					goto IL_0062;
				case 1:
					((SkillComponent)(skillComponent)).AddAbortInput((EInputKey)(19));
					cLIP_OnChangeInput3 = clip;
					num4 = 1;
					if (TraceRt.On)
					{
						num3 = num4;
						cLIP_OnChangeInput2 = cLIP_OnChangeInput3;
						num = 10;
						continue;
					}
					goto IL_01c5;
				case 4:
					if (!((Entity)(unit)).IsDisposed)
					{
						num = 7;
						continue;
					}
					return;
				case 8:
					cLIP_OnChangeInput2.bAdd = (byte)num3 != 0;
					goto IL_0062;
				case 3:
					{
						cLIP_OnChangeInput.bTriggered = (byte)num2 != 0;
						return;
					}
					IL_0062:
					num = 5;
					continue;
					IL_01c5:
					num3 = num4;
					cLIP_OnChangeInput2 = cLIP_OnChangeInput3;
					num = 8;
					continue;
					IL_01e2:
					num2 = num5;
					cLIP_OnChangeInput = cLIP_OnChangeInput4;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((-1522436249), (200565308))));
			goto IL_00e5;
		}

		public override void OnExit(CLIP_OnChangeInput clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_0050;
			IL_0050:
			num = 0;
			goto IL_000b;
			IL_000b:
			Unit unit = default;
			CLIP_OnChangeInput cLIP_OnChangeInput2 = default;
			int num3 = default;
			while (true)
			{
				CLIP_OnChangeInput cLIP_OnChangeInput;
				int num2;
				switch (num)
				{
				case 1:
					if (((Entity)(unit)).IsDisposed)
					{
						return;
					}
					num = 3;
					continue;
				case 6:
					cLIP_OnChangeInput2.bAdd = (byte)num3 != 0;
					return;
				case 0:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit == null)
					{
						return;
					}
					num = 1;
					continue;
				case 5:
					cLIP_OnChangeInput = cLIP_OnChangeInput2;
					num2 = TraceRt.WI((num3), (162768371));
					goto IL_0137;
				case 2:
					((SkillComponent)(((Entity)(unit)).GetComponent<SkillComponent>())).RemoveAbortInput((EInputKey)(ExprUtility.Add((-603827156), (603827175))));
					cLIP_OnChangeInput = clip;
					num2 = 0;
					if (TraceRt.On)
					{
						num3 = num2;
						cLIP_OnChangeInput2 = cLIP_OnChangeInput;
						num = 5;
						continue;
					}
					goto IL_0137;
				case 3:
					{
						if (clip.bAdd)
						{
							num = 2;
							continue;
						}
						return;
					}
					IL_0137:
					num3 = num2;
					cLIP_OnChangeInput2 = cLIP_OnChangeInput;
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((109229198));
			goto IL_0050;
		}

		public override void OnRootDestroyed(CLIP_OnChangeInput clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_0147;
			IL_0147:
			num = 5;
			goto IL_000b;
			IL_000b:
			Unit unit = default;
			int num3 = default;
			CLIP_OnChangeInput cLIP_OnChangeInput4 = default;
			CLIP_OnChangeInput cLIP_OnChangeInput2 = default;
			object obj2 = default;
			while (true)
			{
				CLIP_OnChangeInput cLIP_OnChangeInput3;
				int num2;
				CLIP_OnChangeInput cLIP_OnChangeInput;
				object obj;
				switch (num)
				{
				case 3:
					((SkillComponent)(((Entity)(unit)).GetComponent<SkillComponent>())).RemoveAbortInput((EInputKey)(19));
					cLIP_OnChangeInput3 = clip;
					num2 = 0;
					if (TraceRt.On)
					{
						num3 = num2;
						cLIP_OnChangeInput4 = cLIP_OnChangeInput3;
						num = 2;
						continue;
					}
					goto IL_0188;
				case 7:
					cLIP_OnChangeInput = cLIP_OnChangeInput2;
					obj = obj2;
					TraceRt.WO((obj), (ExprUtility.Xor((1243348483), (1323056483))));
					goto IL_016c;
				case 1:
					if (clip.bAdd)
					{
						num = 3;
						continue;
					}
					return;
				case 0:
					cLIP_OnChangeInput2.OnTriggerEvent = (Action<EventClip>)obj2;
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit != null)
					{
						num = 6;
						continue;
					}
					return;
				case 8:
					cLIP_OnChangeInput4.bAdd = (byte)num3 != 0;
					return;
				case 6:
					if (!((Entity)(unit)).IsDisposed)
					{
						num = 1;
						continue;
					}
					return;
				case 2:
					cLIP_OnChangeInput3 = cLIP_OnChangeInput4;
					num2 = TraceRt.WI((num3), (308905261));
					goto IL_0188;
				case 5:
					{
						cLIP_OnChangeInput = clip;
						obj = null;
						if (TraceRt.On)
						{
							obj2 = obj;
							cLIP_OnChangeInput2 = cLIP_OnChangeInput;
							num = 7;
							continue;
						}
						goto IL_016c;
					}
					IL_016c:
					obj2 = obj;
					cLIP_OnChangeInput2 = cLIP_OnChangeInput;
					num = 0;
					continue;
					IL_0188:
					num3 = num2;
					cLIP_OnChangeInput4 = cLIP_OnChangeInput3;
					num = 8;
					continue;
				}
				break;
			}
			TraceRt.E0((187866331));
			goto IL_0147;
		}
	}
}
