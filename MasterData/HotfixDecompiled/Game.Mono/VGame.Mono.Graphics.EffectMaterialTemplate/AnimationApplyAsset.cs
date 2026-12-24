namespace VGame.Mono.Graphics.EffectMaterialTemplate
{
	public class AnimationApplyAsset : PlayableAsset, ITimelineClipAsset
	{
		public Transform meshLod0Parent;

		[Tooltip("角色根节点，用于自动查找所有LOD层级")]
		public Transform characterRoot;

		[Tooltip("多条动画轨道的话默认取第一个")]
		private AnimationTrack firstAnimTrack;

		private AnimationClip commonAnimClip;

		private List<ActivationNodeMarker> activationMarkers;

		private List<MaterialTextureMarker> textureMarkers;

		private List<MaterialFeatureToggleMarker> featureToggleMarkers;

		private PlayableDirector subTimelineDirector;

		private List<ActivationNodeMarker> activationMarkerList = new List<ActivationNodeMarker>();

		private List<MaterialTextureMarker> textureMarkerList = new List<MaterialTextureMarker>();

		private List<MaterialFeatureToggleMarker> featureToggleMarkerList = new List<MaterialFeatureToggleMarker>();

		public ClipCaps clipCaps => (ClipCaps)ExprUtility.Multiply((-1691519837), (0));

		public unsafe override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
		{
			int num = 2;
			TimelineAsset timelineAsset = default;
			ScriptPlayable<AnimationApplyBehaviour> scriptPlayable = default;
			AnimationApplyBehaviour animationApplyBehaviour = default;
			IEnumerable<TrackAsset> enumerable = default;
			AnimationTrack animationTrack2 = default;
			IEnumerable<IMarker> enumerable2 = default;
			ActivationNodeMarker activationNodeMarker = default;
			MaterialTextureMarker materialTextureMarker = default;
			MaterialFeatureToggleMarker materialFeatureToggleMarker = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					timelineAsset = ((PlayableDirector)(subTimelineDirector)).playableAsset as TimelineAsset;
					if ((UnityEngine.Object)(timelineAsset) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_044d;
				default:
				{
					scriptPlayable = ScriptPlayable<AnimationApplyBehaviour>.Create((graph), (ExprUtility.Multiply((-1691519837), (0))));
					animationApplyBehaviour = ((ScriptPlayable<AnimationApplyBehaviour>*)((nint)(&scriptPlayable)))->GetBehaviour();
					PlayableDirector playableDirector = ((GameObject)(owner)).GetAddComponent<PlayableDirector>();
					subTimelineDirector = playableDirector;
					((AnimationApplyAsset)(this)).ExtractAnimationClipAuto();
					animationApplyBehaviour.commonAnimClip = commonAnimClip;
					animationApplyBehaviour.meshLod0Parent = meshLod0Parent;
					((AnimationApplyBehaviour)(animationApplyBehaviour)).OnInit();
					((AnimationApplyAsset)(this)).CollectAllLodParents((AnimationApplyBehaviour)(animationApplyBehaviour));
					if ((UnityEngine.Object)(subTimelineDirector) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_044d;
				}
				case 0:
					if ((UnityEngine.Object)(((PlayableDirector)(subTimelineDirector)).playableAsset) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_044d;
				case 3:
					enumerable = ((TimelineAsset)(timelineAsset)).GetOutputTracks();
					if (enumerable != null)
					{
						num = 4;
						break;
					}
					goto IL_044d;
				case 4:
					{
						AnimationTrack animationTrack = null;
						using (IEnumerator<TrackAsset> enumerator = enumerable.GetEnumerator())
						{
							while (true)
							{
								IL_0193:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 2:
										animationTrack = animationTrack2;
										goto end_IL_0162;
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0162;
										}
										num = 0;
										continue;
									}
									animationTrack2 = enumerator.Current as AnimationTrack;
									if ((object)animationTrack2 != null)
									{
										num = 2;
										continue;
									}
									goto IL_0193;
									continue;
									end_IL_0162:
									break;
								}
								break;
							}
						}
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 0:
								break;
							default:
								goto IL_0210;
							case 2:
								goto end_IL_01d2;
							}
							enumerable2 = ((TrackAsset)(animationTrack)).GetMarkers();
							if (enumerable2 != null)
							{
								num = 2;
								continue;
							}
							goto IL_044d;
							IL_0210:
							if ((UnityEngine.Object)(animationTrack) != (UnityEngine.Object)(null))
							{
								num = 0;
								continue;
							}
							goto IL_044d;
							continue;
							end_IL_01d2:
							break;
						}
						activationMarkerList.Clear();
						using (IEnumerator<IMarker> enumerator2 = enumerable2.GetEnumerator())
						{
							while (true)
							{
								IL_025f:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 2:
										activationMarkerList.Add(activationNodeMarker);
										break;
									default:
										activationNodeMarker = enumerator2.Current as ActivationNodeMarker;
										if ((object)activationNodeMarker != null)
										{
											num = 2;
											continue;
										}
										break;
									case 1:
										if (enumerator2.MoveNext())
										{
											num = 0;
											continue;
										}
										goto end_IL_024a;
									}
									goto IL_025f;
									continue;
									end_IL_024a:
									break;
								}
								break;
							}
						}
						switch (0)
						{
						}
						animationApplyBehaviour.activationMarkers = activationMarkerList;
						textureMarkerList.Clear();
						using (IEnumerator<IMarker> enumerator2 = enumerable2.GetEnumerator())
						{
							while (true)
							{
								IL_0317:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 2:
										textureMarkerList.Add(materialTextureMarker);
										break;
									default:
										materialTextureMarker = enumerator2.Current as MaterialTextureMarker;
										if ((object)materialTextureMarker != null)
										{
											num = 2;
											continue;
										}
										break;
									case 1:
										if (!enumerator2.MoveNext())
										{
											goto end_IL_0302;
										}
										num = 0;
										continue;
									}
									goto IL_0317;
									continue;
									end_IL_0302:
									break;
								}
								break;
							}
						}
						switch (0)
						{
						}
						animationApplyBehaviour.textureMarkers = textureMarkerList;
						featureToggleMarkerList.Clear();
						using (IEnumerator<IMarker> enumerator2 = enumerable2.GetEnumerator())
						{
							while (true)
							{
								IL_0402:
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 2:
										if (!enumerator2.MoveNext())
										{
											goto end_IL_03ba;
										}
										num = 1;
										continue;
									default:
										materialFeatureToggleMarker = enumerator2.Current as MaterialFeatureToggleMarker;
										if ((object)materialFeatureToggleMarker != null)
										{
											num = 0;
											continue;
										}
										break;
									case 0:
										featureToggleMarkerList.Add(materialFeatureToggleMarker);
										break;
									}
									goto IL_0402;
									continue;
									end_IL_03ba:
									break;
								}
								break;
							}
						}
						num = 0;
						goto IL_0433;
					}
					IL_044d:
					num = 1;
					goto IL_0433;
					IL_0433:
					switch (num)
					{
					case 1:
						return (Playable)(scriptPlayable);
					}
					animationApplyBehaviour.featureToggleMarkers = featureToggleMarkerList;
					goto IL_044d;
				}
			}
		}

		private void ExtractAnimationClipAuto()
		{
			int num = 0;
			TimelineAsset timelineAsset = default;
			AnimationTrack animationTrack = default;
			AnimationPlayableAsset animationPlayableAsset = default;
			TimelineClip timelineClip = default;
			object obj5 = default;
			object obj7 = default;
			object obj8 = default;
			object obj9 = default;
			object obj3 = default;
			UnityEngine.Object obj2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!(UnityEngine.Object)(subTimelineDirector) == (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_0093;
				case 4:
					Log.LogError((string)("[AnimationApplyAsset] 请检查材质模板动画对象(Director/{roleName}_chatMat_Timeline)有么有PlayableDirector组件和依赖PlayableAsset！"));
					return;
				case 3:
					if (!(UnityEngine.Object)(((PlayableDirector)(subTimelineDirector)).playableAsset) == (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_0093;
				case 1:
					timelineAsset = ((PlayableDirector)(subTimelineDirector)).playableAsset as TimelineAsset;
					num = ((!(UnityEngine.Object)(timelineAsset) == (UnityEngine.Object)(null)) ? 5 : 2);
					break;
				case 2:
					Log.LogError((string)("[AnimationApplyAsset] playableAsset不是TimelineAsset类型！"));
					return;
				case 5:
					{
						using (IEnumerator<TrackAsset> enumerator = ((TimelineAsset)(timelineAsset)).GetOutputTracks().GetEnumerator())
						{
							while (true)
							{
								IL_012e:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 0:
										firstAnimTrack = animationTrack;
										goto end_IL_00fc;
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_00fc;
										}
										num = 2;
										continue;
									}
									animationTrack = enumerator.Current as AnimationTrack;
									if ((object)animationTrack != null)
									{
										num = 0;
										continue;
									}
									goto IL_012e;
									continue;
									end_IL_00fc:
									break;
								}
								break;
							}
						}
						num = 2;
						while (true)
						{
							switch (num)
							{
							case 1:
								Log.LogError((string)("[AnimationApplyAsset] 子Timeline中未找到Animation Track！"));
								return;
							default:
								num = ((UnityEngine.Object)(firstAnimTrack) == (UnityEngine.Object)(null) ? 1 : 0);
								break;
							case 0:
							{
								IEnumerable<TimelineClip> enumerable = ((TrackAsset)(firstAnimTrack)).GetClips();
								List<TimelineClip> list = new List<TimelineClip>();
								using (IEnumerator<TimelineClip> enumerator2 = enumerable.GetEnumerator())
								{
									while (true)
									{
										IL_0212:
										num = 1;
										while (true)
										{
											switch (num)
											{
											case 1:
												if (enumerator2.MoveNext())
												{
													num = 0;
													continue;
												}
												goto end_IL_01eb;
											}
											TimelineClip current = enumerator2.Current;
											list.Add(current);
											goto IL_0212;
											continue;
											end_IL_01eb:
											break;
										}
										break;
									}
								}
								num = 5;
								while (true)
								{
									object obj4;
									object obj6;
									object obj10;
									object obj11;
									switch (num)
									{
									default:
										num = ((list.Count != 0) ? 0 : 12);
										break;
									case 6:
										animationPlayableAsset = ((TimelineClip)(timelineClip)).asset as AnimationPlayableAsset;
										num = ((!(UnityEngine.Object)(animationPlayableAsset) == (UnityEngine.Object)(null)) ? 9 : 7);
										break;
									case 11:
										Log.LogError((string)("[AnimationApplyAsset] 无法获取第一个Timeline Clip！"));
										return;
									case 3:
										obj4 = obj5;
										obj6 = obj7;
										if (obj6 == null)
										{
											obj8 = obj6;
											obj9 = obj4;
											num = 10;
											break;
										}
										goto IL_0431;
									case 12:
										Log.LogError((string)("[AnimationApplyAsset] 目标Animation Track上没有Timeline Clip（未K帧）！\n录制的动画轨道剪辑必须右键执行 Convert to clip Track"));
										return;
									case 1:
										obj10 = obj3;
										obj11 = obj2.GetType().Name;
										goto IL_0411;
									case 2:
										Log.LogError((string)((string)obj9 + (string)obj8));
										return;
									case 0:
										timelineClip = list[0];
										num = ((timelineClip == null) ? 11 : 6);
										break;
									case 8:
										obj10 = obj3;
										obj11 = null;
										goto IL_0411;
									case 10:
										obj4 = obj9;
										obj6 = "null";
										goto IL_0431;
									case 4:
										Log.LogError((string)("[AnimationApplyAsset] AnimationPlayableAsset.clip为空！"));
										return;
									case 9:
										commonAnimClip = ((AnimationPlayableAsset)(animationPlayableAsset)).clip;
										if (!(UnityEngine.Object)(commonAnimClip) != (UnityEngine.Object)(null))
										{
											num = 4;
											break;
										}
										return;
									case 7:
										{
											UnityEngine.Object obj = ((TimelineClip)(timelineClip)).asset;
											if ((object)obj == null)
											{
												obj2 = obj;
												obj3 = "[AnimationApplyAsset] Timeline Clip的资产不是AnimationPlayableAsset！实际类型: ";
												num = 8;
											}
											else
											{
												obj2 = obj;
												obj3 = "[AnimationApplyAsset] Timeline Clip的资产不是AnimationPlayableAsset！实际类型: ";
												num = 1;
											}
											break;
										}
										IL_0431:
										obj8 = obj6;
										obj9 = obj4;
										num = 2;
										break;
										IL_0411:
										obj7 = obj11;
										obj5 = obj10;
										num = 3;
										break;
									}
								}
							}
							}
						}
					}
					IL_0093:
					num = 4;
					break;
				}
			}
		}

		private void CollectAllLodParents(AnimationApplyBehaviour behaviour)
		{
			if (behaviour == null)
			{
				return;
			}
			int num = 4;
			int num2 = default;
			Transform transform2 = default;
			Transform transform = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					Log.LogWarning((string)("[AnimationApplyAsset] 未找到任何LOD层级，使用Mesh_Lod0作为备选"));
					if ((UnityEngine.Object)(meshLod0Parent) != (UnityEngine.Object)(null))
					{
						num = 12;
						break;
					}
					return;
				case 14:
					Log.LogWarning((string)("[AnimationApplyAsset] 未指定角色根节点，仅使用Mesh_Lod0"));
					if (!(UnityEngine.Object)(meshLod0Parent) != (UnityEngine.Object)(null))
					{
						return;
					}
					num = 10;
					break;
				case 3:
					num2 = 0;
					goto IL_0249;
				case 6:
					behaviour.allLodParents.Add(transform2);
					goto IL_0218;
				case 11:
					transform2 = ((Transform)(transform)).GetChild((num2));
					if (((UnityEngine.Object)(transform2)).name.Contains("Mesh_Lod"))
					{
						num = 6;
						break;
					}
					goto IL_0218;
				case 5:
					num = ((UnityEngine.Object)(transform) == (UnityEngine.Object)(null) ? 14 : 3);
					break;
				case 13:
					if ((UnityEngine.Object)(meshLod0Parent) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 7;
					break;
				case 2:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0249;
				case 10:
					behaviour.allLodParents.Add(meshLod0Parent);
					return;
				case 7:
					behaviour.allLodParents.Clear();
					transform = characterRoot;
					if ((UnityEngine.Object)(transform) == (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_013f;
				case 9:
					transform = ((Transform)(meshLod0Parent)).parent;
					goto IL_013f;
				case 1:
					if (behaviour.allLodParents.Count == 0)
					{
						num = 8;
						break;
					}
					return;
				default:
					if ((UnityEngine.Object)(characterRoot) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 13;
					break;
				case 12:
					behaviour.allLodParents.Add(meshLod0Parent);
					return;
				case 15:
					num = ((num2 < ((Transform)(transform)).childCount) ? 11 : 1);
					break;
				case 0:
					{
						if ((UnityEngine.Object)(meshLod0Parent) != (UnityEngine.Object)(null))
						{
							num = 9;
							break;
						}
						goto IL_013f;
					}
					IL_0249:
					num = 15;
					break;
					IL_0218:
					num = 2;
					break;
					IL_013f:
					num = 5;
					break;
				}
			}
		}
	}
}
