namespace VGame.UniScript.Impl
{
	public class CLIP_OnConditionTrueHandler : EventClipHandler<CLIP_OnConditionTrue>
	{
		public override void OnUpdate(CLIP_OnConditionTrue clip, FP time)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0009;
			}
			goto IL_0094;
			IL_0094:
			num = 0;
			goto IL_0009;
			IL_0009:
			Unit unit = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					unit = ((SerializableUnit)(((ActionClip)(clip)).actor as SerializableUnit)).Unit;
					if (clip.checkMode == ConditionList.ConditionsCheckMode.AllTrueRequired)
					{
						goto IL_001e;
					}
					num = 0;
					goto IL_0141;
				case 1:
					{
						List<ConditionTask>.Enumerator enumerator = clip.conditionList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00cb:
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
										goto end_IL_00b5;
									}
									ConditionTask current = enumerator.Current;
									if (!((ConditionTask)(current)).CheckOnce((IUniAgent)(unit), (IBlackboard)(((Task)(current)).ownerSystemBlackboard)))
									{
										return;
									}
									goto IL_00cb;
									continue;
									end_IL_00b5:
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
						goto IL_0141;
					}
					IL_0141:
					switch (num)
					{
					default:
						((EventClip)(clip)).Trigger();
						break;
					case 0:
					{
						List<ConditionTask>.Enumerator enumerator = clip.conditionList.GetEnumerator();
						try
						{
							while (true)
							{
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 2:
										if (!enumerator.MoveNext())
										{
											return;
										}
										num = 0;
										continue;
									case 1:
										((EventClip)(clip)).Trigger();
										return;
									}
									ConditionTask current2 = enumerator.Current;
									if (!((ConditionTask)(current2)).CheckOnce((IUniAgent)(unit), (IBlackboard)(((Task)(current2)).ownerSystemBlackboard)))
									{
										break;
									}
									num = 1;
								}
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
					}
					return;
				}
				break;
				IL_001e:
				num = 1;
			}
			int num2 = 238206632;
			long serializedValue = time._serializedValue;
			TraceRt.E1((num2), ((int)ExprUtility.Xor((serializedValue), (ExprUtility.ShiftRight((serializedValue), (32))))));
			goto IL_0094;
		}
	}
}
