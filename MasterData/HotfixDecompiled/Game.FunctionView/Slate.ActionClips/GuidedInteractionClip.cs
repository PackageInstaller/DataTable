namespace Slate.ActionClips
{
	[Name("指引交互界面")]
	[Attachable(new System.Type[] { typeof(UITrack) })]
	public class GuidedInteractionClip : ActionClip, IDialogueStep, ICutscenePreload
	{
		[SerializeField]
		[HideInInspector]
		private string panelPath;

		[SerializeField]
		[HideInInspector]
		private int selectedDialogueIndex;

		private GameObject panelPrefab;

		private GameObject panelObj;

		public List<int> SelectedIDs;

		private bool _panelVisibleEventRegistered;

		protected override void OnEnter()
		{
			int num = 4;
			GuidedInteractionPanel guidedInteractionPanel = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = (string.IsNullOrEmpty(panelPath) ? 2 : 3);
					break;
				case 6:
					((Slate.IDirector)(((Slate.ActionClip)(this)).root)).Pause();
					panelPrefab = DialogueUtil.GetPreloadedAsset<GameObject>((string)(panelPath));
					num = ((!(UnityEngine.Object)(panelPrefab) == (UnityEngine.Object)(null)) ? 0 : 1);
					break;
				case 3:
					if ((UnityEngine.Object)(panelObj) != (UnityEngine.Object)(null))
					{
						return;
					}
					num = 6;
					break;
				case 1:
					Log.Error((string)("[Story][GuidedInteractionClip] Panel Prefab is null"));
					return;
				case 7:
					((GuidedInteractionPanel)(guidedInteractionPanel)).SetSelectedIDs((List<int>)(SelectedIDs));
					goto IL_0058;
				case 0:
				{
					panelObj = UnityEngine.Object.Instantiate((GameObject)(panelPrefab), (Transform)(((GameObject)(((Slate.IDirector)(((Slate.ActionClip)(this)).root)).context)).transform));
					GameObject gameObject = panelObj;
					Cutscene[] array = new Cutscene[2];
					array[0] = ((Slate.ActionClip)(this)).root as Cutscene;
					array[1] = ((Slate.ActionClip)(this)).parentCutscene as Cutscene;
					LobbyAvatarCameraGuideHold.HostGuidedInteractionPanel((GameObject)(gameObject), (array));
					((UnityEngine.Object)(panelObj)).hideFlags = (HideFlags)(52);
					guidedInteractionPanel = ((GameObject)(panelObj)).GetComponent<GuidedInteractionPanel>();
					if ((UnityEngine.Object)(guidedInteractionPanel) != (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					goto IL_0058;
				}
				case 2:
					Log.Error((string)("[Story][GuidedInteractionClip] Panel Path is empty"));
					return;
				case 5:
					{
						((GuidedInteractionClip)(this)).RegisterPanelVisibleEvent();
						((GuidedInteractionClip)(this)).ApplyDefaultVisible();
						Log.Info((string)(ZString.Format((string)("[Story][GuidedInteractionClip] Panel active: {0}"), ((((GameObject)(panelObj)).activeSelf ? ((byte)1) : ((byte)0))) != 0)));
						return;
					}
					IL_0058:
					num = 5;
					break;
				}
			}
		}

		public string GetPanelPath()
		{
			return panelPath;
		}

		public static void TryApplySelectedIDs(GuidedInteractionClip clip, List<int> ids)
		{
			GuidedInteractionPanel guidedInteractionPanel = default;
						goto __obf_state_0_default;
			__obf_state_0_4:
				if (ids.Count == 0)
				{
					return;
				}
				goto __obf_state_0_1;
			__obf_state_0_2:
				guidedInteractionPanel = ((GameObject)(clip.panelObj)).GetComponent<GuidedInteractionPanel>();
				if ((UnityEngine.Object)(guidedInteractionPanel) != (UnityEngine.Object)(null))
				{
					goto __obf_state_0_0;
				}
				return;
			__obf_state_0_1:
				clip.SelectedIDs = ids;
				if (!(UnityEngine.Object)(clip.panelObj) == (UnityEngine.Object)(null))
				{
					goto __obf_state_0_2;
				}
				return;
			__obf_state_0_default:
				if (!(UnityEngine.Object)(clip) == (UnityEngine.Object)(null) && ids != null)
				{
					goto __obf_state_0_4;
				}
				return;
			__obf_state_0_0:
				((GuidedInteractionPanel)(guidedInteractionPanel)).SetSelectedIDs((List<int>)(ids));
				return;


		}

		protected override void OnRootPreDisabled()
		{
			((GuidedInteractionClip)(this)).DestroyUiObj();
		}

		protected override void OnRootDestroyed()
		{
			((GuidedInteractionClip)(this)).DestroyUiObj();
		}

		private void DestroyUiObj()
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 2:
					UnityEngine.Object.Destroy((UnityEngine.Object)(panelObj));
					return;
				case 3:
					if ((UnityEngine.Object)(panelObj) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					return;
				case 5:
					LobbyAvatarCameraGuideHold.ReleaseGuidedInteractionPanel((GameObject)(panelObj));
					goto IL_002e;
				default:
					((GuidedInteractionClip)(this)).UnRegisterPanelVisibleEvent();
					if ((UnityEngine.Object)(panelObj) != (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_002e;
				case 1:
					num = (UnityEngine.Application.isPlaying ? 2 : 0);
					break;
				case 0:
					{
						UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(panelObj));
						return;
					}
					IL_002e:
					num = 3;
					break;
				}
			}
		}

		private void RegisterPanelVisibleEvent()
		{
			EventDispatcherComponent eventDispatcherComponent = default;
						goto __obf_state_1_default;
			__obf_state_1_3:
				if (_panelVisibleEventRegistered)
				{
					return;
				}
				goto __obf_state_1_1;
			__obf_state_1_1:
				eventDispatcherComponent = YIUIComponent.EventDispatcher;
				if (eventDispatcherComponent == null)
				{
					return;
				}
				goto __obf_state_1_0;
			__obf_state_1_default:
				if (UnityEngine.Application.isPlaying)
				{
					goto __obf_state_1_3;
				}
				return;
			__obf_state_1_0:
				((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_GuidedInteractionPanelVisible>)(new Action<Evt_GuidedInteractionPanelVisible>(OnLobbyStoryPanelVisible)), (((byte)(0))) != 0);
				_panelVisibleEventRegistered = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				return;


		}

		private void UnRegisterPanelVisibleEvent()
		{
			int num = 3;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = 0;
					break;
				case 2:
				{
					EventDispatcherComponent eventDispatcherComponent2 = YIUIComponent.EventDispatcher;
					if (eventDispatcherComponent2 == null)
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 1;
					}
					else
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 4;
					}
					break;
				}
				case 4:
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_GuidedInteractionPanelVisible>)(new Action<Evt_GuidedInteractionPanelVisible>(OnLobbyStoryPanelVisible)));
					goto case 1;
				default:
					if (!_panelVisibleEventRegistered)
					{
						return;
					}
					num = 2;
					break;
				case 0:
					_panelVisibleEventRegistered = (byte)(0) != 0;
					return;
				}
			}
		}

		private void OnLobbyStoryPanelVisible(Evt_GuidedInteractionPanelVisible evt)
		{
			if (evt == null)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(panelObj) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
				{
					bool flag = LobbyAvatarCameraGuideHold.ShouldShowPanel((GameObject)(panelObj), (Evt_GuidedInteractionPanelVisible)(evt));
					Log.Info((string)(ZString.Format((string)("[Story][GuidedInteractionClip] OnLobbyStoryPanelVisible : {0} slot:{1} -> {2}"), ((evt.Visible ? ((byte)1) : ((byte)0))) != 0, (evt.SlotIndex), ((flag ? ((byte)1) : ((byte)0))) != 0)));
					((GuidedInteractionClip)(this)).SetVisible(((flag ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				}
				num = 1;
			}
		}

		private void ApplyDefaultVisible()
		{
			bool? flag = default;
						goto __obf_state_2_default;
			__obf_state_2_3:
				if (!(UnityEngine.Object)(panelObj) == (UnityEngine.Object)(null))
				{
					goto __obf_state_2_1;
				}
				return;
			__obf_state_2_1:
				flag = LobbyAvatarCameraGuideHold.QueryInteractionPanelVisible((GameObject)(panelObj));
				if (flag.HasValue)
				{
					goto __obf_state_2_0;
				}
				return;
			__obf_state_2_0:
				((GuidedInteractionClip)(this)).SetVisible(((flag.Value ? ((byte)1) : ((byte)0))) != 0);
				return;
			__obf_state_2_default:
				if (!UnityEngine.Application.isPlaying)
				{
					return;
				}
				goto __obf_state_2_3;


		}

		private void SetVisible(bool visible)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(panelObj) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					((GameObject)(panelObj)).SetActive(((visible ? ((byte)1) : ((byte)0))) != 0);
					Log.Info((string)(ZString.Format((string)("[Story][GuidedInteractionClip] SetVisible: {0}"), ((visible ? ((byte)1) : ((byte)0))) != 0)));
					return;
				}
				num = 0;
			}
		}

		public float GetStepStartTime()
		{
			return ((Slate.ActionClip)(this)).startTime;
		}

		public int GetStepCfgID()
		{
			return 0;
		}

		public bool Skippable()
		{
			return (byte)(0) != 0;
		}

		public void GetDependencies(List<string> lstRes)
		{
						goto __obf_state_3_default;
			__obf_state_3_0:
				if (!lstRes.Contains(panelPath))
				{
					goto __obf_state_3_1;
				}
				return;
			__obf_state_3_default:
				if (!string.IsNullOrEmpty(panelPath))
				{
					goto __obf_state_3_0;
				}
				return;
			__obf_state_3_1:
				lstRes.Add(panelPath);
				return;


		}
	}
}
