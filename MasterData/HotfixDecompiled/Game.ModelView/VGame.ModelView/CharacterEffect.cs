namespace VGame.ModelView
{
	public class CharacterEffect : MonoBehaviour
	{
		public EffectInfo effectInfo;

		public CharMaterialController charMaterialController;

		private EffectPlayback effectPlayback;

		private Transform cameraTransform;

		private EffectCharCounter effectCharCounter;

		private object carrierAction;

		private readonly List<CarrierEffectPlayer> carrierPlayers = new List<CarrierEffectPlayer>();

		private void Awake()
		{
			charMaterialController = ((GameObject)(((UnityEngine.Component)(this)).gameObject)).GetComponentInChildren<CharMaterialController>();
			effectPlayback = new EffectPlayback(charMaterialController, (byte)(0) != 0);
			effectCharCounter = ((UnityEngine.Component)(this)).GetComponent<EffectCharCounter>();
		}

		private void OnDisable()
		{
			((CharacterEffect)(this)).EndCarrierAction((null));
		}

		private void OnDestroy()
		{
			int num = 0;
			EffectPlayback effectPlayback = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 2:
					((EffectPlayback)(effectPlayback)).Clear();
					return;
				}
				((CharacterEffect)(this)).EndCarrierAction((null));
				EffectPlayback effectPlayback2 = this.effectPlayback;
				if (effectPlayback2 == null)
				{
					effectPlayback = effectPlayback2;
					num = 1;
				}
				else
				{
					effectPlayback = effectPlayback2;
					num = 2;
				}
			}
		}

		public void SetCameraTransform(Transform value)
		{
			switch (0)
			{
			default:
			{
				cameraTransform = value;
				List<CarrierEffectPlayer>.Enumerator enumerator = carrierPlayers.GetEnumerator();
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
						((CarrierEffectPlayer)(enumerator.Current)).SetCameraTransform((Transform)(value));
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

		public void BeginCarrierAction(object action, int logicId, string animName, string variantEffectKey, FP startPlayTime, int cutFrame)
		{
			int num = 0;
			Dictionary<string, List<EffectGroup>> dictionary = default;
			object obj3 = default;
			List<EffectGroup> value = default;
			EffectInfo effectInfo = default;
			EffectGroup current = default;
			object obj = default;
			CarrierEffectData current2 = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 3:
					dictionary = (Dictionary<string, List<EffectGroup>>)obj3;
					if (dictionary == null)
					{
						return;
					}
					num = 5;
					break;
				case 5:
					value = null;
					if (!string.IsNullOrEmpty(variantEffectKey))
					{
						num = 7;
						break;
					}
					goto IL_004c;
				default:
				{
					((CharacterEffect)(this)).EndCarrierAction((null));
					carrierAction = action;
					EffectInfo effectInfo2 = this.effectInfo;
					if (effectInfo2 == null)
					{
						effectInfo = effectInfo2;
						num = 6;
					}
					else
					{
						effectInfo = effectInfo2;
						num = 8;
					}
					break;
				}
				case 1:
					if (!string.IsNullOrEmpty(animName))
					{
						num = 2;
						break;
					}
					goto IL_0097;
				case 2:
					dictionary.TryGetValue(animName, out value);
					goto IL_0097;
				case 6:
					obj2 = null;
					goto IL_0112;
				case 8:
					obj2 = effectInfo.effectCache;
					goto IL_0112;
				case 7:
					dictionary.TryGetValue(variantEffectKey, out value);
					goto IL_004c;
				case 4:
					{
						List<EffectGroup>.Enumerator enumerator = value.GetEnumerator();
						try
						{
							while (true)
							{
								switch (0)
								{
								}
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 2;
								while (true)
								{
									switch (num)
									{
									default:
										current = enumerator.Current;
										obj = current?.carrierEffectDatas;
										num = 1;
										continue;
									case 1:
										if (obj != null)
										{
											num = 0;
											continue;
										}
										break;
									case 0:
									{
										List<CarrierEffectData>.Enumerator enumerator2 = current.carrierEffectDatas.GetEnumerator();
										try
										{
											while (true)
											{
												IL_01d9:
												num = 1;
												while (true)
												{
													switch (num)
													{
													default:
														current2 = enumerator2.Current;
														if (current2 != null)
														{
															num = 0;
															continue;
														}
														break;
													case 1:
														if (!enumerator2.MoveNext())
														{
															goto end_IL_01a1;
														}
														num = 2;
														continue;
													case 0:
													{
														CarrierEffectPlayer carrierEffectPlayer = new CarrierEffectPlayer(this, current2, logicId, startPlayTime, cutFrame);
														((CarrierEffectPlayer)(carrierEffectPlayer)).SetCameraTransform((Transform)(cameraTransform));
														carrierPlayers.Add(carrierEffectPlayer);
														((CarrierEffectPlayer)(carrierEffectPlayer)).Start();
														break;
													}
													}
													goto IL_01d9;
													continue;
													end_IL_01a1:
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
										break;
									}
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
					IL_0112:
					obj3 = obj2;
					num = 3;
					break;
					IL_0097:
					if (value == null)
					{
						return;
					}
					num = 4;
					break;
					IL_004c:
					if (value == null)
					{
						num = 1;
						break;
					}
					goto IL_0097;
				}
			}
		}

		public void EndCarrierAction(object action = null)
		{
			int num;
			if (action != null)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0025;
			IL_0025:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				carrierAction = null;
				List<CarrierEffectPlayer>.Enumerator enumerator = carrierPlayers.GetEnumerator();
				try
				{
					while (true)
					{
						IL_0084:
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0054;
								}
								num = 0;
								continue;
							}
							((CarrierEffectPlayer)(enumerator.Current)).Stop();
							goto IL_0084;
							continue;
							end_IL_0054:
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
				carrierPlayers.Clear();
				return;
			}
			}
			if (action != carrierAction)
			{
				return;
			}
			goto IL_0025;
		}

		public void ClearAllEffects()
		{
			int num = 0;
			EffectPlayback effectPlayback = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((EffectPlayback)(effectPlayback)).Clear();
					goto case 1;
				case 1:
					num = 3;
					continue;
				case 3:
					((CharacterEffect)(this)).ClearActionSorting();
					return;
				}
				((CharacterEffect)(this)).EndCarrierAction((null));
				EffectPlayback effectPlayback2 = this.effectPlayback;
				if (effectPlayback2 == null)
				{
					effectPlayback = effectPlayback2;
					num = 1;
				}
				else
				{
					effectPlayback = effectPlayback2;
					num = 2;
				}
			}
		}

		public void BeginActionSorting(string animName, string variantEffectKey)
		{
			int num = 3;
			EffectCharCounter effectCharCounter6 = default;
			EffectAnimationClipData effectAnimationClipData = default;
			Dictionary<string, List<EffectGroup>> dictionary = default;
			List<EffectGroup> value = default;
			EffectCharCounter effectCharCounter3 = default;
			object obj4 = default;
			EffectGroup effectGroup = default;
			EffectInfo effectInfo2 = default;
			EffectCharCounter effectCharCounter7 = default;
			int num5 = default;
			object obj = default;
			EffectCharCounter effectCharCounter = default;
			int num2 = default;
			while (true)
			{
				EffectCharCounter effectCharCounter5;
				int num4;
				EffectCharCounter effectCharCounter4;
				int num3;
				object obj3;
				object obj2;
				switch (num)
				{
				case 16:
					effectCharCounter5 = effectCharCounter6;
					num4 = effectAnimationClipData.orderInLayer;
					goto IL_029b;
				case 1:
					dictionary.TryGetValue(animName, out value);
					goto IL_0170;
				case 14:
					effectCharCounter4 = effectCharCounter3;
					num3 = 0;
					goto IL_0272;
				case 13:
					if (value.Count <= ExprUtility.Multiply((-1691519837), (0)))
					{
						goto IL_007a;
					}
					num = 19;
					break;
				default:
					if ((UnityEngine.Object)(this.effectCharCounter) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 15;
					break;
				case 2:
					effectCharCounter5 = effectCharCounter6;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_029b;
				case 5:
					effectCharCounter4 = effectCharCounter3;
					num3 = effectAnimationClipData.sortingLayerID;
					goto IL_0272;
				case 4:
					dictionary = (Dictionary<string, List<EffectGroup>>)obj4;
					if (dictionary != null)
					{
						num = 17;
						break;
					}
					goto IL_0170;
				case 0:
					if (!string.IsNullOrEmpty(animName))
					{
						num = 1;
						break;
					}
					goto IL_0170;
				case 19:
				{
					EffectGroup effectGroup2 = value[ExprUtility.Multiply((-1691519837), (0))];
					if (effectGroup2 == null)
					{
						effectGroup = effectGroup2;
						num = 11;
					}
					else
					{
						effectGroup = effectGroup2;
						num = 7;
					}
					break;
				}
				case 7:
					obj3 = effectGroup.animationClipData;
					goto IL_024b;
				case 6:
					obj2 = effectInfo2.effectCache;
					goto IL_0224;
				case 11:
					obj3 = null;
					goto IL_024b;
				case 17:
					if (!string.IsNullOrEmpty(variantEffectKey))
					{
						num = 10;
						break;
					}
					goto IL_013a;
				case 9:
				{
					((EffectCharCounter)(effectCharCounter7)).SetSortingLayerAndApply((num5));
					EffectCharCounter effectCharCounter8 = this.effectCharCounter;
					if (effectAnimationClipData == null)
					{
						effectCharCounter6 = effectCharCounter8;
						num = 2;
					}
					else
					{
						effectCharCounter6 = effectCharCounter8;
						num = 16;
					}
					break;
				}
				case 10:
					dictionary.TryGetValue(variantEffectKey, out value);
					goto IL_013a;
				case 15:
				{
					value = null;
					EffectInfo effectInfo = this.effectInfo;
					if (effectInfo == null)
					{
						effectInfo2 = effectInfo;
						num = 18;
					}
					else
					{
						effectInfo2 = effectInfo;
						num = 6;
					}
					break;
				}
				case 18:
					obj2 = null;
					goto IL_0224;
				case 8:
				{
					effectAnimationClipData = (EffectAnimationClipData)obj;
					EffectCharCounter effectCharCounter2 = this.effectCharCounter;
					if (effectAnimationClipData == null)
					{
						effectCharCounter3 = effectCharCounter2;
						num = 14;
					}
					else
					{
						effectCharCounter3 = effectCharCounter2;
						num = 5;
					}
					break;
				}
				case 12:
					{
						((EffectCharCounter)(effectCharCounter)).SetOrderInLayerAndApply((num2));
						return;
					}
					IL_024b:
					obj = obj3;
					num = 8;
					break;
					IL_013a:
					if (value == null)
					{
						num = 0;
						break;
					}
					goto IL_0170;
					IL_0272:
					num5 = num3;
					effectCharCounter7 = effectCharCounter4;
					num = 9;
					break;
					IL_0224:
					obj4 = obj2;
					num = 4;
					break;
					IL_0170:
					if (value != null)
					{
						num = 13;
						break;
					}
					goto IL_007a;
					IL_029b:
					num2 = num4;
					effectCharCounter = effectCharCounter5;
					num = 12;
					break;
					IL_007a:
					obj3 = null;
					goto IL_024b;
				}
			}
		}

		public void ClearActionSorting()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(effectCharCounter) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
					((EffectCharCounter)(effectCharCounter)).SetSortingLayerAndApply((0));
					((EffectCharCounter)(effectCharCounter)).SetOrderInLayerAndApply((ExprUtility.Multiply((-1691519837), (0))));
					return;
				}
				num = 1;
			}
		}

		private static string GetFxAnimKey(string animName, string variantEffectKey)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ZString.Concat((string)(variantEffectKey), (string)("@"), (string)(animName));
				}
				if (!string.IsNullOrEmpty(variantEffectKey))
				{
					num = 1;
					continue;
				}
				return animName;
			}
		}

		public unsafe void UpdateEffect(int logicId, string animName, FP currentTime, FP animStartTime, int animCutFrame, Transform cameraTr, GameObject terrainRoot, Dictionary<string, Transform> vp, string variantEffectKey = null, FP? logicFixedTime = null)
		{
			int num = 6;
			string text = default;
			List<EffectGroup> value = default;
			EffectInfo effectInfo = default;
			object obj7 = default;
			EffectPlayback effectPlayback2 = default;
			object obj2 = default;
			ref EffectPlaybackContext reference2 = default;
			EffectGroup current = default;
			object obj4 = default;
			ref EffectPlaybackContext reference3 = default;
			object obj5 = default;
			EffectPlayback effectPlayback4 = default;
			float num4 = default;
			EffectGroup current2 = default;
			PlayableDirector playableDirector = default;
			int num3 = default;
			while (true)
			{
				object obj6;
				switch (num)
				{
				case 0:
					text = CharacterEffect.GetFxAnimKey((string)(animName), (string)(variantEffectKey));
					((EffectPlayback)(this.effectPlayback)).Tick((string)(text), (currentTime));
					value = null;
					if (!string.IsNullOrEmpty(variantEffectKey))
					{
						num = 3;
						break;
					}
					goto IL_0094;
				case 2:
				{
					EffectInfo effectInfo2 = this.effectInfo;
					if (effectInfo2 == null)
					{
						effectInfo = effectInfo2;
						num = 8;
					}
					else
					{
						effectInfo = effectInfo2;
						num = 4;
					}
					break;
				}
				default:
					((CharacterEffect)(this)).SetCameraTransform((Transform)(cameraTr));
					if (this.effectPlayback != null)
					{
						num = 2;
						break;
					}
					return;
				case 5:
					if (obj7 != null)
					{
						num = 0;
						break;
					}
					return;
				case 8:
					obj6 = null;
					goto IL_0128;
				case 7:
					if (!this.effectInfo.effectCache.TryGetValue(animName, out value))
					{
						return;
					}
					goto IL_006a;
				case 4:
					obj6 = effectInfo.effectCache;
					goto IL_0128;
				case 3:
					this.effectInfo.effectCache.TryGetValue(variantEffectKey, out value);
					goto IL_0094;
				case 1:
					{
						FP fP = ((currentTime) - (animStartTime)) / (EngineTime.fixedDeltaTime_Orignal);
						int num2 = ((FP*)((nint)(&fP)))->AsInt();
						bool flag = num2 == ExprUtility.Multiply((-1691519837), (0));
						num2 += animCutFrame;
						((EffectPlayback)(this.effectPlayback)).BeginFrame((string)(text), (num2));
						EffectPlaybackContext effectPlaybackContext = new EffectPlaybackContext(logicId, currentTime, ((currentTime) - (animStartTime)) + (((FP)(animCutFrame)) * (EngineTime.fixedDeltaTime_Orignal)), num2, num2, flag, cameraTr, vp, logicFixedTime);
						List<EffectGroup>.Enumerator enumerator = value.GetEnumerator();
						try
						{
							while (true)
							{
								IL_021e:
								num = 0;
								while (true)
								{
									EffectPlayback effectPlayback;
									object obj;
									ref EffectPlaybackContext reference;
									object obj3;
									switch (num)
									{
									case 3:
										effectPlayback = effectPlayback2;
										obj = obj2;
										reference = ref reference2;
										obj3 = null;
										break;
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_01e5;
										}
										num = 4;
										continue;
									default:
									{
										current = enumerator.Current;
										EffectPlayback effectPlayback3 = this.effectPlayback;
										string text2 = text;
										if (current == null)
										{
											reference2 = ref effectPlaybackContext;
											obj2 = text2;
											effectPlayback2 = effectPlayback3;
											num = 3;
										}
										else
										{
											reference2 = ref effectPlaybackContext;
											obj2 = text2;
											effectPlayback2 = effectPlayback3;
											num = 1;
										}
										continue;
									}
									case 2:
										goto IL_023f;
									case 1:
										effectPlayback = effectPlayback2;
										obj = obj2;
										reference = ref reference2;
										obj3 = current.materialClipDatas;
										break;
									}
									obj4 = obj3;
									reference3 = ref reference;
									obj5 = obj;
									effectPlayback4 = effectPlayback;
									num = 2;
									continue;
									IL_023f:
									((EffectPlayback)(effectPlayback4)).PlayMaterials((string)(obj5), in *(EffectPlaybackContext*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference3)), (List<MaterialClipData>)(obj4));
									goto IL_021e;
									continue;
									end_IL_01e5:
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
						enumerator = value.GetEnumerator();
						try
						{
							do
							{
								num = 4;
								while (true)
								{
									switch (num)
									{
									case 3:
									{
										ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
										ET.Scene scene = SceneUtil.FirstCurrentScene();
										Evt_ShowTimelineFx evt_ShowTimelineFx = new Evt_ShowTimelineFx
										{
											FxInfo = new FxInfo
											{
												target = ((GameObject)(terrainRoot)).transform,
												unitFromId = logicId,
												isSceneTimelineEffect = ((byte)(1) != 0),
												isAllowInterrupt = ((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0),
												startTime = num4,
												duration = -2031774981,
												timelineName = current2.sceneClipData.timelineName,
												logicFixedTime = logicFixedTime
											}
										};
										TraceRt.ViewEnter((ExprUtility.Multiply((-1409304531), (2105371967))));
										((ET.EventSystem)(eventSystem)).Publish((ET.Scene)(scene), (evt_ShowTimelineFx));
										TraceRt.ViewExit();
										goto IL_0330;
									}
									case 2:
										GraphicsUtils.InitActorSceneTimeline((GameObject)(terrainRoot), (string)(current2.sceneClipData.timelineName), (num4), out *(PlayableDirector*)((UIntPtr)(&playableDirector)));
										if ((UnityEngine.Object)(playableDirector) != (UnityEngine.Object)(null))
										{
											num = 3;
											continue;
										}
										goto IL_0330;
									case 4:
										if (!enumerator.MoveNext())
										{
											return;
										}
										num = 6;
										continue;
									case 7:
									{
										float num5 = num2 - num3;
										fP = EngineTime.fixedDeltaTime_Orignal;
										num4 = num5 * ((FP*)((nint)(&fP)))->AsFloat();
										if ((UnityEngine.Object)(terrainRoot) != (UnityEngine.Object)(null))
										{
											num = 2;
											continue;
										}
										goto IL_0330;
									}
									case 0:
										fP = ((FP)(current2.sceneClipData.enterTime)) / (EngineTime.fixedDeltaTime_Orignal);
										num3 = ((FP*)((nint)(&fP)))->AsInt();
										if (num2 == num3)
										{
											break;
										}
										if (flag)
										{
											num = 5;
											continue;
										}
										goto IL_0330;
									case 5:
										if (num2 >= num3)
										{
											break;
										}
										goto IL_0330;
									default:
										current2 = enumerator.Current;
										((EffectPlayback)(this.effectPlayback)).PlayTimeline((EffectAnimationClipData)(current2.animationClipData), in *(EffectPlaybackContext*)((UIntPtr)(&effectPlaybackContext)));
										if (!string.IsNullOrEmpty(current2.sceneClipData.timelineName))
										{
											num = 0;
											continue;
										}
										goto IL_0330;
									case 1:
										goto end_IL_0304;
										IL_0330:
										num = 1;
										continue;
									}
									num = 7;
									continue;
									end_IL_0304:
									break;
								}
							}
							while (!((EffectPlayback)(this.effectPlayback)).PlayEffects(in *(EffectPlaybackContext*)((UIntPtr)(&effectPlaybackContext)), (List<EffectClipData>)(current2.effectClipDatas)));
							return;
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
					IL_006a:
					num = 1;
					break;
					IL_0128:
					obj7 = obj6;
					num = 5;
					break;
					IL_0094:
					if (value == null)
					{
						num = 7;
						break;
					}
					goto IL_006a;
				}
			}
		}
	}
}
