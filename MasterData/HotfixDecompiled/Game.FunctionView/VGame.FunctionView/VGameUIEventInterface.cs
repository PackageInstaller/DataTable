namespace VGame.FunctionView
{
	public class VGameUIEventInterface : YIUIEventInterface
	{
		public override void OnClosePanelStart(PanelInfo info)
		{
			if (info == null)
			{
				return;
			}
			int num = 2;
			BasePanel basePanel = default;
			EventDispatcherComponent eventDispatcherComponent2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Scene clientScene = YIUIComponent.ClientScene;
					OnClosePanelStart onClosePanelStart = new OnClosePanelStart
					{
						PanelName = ((PanelInfo)(info)).Name,
						IsNotFull = ((BasePanel)(basePanel)).PanelNotFull
					};
					TraceRt.ViewEnter((ExprUtility.Xor((1557580202), (1133444811))));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (onClosePanelStart));
					TraceRt.ViewExit();
					EventDispatcherComponent eventDispatcherComponent = YIUIComponent.EventDispatcher;
					if (eventDispatcherComponent == null)
					{
						eventDispatcherComponent2 = eventDispatcherComponent;
						num = 3;
					}
					else
					{
						eventDispatcherComponent2 = eventDispatcherComponent;
						num = 1;
					}
					break;
				}
				case 4:
					basePanel = ((PanelInfo)(info)).UIBasePanel;
					if (((BasePanel)(basePanel)).Layer == (EPanelLayer)3)
					{
						num = 0;
						break;
					}
					return;
				case 3:
					return;
				case 1:
					((EventDispatcherComponent)(eventDispatcherComponent2)).FireEvent((new OnClosePanelStart
					{
						PanelName = ((PanelInfo)(info)).Name,
						IsNotFull = ((BasePanel)(basePanel)).PanelNotFull
					}));
					return;
				default:
					if (((PanelInfo)(info)).UIBasePanel == null)
					{
						return;
					}
					num = 4;
					break;
				}
			}
		}

		public override void OnUIOpenTweenStart(BaseWindow panel)
		{
						goto __obf_state_342_default;
			__obf_state_342_3:
				if (!((BaseWindow)(panel)).WindowBanTween)
				{
					goto __obf_state_342_1;
				}
				goto IL_0035;
			__obf_state_342_1:
				GuideNodeLayerBlock.NotifyPanelBlockStarted((string)(((UIBase)(panel)).UIResName));
				goto IL_0035;
			__obf_state_342_default:
				if (((BaseWindow)(panel)).PlaySoundOnOpenTween)
				{
					goto __obf_state_342_4;
				}
				goto IL_00f7;
			__obf_state_342_0:
				if (!(panel is BaseView))
				{
					goto __obf_state_342_3;
				}
				goto IL_0035;
			__obf_state_342_4:
				{
					ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
					Scene clientScene2 = YIUIComponent.ClientScene;
					Evt_PlaySoundUIOpenTween evt_PlaySoundUIOpenTween = new Evt_PlaySoundUIOpenTween
					{
						Category = ((BaseWindow)(panel)).Category
					};
					TraceRt.ViewEnter((ExprUtility.Add((2082695605), (-2044870931))));
					((ET.EventSystem)(eventSystem2)).Publish((Scene)(clientScene2), (evt_PlaySoundUIOpenTween));
					TraceRt.ViewExit();
					goto IL_00f7;
				}
			__obf_state_342_5:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Scene clientScene = YIUIComponent.ClientScene;
					Evt_CloseTransitionUIPanels evt_CloseTransitionUIPanels = new Evt_CloseTransitionUIPanels
					{
						OpeningPanelName = ((UIBase)(panel)).UIResName
					};
					TraceRt.ViewEnter((ExprUtility.Multiply((265996035), (-1974776749))));
					ETTask eTTask = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(clientScene), (evt_CloseTransitionUIPanels));
					TraceRt.ViewExit();
					((ETTask)(eTTask)).Coroutine();
					return;
				}
			IL_0035:
				goto __obf_state_342_5;
			IL_00f7:
				goto __obf_state_342_0;


		}

		public override void OnUIOpenTweenAfter(BaseWindow panel)
		{
			int num = 2;
			Evt_NewbieGuideTrigger evt_NewbieGuideTrigger2 = default;
			ref Evt_NewbieGuideTrigger reference4 = default;
			Scene scene4 = default;
			ET.EventSystem eventSystem4 = default;
			EventDispatcherComponent eventDispatcherComponent4 = default;
			EventDispatcherComponent eventDispatcherComponent5 = default;
			ref Evt_UIOpenTweenFinished reference5 = default;
			EventDispatcherComponent eventDispatcherComponent9 = default;
			ref Evt_UIOpenTweenFinished reference9 = default;
			EventDispatcherComponent eventDispatcherComponent7 = default;
			ref Evt_UIOpenTweenFinished reference7 = default;
			object panelName = default;
			Evt_UIOpenTweenFinished evt_UIOpenTweenFinished = default;
			EventDispatcherComponent eventDispatcherComponent2 = default;
			ref Evt_UIOpenTweenFinished reference2 = default;
			object viewResName = default;
			ET.EventSystem eventSystem2 = default;
			Scene scene2 = default;
			ref Evt_NewbieGuideTrigger reference = default;
			object triggerAliveChecker = default;
			while (true)
			{
				EventDispatcherComponent eventDispatcherComponent6;
				ref Evt_UIOpenTweenFinished reference6;
				object obj2;
				EventDispatcherComponent eventDispatcherComponent8;
				ref Evt_UIOpenTweenFinished reference8;
				object obj3;
				ET.EventSystem eventSystem3;
				Scene scene3;
				ref Evt_NewbieGuideTrigger reference3;
				object obj;
				switch (num)
				{
				case 12:
				{
					ET.EventSystem eventSystem5 = ET.Singleton<ET.EventSystem>.Instance;
					Scene clientScene = YIUIComponent.ClientScene;
					evt_NewbieGuideTrigger2 = new Evt_NewbieGuideTrigger
					{
						Type = (EGuideTriggerType)2,
						Args = GuideTriggerArgs.ForUIOpenTweenFinished((string)(((UIBase)(panel)).UIResName), (string)(((UIBase)(panel)).UIPkgName))
					};
					if (!(panel is BaseView))
					{
						reference4 = ref evt_NewbieGuideTrigger2;
						scene4 = clientScene;
						eventSystem4 = eventSystem5;
						num = 0;
					}
					else
					{
						reference4 = ref evt_NewbieGuideTrigger2;
						scene4 = clientScene;
						eventSystem4 = eventSystem5;
						num = 5;
					}
					break;
				}
				default:
				{
					EventDispatcherComponent eventDispatcherComponent11 = YIUIComponent.EventDispatcher;
					if (eventDispatcherComponent11 == null)
					{
						eventDispatcherComponent4 = eventDispatcherComponent11;
						num = 10;
					}
					else
					{
						eventDispatcherComponent4 = eventDispatcherComponent11;
						num = 3;
					}
					break;
				}
				case 8:
					eventDispatcherComponent6 = eventDispatcherComponent5;
					reference6 = ref reference5;
					obj2 = null;
					goto IL_01b5;
				case 9:
					eventDispatcherComponent6 = eventDispatcherComponent5;
					reference6 = ref reference5;
					obj2 = ((UIBase)(panel)).UIResName;
					goto IL_01b5;
				case 4:
					eventDispatcherComponent8 = eventDispatcherComponent9;
					reference8 = ref reference9;
					obj3 = ((UIBase)(panel)).UIResName;
					goto IL_01e4;
				case 1:
				{
					EventDispatcherComponent eventDispatcherComponent10 = eventDispatcherComponent7;
					reference7.PanelName = (string)panelName;
					if (!(panel is BaseView))
					{
						reference9 = ref evt_UIOpenTweenFinished;
						eventDispatcherComponent9 = eventDispatcherComponent10;
						num = 6;
					}
					else
					{
						reference9 = ref evt_UIOpenTweenFinished;
						eventDispatcherComponent9 = eventDispatcherComponent10;
						num = 4;
					}
					break;
				}
				case 6:
					eventDispatcherComponent8 = eventDispatcherComponent9;
					reference8 = ref reference9;
					obj3 = null;
					goto IL_01e4;
				case 3:
				{
					EventDispatcherComponent eventDispatcherComponent3 = eventDispatcherComponent4;
					evt_UIOpenTweenFinished = default;
					if (!(panel is BaseView))
					{
						reference5 = ref evt_UIOpenTweenFinished;
						eventDispatcherComponent5 = eventDispatcherComponent3;
						num = 9;
					}
					else
					{
						reference5 = ref evt_UIOpenTweenFinished;
						eventDispatcherComponent5 = eventDispatcherComponent3;
						num = 8;
					}
					break;
				}
				case 0:
					eventSystem3 = eventSystem4;
					scene3 = scene4;
					reference3 = ref reference4;
					obj = VGameUIEventInterface.BuildPanelAliveChecker((string)(((UIBase)(panel)).UIResName));
					goto IL_0217;
				case 5:
					eventSystem3 = eventSystem4;
					scene3 = scene4;
					reference3 = ref reference4;
					obj = null;
					goto IL_0217;
				case 7:
				{
					EventDispatcherComponent eventDispatcherComponent = eventDispatcherComponent2;
					reference2.ViewResName = (string)viewResName;
					((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((evt_UIOpenTweenFinished));
					goto case 10;
				}
				case 10:
					num = 12;
					break;
				case 11:
					{
						ET.EventSystem eventSystem = eventSystem2;
						Scene scene = scene2;
						reference.TriggerAliveChecker = (Func<bool>)triggerAliveChecker;
						Evt_NewbieGuideTrigger evt_NewbieGuideTrigger = evt_NewbieGuideTrigger2;
						TraceRt.ViewEnter((367354731));
						((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_NewbieGuideTrigger));
						TraceRt.ViewExit();
						return;
					}
					IL_0217:
					triggerAliveChecker = obj;
					reference = ref reference3;
					scene2 = scene3;
					eventSystem2 = eventSystem3;
					num = 11;
					break;
					IL_01b5:
					panelName = obj2;
					reference7 = ref reference6;
					eventDispatcherComponent7 = eventDispatcherComponent6;
					num = 1;
					break;
					IL_01e4:
					viewResName = obj3;
					reference2 = ref reference8;
					eventDispatcherComponent2 = eventDispatcherComponent8;
					num = 7;
					break;
				}
			}
		}

		private static Func<bool> BuildPanelAliveChecker(string panelName)
		{
			return () =>
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((YIUIFramework.Singleton<PanelMgr>.Inst != null) ? 0 : 1);
						break;
					case 0:
						return ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).HasOpened((string)(panelName), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					case 1:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
				}
			};
		}

		public override void OnUICloseTweenStart(BaseWindow panel)
		{
						goto __obf_state_343_default;
			__obf_state_343_0:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Scene clientScene = YIUIComponent.ClientScene;
					Evt_PlaySoundUICloseTween evt_PlaySoundUICloseTween = new Evt_PlaySoundUICloseTween
					{
						Category = ((BaseWindow)(panel)).Category
					};
					TraceRt.ViewEnter((81537841));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_PlaySoundUICloseTween));
					TraceRt.ViewExit();
					return;
				}
			__obf_state_343_default:
				if (((BaseWindow)(panel)).PlaySoundOnOpenTween)
				{
					goto __obf_state_343_0;
				}
				return;


		}

		public override void OnUICloseTweenAfter(BaseWindow panel)
		{
			int num = 6;
			EventDispatcherComponent eventDispatcherComponent10 = default;
			ref Evt_UICloseTweenFinished reference6 = default;
			EventDispatcherComponent eventDispatcherComponent5 = default;
			ref Evt_UICloseTweenFinished reference4 = default;
			object panelName = default;
			Evt_UICloseTweenFinished evt_UICloseTweenFinished = default;
			EventDispatcherComponent eventDispatcherComponent7 = default;
			ref Evt_UICloseTweenFinished reference3 = default;
			EventDispatcherComponent eventDispatcherComponent4 = default;
			EventDispatcherComponent eventDispatcherComponent2 = default;
			ref Evt_UICloseTweenFinished reference = default;
			object viewResName = default;
			while (true)
			{
				EventDispatcherComponent eventDispatcherComponent8;
				ref Evt_UICloseTweenFinished reference5;
				object obj2;
				EventDispatcherComponent eventDispatcherComponent3;
				ref Evt_UICloseTweenFinished reference2;
				object obj;
				switch (num)
				{
				case 2:
					eventDispatcherComponent8 = eventDispatcherComponent10;
					reference5 = ref reference6;
					obj2 = null;
					goto IL_013e;
				case 8:
				{
					EventDispatcherComponent eventDispatcherComponent9 = eventDispatcherComponent5;
					reference4.PanelName = (string)panelName;
					if (!(panel is BaseView))
					{
						reference6 = ref evt_UICloseTweenFinished;
						eventDispatcherComponent10 = eventDispatcherComponent9;
						num = 2;
					}
					else
					{
						reference6 = ref evt_UICloseTweenFinished;
						eventDispatcherComponent10 = eventDispatcherComponent9;
						num = 9;
					}
					break;
				}
				default:
				{
					EventDispatcherComponent eventDispatcherComponent11 = YIUIComponent.EventDispatcher;
					if (eventDispatcherComponent11 == null)
					{
						eventDispatcherComponent7 = eventDispatcherComponent11;
						num = 0;
					}
					else
					{
						eventDispatcherComponent7 = eventDispatcherComponent11;
						num = 1;
					}
					break;
				}
				case 0:
					num = 7;
					break;
				case 9:
					eventDispatcherComponent8 = eventDispatcherComponent10;
					reference5 = ref reference6;
					obj2 = ((UIBase)(panel)).UIResName;
					goto IL_013e;
				case 1:
				{
					EventDispatcherComponent eventDispatcherComponent6 = eventDispatcherComponent7;
					evt_UICloseTweenFinished = default;
					if (!(panel is BaseView))
					{
						reference3 = ref evt_UICloseTweenFinished;
						eventDispatcherComponent4 = eventDispatcherComponent6;
						num = 4;
					}
					else
					{
						reference3 = ref evt_UICloseTweenFinished;
						eventDispatcherComponent4 = eventDispatcherComponent6;
						num = 3;
					}
					break;
				}
				case 3:
					eventDispatcherComponent3 = eventDispatcherComponent4;
					reference2 = ref reference3;
					obj = null;
					goto IL_010f;
				case 4:
					eventDispatcherComponent3 = eventDispatcherComponent4;
					reference2 = ref reference3;
					obj = ((UIBase)(panel)).UIResName;
					goto IL_010f;
				case 5:
				{
					EventDispatcherComponent eventDispatcherComponent = eventDispatcherComponent2;
					reference.ViewResName = (string)viewResName;
					((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((evt_UICloseTweenFinished));
					goto case 0;
				}
				case 7:
					{
						ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
						Scene clientScene = YIUIComponent.ClientScene;
						Evt_NewbieGuideTrigger evt_NewbieGuideTrigger = new Evt_NewbieGuideTrigger
						{
							Type = (EGuideTriggerType)5,
							Args = GuideTriggerArgs.ForUICloseTweenFinished((string)(((UIBase)(panel)).UIResName), (string)(((UIBase)(panel)).UIPkgName))
						};
						TraceRt.ViewEnter((56422131));
						((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_NewbieGuideTrigger));
						TraceRt.ViewExit();
						return;
					}
					IL_010f:
					panelName = obj;
					reference4 = ref reference2;
					eventDispatcherComponent5 = eventDispatcherComponent3;
					num = 8;
					break;
					IL_013e:
					viewResName = obj2;
					reference = ref reference5;
					eventDispatcherComponent2 = eventDispatcherComponent8;
					num = 5;
					break;
				}
			}
		}

		public override void OnOpenPanelStart(PanelInfo info)
		{
			if (info == null)
			{
				return;
			}
			bool isNotFull = default;
						goto __obf_state_344_default;
			__obf_state_344_0:
				{
					BasePanel basePanel = ((PanelInfo)(info)).UIBasePanel;
					isNotFull = ((BasePanel)(basePanel)).PanelNotFull;
					if (((BasePanel)(basePanel)).Layer == (EPanelLayer)3)
					{
						goto __obf_state_344_2;
					}
					return;
				}
			__obf_state_344_2:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Scene clientScene = YIUIComponent.ClientScene;
					OnOpenPanelStart onOpenPanelStart = new OnOpenPanelStart
					{
						PanelName = ((PanelInfo)(info)).Name,
						IsNotFull = isNotFull
					};
					TraceRt.ViewEnter((ExprUtility.Multiply((272007097), (-1240716521))));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (onOpenPanelStart));
					TraceRt.ViewExit();
					return;
				}
			__obf_state_344_default:
				if (((PanelInfo)(info)).UIBasePanel == null)
				{
					return;
				}
				goto __obf_state_344_0;


		}

		public override void OnOpenPanelAfter(PanelInfo info)
		{
			if (info == null)
			{
				return;
			}
			bool isNotFull = default;
						goto __obf_state_345_default;
			__obf_state_345_3:
				{
					ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
					Scene clientScene2 = YIUIComponent.ClientScene;
					OnOpenPanelAfter onOpenPanelAfter = new OnOpenPanelAfter
					{
						PanelName = ((PanelInfo)(info)).Name,
						IsNotFull = isNotFull
					};
					TraceRt.ViewEnter((489980273));
					((ET.EventSystem)(eventSystem2)).Publish((Scene)(clientScene2), (onOpenPanelAfter));
					TraceRt.ViewExit();
					goto IL_00d8;
				}
			__obf_state_345_default:
				if (((PanelInfo)(info)).UIBasePanel == null)
				{
					return;
				}
				goto __obf_state_345_2;
			__obf_state_345_2:
				{
					BasePanel basePanel = ((PanelInfo)(info)).UIBasePanel;
					isNotFull = ((BasePanel)(basePanel)).PanelNotFull;
					if (((BasePanel)(basePanel)).Layer == (EPanelLayer)3)
					{
						goto __obf_state_345_3;
					}
					goto IL_00d8;
				}
			__obf_state_345_1:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Scene clientScene = YIUIComponent.ClientScene;
					Evt_OpenPanelNumberLog evt_OpenPanelNumberLog = new Evt_OpenPanelNumberLog
					{
						PanelName = ((PanelInfo)(info)).Name
					};
					TraceRt.ViewEnter((399316246));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_OpenPanelNumberLog));
					TraceRt.ViewExit();
					return;
				}
			IL_00d8:
				goto __obf_state_345_1;


		}

		public override void PlaySound(int btnAudioId)
		{
			((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((btnAudioId), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
		}

		public override void PublishUIAnimFrameEvent(string eventName)
		{
			int num = 0;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 1:
					((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((new Evt_UIAnimFrame
					{
						EventName = eventName
					}));
					return;
				}
				EventDispatcherComponent eventDispatcherComponent2 = YIUIComponent.EventDispatcher;
				if (eventDispatcherComponent2 == null)
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 2;
				}
				else
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 1;
				}
			}
		}
	}
}
