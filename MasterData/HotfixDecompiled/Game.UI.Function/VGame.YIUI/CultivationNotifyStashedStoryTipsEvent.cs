namespace VGame.YIUI
{
	[Event(SceneType.Client)]
	public class CultivationNotifyStashedStoryTipsEvent : AEvent<Evt_CultivationLogicStoryPlayStart>
	{
		protected unsafe override void Run(Scene scene, Evt_CultivationLogicStoryPlayStart evt)
		{
			int num = 1;
			List<System.Action> list = default;
			System.Action action = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((CultivationCacheComponent)(((CultivationComponent)(((Entity)(scene)).CultivationComp())).CacheComp())).TryGetStashedStoryTips((evt.LogicID), out list))
					{
						return;
					}
					break;
				case 0:
				{
					Log.LogInfo((string)("[Cultivation] 剧情 {0} 开始播放，显示延迟的提示"), (evt.LogicID));
					List<System.Action>.Enumerator enumerator = list.GetEnumerator();
					try
					{
						while (true)
						{
							num = 3;
							while (true)
							{
								switch (num)
								{
								case 3:
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 0;
									continue;
								default:
								{
									System.Action current = enumerator.Current;
									if (current == null)
									{
										action = current;
										num = 1;
									}
									else
									{
										action = current;
										num = 2;
									}
									continue;
								}
								case 1:
									break;
								case 2:
									action();
									break;
								}
								break;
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
				num = 0;
			}
		}
	}
}
