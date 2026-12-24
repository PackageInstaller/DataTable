namespace Slate.ActionClips
{
	[Name("打开界面")]
	[Attachable(new System.Type[] { typeof(UITrack) })]
	public class OpenPanelClip : ActionClip
	{
		public string PanelName = "ScreenMaskPanel";

		public List<string> PanelParam;

		public string ListenEventName = string.Empty;

		public bool CloseUIOnDestory = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public bool CloseUIOnNextCutscene;

		protected override void OnEnter()
		{
			int num = 2;
			float result = default;
			float result2 = default;
			Color color = default;
			while (true)
			{
				Color color2;
				switch (num)
				{
				case 9:
					float.TryParse(PanelParam[0], out result);
					float.TryParse(PanelParam[1], out result2);
					if (PanelParam.Count >= 3)
					{
						num = 5;
						break;
					}
					goto IL_01cb;
				case 7:
				{
					ET.EventSystem eventSystem3 = ET.Singleton<ET.EventSystem>.Instance;
					ET.Scene clientScene3 = YIUIComponent.ClientScene;
					Evt_CloseTransitionUIPanels evt_CloseTransitionUIPanels = new Evt_CloseTransitionUIPanels
					{
						OpeningPanelName = PanelName
					};
					TraceRt.ViewEnter((40283569));
					ETTask eTTask3 = ((ET.EventSystem)(eventSystem3)).PublishAsync((ET.Scene)(clientScene3), (evt_CloseTransitionUIPanels));
					TraceRt.ViewExit();
					((ETTask)(eTTask3)).Coroutine();
					goto IL_03e0;
				}
				case 3:
					((Slate.IDirector)(((Slate.ActionClip)(this)).root)).Pause();
					return;
				case 4:
				{
					ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
					ET.Scene clientScene2 = YIUIComponent.ClientScene;
					Evt_ShowUIPanel<List<string>> evt_ShowUIPanel2 = new Evt_ShowUIPanel<List<string>>
					{
						PanelName = PanelName,
						p1 = PanelParam
					};
					TraceRt.ViewEnter((240974150));
					ETTask eTTask2 = ((ET.EventSystem)(eventSystem2)).PublishAsync((ET.Scene)(clientScene2), (evt_ShowUIPanel2));
					TraceRt.ViewExit();
					((ETTask)(eTTask2)).Coroutine();
					goto IL_03c8;
				}
				case 13:
				{
					Color p = color;
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					ET.Scene clientScene = YIUIComponent.ClientScene;
					Evt_ShowUIPanel<Color, float, float, float, bool> evt_ShowUIPanel = new Evt_ShowUIPanel<Color, float, float, float, bool>
					{
						PanelName = PanelName,
						p1 = p,
						p2 = result,
						p3 = 1913848805,
						p4 = result2,
						p5 = ((byte)(0) != 0)
					};
					TraceRt.ViewEnter((477541891));
					ETTask eTTask = ((ET.EventSystem)(eventSystem)).PublishAsync((ET.Scene)(clientScene), (evt_ShowUIPanel));
					TraceRt.ViewExit();
					((ETTask)(eTTask)).Coroutine();
					goto IL_03c8;
				}
				case 0:
					if (!string.IsNullOrWhiteSpace(PanelName))
					{
						num = 10;
						break;
					}
					goto IL_03e0;
				case 5:
					if (PanelParam[2].ToLower() == "white")
					{
						color2 = Color.white;
						goto IL_0461;
					}
					goto IL_01cb;
				case 12:
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_TriggerOpenPanelClip>)(new Action<Evt_TriggerOpenPanelClip>(OnTriggerEvent)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_0113;
				case 1:
					if (PanelName == "ScreenTransitionPanel")
					{
						num = 15;
						break;
					}
					goto IL_02cd;
				case 8:
				{
					ET.EventSystem eventSystem4 = ET.Singleton<ET.EventSystem>.Instance;
					ET.Scene clientScene4 = YIUIComponent.ClientScene;
					Evt_ShowUIPanel evt_ShowUIPanel3 = new Evt_ShowUIPanel
					{
						PanelName = PanelName
					};
					TraceRt.ViewEnter((ExprUtility.Xor((704277809), (897392527))));
					ETTask eTTask4 = ((ET.EventSystem)(eventSystem4)).PublishAsync((ET.Scene)(clientScene4), (evt_ShowUIPanel3));
					TraceRt.ViewExit();
					((ETTask)(eTTask4)).Coroutine();
					goto IL_03c8;
				}
				case 10:
					if (PanelParam != null)
					{
						num = 6;
						break;
					}
					goto IL_03d4;
				case 6:
					if (PanelParam.Count == 0)
					{
						goto IL_03d4;
					}
					num = 1;
					break;
				case 14:
					color2 = Color.black;
					goto IL_0461;
				case 15:
					if (PanelParam.Count >= 2)
					{
						num = 9;
						break;
					}
					goto IL_02cd;
				default:
					((Slate.ActionClip)(this)).OnEnter();
					if (ET.Singleton<ET.EventSystem>.Instance != null && YIUIComponent.ClientScene != null)
					{
						num = 0;
						break;
					}
					goto IL_03e0;
				case 11:
					{
						if (!string.IsNullOrWhiteSpace(ListenEventName))
						{
							num = 3;
							break;
						}
						return;
					}
					IL_03c8:
					num = 7;
					break;
					IL_03e0:
					if (YIUIComponent.ClientScene != null)
					{
						num = 12;
						break;
					}
					goto IL_0113;
					IL_03d4:
					num = 8;
					break;
					IL_01cb:
					num = 14;
					break;
					IL_02cd:
					num = 4;
					break;
					IL_0113:
					num = 11;
					break;
					IL_0461:
					color = color2;
					num = 13;
					break;
				}
			}
		}

		protected override void OnRootDestroyed()
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!string.IsNullOrWhiteSpace(PanelName))
					{
						num = 4;
						break;
					}
					goto IL_0130;
				case 1:
					if (CloseUIOnDestory)
					{
						num = 5;
						break;
					}
					goto IL_0130;
				default:
					((Slate.ActionClip)(this)).OnRootDisabled();
					num = ((!CloseUIOnNextCutscene) ? 1 : 2);
					break;
				case 4:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					ET.Scene clientScene = YIUIComponent.ClientScene;
					Evt_CloseUIPanel evt_CloseUIPanel = new Evt_CloseUIPanel
					{
						PanelName = PanelName
					};
					TraceRt.ViewEnter((269948615));
					ETTask eTTask = ((ET.EventSystem)(eventSystem)).PublishAsync((ET.Scene)(clientScene), (evt_CloseUIPanel));
					TraceRt.ViewExit();
					((ETTask)(eTTask)).Coroutine();
					goto IL_0130;
				}
				case 2:
				{
					string panelNameCopy = PanelName;
					DialogueUtil.SetCutscenePreExecutionAction((Action)((Action)(() =>
					{
												goto __obf_state_586_default;
						__obf_state_586_default:
							if (ET.Singleton<ET.EventSystem>.Instance == null || YIUIComponent.ClientScene == null)
							{
								return;
							}
							goto __obf_state_586_1;
						__obf_state_586_0:
							{
								ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
								ET.Scene clientScene2 = YIUIComponent.ClientScene;
								Evt_CloseUIPanel evt_CloseUIPanel2 = new Evt_CloseUIPanel
								{
									PanelName = panelNameCopy
								};
								TraceRt.ViewEnter((499177090));
								ETTask eTTask2 = ((ET.EventSystem)(eventSystem2)).PublishAsync((ET.Scene)(clientScene2), (evt_CloseUIPanel2));
								TraceRt.ViewExit();
								((ETTask)(eTTask2)).Coroutine();
								return;
							}
						__obf_state_586_1:
							if (string.IsNullOrWhiteSpace(panelNameCopy))
							{
								return;
							}
							goto __obf_state_586_0;


					})));
					goto IL_0130;
				}
				case 5:
					if (ET.Singleton<ET.EventSystem>.Instance != null && YIUIComponent.ClientScene != null)
					{
						num = 0;
						break;
					}
					goto IL_0130;
				case 6:
					{
						((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_TriggerOpenPanelClip>)(new Action<Evt_TriggerOpenPanelClip>(OnTriggerEvent)));
						return;
					}
					IL_0130:
					if (YIUIComponent.ClientScene != null)
					{
						num = 6;
						break;
					}
					return;
				}
			}
		}

		private void OnTriggerEvent(Evt_TriggerOpenPanelClip pParam)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((Slate.IDirector)(((Slate.ActionClip)(this)).root)).Resume();
					return;
				}
				if (pParam.TriggerParam == ListenEventName)
				{
					num = 0;
					continue;
				}
				return;
			}
		}
	}
}
