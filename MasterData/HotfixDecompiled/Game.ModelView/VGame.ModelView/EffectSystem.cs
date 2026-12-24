namespace VGame.ModelView
{
	public class EffectSystem : ET.Singleton<EffectSystem>
	{
		private class TickPresenterInfo
		{
			public TickPresenter presenter;

			public int timeOwnerId;

			public FP lastTime;

			public Action<TickPresenter> onEnd;
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass41_0
		{
			public FxInfo fxInfo;

			public Func<System.Threading.Tasks.Task> timelineOverCallBack;

			public bool bNeedCleanCmc;

			public CharMaterialController cmc;

			internal void <PlayHeroEnterEffect>b__0(FxInfo x)
			{
				int num = 0;
				CharMaterialController charMaterialController = default;
				Func<System.Threading.Tasks.Task> func2 = default;
				while (true)
				{
					switch (num)
					{
					case 8:
						((CharMaterialController)(charMaterialController)).ClearPlayerEnterTimeline();
						return;
					case 4:
					{
						CharMaterialController charMaterialController2 = cmc;
						if ((object)charMaterialController2 == null)
						{
							charMaterialController = charMaterialController2;
							num = 2;
						}
						else
						{
							charMaterialController = charMaterialController2;
							num = 8;
						}
						break;
					}
					default:
						if (fxInfo.controller != null)
						{
							num = 5;
							break;
						}
						goto IL_005b;
					case 1:
						func2();
						goto case 7;
					case 3:
					{
						Func<System.Threading.Tasks.Task> func = timelineOverCallBack;
						if (func == null)
						{
							func2 = func;
							num = 7;
						}
						else
						{
							func2 = func;
							num = 1;
						}
						break;
					}
					case 5:
						((IEffectController)(fxInfo.controller)).ClearTimelineBinds();
						goto IL_005b;
					case 6:
						if (bNeedCleanCmc)
						{
							num = 4;
							break;
						}
						return;
					case 2:
						return;
					case 7:
						{
							num = 6;
							break;
						}
						IL_005b:
						num = 3;
						break;
					}
				}
			}

			internal void <PlayHeroEnterEffect>b__1()
			{
				int num = 4;
				CharMaterialController charMaterialController = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						num = 5;
						break;
					case 6:
						if (fxInfo.controller != null)
						{
							num = 3;
							break;
						}
						goto IL_007a;
					case 3:
						((IEffectController)(fxInfo.controller)).ClearTimelineBinds();
						goto IL_007a;
					default:
						if (fxInfo.onDestroy != null)
						{
							num = 2;
							break;
						}
						return;
					case 1:
					{
						fxInfo.removed = (byte)(1) != 0;
						CharMaterialController charMaterialController2 = cmc;
						if ((object)charMaterialController2 == null)
						{
							charMaterialController = charMaterialController2;
							num = 0;
						}
						else
						{
							charMaterialController = charMaterialController2;
							num = 7;
						}
						break;
					}
					case 7:
						((CharMaterialController)(charMaterialController)).ClearPlayerEnterTimeline();
						goto case 0;
					case 5:
						bNeedCleanCmc = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						return;
					case 2:
						{
							if (!fxInfo.removed)
							{
								num = 6;
								break;
							}
							return;
						}
						IL_007a:
						num = 1;
						break;
					}
				}
			}

			internal void <PlayHeroEnterEffect>b__2()
			{
				int num = 0;
				CharMaterialController charMaterialController2 = default;
				while (true)
				{
					switch (num)
					{
					case 3:
						if (fxInfo.controller != null)
						{
							num = 5;
							break;
						}
						goto IL_0098;
					case 2:
						if (!fxInfo.removed)
						{
							num = 3;
							break;
						}
						return;
					case 6:
						((CharMaterialController)(charMaterialController2)).ClearPlayerEnterTimeline();
						goto case 4;
					case 7:
						bNeedCleanCmc = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						return;
					case 1:
					{
						fxInfo.removed = (byte)(1) != 0;
						CharMaterialController charMaterialController = cmc;
						if ((object)charMaterialController == null)
						{
							charMaterialController2 = charMaterialController;
							num = 4;
						}
						else
						{
							charMaterialController2 = charMaterialController;
							num = 6;
						}
						break;
					}
					default:
						if (fxInfo.onDestroy != null)
						{
							num = 2;
							break;
						}
						return;
					case 4:
						num = 7;
						break;
					case 5:
						{
							((IEffectController)(fxInfo.controller)).ClearTimelineBinds();
							goto IL_0098;
						}
						IL_0098:
						num = 1;
						break;
					}
				}
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass42_0
		{
			public FxInfo fxInfo;

			public Func<System.Threading.Tasks.Task> timelineOverCallBack;

			public bool bNeedCleanCmc;

			public CharMaterialController cmc;

			internal void <PlayHeroExitEffect>b__0(FxInfo x)
			{
				int num = 1;
				Func<System.Threading.Tasks.Task> func2 = default;
				CharMaterialController charMaterialController2 = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						return;
					case 5:
						func2();
						goto case 8;
					case 6:
						if (bNeedCleanCmc)
						{
							num = 7;
							break;
						}
						return;
					case 4:
						((IEffectController)(fxInfo.controller)).ClearTimelineBinds();
						goto IL_003a;
					case 8:
						num = 6;
						break;
					default:
						if (fxInfo.controller != null)
						{
							num = 4;
							break;
						}
						goto IL_003a;
					case 3:
						((CharMaterialController)(charMaterialController2)).ClearPlayerExitTimeline();
						return;
					case 7:
					{
						CharMaterialController charMaterialController = cmc;
						if ((object)charMaterialController == null)
						{
							charMaterialController2 = charMaterialController;
							num = 0;
						}
						else
						{
							charMaterialController2 = charMaterialController;
							num = 3;
						}
						break;
					}
					case 2:
						{
							Func<System.Threading.Tasks.Task> func = timelineOverCallBack;
							if (func == null)
							{
								func2 = func;
								num = 8;
							}
							else
							{
								func2 = func;
								num = 5;
							}
							break;
						}
						IL_003a:
						num = 2;
						break;
					}
				}
			}

			internal void <PlayHeroExitEffect>b__1()
			{
				int num = 3;
				CharMaterialController charMaterialController = default;
				while (true)
				{
					switch (num)
					{
					case 7:
						num = 6;
						break;
					case 0:
						((IEffectController)(fxInfo.controller)).ClearTimelineBinds();
						goto IL_00fd;
					default:
						if (fxInfo.onDestroy != null)
						{
							num = 5;
							break;
						}
						return;
					case 6:
						bNeedCleanCmc = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						return;
					case 1:
						if (fxInfo.controller != null)
						{
							num = 0;
							break;
						}
						goto IL_00fd;
					case 5:
						if (!fxInfo.removed)
						{
							num = 1;
							break;
						}
						return;
					case 2:
					{
						fxInfo.removed = (byte)(1) != 0;
						CharMaterialController charMaterialController2 = cmc;
						if ((object)charMaterialController2 == null)
						{
							charMaterialController = charMaterialController2;
							num = 7;
						}
						else
						{
							charMaterialController = charMaterialController2;
							num = 4;
						}
						break;
					}
					case 4:
						{
							((CharMaterialController)(charMaterialController)).ClearPlayerExitTimeline();
							goto case 7;
						}
						IL_00fd:
						num = 2;
						break;
					}
				}
			}

			internal void <PlayHeroExitEffect>b__2()
			{
				int num = 7;
				CharMaterialController charMaterialController = default;
				while (true)
				{
					switch (num)
					{
					case 3:
						((CharMaterialController)(charMaterialController)).ClearPlayerExitTimeline();
						goto case 1;
					case 6:
						if (!fxInfo.removed)
						{
							num = 2;
							break;
						}
						return;
					default:
						if (fxInfo.onDestroy != null)
						{
							num = 6;
							break;
						}
						return;
					case 0:
						((IEffectController)(fxInfo.controller)).ClearTimelineBinds();
						goto IL_00c6;
					case 4:
						bNeedCleanCmc = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						return;
					case 1:
						num = 4;
						break;
					case 5:
					{
						fxInfo.removed = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						CharMaterialController charMaterialController2 = cmc;
						if ((object)charMaterialController2 == null)
						{
							charMaterialController = charMaterialController2;
							num = 1;
						}
						else
						{
							charMaterialController = charMaterialController2;
							num = 3;
						}
						break;
					}
					case 2:
						{
							if (fxInfo.controller != null)
							{
								num = 0;
								break;
							}
							goto IL_00c6;
						}
						IL_00c6:
						num = 5;
						break;
					}
				}
			}
		}

		private List<FxInfo> effectInstances = new List<FxInfo>();

		private Dictionary<string, HashSet<FxInfo>> effectInstDict = new Dictionary<string, HashSet<FxInfo>>();

		private readonly List<CarrierEffectPlayer> carrierPlayers = new List<CarrierEffectPlayer>();

		private List<TickPresenterInfo> tickPresenters = new List<TickPresenterInfo>();

		private RadialBlurTask m_radialBlurTask;

		private MotionBlurTask m_motionBlurTask;

		private Dictionary<GameObject, GhostTask> m_ghostTaskDict = new Dictionary<GameObject, GhostTask>();

		public bool debugOffEffect;

		public void RegisterCarrier(CarrierEffectPlayer player)
		{
			carrierPlayers.Add(player);
		}

		public void UnregisterCarrier(CarrierEffectPlayer player)
		{
			carrierPlayers.Remove(player);
		}

		public void StopEffect(FxInfo fxInfo)
		{
			if (fxInfo == null)
			{
				return;
			}
			HashSet<FxInfo> value = default;
						goto __obf_state_1037_default;
			__obf_state_1037_default:
				if (!effectInstances.Remove(fxInfo))
				{
					return;
				}
				goto __obf_state_1037_0;
			__obf_state_1037_5:
				effectInstDict.Remove(fxInfo.key);
				goto IL_0028;
			__obf_state_1037_1:
				((HashSet<FxInfo>)(value)).Remove((FxInfo)(fxInfo));
				if (((HashSet<FxInfo>)(value)).Count == 0)
				{
					goto __obf_state_1037_5;
				}
				goto IL_0028;
			__obf_state_1037_3:
				if (effectInstDict.TryGetValue(fxInfo.key, out value))
				{
					goto __obf_state_1037_1;
				}
				goto IL_0028;
			__obf_state_1037_0:
				if (!string.IsNullOrEmpty(fxInfo.key))
				{
					goto __obf_state_1037_3;
				}
				goto IL_0028;
			__obf_state_1037_2:
				{
					((EffectSystem)(this)).DestroyFx((FxInfo)(fxInfo));
					return;
				}
			IL_0028:
				goto __obf_state_1037_2;


		}

		public void DiscardEffect(FxInfo fxInfo)
		{
			if (fxInfo != null)
			{
				switch (0)
				{
				}
				((EffectSystem)(this)).DestroyFx((FxInfo)(fxInfo));
			}
		}

		private GameObject CreateFx(string path)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ResManager.Load<GameObject>((string)(path));
				case 2:
					return GameObjectPoolHelper.GetObjectFromPool((string)(path), (((byte)(1))) != 0, (1), (((byte)(1))) != 0);
				}
				num = ((PrefabSerializeManager.GetSerializeFileIndexByName((string)(path)) == -1) ? 2 : 0);
			}
		}

		private void DestroyFx(FxInfo fxInfo)
		{
			int num = 6;
			Transform transform = default;
			Action<FxInfo> action = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 4:
					if ((UnityEngine.Object)(fxInfo.go) != (UnityEngine.Object)(null))
					{
						num = 1;
						continue;
					}
					goto IL_00e7;
				case 7:
					obj = ((UnityEngine.Component)(transform)).gameObject;
					goto IL_0154;
				case 10:
					action(fxInfo);
					goto case 5;
				case 1:
					((EffectSystem)(this)).ClearVolumeEffect((FxInfo)(fxInfo));
					EffectSystem.ReleaseFxObject((string)(fxInfo.path), (GameObject)(fxInfo.go));
					goto IL_00e7;
				case 3:
					obj = null;
					goto IL_0154;
				case 0:
					GraphicsUtils.ClearActorSceneTimeline((GameObject)(obj2));
					goto IL_003d;
				case 9:
					if (fxInfo.isSceneTimelineEffect)
					{
						num = 8;
						continue;
					}
					goto IL_003d;
				case 5:
					num = 4;
					continue;
				case 8:
				{
					Transform target = fxInfo.target;
					if ((object)target == null)
					{
						transform = target;
						num = 3;
					}
					else
					{
						transform = target;
						num = 7;
					}
					continue;
				}
				case 2:
					{
						((FxInfo)(fxInfo)).Clear();
						return;
					}
					IL_0154:
					obj2 = obj;
					num = 0;
					continue;
					IL_00e7:
					num = 9;
					continue;
					IL_003d:
					num = 2;
					continue;
				}
				fxInfo.isStartPlay = (byte)(0) != 0;
				Action<FxInfo> onDestroy = fxInfo.onDestroy;
				if (onDestroy == null)
				{
					action = onDestroy;
					num = 5;
				}
				else
				{
					action = onDestroy;
					num = 10;
				}
			}
		}

		private void ClearVolumeEffect(FxInfo fxInfo)
		{
			VolumeControllerEffect volumeControllerEffect = default;
			EffectController effectController = default;
						goto __obf_state_1038_default;
			__obf_state_1038_2:
				volumeControllerEffect = ((EffectController)(effectController)).VolumeController;
				if ((UnityEngine.Object)(volumeControllerEffect) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_1038_1;
			__obf_state_1038_1:
				((EffectController)(effectController)).SampleAnimation((((EffectController)(effectController)).GetTimelineTime()));
				((VolumeControllerBase)(volumeControllerEffect)).DoUpdate();
				return;
			__obf_state_1038_default:
				effectController = fxInfo.controller as EffectController;
				if ((object)effectController != null)
				{
					goto __obf_state_1038_2;
				}
				return;


		}

		private static void ReleaseFxObject(string path, GameObject go)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					PrefabSerializeManager.Release((GameObject)(go));
					return;
				default:
					num = ((PrefabSerializeManager.GetSerializeFileIndexByName((string)(path)) == -1) ? 2 : 1);
					break;
				case 2:
					GameObjectPoolHelper.ReturnObjectToPool((GameObject)(go), (((byte)(1))) != 0);
					return;
				}
			}
		}

		public GameObject SpawnFxInstance(string path, int unitFromId, bool resetScale = true)
		{
			int num = 2;
			Transform transform2 = default;
			Vector3 vector = default;
			GameObject gameObject = default;
			Transform transform4 = default;
			Vector3 vector3 = default;
			IEffectController effectController = default;
			while (true)
			{
				Transform transform3;
				Vector3 vector2;
				switch (num)
				{
				case 0:
					transform3 = transform2;
					vector2 = vector;
					goto IL_015e;
				case 3:
					Log.Error((string)(ZString.Format((string)("特效资源未加载, 请检查 ArtRes 和 Bundles 目录是否漏提交: {0}"), (string)(path))));
					return null;
				case 7:
				{
					vector = ((Transform)(((GameObject)(gameObject)).transform)).localScale;
					((Transform)(((GameObject)(gameObject)).transform)).SetParent((Transform)(((GlobalComponent)(GlobalComponent.Instance)).Global));
					Transform transform = ((GameObject)(gameObject)).transform;
					if (!resetScale)
					{
						transform2 = transform;
						num = 0;
					}
					else
					{
						transform2 = transform;
						num = 6;
					}
					continue;
				}
				case 1:
					((Transform)(transform4)).localScale = (vector3);
					effectController = ((GameObject)(gameObject)).GetComponent<IEffectController>();
					if (effectController != null)
					{
						num = 4;
						continue;
					}
					break;
				case 6:
					transform3 = transform2;
					vector2 = Vector3.one;
					goto IL_015e;
				default:
					if (debugOffEffect)
					{
						return null;
					}
					num = 5;
					continue;
				case 4:
					EffectSystem.ApplyEffectLayer((GameObject)(gameObject), (IEffectController)(effectController), (unitFromId));
					break;
				case 5:
					{
						gameObject = ((EffectSystem)(this)).CreateFx((string)(path));
						num = ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null) ? 3 : 7);
						continue;
					}
					IL_015e:
					vector3 = vector2;
					transform4 = transform3;
					num = 1;
					continue;
				}
				break;
			}
			return gameObject;
		}

		public void DespawnFxInstance(string path, GameObject inst)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(inst) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 1:
					EffectSystem.ReleaseFxObject((string)(path), (GameObject)(inst));
					return;
				}
				num = 1;
			}
		}

		public void StartTickPresenter(TickPresenter presenter, int timeOwnerId, Action<TickPresenter> onEnd)
		{
			int num = 0;
			List<TickPresenterInfo> list4 = default;
			TickPresenterInfo tickPresenterInfo5 = default;
			TickPresenterInfo tickPresenterInfo7 = default;
			UnitView unitView = default;
			List<TickPresenterInfo> list2 = default;
			TickPresenterInfo tickPresenterInfo2 = default;
			TickPresenterInfo tickPresenterInfo3 = default;
			FP lastTime = default;
			while (true)
			{
				List<TickPresenterInfo> list3;
				TickPresenterInfo tickPresenterInfo4;
				TickPresenterInfo tickPresenterInfo6;
				FP fP;
				switch (num)
				{
				case 1:
					list3 = list4;
					tickPresenterInfo4 = tickPresenterInfo5;
					tickPresenterInfo6 = tickPresenterInfo7;
					fP = FP.Zero;
					goto IL_00ab;
				default:
					if ((UnityEngine.Object)(presenter) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 2;
					break;
				case 2:
				{
					unitView = UnitViewRegistry.ViewOf((timeOwnerId));
					List<TickPresenterInfo> list5 = tickPresenters;
					TickPresenterInfo tickPresenterInfo8 = new TickPresenterInfo
					{
						presenter = presenter,
						timeOwnerId = timeOwnerId
					};
					if (unitView == null)
					{
						tickPresenterInfo7 = tickPresenterInfo8;
						tickPresenterInfo5 = tickPresenterInfo8;
						list4 = list5;
						num = 1;
					}
					else
					{
						tickPresenterInfo7 = tickPresenterInfo8;
						tickPresenterInfo5 = tickPresenterInfo8;
						list4 = list5;
						num = 4;
					}
					break;
				}
				case 4:
					list3 = list4;
					tickPresenterInfo4 = tickPresenterInfo5;
					tickPresenterInfo6 = tickPresenterInfo7;
					fP = ((UnitView)(unitView)).InterpolatedTime;
					goto IL_00ab;
				case 3:
					{
						List<TickPresenterInfo> list = list2;
						TickPresenterInfo tickPresenterInfo = tickPresenterInfo2;
						tickPresenterInfo3.lastTime = lastTime;
						tickPresenterInfo.onEnd = onEnd;
						list.Add(tickPresenterInfo);
						return;
					}
					IL_00ab:
					lastTime = fP;
					tickPresenterInfo3 = tickPresenterInfo6;
					tickPresenterInfo2 = tickPresenterInfo4;
					list2 = list3;
					num = 3;
					break;
				}
			}
		}

		private unsafe void UpdateTickPresenters(float deltaTime)
		{
			int num = 1;
			int num2 = default;
			TickPresenterInfo tickPresenterInfo = default;
			UnitView unitView = default;
			float num3 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 = ExprUtility.Subtract((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_00e1;
				case 9:
					((EffectSystem)(this)).EndTickPresenter((num2));
					goto IL_005a;
				case 5:
					tickPresenterInfo = tickPresenters[num2];
					unitView = UnitViewRegistry.ViewOf((tickPresenterInfo.timeOwnerId));
					if (!(UnityEngine.Object)(tickPresenterInfo.presenter) == (UnityEngine.Object)(null) && unitView != null)
					{
						num = 6;
						continue;
					}
					break;
				case 10:
					if (num2 >= 0)
					{
						num = 5;
						continue;
					}
					return;
				case 3:
					if (num3 > 1913848805)
					{
						num = 8;
						continue;
					}
					goto IL_0048;
				case 7:
					((EffectSystem)(this)).EndTickPresenter((num2));
					goto IL_005a;
				case 0:
					if (num3 < 1913848805)
					{
						goto IL_0051;
					}
					goto IL_0063;
				case 8:
					((TickPresenter)(tickPresenterInfo.presenter)).Tick((num3));
					goto IL_0048;
				default:
					num2 = tickPresenters.Count - (1);
					goto IL_00e1;
				case 6:
				{
					FP fP = ((UnitView)(unitView)).InterpolatedTime;
					FP fP2 = (fP) - (tickPresenterInfo.lastTime);
					num3 = ((FP*)((nint)(&fP2)))->AsFloat();
					tickPresenterInfo.lastTime = fP;
					if (!((UnitView)(unitView)).Freeze)
					{
						num = 0;
						continue;
					}
					goto IL_0051;
				}
				case 2:
					{
						if (!((TickPresenter)(tickPresenterInfo.presenter)).IsPlaying)
						{
							num = 9;
							continue;
						}
						goto IL_005a;
					}
					IL_00e1:
					num = 10;
					continue;
					IL_0051:
					num3 = 1913848805;
					goto IL_0063;
					IL_0063:
					num = 3;
					continue;
					IL_0048:
					num = 2;
					continue;
					IL_005a:
					num = 4;
					continue;
				}
				num = 7;
			}
		}

		private void EndTickPresenter(int index)
		{
			int num = 0;
			Action<TickPresenter> action = default;
			TickPresenterInfo tickPresenterInfo = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 1:
					action(tickPresenterInfo.presenter);
					return;
				}
				tickPresenterInfo = tickPresenters[index];
				tickPresenters.RemoveAt(index);
				Action<TickPresenter> onEnd = tickPresenterInfo.onEnd;
				if (onEnd == null)
				{
					action = onEnd;
					num = 2;
				}
				else
				{
					action = onEnd;
					num = 1;
				}
			}
		}

		public void Clear()
		{
			int num = 4;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = carrierPlayers.Count - (1);
					goto IL_00d9;
				case 7:
					((EffectSystem)(this)).EndTickPresenter((num3));
					num3 -= 1;
					goto IL_00b8;
				case 5:
					((EffectSystem)(this)).StopEffect((FxInfo)(effectInstances[effectInstances.Count - (1)]));
					goto IL_0135;
				case 3:
					num = ((effectInstances.Count <= 0) ? 2 : 5);
					break;
				case 1:
					if (num3 < 0)
					{
						return;
					}
					num = 7;
					break;
				case 2:
					effectInstDict.Clear();
					num3 = tickPresenters.Count - (1);
					goto IL_00b8;
				case 0:
					if (num2 < 0)
					{
						goto IL_0135;
					}
					num = 6;
					break;
				case 6:
					{
						((CarrierEffectPlayer)(carrierPlayers[num2])).Stop();
						num2 = ExprUtility.Subtract((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
						goto IL_00d9;
					}
					IL_00b8:
					num = 1;
					break;
					IL_00d9:
					num = 0;
					break;
					IL_0135:
					num = 3;
					break;
				}
			}
		}

		public unsafe void ClearAll()
		{
			switch (0)
			{
			default:
			{
				((EffectSystem)(this)).Clear();
				((EffectSystem)(this)).StopRadialBlurTask();
				((EffectSystem)(this)).StopMotionBlurTask();
				List<GameObject> list = default;
				VGame.Core.Pool.PooledObject<List<GameObject>> pooledObject = VGame.Core.Pool.ListPool<GameObject>.Get(out *(List<GameObject>*)((UIntPtr)(&list)));
				try
				{
					switch (0)
					{
					default:
					{
						Dictionary<GameObject, GhostTask>.Enumerator enumerator = m_ghostTaskDict.GetEnumerator();
						try
						{
							KeyValuePair<GameObject, GhostTask> current = default;
							while (true)
							{
								IL_00b3:
								int num = 2;
								while (true)
								{
									switch (num)
									{
									case 1:
										((EffectSystem)(this)).StopGhostTask((GameObject)(current.Key));
										goto IL_00aa;
									default:
										current = enumerator.Current;
										if ((UnityEngine.Object)(current.Key) != (UnityEngine.Object)(null))
										{
											num = 1;
											continue;
										}
										goto IL_00aa;
									case 2:
										if (!enumerator.MoveNext())
										{
											goto end_IL_007d;
										}
										num = 3;
										continue;
									case 0:
										break;
										IL_00aa:
										num = 0;
										continue;
									}
									list.Add(current.Key);
									goto IL_00b3;
									continue;
									end_IL_007d:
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
						default:
						{
							List<GameObject>.Enumerator enumerator2 = list.GetEnumerator();
							try
							{
								while (true)
								{
									int num = 1;
									while (true)
									{
										switch (num)
										{
										case 1:
											if (!enumerator2.MoveNext())
											{
												return;
											}
											num = 0;
											continue;
										}
										break;
									}
									GameObject current2 = enumerator2.Current;
									m_ghostTaskDict.Remove(current2);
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
					}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		public void InterruptFx(int logicId)
		{
			((EffectSystem)(this)).RemoveFxByOwner((logicId), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
		}

		public void ClearFxByOwner(int logicId)
		{
			((EffectSystem)(this)).RemoveFxByOwner((logicId), (((byte)(0))) != 0);
		}

		private void RemoveFxByOwner(int logicId, bool onlyInterruptible)
		{
			if (logicId == 0)
			{
				return;
			}
			int num = 2;
			int num2 = default;
			int num3 = default;
			FxInfo fxInfo = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					num = ((num2 < 0) ? 1 : 9);
					continue;
				case 5:
					if (num3 < 0)
					{
						return;
					}
					num = 7;
					continue;
				case 10:
					if (fxInfo.isAllowInterrupt)
					{
						break;
					}
					goto IL_014b;
				case 6:
					((CarrierEffectPlayer)(carrierPlayers[num2])).Stop();
					goto IL_005a;
				case 7:
					fxInfo = effectInstances[num3];
					if (fxInfo.unitFromId == logicId)
					{
						if (onlyInterruptible)
						{
							num = 10;
							continue;
						}
						break;
					}
					goto IL_014b;
				case 9:
					if (((CarrierEffectPlayer)(carrierPlayers[num2])).LogicId == logicId)
					{
						num = 6;
						continue;
					}
					goto IL_005a;
				default:
					num2 = carrierPlayers.Count - (1);
					goto IL_00a9;
				case 0:
					fxInfo.removed = (byte)(1) != 0;
					goto IL_014b;
				case 3:
					num3 = ExprUtility.Subtract((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0052;
				case 1:
					num3 = ExprUtility.Subtract((effectInstances.Count), (1));
					goto IL_0052;
				case 4:
					{
						num2 = ExprUtility.Subtract((num2), (1));
						goto IL_00a9;
					}
					IL_0052:
					num = 5;
					continue;
					IL_00a9:
					num = 8;
					continue;
					IL_014b:
					num = 3;
					continue;
					IL_005a:
					num = 4;
					continue;
				}
				num = 0;
			}
		}

		private static bool ShouldFollowJoint(FxInfo fxInfo)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(1) != 0;
				case 5:
					return (byte)(1) != 0;
				case 2:
					num = (fxInfo.leavePoseApplied ? 3 : 4);
					break;
				case 4:
				{
					int num2 = fxInfo.effectEnterFrame + fxInfo.leaveFrameWhenUnLockAxis;
					num = ((fxInfo.ownerAnimFrame < num2) ? 0 : 8);
					break;
				}
				case 6:
					return fxInfo.playedFrames < fxInfo.leaveFrameWhenUnLockAxis;
				case 7:
					num = ((fxInfo.ownerAnimFrame >= ExprUtility.Multiply((-1691519837), (0))) ? 2 : 6);
					break;
				default:
					num = ((fxInfo.leaveFrameWhenUnLockAxis != 0) ? 7 : 5);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					fxInfo.leavePoseApplied = (byte)(1) != 0;
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			}
		}

		public unsafe void Update(float deltaTime)
		{
			int num = 12;
			FxInfo fxInfo = default;
			int unitFromId = default;
			UnitView unitView = default;
			Quaternion quaternion6 = default;
			int num2 = default;
			Quaternion quaternion2 = default;
			Quaternion quaternion = default;
			bool flag2 = default;
			LockMask lockMask = default;
			Vector3 vector6 = default;
			int num3 = default;
			Quaternion quaternion5 = default;
			Vector3 vector = default;
			Vector3 vector5 = default;
			Quaternion quaternion4 = default;
			Action<FxInfo> action = default;
			Quaternion quaternion3 = default;
			Quaternion quaternion7 = default;
			bool flag = default;
			Vector3 vector3 = default;
			Vector3 vector4 = default;
			FP fP = default;
			Vector3 vector2 = default;
			while (true)
			{
				switch (num)
				{
				case 39:
					if (!(fxInfo.expiredTime <= 1124146265) && (unitFromId == 0 || unitView != null))
					{
						num = 59;
						break;
					}
					goto IL_0874;
				case 63:
					if ((UnityEngine.Object)(fxInfo.target) != (UnityEngine.Object)(null))
					{
						num = 27;
						break;
					}
					goto IL_0d7e;
				case 9:
					quaternion6 = (((Transform)(fxInfo.target)).rotation) * (fxInfo.rot);
					goto IL_04ae;
				case 81:
					fxInfo.playedFrames += 1;
					if (EffectSystem.ShouldFollowJoint((FxInfo)(fxInfo)))
					{
						num = 62;
						break;
					}
					goto IL_0d7e;
				case 64:
					if (!fxInfo.removed)
					{
						num = 39;
						break;
					}
					goto IL_0874;
				case 11:
					if (((IEffectController)(fxInfo.controller)).CheckIsAllowFreeze())
					{
						goto IL_047a;
					}
					goto IL_0621;
				case 40:
					((CarrierEffectPlayer)(carrierPlayers[num2])).Update();
					num2 -= 1;
					goto IL_088c;
				case 77:
					quaternion2 = (quaternion) * (fxInfo.rot);
					goto IL_0900;
				case 79:
					num = ((num2 < 0) ? 72 : 40);
					break;
				case 68:
				{
					FP fP2 = TSMath.Max(((FP)(ExprUtility.Multiply((-1691519837), (0)))), ((((UnitView)(unitView)).InterpolatedTime) - (fxInfo.startGameTime)));
					GraphicsUtils.MoveTimelineTime((GameObject)(((UnityEngine.Component)(fxInfo.target)).gameObject), out *(bool*)((UIntPtr)(&flag2)), (((FP*)((nint)(&fP2)))->AsFloat()), (PlayableDirector)(null));
					if (flag2)
					{
						num = 66;
						break;
					}
					goto IL_072b;
				}
				case 37:
					fxInfo.skipThisFrame = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_072b;
				case 49:
					fxInfo.expiredTime -= deltaTime;
					goto IL_072b;
				case 8:
					if ((UnityEngine.Object)(fxInfo.target) != (UnityEngine.Object)(null))
					{
						num = 67;
						break;
					}
					goto IL_0868;
				case 74:
					num = ((UnityEngine.Object)(fxInfo.go) == (UnityEngine.Object)(null) ? 49 : 20);
					break;
				case 21:
					if ((int)lockMask != 9)
					{
						goto IL_0d7e;
					}
					num = 52;
					break;
				case 70:
					((Transform)(((GameObject)(fxInfo.go)).transform)).rotation = (quaternion6);
					goto IL_0d7e;
				case 0:
					if (!fxInfo.isStartPlay)
					{
						num = 15;
						break;
					}
					goto IL_01d6;
				case 44:
					vector6.y = 1913848805;
					goto IL_0c65;
				case 2:
				{
					FxInfo fxInfo2 = fxInfo;
					fxInfo2.expiredTime = ExprUtility.Subtract((fxInfo2.expiredTime), (deltaTime));
					goto IL_0c59;
				}
				default:
					num2 = ExprUtility.Subtract((carrierPlayers.Count), (1));
					goto IL_088c;
				case 4:
					num = ((!fxInfo.skipThisFrame) ? 68 : 37);
					break;
				case 27:
					if ((UnityEngine.Object)(fxInfo.go) != (UnityEngine.Object)(null))
					{
						num = 60;
						break;
					}
					goto IL_0d7e;
				case 55:
					if (!((IEffectController)(fxInfo.controller)).CheckIsAllowFreeze())
					{
						goto IL_03dd;
					}
					goto IL_072b;
				case 38:
					num3 -= 1;
					goto IL_0eb8;
				case 84:
					fxInfo.removed = (byte)(1) != 0;
					goto IL_01d6;
				case 82:
					fxInfo.expiredTime -= deltaTime;
					((IEffectController)(fxInfo.controller)).DoUpdate((deltaTime));
					goto IL_072b;
				case 14:
					((EffectSystem)(this)).StopEffect((FxInfo)(fxInfo));
					num3 = Math.Min(num3, effectInstances.Count);
					goto IL_072b;
				case 72:
					num3 = ExprUtility.Subtract((effectInstances.Count), (1));
					goto IL_0eb8;
				case 41:
					num = (((int)lockMask == 8) ? 53 : 21);
					break;
				case 83:
					if ((UnityEngine.Object)(fxInfo.go) != (UnityEngine.Object)(null))
					{
						num = 43;
						break;
					}
					goto IL_0d7e;
				case 23:
					if (((UnitView)(unitView)).Freeze)
					{
						goto IL_072b;
					}
					if (!EngineRuntime.Pause)
					{
						num = 2;
						break;
					}
					goto IL_0c59;
				case 31:
					if ((UnityEngine.Object)(fxInfo.target) != (UnityEngine.Object)(null))
					{
						num = 73;
						break;
					}
					goto IL_0d7e;
				case 71:
				{
					Vector3 vector9 = (vector6) + ((quaternion5) * (fxInfo.pos));
					((Transform)(((GameObject)(fxInfo.go)).transform)).position = (vector9);
					goto IL_0d7e;
				}
				case 69:
				{
					float y2 = ((Transform)(((GameObject)(fxInfo.go)).transform)).position.y;
					((Transform)(((GameObject)(fxInfo.go)).transform)).position = (new Vector3(vector.x, y2, vector.z));
					((Transform)(((GameObject)(fxInfo.go)).transform)).rotation = (quaternion2);
					goto IL_0d7e;
				}
				case 3:
				{
					Vector3 vector8 = (vector5) + ((quaternion4) * (fxInfo.pos));
					float y = ((Transform)(((GameObject)(fxInfo.go)).transform)).position.y;
					((Transform)(((GameObject)(fxInfo.go)).transform)).position = (new Vector3(vector8.x, y, vector8.z));
					goto IL_0d7e;
				}
				case 16:
					if ((UnityEngine.Object)(fxInfo.go) != (UnityEngine.Object)(null))
					{
						num = 78;
						break;
					}
					goto IL_0d7e;
				case 57:
					if (!(UnityEngine.Object)(fxInfo.LookAtTarget) != (UnityEngine.Object)(null))
					{
						goto IL_0d7e;
					}
					goto IL_0df1;
				case 20:
					if (fxInfo.controller == null)
					{
						num = 7;
					}
					else
					{
						num = ((unitFromId != 0) ? 46 : 82);
					}
					break;
				case 17:
					if (!fxInfo.ignorePause)
					{
						num = 22;
						break;
					}
					goto IL_0621;
				case 19:
					vector5.y = 1913848805;
					goto IL_06ab;
				case 46:
					if (((UnitView)(unitView)).Freeze)
					{
						num = 55;
						break;
					}
					goto IL_03dd;
				case 15:
					fxInfo.isStartPlay = (byte)(1) != 0;
					goto IL_01d6;
				case 47:
					action(fxInfo);
					goto case 51;
				case 52:
					if ((UnityEngine.Object)(fxInfo.target) != (UnityEngine.Object)(null))
					{
						num = 13;
						break;
					}
					goto IL_0d7e;
				case 80:
					quaternion3 = (quaternion7) * (fxInfo.rot);
					goto IL_1038;
				case 32:
					fxInfo.skipThisFrame = (byte)(0) != 0;
					goto IL_072b;
				case 51:
					if (flag)
					{
						num = ((unitFromId != 0) ? 23 : 48);
					}
					else
					{
						num = 74;
					}
					break;
				case 36:
					if ((UnityEngine.Object)(fxInfo.target) != (UnityEngine.Object)(null))
					{
						num = 50;
						break;
					}
					goto IL_01d6;
				case 42:
					quaternion7 = ((Transform)(fxInfo.target)).rotation;
					vector3 = ((Transform)(fxInfo.target)).position;
					if (fxInfo.treatTargetYAsGround)
					{
						num = 10;
						break;
					}
					goto IL_0b3c;
				case 67:
					if ((UnityEngine.Object)(fxInfo.go) != (UnityEngine.Object)(null))
					{
						num = 29;
						break;
					}
					goto IL_0868;
				case 13:
					if ((UnityEngine.Object)(fxInfo.go) != (UnityEngine.Object)(null))
					{
						num = 33;
						break;
					}
					goto IL_0d7e;
				case 30:
					vector4 = (vector3) + ((quaternion7) * (fxInfo.pos));
					num = ((!(UnityEngine.Object)(fxInfo.LookAtTarget) == (UnityEngine.Object)(null)) ? 76 : 80);
					break;
				case 56:
					quaternion6 = Quaternion.LookRotation(((((Transform)(fxInfo.LookAtTarget)).position) - (((Transform)(((GameObject)(fxInfo.go)).transform)).position)));
					goto IL_04ae;
				case 34:
					num = ((num3 >= 0) ? 61 : 1);
					break;
				case 53:
					if ((UnityEngine.Object)(fxInfo.target) != (UnityEngine.Object)(null))
					{
						num = 16;
						break;
					}
					goto IL_0d7e;
				case 50:
					num = ((!((GameObject)(((UnityEngine.Component)(fxInfo.target)).gameObject)).activeInHierarchy) ? 45 : 0);
					break;
				case 29:
				{
					Vector3 scale = fxInfo.scale;
					Vector3 vector7 = ((Transform)(fxInfo.target)).lossyScale;
					scale = new Vector3(ExprUtility.Multiply((scale.x), (vector7.x)), ExprUtility.Multiply((scale.y), (vector7.y)), vector7.z);
					((Transform)(((GameObject)(fxInfo.go)).transform)).localScale = (scale);
					goto IL_0868;
				}
				case 5:
					if (!(UnityEngine.Object)(fxInfo.target) != (UnityEngine.Object)(null))
					{
						num = 57;
						break;
					}
					goto IL_0df1;
				case 73:
					if ((UnityEngine.Object)(fxInfo.go) != (UnityEngine.Object)(null))
					{
						num = 42;
						break;
					}
					goto IL_0d7e;
				case 75:
					if ((double)((FP*)((nint)(&fP)))->AsFloat() >= fxInfo.expiredTime)
					{
						num = 65;
						break;
					}
					goto IL_072b;
				case 24:
					quaternion2 = Quaternion.LookRotation(((((Transform)(fxInfo.LookAtTarget)).position) - (vector)));
					goto IL_0900;
				case 60:
					quaternion5 = ((Transform)(fxInfo.target)).rotation;
					vector6 = ((Transform)(fxInfo.target)).position;
					if (fxInfo.treatTargetYAsGround)
					{
						num = 44;
						break;
					}
					goto IL_0c65;
				case 45:
					if (fxInfo.isStartPlay)
					{
						num = 84;
						break;
					}
					goto IL_01d6;
				case 43:
					num = ((UnityEngine.Object)(fxInfo.LookAtTarget) == (UnityEngine.Object)(null) ? 9 : 56);
					break;
				case 33:
					quaternion4 = ((Transform)(fxInfo.target)).rotation;
					vector5 = ((Transform)(fxInfo.target)).position;
					if (fxInfo.treatTargetYAsGround)
					{
						num = 19;
						break;
					}
					goto IL_06ab;
				case 58:
					if (!fxInfo.alignAnimation)
					{
						num = 11;
						break;
					}
					goto IL_047a;
				case 54:
					vector2.y = 1913848805;
					goto IL_0665;
				case 18:
					((Transform)(((GameObject)(fxInfo.go)).transform)).position = (vector4);
					((Transform)(((GameObject)(fxInfo.go)).transform)).rotation = (quaternion3);
					goto IL_0d7e;
				case 62:
					lockMask = fxInfo.lockMask;
					num = lockMask switch
					{
						LockMask.None => 31, 
						LockMask.Position => 5, 
						LockMask.Rotation => 63, 
						_ => 41, 
					};
					break;
				case 76:
					quaternion3 = Quaternion.LookRotation(((((Transform)(fxInfo.LookAtTarget)).position) - (vector4)));
					goto IL_1038;
				case 6:
					fxInfo.expiredTime -= deltaTime;
					((IEffectController)(fxInfo.controller)).DoUpdate((deltaTime));
					goto IL_072b;
				case 48:
					fxInfo.expiredTime -= deltaTime;
					((IEffectController)(fxInfo.controller)).DoUpdate((deltaTime));
					goto IL_072b;
				case 7:
					fxInfo.expiredTime -= deltaTime;
					goto IL_072b;
				case 59:
					flag = (string.IsNullOrEmpty(fxInfo.timelineName) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
					if (!flag)
					{
						num = 8;
						break;
					}
					goto IL_0d7e;
				case 35:
				{
					Action<FxInfo> onUpdate = fxInfo.onUpdate;
					if (onUpdate == null)
					{
						action = onUpdate;
						num = 51;
					}
					else
					{
						action = onUpdate;
						num = 47;
					}
					break;
				}
				case 28:
					fP = TSMath.Max(((FP)(0)), ((((UnitView)(unitView)).InterpolatedTime) - (fxInfo.startGameTime)));
					((IEffectController)(fxInfo.controller)).MoveTime((((FP*)((nint)(&fP)))->AsFloat()));
					if (!EngineRuntime.Pause)
					{
						num = 75;
						break;
					}
					goto IL_072b;
				case 61:
					fxInfo = effectInstances[num3];
					unitFromId = fxInfo.unitFromId;
					unitView = UnitViewRegistry.ViewOf((unitFromId));
					if ((int)fxInfo.lockMask != 3)
					{
						num = 25;
						break;
					}
					goto IL_01d6;
				case 66:
					fxInfo.expiredTime = 1124146265;
					goto IL_072b;
				case 22:
					num = (fxInfo.skipThisFrame ? 32 : 28);
					break;
				case 10:
					vector3.y = 1913848805;
					goto IL_0b3c;
				case 65:
					fxInfo.expiredTime = 1124146265;
					goto IL_072b;
				case 25:
					if (!fxInfo.isLightEffect)
					{
						num = 36;
						break;
					}
					goto IL_01d6;
				case 78:
					quaternion = ((Transform)(fxInfo.target)).rotation;
					vector2 = ((Transform)(fxInfo.target)).position;
					if (fxInfo.treatTargetYAsGround)
					{
						num = 54;
						break;
					}
					goto IL_0665;
				case 26:
					vector = (vector2) + ((quaternion) * (fxInfo.pos));
					num = ((UnityEngine.Object)(fxInfo.LookAtTarget) == (UnityEngine.Object)(null) ? 77 : 24);
					break;
				case 1:
					{
						((EffectSystem)(this)).UpdateTickPresenters((deltaTime));
						((EffectSystem)(this)).ProcessRadialBlurTask((deltaTime));
						((EffectSystem)(this)).ProcessMotionBlurTask((deltaTime));
						((EffectSystem)(this)).ProcessGhostTask((deltaTime));
						return;
					}
					IL_0874:
					num = 14;
					break;
					IL_0900:
					num = 69;
					break;
					IL_088c:
					num = 79;
					break;
					IL_0665:
					num = 26;
					break;
					IL_0eb8:
					num = 34;
					break;
					IL_03dd:
					num = 58;
					break;
					IL_047a:
					num = 17;
					break;
					IL_0621:
					num = 6;
					break;
					IL_0c59:
					num = 4;
					break;
					IL_0c65:
					num = 71;
					break;
					IL_01d6:
					num = 64;
					break;
					IL_0b3c:
					num = 30;
					break;
					IL_0d7e:
					num = 35;
					break;
					IL_1038:
					num = 18;
					break;
					IL_0868:
					num = 81;
					break;
					IL_06ab:
					num = 3;
					break;
					IL_04ae:
					num = 70;
					break;
					IL_072b:
					num = 38;
					break;
					IL_0df1:
					num = 83;
					break;
				}
			}
		}

		public void StartRadialBlurTask(RadialBlurTask task)
		{
			int num = 1;
			GlobalVolumeController globalVolumeController = default;
			while (true)
			{
				switch (num)
				{
				default:
					globalVolumeController = GlobalVolumeController.Instance;
					if ((UnityEngine.Object)(globalVolumeController) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					m_radialBlurTask = task;
					m_radialBlurTask.enabled = (byte)(1) != 0;
					globalVolumeController.radialBlurEnable = task.radialBlurEnable;
					globalVolumeController.radialBlurIntensityEnable = task.radialBlurIntensityEnable;
					globalVolumeController.radialBlurCenterEnable = task.radialBlurCenterEnable;
					globalVolumeController.radialBlurSampleCountEnable = task.radialBlurSampleCountEnable;
					globalVolumeController.radialBlurCharacterMaskEnable = task.radialBlurCharacterMaskEnable;
					globalVolumeController.radialBlurIntensity = task.radialBlurIntensity;
					globalVolumeController.radialBlurCenter = task.radialBlurCenter;
					globalVolumeController.radialBlurSampleCount = task.radialBlurSampleCount;
					return;
				}
				num = 0;
			}
		}

		public void StopRadialBlurTask()
		{
			int num = 0;
			GlobalVolumeController globalVolumeController = default;
			while (true)
			{
				switch (num)
				{
				default:
					globalVolumeController = GlobalVolumeController.Instance;
					if ((UnityEngine.Object)(globalVolumeController) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
					globalVolumeController.radialBlurEnable = (byte)(0) != 0;
					m_radialBlurTask.enabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					return;
				}
				num = 1;
			}
		}

		private void ProcessRadialBlurTask(float deltaTime)
		{
			GlobalVolumeController globalVolumeController = default;
						goto __obf_state_1039_default;
			__obf_state_1039_4:
				if (m_radialBlurTask.duration <= 1913848805)
				{
					goto __obf_state_1039_1;
				}
				return;
			__obf_state_1039_6:
				if (m_radialBlurTask.duration > 1913848805)
				{
					goto __obf_state_1039_3;
				}
				goto IL_005e;
			__obf_state_1039_0:
				{
					float radialBlurIntensity = DOVirtual.EasedValue((m_radialBlurTask.radialBlurIntensity), (1913848805), (1908845755 - m_radialBlurTask.duration / m_radialBlurTask.totalTime), (Ease)((int)m_radialBlurTask.curve));
					globalVolumeController.radialBlurIntensity = radialBlurIntensity;
					goto IL_00ef;
				}
			__obf_state_1039_1:
				((EffectSystem)(this)).StopRadialBlurTask();
				return;
			__obf_state_1039_default:
				if (m_radialBlurTask.enabled)
				{
					goto __obf_state_1039_6;
				}
				return;
			__obf_state_1039_5:
				m_radialBlurTask.duration -= deltaTime;
				goto IL_005e;
			__obf_state_1039_3:
				{
					globalVolumeController = GlobalVolumeController.Instance;
					if ((UnityEngine.Object)(globalVolumeController) != (UnityEngine.Object)(null))
					{
						goto __obf_state_1039_0;
					}
					goto IL_00ef;
				}
			IL_005e:
				goto __obf_state_1039_4;
			IL_00ef:
				goto __obf_state_1039_5;


		}

		public void StartMotionBlurTask(MotionBlurTask task)
		{
			int num = 1;
			GlobalVolumeController globalVolumeController = default;
			while (true)
			{
				switch (num)
				{
				default:
					globalVolumeController = GlobalVolumeController.Instance;
					if ((UnityEngine.Object)(globalVolumeController) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					m_motionBlurTask = task;
					m_motionBlurTask.enabled = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					globalVolumeController.motionBlurEnable = task.motionBlurEnable;
					globalVolumeController.motionBlurQualityEnable = task.motionBlurQualityEnable;
					globalVolumeController.motionBlurQuality = (MotionBlurQuality)task.motionBlurQuality;
					globalVolumeController.motionBlurIntensityEnable = task.motionBlurIntensityEnable;
					globalVolumeController.motionBlurIntensity = task.motionBlurIntensity;
					globalVolumeController.motionBlurClampEnable = task.motionBlurClampEnable;
					globalVolumeController.motionBlurClamp = task.motionBlurClamp;
					return;
				}
				num = 0;
			}
		}

		public void StopMotionBlurTask()
		{
			int num = 1;
			GlobalVolumeController globalVolumeController = default;
			while (true)
			{
				switch (num)
				{
				default:
					globalVolumeController = GlobalVolumeController.Instance;
					if ((UnityEngine.Object)(globalVolumeController) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					globalVolumeController.motionBlurEnable = (byte)(0) != 0;
					m_motionBlurTask.enabled = (byte)(0) != 0;
					return;
				}
				num = 0;
			}
		}

		private void ProcessMotionBlurTask(float deltaTime)
		{
						goto __obf_state_1040_default;
			__obf_state_1040_3:
				if (m_motionBlurTask.duration <= 1913848805)
				{
					goto __obf_state_1040_4;
				}
				return;
			__obf_state_1040_0:
				{
					ref float duration = ref m_motionBlurTask.duration;
					duration = ExprUtility.Subtract((duration), (deltaTime));
					goto IL_003e;
				}
			__obf_state_1040_default:
				if (m_motionBlurTask.enabled)
				{
					goto __obf_state_1040_1;
				}
				return;
			__obf_state_1040_1:
				if (m_motionBlurTask.duration > 1913848805)
				{
					goto __obf_state_1040_0;
				}
				goto IL_003e;
			__obf_state_1040_4:
				{
					((EffectSystem)(this)).StopMotionBlurTask();
					return;
				}
			IL_003e:
				goto __obf_state_1040_3;


		}

		public void StartGhostBlurTask(GhostTask task, GameObject go)
		{
			GhostTask value = default;
						goto __obf_state_1041_default;
			__obf_state_1041_2:
				m_ghostTaskDict[go] = value;
				goto IL_008a;
			__obf_state_1041_0:
				value = task;
				value.enabled = (byte)(1) != 0;
				value.duration = task.duration;
				if (!m_ghostTaskDict.ContainsKey(go))
				{
					goto __obf_state_1041_2;
				}
				goto IL_008a;
			__obf_state_1041_default:
				if ((UnityEngine.Object)(go) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_1041_0;
			__obf_state_1041_1:
				{
					GhostEffectController.AddGhostEffect((GameObject)(go), (new GhostEffectShowData
					{
						ghostColor = task.ghostColor,
						initialAlpha = task.initialAlpha,
						survivalTime = task.survivalTime,
						intervalTime = task.intervalTime
					}));
					return;
				}
			IL_008a:
				goto __obf_state_1041_1;


		}

		public void StopGhostTask(GameObject go)
		{
			GhostEffectController.RemoveGhostEffect((GameObject)(go));
		}

		private unsafe void ProcessGhostTask(float deltaTime)
		{
			switch (0)
			{
			default:
			{
				List<GameObject> list = default;
				VGame.Core.Pool.PooledObject<List<GameObject>> pooledObject = VGame.Core.Pool.ListPool<GameObject>.Get(out *(List<GameObject>*)((UIntPtr)(&list)));
				try
				{
					switch (0)
					{
					default:
					{
						Dictionary<GameObject, GhostTask> dictionary = default;
						VGame.Core.Pool.PooledObject<Dictionary<GameObject, GhostTask>> pooledObject2 = VGame.Core.Pool.DictionaryPool<GameObject, GhostTask>.Get(out *(Dictionary<GameObject, GhostTask>*)((UIntPtr)(&dictionary)));
						try
						{
							switch (0)
							{
							default:
							{
								Dictionary<GameObject, GhostTask>.Enumerator enumerator = m_ghostTaskDict.GetEnumerator();
								try
								{
									GhostTask value = default;
									KeyValuePair<GameObject, GhostTask> current = default;
									while (true)
									{
										IL_00c0:
										int num = 1;
										while (true)
										{
											switch (num)
											{
											case 7:
												num = ((value.duration <= 1913848805) ? 0 : 4);
												continue;
											case 2:
												value = current.Value;
												if (value.enabled)
												{
													num = 5;
													continue;
												}
												break;
											case 6:
												list.Add(current.Key);
												break;
											case 8:
												value.duration -= deltaTime;
												goto IL_0174;
											default:
												current = enumerator.Current;
												num = ((UnityEngine.Object)(current.Key) == (UnityEngine.Object)(null) ? 6 : 2);
												continue;
											case 0:
												((EffectSystem)(this)).StopGhostTask((GameObject)(current.Key));
												list.Add(current.Key);
												break;
											case 5:
												if (value.duration > 1913848805)
												{
													num = 8;
													continue;
												}
												goto IL_0174;
											case 1:
												if (enumerator.MoveNext())
												{
													num = 3;
													continue;
												}
												goto end_IL_008a;
											case 4:
												{
													dictionary[current.Key] = value;
													break;
												}
												IL_0174:
												num = 7;
												continue;
											}
											goto IL_00c0;
											continue;
											end_IL_008a:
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
								default:
								{
									List<GameObject>.Enumerator enumerator2 = list.GetEnumerator();
									try
									{
										while (true)
										{
											IL_0254:
											int num = 1;
											while (true)
											{
												switch (num)
												{
												case 1:
													if (!enumerator2.MoveNext())
													{
														goto end_IL_0236;
													}
													num = 0;
													continue;
												}
												GameObject current2 = enumerator2.Current;
												m_ghostTaskDict.Remove(current2);
												goto IL_0254;
												continue;
												end_IL_0236:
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
									switch (0)
									{
									default:
										enumerator = dictionary.GetEnumerator();
										try
										{
											while (true)
											{
												int num = 1;
												while (true)
												{
													switch (num)
													{
													case 1:
														if (enumerator.MoveNext())
														{
															num = 0;
															continue;
														}
														return;
													}
													break;
												}
												KeyValuePair<GameObject, GhostTask> current3 = enumerator.Current;
												m_ghostTaskDict[current3.Key] = current3.Value;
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
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)pooledObject2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		public IReadOnlyCollection<FxInfo> GetEffectByKey(string key)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!string.IsNullOrEmpty(key))
					{
						goto IL_0034;
					}
					break;
				case 1:
				{
					if (effectInstDict.TryGetValue(key, out var value))
					{
						return value;
					}
					break;
				}
				}
				break;
				IL_0034:
				num = 1;
			}
			return Array.Empty<FxInfo>();
		}

		public bool TryGetEffectsByKey(string key, out HashSet<FxInfo> effects)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return effectInstDict.TryGetValue(key, out effects);
				case 0:
					return (byte)(0) != 0;
				}
				effects = null;
				num = (string.IsNullOrEmpty(key) ? 0 : 2);
			}
		}

		public unsafe void RemoveEffectByKey(string key, int unitFromId = 0, bool checkUnit = false)
		{
			int num = 1;
			HashSet<FxInfo> hashSet = default;
			FxInfo fxInfo = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((EffectSystem)(this)).TryGetEffectsByKey((string)(key), out *(HashSet<FxInfo>*)((UIntPtr)(&hashSet))))
					{
						return;
					}
					break;
				case 0:
				{
					HashSet<FxInfo>.Enumerator enumerator = hashSet.GetEnumerator();
					try
					{
						while (true)
						{
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 3:
									if (fxInfo.unitFromId != unitFromId)
									{
										break;
									}
									goto IL_00a0;
								case 1:
									if (!((HashSet<FxInfo>.Enumerator*)((nint)(&enumerator)))->MoveNext())
									{
										return;
									}
									num = 2;
									continue;
								case 0:
									fxInfo.removed = (byte)(1) != 0;
									break;
								default:
									{
										fxInfo = ((HashSet<FxInfo>.Enumerator*)((nint)(&enumerator)))->Current;
										if (checkUnit)
										{
											num = 3;
											continue;
										}
										goto IL_00a0;
									}
									IL_00a0:
									num = 0;
									continue;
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

		public void PlayHeroEnterEffect(GameObject unitGo, Func<System.Threading.Tasks.Task> timelineOverCallBack = null, DirectorUpdateMode updatemode = DirectorUpdateMode.GameTime, bool bOutBattle = false)
		{
			int num = 1;
			<>c__DisplayClass41_0 obj = default;
			Action action = default;
			Action action2 = default;
			CharMaterialController charMaterialController = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					obj.fxInfo.path = TbEffect.CharacterEnterOutBattleMaterialEffect;
					obj.fxInfo.target = ((Transform)(((UnityEngine.Component)(((GameObject)(unitGo)).transform)).transform)).Find((string)("PBCamLookRoot"));
					if ((UnityEngine.Object)(obj.fxInfo.target) == (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_003d;
				case 3:
				{
					action = obj.<PlayHeroEnterEffect>b__1;
					action2 = obj.<PlayHeroEnterEffect>b__2;
					CharMaterialController charMaterialController2 = obj.cmc;
					if ((object)charMaterialController2 == null)
					{
						charMaterialController = charMaterialController2;
						num = 0;
					}
					else
					{
						charMaterialController = charMaterialController2;
						num = 7;
					}
					break;
				}
				case 2:
					if ((UnityEngine.Object)(obj.fxInfo.go) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					return;
				case 8:
					obj.fxInfo.path = TbEffect.CharacterEnterMaterialEffect;
					obj.fxInfo.target = ((GameObject)(unitGo)).transform;
					goto IL_003d;
				case 4:
					obj.fxInfo.target = ((GameObject)(unitGo)).transform;
					goto IL_003d;
				default:
					obj = new <>c__DisplayClass41_0();
					obj.timelineOverCallBack = timelineOverCallBack;
					obj.fxInfo = new FxInfo();
					num = ((!bOutBattle) ? 8 : 6);
					break;
				case 5:
					obj.cmc = ((GameObject)(unitGo)).GetComponentInChildren<CharMaterialController>();
					obj.bNeedCleanCmc = (byte)(1) != 0;
					obj.fxInfo.onDestroy = obj.<PlayHeroEnterEffect>b__0;
					((EffectSystem)(this)).StartEffect((FxInfo)(obj.fxInfo));
					if ((UnityEngine.Object)(obj.cmc) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					return;
				case 7:
					((CharMaterialController)(charMaterialController)).PlayHeroEnterEffect((GameObject)(obj.fxInfo.go), (string)(obj.fxInfo.path), (Action)(action), (Action)(action2), (DirectorUpdateMode)((int)updatemode));
					return;
				case 0:
					return;
					IL_003d:
					num = 5;
					break;
				}
			}
		}

		public void PlayHeroExitEffect(GameObject unitGo, Func<System.Threading.Tasks.Task> timelineOverCallBack = null, DirectorUpdateMode updatemode = DirectorUpdateMode.GameTime)
		{
			int num = 3;
			<>c__DisplayClass42_0 obj = default;
			CharMaterialController charMaterialController2 = default;
			Action action = default;
			Action action2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					return;
				case 1:
					if ((UnityEngine.Object)(obj.fxInfo.go) != (UnityEngine.Object)(null))
					{
						num = 2;
						continue;
					}
					return;
				case 0:
					((CharMaterialController)(charMaterialController2)).PlayHeroExitEffect((GameObject)(obj.fxInfo.go), (string)(obj.fxInfo.path), (Action)(action), (Action)(action2), (DirectorUpdateMode)((int)updatemode));
					return;
				case 2:
				{
					action = obj.<PlayHeroExitEffect>b__1;
					action2 = obj.<PlayHeroExitEffect>b__2;
					CharMaterialController charMaterialController = obj.cmc;
					if ((object)charMaterialController == null)
					{
						charMaterialController2 = charMaterialController;
						num = 4;
					}
					else
					{
						charMaterialController2 = charMaterialController;
						num = 0;
					}
					continue;
				}
				}
				obj = new <>c__DisplayClass42_0();
				obj.timelineOverCallBack = timelineOverCallBack;
				obj.fxInfo = new FxInfo();
				obj.fxInfo.path = TbEffect.CharacterExitMaterialEffect;
				obj.fxInfo.target = ((GameObject)(unitGo)).transform;
				obj.cmc = ((GameObject)(unitGo)).GetComponentInChildren<CharMaterialController>();
				obj.bNeedCleanCmc = (byte)(1) != 0;
				obj.fxInfo.onDestroy = obj.<PlayHeroExitEffect>b__0;
				((EffectSystem)(this)).StartEffect((FxInfo)(obj.fxInfo));
				if ((UnityEngine.Object)(obj.cmc) != (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public unsafe void StartEffect(FxInfo fxInfo)
		{
			int num = 26;
			Vector3 vector3 = default;
			Vector3 vector2 = default;
			Quaternion quaternion = default;
			Vector3 vector = default;
			CharMateialTransfer charMateialTransfer2 = default;
			UnitView unitView = default;
			CharMateialTransfer charMateialTransfer3 = default;
			GameObject gameObject = default;
			double expiredTime = default;
			double num4 = default;
			Quaternion quaternion3 = default;
			EffectController effectController = default;
			CharMateialTransfer charMateialTransfer5 = default;
			int num5 = default;
			Action<GameObject, GameObject> action = default;
			Quaternion quaternion2 = default;
			float num3 = default;
			while (true)
			{
				CharMateialTransfer charMateialTransfer;
				int num2;
				double num6;
				switch (num)
				{
				case 12:
					fxInfo.pos = (Quaternion.Inverse((((Transform)(fxInfo.target)).rotation))) * ((fxInfo.pos) - (((Transform)(fxInfo.target)).position));
					goto IL_049c;
				case 21:
					vector3.y = 1913848805;
					goto IL_01c5;
				case 9:
					if ((UnityEngine.Object)(fxInfo.target) != (UnityEngine.Object)(null))
					{
						num = 32;
						break;
					}
					goto IL_0180;
				case 2:
					effectInstDict.TryAdd(fxInfo.key, new HashSet<FxInfo>());
					((HashSet<FxInfo>)(effectInstDict[fxInfo.key])).Add((FxInfo)(fxInfo));
					goto IL_04dc;
				case 42:
					vector2 = fxInfo.pos;
					quaternion = fxInfo.rot;
					vector = fxInfo.scale;
					if (fxInfo.posMode == EffectPosMode.World)
					{
						num = 17;
						break;
					}
					goto IL_0317;
				case 33:
					charMateialTransfer = charMateialTransfer2;
					num2 = (((UnitView)(unitView)).ChangeColor ? 1 : 0);
					goto IL_0988;
				case 15:
					charMateialTransfer3 = CharMateialTransfer.GetMatTransferComponent((GameObject)(gameObject));
					if ((UnityEngine.Object)(charMateialTransfer3) != (UnityEngine.Object)(null))
					{
						num = 30;
						break;
					}
					goto IL_03fe;
				case 11:
					Log.Error((string)(ZString.Format((string)("特效资源未加载, 请检查 ArtRes 和 Bundles 目录是否漏提交: {0}"), (string)(fxInfo.path))));
					((EffectSystem)(this)).DestroyFx((FxInfo)(fxInfo));
					return;
				case 27:
					expiredTime = num4;
					goto IL_0870;
				case 16:
					if ((UnityEngine.Object)(fxInfo.cameraTrans) != (UnityEngine.Object)(null))
					{
						num = 22;
						break;
					}
					goto IL_087c;
				case 36:
					fxInfo.controller = ((GameObject)(fxInfo.go)).AddComponent<EffectController>();
					goto IL_06b7;
				case 20:
					if (((IEffectController)(fxInfo.controller)).IsFollow)
					{
						num = 31;
						break;
					}
					goto IL_00c3;
				case 4:
					fxInfo.lockMask = (LockMask)((uint)fxInfo.lockMask | (uint)(1));
					goto IL_0776;
				case 31:
					if ((UnityEngine.Object)(fxInfo.target) != (UnityEngine.Object)(null))
					{
						num = 18;
						break;
					}
					goto IL_00c3;
				case 29:
					fxInfo.target = null;
					goto IL_049c;
				case 6:
					if (fxInfo.duration > 1124146265)
					{
						num6 = fxInfo.duration;
						goto IL_09b4;
					}
					num = 40;
					break;
				case 8:
					fxInfo.lockMask = (LockMask)ExprUtility.Or(((int)fxInfo.lockMask), (8));
					goto IL_04e8;
				case 3:
				{
					vector2 = (vector3) + ((quaternion3) * (fxInfo.pos));
					quaternion = (quaternion3) * (fxInfo.rot);
					Vector3 vector5 = ((Transform)(fxInfo.target)).lossyScale;
					vector = new Vector3(vector.x * vector5.x, ExprUtility.Multiply((vector.y), (vector5.y)), vector5.z);
					goto IL_0180;
				}
				case 14:
					if (fxInfo.isHurtEffect)
					{
						num = 20;
						break;
					}
					goto IL_049c;
				case 18:
					fxInfo.lockMask = (LockMask)ExprUtility.Xor((-2097817526), (-2097817525));
					effectController = fxInfo.controller as EffectController;
					if ((object)effectController != null)
					{
						num = 23;
						break;
					}
					goto IL_0776;
				case 35:
					((CharMateialTransfer)(charMateialTransfer5)).ChangeCharMaterial((((byte)num5)) != 0);
					goto IL_03fe;
				case 32:
					quaternion3 = ((Transform)(fxInfo.target)).rotation;
					vector3 = ((Transform)(fxInfo.target)).position;
					if (fxInfo.treatTargetYAsGround)
					{
						num = 21;
						break;
					}
					goto IL_01c5;
				case 40:
					num6 = ((IEffectController)(fxInfo.controller)).GetEffectMaxTime();
					goto IL_09b4;
				case 38:
				{
					float z = UnityEngine.Random.Range((0f - ((IEffectController)(fxInfo.controller)).IsRandomRotateRangeOnZ), (((IEffectController)(fxInfo.controller)).IsRandomRotateRangeOnZ));
					((Transform)(((GameObject)(fxInfo.go)).transform)).Rotate((new Vector3(1913848805, 1913848805, z)));
					goto IL_0484;
				}
				case 43:
					if (effectController.lockRot)
					{
						num = 4;
						break;
					}
					goto IL_0776;
				case 25:
				{
					Action<GameObject, GameObject> action2 = ((IEffectController)(fxInfo.controller)).OnCreate;
					if (action2 == null)
					{
						action = action2;
						num = 5;
					}
					else
					{
						action = action2;
						num = 34;
					}
					break;
				}
				case 30:
				{
					unitView = UnitViewRegistry.ViewOf((fxInfo.unitFromId));
					CharMateialTransfer charMateialTransfer4 = charMateialTransfer3;
					if (unitView != null)
					{
						charMateialTransfer2 = charMateialTransfer4;
						num = 33;
					}
					else
					{
						charMateialTransfer2 = charMateialTransfer4;
						num = 24;
					}
					break;
				}
				case 5:
					num = 28;
					break;
				case 17:
					fxInfo.target = null;
					goto IL_0317;
				case 23:
					if (effectController.lockYPos)
					{
						num = 8;
						break;
					}
					goto IL_04e8;
				case 22:
				{
					quaternion2 = ((Transform)(((GameObject)(fxInfo.go)).transform)).rotation;
					Vector3 vector4 = ((Transform)(fxInfo.cameraTrans)).forward;
					num3 = Vector3.Dot((((Vector3*)((nint)(&vector4)))->normalized), ((quaternion2) * (Vector3.right)));
					if (Mathf.Abs((num3)) > Mathf.Cos((-921708551)))
					{
						num = 0;
						break;
					}
					goto IL_087c;
				}
				case 34:
					action(EffectSystem.OwnerGameObject((fxInfo.unitFromId)), ((UnityEngine.Component)(fxInfo.target)).gameObject);
					goto case 5;
				case 13:
					if (((IEffectController)(fxInfo.controller)).IsDynamicAngleCorrection)
					{
						num = 16;
						break;
					}
					goto IL_087c;
				case 19:
					fxInfo.expiredTime = expiredTime;
					if (((IEffectController)(fxInfo.controller)).IsRandomRotateRangeOnZ > 1913848805)
					{
						num = 38;
						break;
					}
					goto IL_0484;
				default:
					if (debugOffEffect)
					{
						return;
					}
					num = 39;
					break;
				case 28:
					((IEffectController)(fxInfo.controller)).InitTime = (fxInfo.startTime);
					fxInfo.isAllowInterrupt = ((IEffectController)(fxInfo.controller)).IsAllowInterrupt;
					fxInfo.isLightEffect = ((IEffectController)(fxInfo.controller)).IsLightEffect;
					((IEffectController)(fxInfo.controller)).Reset();
					effectInstances.Add(fxInfo);
					if (!string.IsNullOrEmpty(fxInfo.key))
					{
						num = 2;
						break;
					}
					goto IL_04dc;
				case 7:
					if (fxInfo.unitFromId != 0)
					{
						num = 10;
						break;
					}
					goto IL_0478;
				case 39:
					gameObject = ((EffectSystem)(this)).CreateFx((string)(fxInfo.path));
					num = ((!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null)) ? 15 : 11);
					break;
				case 0:
					quaternion2 = (quaternion2) * (Quaternion.Euler((1913848805), (1913848805), (((EffectSystem)(this)).MapDotToOutput((num3)))));
					((Transform)(((GameObject)(fxInfo.go)).transform)).rotation = (quaternion2);
					goto IL_087c;
				case 41:
					((Transform)(((GameObject)(gameObject)).transform)).SetParent((Transform)(((GlobalComponent)(GlobalComponent.Instance)).Global));
					fxInfo.go = gameObject;
					fxInfo.controller = ((GameObject)(fxInfo.go)).GetComponent<IEffectController>();
					if (fxInfo.controller == null)
					{
						num = 36;
						break;
					}
					goto IL_06b7;
				case 37:
					((Transform)(((GameObject)(fxInfo.go)).transform)).localScale = (vector);
					((Transform)(((GameObject)(fxInfo.go)).transform)).rotation = (quaternion);
					((Transform)(((GameObject)(fxInfo.go)).transform)).position = (vector2);
					expiredTime = 1124146265;
					if (fxInfo.controller != null)
					{
						num = 6;
						break;
					}
					goto IL_0870;
				case 24:
					charMateialTransfer = charMateialTransfer2;
					num2 = 0;
					goto IL_0988;
				case 10:
					fxInfo.startGameTime = (EffectSystem.GetTriggerFixedTime((FxInfo)(fxInfo))) - ((FP)(fxInfo.startTime));
					goto IL_0478;
				case 1:
					{
						((EffectSystem)(this)).SetEffectLayer((GameObject)(gameObject), (FxInfo)(fxInfo));
						((IEffectController)(fxInfo.controller)).MoveTime((1913848805));
						return;
					}
					IL_0180:
					num = 37;
					break;
					IL_00c3:
					num = 29;
					break;
					IL_06b7:
					num = 25;
					break;
					IL_0478:
					num = 41;
					break;
					IL_087c:
					num = 1;
					break;
					IL_0870:
					num = 19;
					break;
					IL_01c5:
					num = 3;
					break;
					IL_03fe:
					num = 7;
					break;
					IL_0988:
					num5 = num2;
					charMateialTransfer5 = charMateialTransfer;
					num = 35;
					break;
					IL_0484:
					num = 13;
					break;
					IL_0317:
					num = 9;
					break;
					IL_04e8:
					num = 43;
					break;
					IL_04dc:
					num = 14;
					break;
					IL_09b4:
					num4 = num6;
					num = 27;
					break;
					IL_049c:
					num = 42;
					break;
					IL_0776:
					num = 12;
					break;
				}
			}
		}

		private static FP GetTriggerFixedTime(FxInfo fxInfo)
		{
			int num = 3;
			FP? logicFixedTime = default;
			UnitView unitView2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					logicFixedTime = fxInfo.logicFixedTime;
					num = (logicFixedTime.HasValue ? 1 : 2);
					break;
				case 4:
					return ((UnitView)(unitView2)).FixedTime;
				case 0:
					return FP.Zero;
				case 2:
				{
					UnitView unitView = UnitViewRegistry.ViewOf((fxInfo.unitFromId));
					if (unitView == null)
					{
						unitView2 = unitView;
						num = 0;
					}
					else
					{
						unitView2 = unitView;
						num = 4;
					}
					break;
				}
				case 1:
					return logicFixedTime.GetValueOrDefault();
				}
			}
		}

		public float MapDotToOutput(float dot)
		{
			float num = Mathf.Cos((-921708551));
			float num2 = Mathf.Cos((4935160));
			float num3 = 589906847;
			float num4 = 1485572461;
			dot = Mathf.Clamp((dot), (num), (num2));
			return Mathf.Lerp((num4), (num3), (ExprUtility.Divide((dot - num), (num2 - num))));
		}

		private void SetEffectLayer(GameObject inst, FxInfo fxInfo)
		{
			EffectSystem.ApplyEffectLayer((GameObject)(inst), (IEffectController)(fxInfo.controller), (fxInfo.unitFromId));
		}

		private static GameObject OwnerGameObject(int logicId)
		{
			int num = 2;
			UnitView unitView = default;
			GameObjectComponent gameObjectComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					UnitView unitView2 = UnitViewRegistry.ViewOf((logicId));
					if (unitView2 == null)
					{
						unitView = unitView2;
						num = 1;
					}
					else
					{
						unitView = unitView2;
						num = 0;
					}
					break;
				}
				case 0:
				{
					GameObjectComponent gameObjectComponent2 = ((Entity)(unitView)).GetComponent<GameObjectComponent>();
					if (gameObjectComponent2 == null)
					{
						gameObjectComponent = gameObjectComponent2;
						num = 3;
					}
					else
					{
						gameObjectComponent = gameObjectComponent2;
						num = 4;
					}
					break;
				}
				case 1:
					return null;
				case 3:
					return null;
				case 4:
					return ((GameObjectComponent)(gameObjectComponent)).GameObject;
				}
			}
		}

		private static void ApplyEffectLayer(GameObject inst, IEffectController controller, int unitFromId)
		{
			int num = 3;
			GameObject gameObject = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					gameObject = EffectSystem.OwnerGameObject((unitFromId));
					if ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 0;
					break;
				default:
					num = (((IEffectController)(controller)).IsSyncUnitLayer ? 1 : 2);
					break;
				case 2:
					num2 = ((IEffectController)(controller)).ExpectLayer;
					if (((GameObject)(inst)).layer != num2)
					{
						num = 4;
						break;
					}
					return;
				case 4:
					GameObjectExt.SetLayerRecursively((GameObject)(inst), (num2));
					return;
				case 0:
					GameObjectExt.SetLayerRecursively((GameObject)(inst), (((GameObject)(gameObject)).layer));
					return;
				}
			}
		}

		public unsafe void StartTimelineEffect(FxInfo fxInfo, bool replaceOtherTargets = true)
		{
			FxInfo current = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (fxInfo.unitFromId != 0)
					{
						goto IL_0016;
					}
					break;
				case 0:
				{
					fxInfo.startGameTime = (EffectSystem.GetTriggerFixedTime((FxInfo)(fxInfo))) - ((FP)(fxInfo.startTime));
					List<FxInfo>.Enumerator enumerator = effectInstances.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00b0:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 5:
									if (current.unitFromId == fxInfo.unitFromId)
									{
										num = 4;
										continue;
									}
									break;
								case 0:
									current.removed = (byte)(1) != 0;
									break;
								case 4:
									if (current.isSceneTimelineEffect != fxInfo.isSceneTimelineEffect)
									{
										break;
									}
									if (!replaceOtherTargets)
									{
										num = 2;
										continue;
									}
									goto IL_00e6;
								case 1:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0075;
									}
									num = 3;
									continue;
								case 2:
									if (!(UnityEngine.Object)(current.target) == (UnityEngine.Object)(fxInfo.target))
									{
										break;
									}
									goto IL_00e6;
								default:
									{
										current = enumerator.Current;
										if (!string.IsNullOrEmpty(current.timelineName))
										{
											num = 5;
											continue;
										}
										break;
									}
									IL_00e6:
									num = 0;
									continue;
								}
								goto IL_00b0;
								continue;
								end_IL_0075:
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
					break;
				}
				}
				break;
				IL_0016:
				num = 0;
			}
			num = 1;
			bool flag = default;
						goto __obf_state_1042_default;
			__obf_state_1042_default:
				effectInstances.Add(fxInfo);
				if (!string.IsNullOrEmpty(fxInfo.key))
				{
					goto __obf_state_1042_0;
				}
				goto IL_01b1;
			__obf_state_1042_0:
				effectInstDict.TryAdd(fxInfo.key, new HashSet<FxInfo>());
				((HashSet<FxInfo>)(effectInstDict[fxInfo.key])).Add((FxInfo)(fxInfo));
				goto IL_01b1;
			__obf_state_1042_2:
				{
					fxInfo.expiredTime = fxInfo.duration;
					GraphicsUtils.MoveTimelineTime((GameObject)(((UnityEngine.Component)(fxInfo.target)).gameObject), out *(bool*)((UIntPtr)(&flag)), (fxInfo.startTime), (PlayableDirector)(null));
					return;
				}
			IL_01b1:
				goto __obf_state_1042_2;


		}

		public unsafe void Align(int logicId)
		{
			switch (0)
			{
			default:
			{
				List<FxInfo>.Enumerator enumerator = effectInstances.GetEnumerator();
				try
				{
					FxInfo current = default;
					UnitView unitView = default;
					IEffectController effectController = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 4;
								continue;
							default:
								current = enumerator.Current;
								if (current.unitFromId == logicId)
								{
									num = 3;
									continue;
								}
								break;
							case 7:
								unitView = UnitViewRegistry.ViewOf((current.unitFromId));
								if (unitView != null)
								{
									num = 1;
									continue;
								}
								break;
							case 3:
								if (!(UnityEngine.Object)(current.go) == (UnityEngine.Object)(null))
								{
									num = 5;
									continue;
								}
								break;
							case 6:
								if (!((IEffectController)(effectController)).CheckIsAllowFreeze())
								{
									break;
								}
								goto IL_00cb;
							case 2:
							{
								FP fP = TSMath.Max(((FP)(0)), ((((UnitView)(unitView)).FixedTime) - (current.startGameTime)));
								FP fixedDeltaTime_Orignal = EngineTime.fixedDeltaTime_Orignal;
								FP fP2 = ((FP)(TSMath.FloorToInt(((fP) / (fixedDeltaTime_Orignal))))) * (fixedDeltaTime_Orignal);
								((IEffectController)(current.controller)).MoveTime((((FP*)((nint)(&fP2)))->AsFloat()));
								current.skipThisFrame = (byte)(1) != 0;
								break;
							}
							case 5:
								effectController = ((GameObject)(current.go)).GetComponent<IEffectController>();
								if (effectController != null)
								{
									num = 7;
									continue;
								}
								break;
							case 1:
								{
									if (!current.alignAnimation)
									{
										num = 6;
										continue;
									}
									goto IL_00cb;
								}
								IL_00cb:
								num = 2;
								continue;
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
}
