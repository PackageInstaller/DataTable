namespace VGame.ModelView
{
	[ComponentOf(typeof(UnitView))]
	public class LightGOCollectorComponent : Entity, IAwake, IUpdate, IDestroy
	{
		public List<HandoverLightGo> RecordLightGOs = new List<HandoverLightGo>();

		public List<HandoverLightGo> HandoverLightGOs = new List<HandoverLightGo>();

		public System.Type ModelReadyEventType;

		private List<Action> _pendingLights;

		public void WaitForModel(Action callback)
		{
			int num = 0;
			List<Action> list = default;
			while (true)
			{
				List<Action> list2;
				switch (num)
				{
				case 2:
					list2 = (_pendingLights = new List<Action>(2));
					goto IL_008a;
				default:
					((EventDispatcherComponent)(((Entity)(((Entity)(this)).GetParent<UnitView>())).GetComponent<EventDispatcherComponent>())).RegisterEventWithType((System.Type)(ModelReadyEventType), (Action)(callback), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					list2 = _pendingLights;
					if (list2 == null)
					{
						list = list2;
						num = 2;
						break;
					}
					goto IL_008a;
				case 1:
					{
						list.Add(callback);
						return;
					}
					IL_008a:
					list = list2;
					num = 1;
					break;
				}
			}
		}

		public void CancelWaitForModel(Action callback)
		{
			int num = 5;
			int num3 = default;
			EventDispatcherComponent eventDispatcherComponent2 = default;
			List<Action> list = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 0:
					if (num3 != 0)
					{
						num = 4;
						continue;
					}
					return;
				case 4:
				{
					EventDispatcherComponent eventDispatcherComponent = ((Entity)(((Entity)(this)).GetParent<UnitView>())).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent == null)
					{
						eventDispatcherComponent2 = eventDispatcherComponent;
						num = 2;
					}
					else
					{
						eventDispatcherComponent2 = eventDispatcherComponent;
						num = 1;
					}
					continue;
				}
				case 3:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					break;
				case 2:
					return;
				case 1:
					((EventDispatcherComponent)(eventDispatcherComponent2)).UnRegisterEventWithType((System.Type)(ModelReadyEventType), (Action)(callback));
					return;
				default:
				{
					List<Action> pendingLights = _pendingLights;
					if (pendingLights == null)
					{
						list = pendingLights;
						num = 3;
					}
					else
					{
						list = pendingLights;
						num = 6;
					}
					continue;
				}
				case 6:
					num2 = (list.Remove(callback) ? 1 : 0);
					break;
				}
				num3 = num2;
				num = 0;
			}
		}

		public void ClearPendingLights()
		{
			int num = 1;
			Action current = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (_pendingLights != null)
					{
						num = 0;
						break;
					}
					return;
				case 0:
					if (_pendingLights.Count != 0)
					{
						num = 2;
						break;
					}
					return;
				case 2:
				{
					EventDispatcherComponent eventDispatcherComponent = ((Entity)(((Entity)(this)).GetParent<UnitView>())).GetComponent<EventDispatcherComponent>();
					List<Action>.Enumerator enumerator = _pendingLights.GetEnumerator();
					try
					{
						while (true)
						{
							IL_008a:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 0:
									((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEventWithType((System.Type)(ModelReadyEventType), (Action)(current));
									break;
								default:
									current = enumerator.Current;
									if (eventDispatcherComponent != null)
									{
										num = 0;
										continue;
									}
									break;
								case 1:
									if (enumerator.MoveNext())
									{
										num = 2;
										continue;
									}
									goto end_IL_0076;
								}
								goto IL_008a;
								continue;
								end_IL_0076:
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
					switch (0)
					{
					}
					_pendingLights.Clear();
					return;
				}
				}
			}
		}

		public void RecordLightGo(string prefabPath, GameObject go)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(go) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
					RecordLightGOs.Add(new HandoverLightGo
					{
						PrefabPath = prefabPath,
						Go = go
					});
					return;
				}
				num = 1;
			}
		}

		public void ParkLightGo(string prefabPath, GameObject go)
		{
			HandoverLightGOs.Add(new HandoverLightGo
			{
				PrefabPath = prefabPath,
				Go = go,
				ParkTime = Time.unscaledTime
			});
		}

		public GameObject TakeParkedLightGo(string prefabPath)
		{
			int num = 2;
			HandoverLightGo handoverLightGo = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					handoverLightGo = HandoverLightGOs[num2];
					num = ((!(handoverLightGo.PrefabPath != prefabPath)) ? 5 : 4);
					break;
				case 5:
					HandoverLightGOs.RemoveAt(num2);
					if ((UnityEngine.Object)(handoverLightGo.Go) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_0043;
				default:
					num2 = 0;
					goto IL_0043;
				case 4:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0043;
				case 3:
					return handoverLightGo.Go;
				case 1:
					{
						if (num2 < HandoverLightGOs.Count)
						{
							num = 0;
							break;
						}
						return null;
					}
					IL_0043:
					num = 1;
					break;
				}
			}
		}
	}
}
