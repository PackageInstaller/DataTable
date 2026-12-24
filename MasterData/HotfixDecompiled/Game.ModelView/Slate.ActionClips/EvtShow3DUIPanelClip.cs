namespace Slate.ActionClips
{
	[Name("派发事件/打开3D界面(Evt_Show3DUIPanel)")]
	[Attachable(new System.Type[] { typeof(EventTrack) })]
	public class EvtShow3DUIPanelClip : DispatchEventClip<Evt_Show3DUIPanel>
	{
		public string PanelName;

		public string PanelGoPath;

		public bool waitPanelClose = (byte)(1) != 0;

		public Vector2 canvasSize;

		public string CanvasTag = "WorldCanvas";

		public int ListenParam;

		public Vector3 canvasLocalPosition;

		public Quaternion canvasLocalRotation;

		private Canvas worldCanvas;

		protected override void Dispatch()
		{
			if (YIUIComponent.ClientScene == null)
			{
				return;
			}
			GameObject gameObject = default;
						goto __obf_state_573_default;
			__obf_state_573_0:
				((EvtShow3DUIPanelClip)(this)).SetupWorldCanvas((GameObject)(gameObject));
				EventParam.PanelName = PanelName;
				EventParam.TagName = CanvasTag;
				if (ET.Singleton<ET.EventSystem>.Instance != null)
				{
					goto __obf_state_573_2;
				}
				goto IL_0037;
			__obf_state_573_1:
				((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_ForumShowPopular>)(new Action<Evt_ForumShowPopular>(OnTriggerEvent)), (((byte)(0))) != 0);
				if (waitPanelClose)
				{
					goto __obf_state_573_4;
				}
				return;
			__obf_state_573_default:
				gameObject = ((EvtShow3DUIPanelClip)(this)).TryFindCharacterInScene();
				if (!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
				{
					goto __obf_state_573_0;
				}
				return;
			__obf_state_573_2:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					ET.Scene clientScene = YIUIComponent.ClientScene;
					Evt_Show3DUIPanel eventParam = EventParam;
					TraceRt.ViewEnter((ExprUtility.Multiply((-32618661), (1629733640))));
					ETTask eTTask = ((ET.EventSystem)(eventSystem)).PublishAsync((ET.Scene)(clientScene), (eventParam));
					TraceRt.ViewExit();
					((ETTask)(eTTask)).Coroutine();
					goto IL_0037;
				}
			__obf_state_573_4:
				{
					((Slate.IDirector)(((Slate.ActionClip)(this)).root)).Pause();
					return;
				}
			IL_0037:
				goto __obf_state_573_1;


		}

		public GameObject TryFindCharacterInScene()
		{
			Transform transform = default;
			Cutscene cutscene = default;
						goto __obf_state_574_default;
			__obf_state_574_5:
				if (!(UnityEngine.Object)(transform) == (UnityEngine.Object)(null))
				{
					goto __obf_state_574_2;
				}
				return null;
			__obf_state_574_6:
				cutscene = ((Slate.ActionClip)(this)).root as Cutscene;
				if (!(UnityEngine.Object)(cutscene) == (UnityEngine.Object)(null))
				{
					goto __obf_state_574_3;
				}
				goto IL_00cd;
			__obf_state_574_1:
				transform = ((Transform)(((GameObject)(cutscene.StoryScene)).transform)).Find((string)(PanelGoPath));
				if ((UnityEngine.Object)(transform) == (UnityEngine.Object)(null))
				{
					goto __obf_state_574_0;
				}
				goto IL_007c;
			__obf_state_574_3:
				if ((UnityEngine.Object)(cutscene.StoryScene) == (UnityEngine.Object)(null))
				{
					goto IL_00cd;
				}
				goto __obf_state_574_1;
			__obf_state_574_0:
				{
					int num2 = PanelGoPath.IndexOf((char)47);
					transform = ((Transform)(((GameObject)(cutscene.StoryScene)).transform)).Find((string)(PanelGoPath.Substring(num2 + (1))));
					goto IL_007c;
				}
			__obf_state_574_default:
				if (!string.IsNullOrEmpty(PanelGoPath))
				{
					goto __obf_state_574_6;
				}
				return null;
			__obf_state_574_2:
				{
					return ((UnityEngine.Component)(transform)).gameObject;
				}
			IL_007c:
				goto __obf_state_574_5;
			IL_00cd:
				return null;


		}

		private void SetupWorldCanvas(GameObject target)
		{
			DynamicCanvasComponent dynamicCanvasComponent = default;
						goto __obf_state_575_default;
			__obf_state_575_2:
				((Canvas)(worldCanvas)).renderMode = (RenderMode)(2);
				((Canvas)(worldCanvas)).worldCamera = (Camera)(Camera.main);
				((Canvas)(worldCanvas)).sortingOrder = (-1);
				((Transform)(((UnityEngine.Component)(worldCanvas)).transform)).SetParent((Transform)(((GameObject)(target)).transform), (((byte)(0))) != 0);
				((Transform)(((UnityEngine.Component)(worldCanvas)).transform)).localPosition = (canvasLocalPosition);
				((Transform)(((UnityEngine.Component)(worldCanvas)).transform)).localRotation = (canvasLocalRotation);
				((RectTransform)(((UnityEngine.Component)(worldCanvas)).GetComponent<RectTransform>())).sizeDelta = (canvasSize);
				dynamicCanvasComponent = ((UnityEngine.Component)(worldCanvas)).GetOrAddComponent<DynamicCanvasComponent>();
				if ((UnityEngine.Object)(dynamicCanvasComponent) != (UnityEngine.Object)(null))
				{
					goto __obf_state_575_1;
				}
				return;
			__obf_state_575_3:
				worldCanvas = ((EvtShow3DUIPanelClip)(this)).CreateWorldCanvas();
				goto IL_0134;
			__obf_state_575_default:
				if ((UnityEngine.Object)(worldCanvas) == (UnityEngine.Object)(null))
				{
					goto __obf_state_575_3;
				}
				goto IL_0134;
			__obf_state_575_1:
				{
					dynamicCanvasComponent.m_ShowPanels.Add(PanelName);
					return;
				}
			IL_0134:
				goto __obf_state_575_2;


		}

		private Canvas CreateWorldCanvas()
		{
			int num = 2;
			GameObject gameObject = default;
			Canvas canvas = default;
			while (true)
			{
				Canvas canvas2;
				switch (num)
				{
				default:
					gameObject = new GameObject("WorldSpaceCanvas");
					((GameObject)(gameObject)).tag = (string)(CanvasTag);
					canvas2 = ((GameObject)(gameObject)).AddComponent<Canvas>();
					((GameObject)(gameObject)).AddComponent<CanvasScaler>();
					((GameObject)(gameObject)).AddComponent<GraphicRaycaster>();
					if (YIUIComponent.ClientScene != null)
					{
						canvas = canvas2;
						num = 1;
						break;
					}
					goto IL_0095;
				case 1:
					canvas2 = canvas;
					(((Slate.ActionClip)(this)).root as Cutscene).ChangedCharacterDict.Add(gameObject, null);
					goto IL_0095;
				case 0:
					{
						return canvas;
					}
					IL_0095:
					canvas = canvas2;
					num = 0;
					break;
				}
			}
		}

		protected override void OnRootDestroyed()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					((Slate.ActionClip)(this)).OnRootDisabled();
					if (YIUIComponent.ClientScene != null)
					{
						break;
					}
					return;
				case 1:
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_ForumShowPopular>)(new Action<Evt_ForumShowPopular>(OnTriggerEvent)));
					return;
				}
				num = 1;
			}
		}

		private void OnTriggerEvent(Evt_ForumShowPopular pParam)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((Slate.IDirector)(((Slate.ActionClip)(this)).root)).Play();
					return;
				}
				if (pParam.p1 == ListenParam)
				{
					num = 1;
					continue;
				}
				return;
			}
		}
	}
}
