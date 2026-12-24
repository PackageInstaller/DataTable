namespace VGame.UniScript.Impl
{
	public class CLIP_ConditionalDeriveTemplateHandler : AActionClipHandler<CLIP_ConditionalDeriveTemplate>
	{
		public override void OnEnter(CLIP_ConditionalDeriveTemplate clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_0102;
			IL_0102:
			num = 4;
			goto IL_000b;
			IL_000b:
			Unit unit = default;
			List<int> list = default;
			int num4 = default;
			CLIP_ConditionalDeriveTemplate cLIP_ConditionalDeriveTemplate3 = default;
			BattleScriptComponent battleScriptComponent3 = default;
			int num2 = default;
			CLIP_ConditionalDeriveTemplate cLIP_ConditionalDeriveTemplate = default;
			BattleScriptComponent battleScriptComponent2 = default;
			while (true)
			{
				List<int> list2;
				switch (num)
				{
				case 6:
					if (!((Entity)(unit)).IsDisposed)
					{
						num = 2;
						continue;
					}
					return;
				case 0:
					list2 = list;
					TraceRt.WS((ExprUtility.Add((-1811051833), (1818068157))));
					goto IL_0119;
				case 4:
					if (((Timeline)((ActionClip)(clip)).root).Fail)
					{
						return;
					}
					num = 3;
					continue;
				case 3:
					unit = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit == null)
					{
						return;
					}
					num = 6;
					continue;
				case 2:
					list2 = clip.ConditionList;
					if (TraceRt.On)
					{
						list = list2;
						num = 0;
						continue;
					}
					goto IL_0119;
				case 1:
					{
						list.Clear();
						List<int>.Enumerator enumerator = clip.ConditionTemplateList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_014f:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_013f;
										}
										num = 0;
										continue;
									}
									_ = enumerator.Current;
									goto IL_014f;
									continue;
									end_IL_013f:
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
						num = 2;
						while (true)
						{
							BattleScriptComponent battleScriptComponent4;
							CLIP_ConditionalDeriveTemplate cLIP_ConditionalDeriveTemplate4;
							int num5;
							BattleScriptComponent battleScriptComponent;
							CLIP_ConditionalDeriveTemplate cLIP_ConditionalDeriveTemplate2;
							int num3;
							switch (num)
							{
							default:
								battleScriptComponent4 = ((Entity)(((Entity)(unit)).Domain)).GetComponent<BattleScriptComponent>();
								cLIP_ConditionalDeriveTemplate4 = clip;
								num5 = ((ActionClip)(clip)).ID;
								if (TraceRt.On)
								{
									num4 = num5;
									cLIP_ConditionalDeriveTemplate3 = cLIP_ConditionalDeriveTemplate4;
									battleScriptComponent3 = battleScriptComponent4;
									num = 1;
									break;
								}
								goto IL_025f;
							case 1:
								battleScriptComponent4 = battleScriptComponent3;
								cLIP_ConditionalDeriveTemplate4 = cLIP_ConditionalDeriveTemplate3;
								num5 = TraceRt.WI((num4), (172402104));
								goto IL_025f;
							case 4:
								battleScriptComponent = battleScriptComponent3;
								cLIP_ConditionalDeriveTemplate3.regID = num4;
								cLIP_ConditionalDeriveTemplate2 = clip;
								num3 = 1;
								if (TraceRt.On)
								{
									num2 = num3;
									cLIP_ConditionalDeriveTemplate = cLIP_ConditionalDeriveTemplate2;
									battleScriptComponent2 = battleScriptComponent;
									num = 0;
									break;
								}
								goto IL_0281;
							case 0:
								battleScriptComponent = battleScriptComponent2;
								cLIP_ConditionalDeriveTemplate2 = cLIP_ConditionalDeriveTemplate;
								num3 = TraceRt.WI((num2), (450252303));
								goto IL_0281;
							case 3:
								{
									cLIP_ConditionalDeriveTemplate.bInit = (byte)num2 != 0;
									return;
								}
								IL_025f:
								num4 = num5;
								cLIP_ConditionalDeriveTemplate3 = cLIP_ConditionalDeriveTemplate4;
								battleScriptComponent3 = battleScriptComponent4;
								num = 4;
								break;
								IL_0281:
								num2 = num3;
								cLIP_ConditionalDeriveTemplate = cLIP_ConditionalDeriveTemplate2;
								battleScriptComponent2 = battleScriptComponent;
								num = 3;
								break;
							}
						}
					}
					IL_0119:
					list = list2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((-49825889), (-357240605))));
			goto IL_0102;
		}

		public override void OnExit(CLIP_ConditionalDeriveTemplate clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_002b;
			IL_002b:
			num = 0;
			goto IL_000b;
			IL_000b:
			CLIP_ConditionalDeriveTemplate cLIP_ConditionalDeriveTemplate2 = default;
			int num3 = default;
			while (true)
			{
				CLIP_ConditionalDeriveTemplate cLIP_ConditionalDeriveTemplate;
				int num2;
				switch (num)
				{
				case 1:
					cLIP_ConditionalDeriveTemplate2.bInit = (byte)num3 != 0;
					goto IL_00cf;
				case 5:
					((Entity)(((Entity)(((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit)).Domain)).GetComponent<BattleScriptComponent>();
					cLIP_ConditionalDeriveTemplate = clip;
					num2 = 0;
					if (TraceRt.On)
					{
						num3 = num2;
						cLIP_ConditionalDeriveTemplate2 = cLIP_ConditionalDeriveTemplate;
						num = 3;
						continue;
					}
					goto IL_00f2;
				case 0:
					if (clip.bInit)
					{
						num = 5;
						continue;
					}
					goto IL_00cf;
				case 3:
					cLIP_ConditionalDeriveTemplate = cLIP_ConditionalDeriveTemplate2;
					num2 = TraceRt.WI((num3), (323117047));
					goto IL_00f2;
				case 2:
					{
						((AActionClipHandler<CLIP_ConditionalDeriveTemplate>)(this)).OnExit((CLIP_ConditionalDeriveTemplate)(clip));
						return;
					}
					IL_00cf:
					num = 2;
					continue;
					IL_00f2:
					num3 = num2;
					cLIP_ConditionalDeriveTemplate2 = cLIP_ConditionalDeriveTemplate;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((255869870));
			goto IL_002b;
		}

		public override void OnRootDestroyed(CLIP_ConditionalDeriveTemplate clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0059;
			IL_0059:
			num = 4;
			goto IL_0008;
			IL_0008:
			CLIP_ConditionalDeriveTemplate cLIP_ConditionalDeriveTemplate = default;
			int num2 = default;
			while (true)
			{
				CLIP_ConditionalDeriveTemplate cLIP_ConditionalDeriveTemplate2;
				int num3;
				switch (num)
				{
				case 2:
					cLIP_ConditionalDeriveTemplate2 = cLIP_ConditionalDeriveTemplate;
					num3 = TraceRt.WI((num2), (212786326));
					goto IL_00dd;
				case 4:
					if (clip.bInit)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					((Entity)(((Entity)(((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit)).Domain)).GetComponent<BattleScriptComponent>();
					cLIP_ConditionalDeriveTemplate2 = clip;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num2 = num3;
						cLIP_ConditionalDeriveTemplate = cLIP_ConditionalDeriveTemplate2;
						num = 2;
						continue;
					}
					goto IL_00dd;
				case 3:
					{
						cLIP_ConditionalDeriveTemplate.bInit = (byte)num2 != 0;
						return;
					}
					IL_00dd:
					num2 = num3;
					cLIP_ConditionalDeriveTemplate = cLIP_ConditionalDeriveTemplate2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((367875227));
			goto IL_0059;
		}
	}
}
