namespace VGame.Function
{
	[FriendOf(typeof(Story))]
	public sealed class StoryPreDisposeSystem : PreDisposeSystem<Story>
	{
		protected override void PreDispose(Story self)
		{
			int num = 2;
			TriggerGroupInfo triggerGroupInfo = default;
			int num3 = default;
			TriggerGraph current = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					triggerGroupInfo = ((Story)(self)).StoryInfo.triggerGroups[num3];
					if (triggerGroupInfo.enabled)
					{
						num = 1;
						break;
					}
					goto IL_01b9;
				case 0:
					num3 = 0;
					goto IL_01b0;
				default:
					((Story)(self)).IsDisposing = (((byte)(1))) != 0;
					((Story)(self)).OnStoryFinishReport = (Func<StoryFinishInfo, ETTask>)(null);
					((Story)(self)).OnStoryFinish = (Action<StoryFinishInfo>)(null);
					((Story)(self)).UnRegisterEvents();
					if (((Story)(self)).StoryInfo == null)
					{
						return;
					}
					num = 0;
					break;
				case 1:
					{
						List<TriggerGraph>.Enumerator enumerator = triggerGroupInfo.graphs.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0140:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_00d7;
										}
										num = 0;
										continue;
									default:
										current = enumerator.Current;
										if (current != null)
										{
											num = 2;
											continue;
										}
										break;
									case 2:
									{
										TriggerGraph triggerGraph = current;
										int num2 = 0;
										TraceRt.ViewEnter((5632135));
										((Graph)(triggerGraph)).Stop((((byte)num2)) != 0);
										TraceRt.ViewExit();
										break;
									}
									}
									goto IL_0140;
									continue;
									end_IL_00d7:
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
						goto IL_01b9;
					}
					IL_01c2:
					if (num3 < ((Story)(self)).StoryInfo.triggerGroups.Count)
					{
						num = 3;
						break;
					}
					return;
					IL_01b0:
					num = 0;
					goto IL_0186;
					IL_01b9:
					num = 1;
					goto IL_0186;
					IL_0186:
					switch (num)
					{
					case 0:
						goto IL_01c2;
					}
					num3 = ExprUtility.Add((num3), (1));
					goto IL_01b0;
				}
			}
		}
	}
}
