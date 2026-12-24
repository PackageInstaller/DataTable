namespace VGame.FunctionView
{
	public class GuidedInteractionPanel : MonoBehaviour
	{
		[Unity.Collections.ReadOnly]
		public List<GuidedInteractionCompBase> AllGuidedInteractionComp = new List<GuidedInteractionCompBase>();

		private Canvas canvas;

		private void Start()
		{
						goto __obf_state_228_default;
			__obf_state_228_default:
				canvas = ((UnityEngine.Component)(this)).GetComponent<Canvas>();
				if ((UnityEngine.Object)(canvas) != (UnityEngine.Object)(null))
				{
					goto __obf_state_228_0;
				}
				goto IL_008b;
			__obf_state_228_0:
				((Canvas)(canvas)).worldCamera = (Camera)(((UICameraMgr)(UICameraMgr.Instance)).uiCamera);
				((Canvas)(canvas)).sortingOrder = (5999);
				goto IL_008b;
			__obf_state_228_1:
				{
					EventDispatcherComponent eventDispatcherComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_GuidedInteractionOnTrigger>)(new Action<Evt_GuidedInteractionOnTrigger>(OnGuidedInteractionOnTrigger)), (((byte)(0))) != 0);
					((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_FindGuidedInteractionButtonRect>)(new Action<Evt_FindGuidedInteractionButtonRect>(OnFindGuideButtonRect)), (((byte)(0))) != 0);
					return;
				}
			IL_008b:
				goto __obf_state_228_1;


		}

		private void OnDestroy()
		{
			EventDispatcherComponent eventDispatcherComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
			((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_GuidedInteractionOnTrigger>)(new Action<Evt_GuidedInteractionOnTrigger>(OnGuidedInteractionOnTrigger)));
			((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_FindGuidedInteractionButtonRect>)(new Action<Evt_FindGuidedInteractionButtonRect>(OnFindGuideButtonRect)));
		}

		private void OnFindGuideButtonRect(Evt_FindGuidedInteractionButtonRect evt)
		{
			if (evt == null)
			{
				return;
			}
			int num = 0;
			GuidedInteractionCompBase current = default;
			RectTransform rectTransform = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!((Behaviour)(this)).isActiveAndEnabled)
					{
						return;
					}
					num = 2;
					break;
				default:
					if ((UnityEngine.Object)(evt.Result) != (UnityEngine.Object)(null))
					{
						return;
					}
					num = 1;
					break;
				case 2:
				{
					List<GuidedInteractionCompBase>.Enumerator enumerator = AllGuidedInteractionComp.GetEnumerator();
					try
					{
						while (true)
						{
							num = 5;
							while (true)
							{
								switch (num)
								{
								default:
									current = enumerator.Current;
									if (!(UnityEngine.Object)(current) == (UnityEngine.Object)(null))
									{
										num = 0;
										continue;
									}
									break;
								case 0:
									if (((GameObject)(((UnityEngine.Component)(current)).gameObject)).activeInHierarchy)
									{
										num = 3;
										continue;
									}
									break;
								case 5:
									if (enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									return;
								case 3:
									rectTransform = ((Transform)(((UnityEngine.Component)(current)).transform)).Find((string)("SurroundCircle_1")) as RectTransform;
									if (!(UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null))
									{
										num = 2;
										continue;
									}
									break;
								case 2:
									if (((GameObject)(((UnityEngine.Component)(rectTransform)).gameObject)).activeInHierarchy)
									{
										num = 4;
										continue;
									}
									break;
								case 4:
									evt.Result = rectTransform;
									return;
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
			}
		}

		private void OnGuidedInteractionOnTrigger(Evt_GuidedInteractionOnTrigger obj)
		{
			UnityEngine.Object.Destroy((UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject));
		}

		public void SetSelectedIDs(List<int> hasChoicedIDs)
		{
			switch (0)
			{
			default:
			{
				List<int>.Enumerator enumerator = hasChoicedIDs.GetEnumerator();
				try
				{
					GuidedInteractionCompBase current2 = default;
					while (true)
					{
						switch (0)
						{
						}
						if (!enumerator.MoveNext())
						{
							return;
						}
						switch (0)
						{
						}
						int current = enumerator.Current;
						List<GuidedInteractionCompBase>.Enumerator enumerator2 = AllGuidedInteractionComp.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0087:
								int num = 2;
								while (true)
								{
									switch (num)
									{
									case 2:
										if (!enumerator2.MoveNext())
										{
											goto end_IL_0065;
										}
										num = 0;
										continue;
									default:
										current2 = enumerator2.Current;
										if (current2.CompId == current)
										{
											num = 1;
											continue;
										}
										break;
									case 1:
										((GameObject)(((UnityEngine.Component)(current2)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
										break;
									}
									goto IL_0087;
									continue;
									end_IL_0065:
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
								((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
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
		}
	}
}
