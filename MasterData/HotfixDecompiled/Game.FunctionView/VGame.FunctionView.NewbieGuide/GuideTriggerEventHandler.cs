namespace VGame.FunctionView.NewbieGuide
{
	[FriendOf(typeof(DelayedNotificationComponent))]
	[Event(SceneType.Client)]
	public class GuideTriggerEventHandler : AEvent<Evt_NewbieGuideTrigger>
	{
		protected unsafe override void Run(Scene scene, Evt_NewbieGuideTrigger evt)
		{
			int num = (RuntimeSettings.NewbieGuideEnable ? 22 : 8);
			string text = default;
			SceneComponent sceneComponent = default;
			DelayedNotificationComponent delayedNotificationComponent = default;
			GuideNotificationData guideNotificationData2 = default;
			GuideIndexEntry guideIndexEntry = default;
			List<GuideIndexEntry> list = default;
			bool flag2 = default;
			ENotificationScopeType eNotificationScopeType = default;
			bool flag3 = default;
			TriggerContext triggerContext = default;
			bool flag = default;
			System.Action action3 = default;
			System.Action action2 = default;
			System.Action action = default;
			int num5 = default;
			object obj = default;
			int num2 = default;
			while (true)
			{
				int num4;
				int num3;
				object obj2;
				switch (num)
				{
				case 13:
					num4 = ((evt.Type == (EGuideTriggerType)2) ? 1 : 0);
					goto IL_07e7;
				case 42:
					num3 = 1;
					goto IL_083b;
				case 41:
					Log.Warning((string)("[新手引导][调试] GuideNotificationHandler 未登记到 Handlers——派发时会被丢弃！"));
					goto IL_06ed;
				case 6:
					if (GuideReplayTracker.IsInflight((string)(text)))
					{
						num = 33;
						break;
					}
					goto IL_01eb;
				case 22:
					sceneComponent = SceneUtil.SceneComponent();
					if (sceneComponent != null)
					{
						num = 29;
						break;
					}
					goto IL_0150;
				case 9:
				{
					bool flag4 = ((DelayedNotificationComponent)(delayedNotificationComponent)).Register((IDelayedNotificationData)(guideNotificationData2));
					Log.Info((string)(ZString.Format((string)("[新手引导][调试] 触发命中(独立入队) type:{0} guideId:{1} priority:{2} 候选数:{3} 注册成功:{4} 养成中:{5} 作用域:{6} 延后:{7}"), (EGuideTriggerType)((int)evt.Type), (guideIndexEntry.GuideId), (guideIndexEntry.Priority), (list.Count), ((flag4 ? ((byte)1) : ((byte)0))) != 0, ((flag2 ? ((byte)1) : ((byte)0))) != 0, (ENotificationScopeType)((int)eNotificationScopeType), ((flag3 ? ((byte)1) : ((byte)0))) != 0)));
					if (flag3)
					{
						return;
					}
					num = 34;
					break;
				}
				case 34:
					if (!delayedNotificationComponent.ScopeLocked)
					{
						num = 15;
						break;
					}
					goto IL_061d;
				case 16:
					if (!evt.IsReplay)
					{
						return;
					}
					num = 48;
					break;
				case 18:
					if (!evt.ForceTrigger)
					{
						num = 28;
						break;
					}
					goto IL_011a;
				case 21:
					obj2 = evt.Args.PanelOrViewName;
					goto IL_0811;
				case 14:
					GuideReplayTracker.Clear((string)(text));
					goto IL_036a;
				case 43:
					if (!evt.IsReplay)
					{
						num = 14;
						break;
					}
					goto IL_036a;
				case 4:
					if (evt.ForceTrigger)
					{
						goto IL_0244;
					}
					goto case 38;
				case 48:
					GuideReplayTracker.Clear((string)(text));
					return;
				case 40:
					list = ((GuideTriggerScheduler)(GuideTriggerService.Scheduler)).MatchCandidates((EGuideTriggerType)((int)evt.Type), in *(GuideTriggerArgs*)((UIntPtr)(&evt.Args)), (TriggerContext)(triggerContext));
					if (flag)
					{
						num = 1;
						break;
					}
					goto IL_0416;
				case 31:
					Log.Info((string)(ZString.Format((string)("[新手引导][调试] 作用域阻塞中，引导仅入队待解锁 type:{0} guideId:{1} 锁:{2} 派发中:{3}"), (EGuideTriggerType)((int)evt.Type), (guideIndexEntry.GuideId), ((delayedNotificationComponent.ScopeLocked ? ((byte)1) : ((byte)0))) != 0, ((delayedNotificationComponent.IsNotifying ? ((byte)1) : ((byte)0))) != 0)));
					return;
				case 12:
					GuideReplayTracker.RemoveTriggered((string)(text), (List<GuideIndexEntry>)(list));
					goto IL_0416;
				case 15:
					if (delayedNotificationComponent.IsNotifying)
					{
						goto IL_061d;
					}
					num = 46;
					break;
				case 51:
					num = 35;
					break;
				case 3:
					if (!evt.ForceCallComplete)
					{
						num = 4;
						break;
					}
					goto IL_0244;
				case 19:
					action3();
					return;
				case 37:
					flag = evt.Type == (EGuideTriggerType)2;
					if (!flag)
					{
						obj2 = null;
						goto IL_0811;
					}
					num = 21;
					break;
				case 5:
					delayedNotificationComponent = ((Entity)(YIUIComponent.ClientScene)).DelayedNotificationComp();
					if (delayedNotificationComponent != null)
					{
						num = 17;
						break;
					}
					return;
				case 2:
				{
					System.Action completeCallback3 = evt.CompleteCallback;
					if (completeCallback3 == null)
					{
						action3 = completeCallback3;
						num = 20;
					}
					else
					{
						action3 = completeCallback3;
						num = 19;
					}
					break;
				}
				case 39:
				{
					System.Action completeCallback2 = evt.CompleteCallback;
					if (completeCallback2 == null)
					{
						action2 = completeCallback2;
						num = 51;
					}
					else
					{
						action2 = completeCallback2;
						num = 44;
					}
					break;
				}
				case 47:
					action();
					goto case 38;
				case 30:
					if (((SceneComponent)(sceneComponent)).GetCurrentSceneType() == ESceneType.None)
					{
						return;
					}
					num = 5;
					break;
				case 38:
					num = 52;
					break;
				case 10:
					triggerContext = null;
					if (evt.CompleteCallback == null)
					{
						num = 18;
						break;
					}
					goto IL_011a;
				case 44:
					action2();
					goto case 51;
				case 35:
					Log.Info((string)(ZString.Format((string)("[新手引导] 界面打开触发仍在派发中，丢弃重复的全新触发 panel:{0}"), (string)(text))));
					return;
				case 0:
					flag3 = (byte)num5 != 0;
					num = ((GuideTriggerService.IsGuideRunning && !flag3) ? 3 : 10);
					break;
				case 36:
					text = (string)obj;
					if (flag)
					{
						num = 49;
						break;
					}
					goto IL_01eb;
				case 11:
					if (list.Count != 0)
					{
						num = 26;
						break;
					}
					goto IL_0205;
				case 17:
					num = (GuideTriggerService.IsGuideRunning ? 13 : 27);
					break;
				case 23:
					GuideReplayTracker.Clear((string)(evt.Args.PanelOrViewName));
					return;
				case 33:
					if (!evt.ForceCallComplete)
					{
						num = 7;
						break;
					}
					goto IL_0735;
				case 52:
					if (evt.IsReplay)
					{
						num = 50;
						break;
					}
					return;
				case 1:
					if (evt.IsReplay)
					{
						num = 12;
						break;
					}
					goto IL_0416;
				case 20:
					return;
				case 28:
					if (evt.ForceCallComplete)
					{
						goto IL_011a;
					}
					goto IL_0671;
				case 7:
					if (!evt.ForceTrigger)
					{
						goto case 51;
					}
					goto IL_0735;
				case 49:
					if (!evt.IsReplay)
					{
						num = 6;
						break;
					}
					goto IL_01eb;
				case 25:
				{
					System.Action completeCallback = evt.CompleteCallback;
					if (completeCallback == null)
					{
						action = completeCallback;
						num = 38;
					}
					else
					{
						action = completeCallback;
						num = 47;
					}
					break;
				}
				case 27:
					num4 = 0;
					goto IL_07e7;
				case 24:
					triggerContext = new TriggerContext
					{
						CompleteCallback = evt.CompleteCallback,
						ForceTrigger = evt.ForceTrigger,
						ForceCallComplete = evt.ForceCallComplete
					};
					goto IL_0671;
				default:
					if (!evt.ForceCallComplete)
					{
						num = 45;
						break;
					}
					goto IL_05df;
				case 26:
					guideIndexEntry = list[0];
					flag2 = ((SystemDomainComponent)(((Entity)(YIUIComponent.ClientScene)).SystemDomainComp())).IsDomainActive((ESystemDomainType)(2));
					if (flag2)
					{
						num3 = 2;
						goto IL_083b;
					}
					num = 42;
					break;
				case 45:
					if (!evt.ForceTrigger)
					{
						return;
					}
					goto IL_05df;
				case 29:
					if (((SceneComponent)(sceneComponent)).GetCurrentSceneType() == (ESceneType)2)
					{
						return;
					}
					goto IL_0150;
				case 50:
					if (evt.Type != (EGuideTriggerType)2)
					{
						return;
					}
					num = 23;
					break;
				case 32:
				{
					eNotificationScopeType = (ENotificationScopeType)num2;
					GuideNotificationData guideNotificationData = new GuideNotificationData(list, triggerContext);
					((DelayedNotificationData)(guideNotificationData)).ScopeType = (ENotificationScopeType)((int)eNotificationScopeType);
					guideNotificationData.TriggerType = evt.Type;
					guideNotificationData.TriggerArgs = evt.Args;
					guideNotificationData.TriggerAliveChecker = evt.TriggerAliveChecker;
					guideNotificationData2 = guideNotificationData;
					if (!delayedNotificationComponent.Handlers.ContainsKey(typeof(GuideNotificationData)))
					{
						num = 41;
						break;
					}
					goto IL_06ed;
				}
				case 46:
					{
						((DelayedNotificationComponent)(delayedNotificationComponent)).EnterOrResumeScope((ENotificationScopeType)((int)eNotificationScopeType));
						return;
					}
					IL_0416:
					if (list != null)
					{
						num = 11;
						break;
					}
					goto IL_0205;
					IL_05df:
					num = 2;
					break;
					IL_0205:
					if (!flag)
					{
						return;
					}
					num = 16;
					break;
					IL_01eb:
					if (flag)
					{
						num = 43;
						break;
					}
					goto IL_036a;
					IL_0671:
					num = 37;
					break;
					IL_0244:
					num = 25;
					break;
					IL_0735:
					num = 39;
					break;
					IL_07e7:
					num5 = num4;
					num = 0;
					break;
					IL_036a:
					num = 40;
					break;
					IL_0811:
					obj = obj2;
					num = 36;
					break;
					IL_011a:
					num = 24;
					break;
					IL_06ed:
					num = 9;
					break;
					IL_061d:
					num = 31;
					break;
					IL_083b:
					num2 = num3;
					num = 32;
					break;
					IL_0150:
					num = 30;
					break;
				}
			}
		}
	}
}
