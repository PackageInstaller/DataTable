namespace VGame.Mono.Graphics.EffectMaterialTemplate
{
	public class AnimationApplyBehaviour : PlayableBehaviour
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Comparison<ActivationNodeMarker> <>9__17_0;

			internal int <GetCurrentActivationMarker>b__17_0(ActivationNodeMarker a, ActivationNodeMarker b)
			{
				return ((Marker)(a)).time.CompareTo(((Marker)(b)).time);
			}
		}

		public AnimationClip commonAnimClip;

		public List<ActivationNodeMarker> activationMarkers = new List<ActivationNodeMarker>();

		public List<MaterialTextureMarker> textureMarkers = new List<MaterialTextureMarker>();

		public List<MaterialFeatureToggleMarker> featureToggleMarkers = new List<MaterialFeatureToggleMarker>();

		public Transform meshLod0Parent;

		public List<Transform> allLodParents = new List<Transform>();

		private List<Renderer> currentActiveRenderers = new List<Renderer>();

		private HashSet<MaterialTextureMarker> processedTextureMarkers = new HashSet<MaterialTextureMarker>();

		private HashSet<MaterialFeatureToggleMarker> processedFeatureToggleMarkers = new HashSet<MaterialFeatureToggleMarker>();

		private List<ActivationNodeMarker> sortedMarkers = new List<ActivationNodeMarker>();

		private List<Renderer> lod0TargetRenderers = new List<Renderer>();

		private CharMaterialController charMatController;

		private const float ResetTime = 0.001f;

		private bool isInit;

		public void OnInit()
		{
						goto __obf_state_397_default;
			__obf_state_397_4:
				isInit = (byte)(1) != 0;
				return;
			__obf_state_397_1:
				if ((UnityEngine.Object)(meshLod0Parent) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_397_3;
			__obf_state_397_2:
				charMatController = ((UnityEngine.Component)(meshLod0Parent)).GetComponent<CharMaterialController>();
				goto IL_005b;
			__obf_state_397_default:
				if (!isInit)
				{
					goto __obf_state_397_1;
				}
				return;
			__obf_state_397_3:
				{
					if ((UnityEngine.Object)(charMatController) == (UnityEngine.Object)(null))
					{
						goto __obf_state_397_2;
					}
					goto IL_005b;
				}
			IL_005b:
				goto __obf_state_397_4;


		}

		public override void OnPlayableCreate(Playable playable)
		{
			((AnimationApplyBehaviour)(this)).OnInit();
		}

		public override void PrepareFrame(Playable playable, FrameData info)
		{
			ActivationNodeMarker activationNodeMarker = default;
			float num2 = default;
						goto __obf_state_398_default;
			__obf_state_398_6:
				((AnimationApplyBehaviour)(this)).UpdateRendererActivation((ActivationNodeMarker)(activationNodeMarker));
				goto IL_005a;
			__obf_state_398_default:
				((PlayableBehaviour)(this)).PrepareFrame((playable), (info));
				if (!(UnityEngine.Object)(commonAnimClip) == (UnityEngine.Object)(null))
				{
					goto __obf_state_398_1;
				}
				return;
			__obf_state_398_4:
				((AnimationApplyBehaviour)(this)).ApplyAnimationToAllLods((num2));
				return;
			__obf_state_398_0:
				((AnimationApplyBehaviour)(this)).ProcessTextureMarkers((num2));
				((AnimationApplyBehaviour)(this)).ProcessFeatureToggleMarkers((num2));
				if (currentActiveRenderers.Count > 0)
				{
					goto __obf_state_398_4;
				}
				return;
			__obf_state_398_2:
				if (activationMarkers.Count == 0)
				{
					return;
				}
				goto __obf_state_398_5;
			__obf_state_398_5:
				num2 = (float)(playable).GetTime();
				activationNodeMarker = ((AnimationApplyBehaviour)(this)).GetCurrentActivationMarker((num2));
				if ((UnityEngine.Object)(activationNodeMarker) != (UnityEngine.Object)(null))
				{
					goto __obf_state_398_6;
				}
				goto IL_005a;
			__obf_state_398_1:
				{
					if (allLodParents.Count == 0)
					{
						return;
					}
					goto __obf_state_398_2;
				}
			IL_005a:
				goto __obf_state_398_0;


		}

		private ActivationNodeMarker GetCurrentActivationMarker(float currentTime)
		{
			int num = 4;
			int num2 = default;
			List<ActivationNodeMarker> list = default;
			Comparison<ActivationNodeMarker> comparison = default;
			while (true)
			{
				List<ActivationNodeMarker> list2;
				Comparison<ActivationNodeMarker> comparison2;
				switch (num)
				{
				case 7:
					return sortedMarkers[num2];
				default:
					if (activationMarkers.Count == 0)
					{
						return null;
					}
					num = 5;
					break;
				case 6:
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_0139;
				case 2:
					list.Sort(comparison);
					num2 = sortedMarkers.Count - (1);
					goto IL_0139;
				case 0:
					list2 = list;
					comparison2 = (<>c.<>9__17_0 = (ActivationNodeMarker a, ActivationNodeMarker b) => ((Marker)(a)).time.CompareTo(((Marker)(b)).time));
					goto IL_0151;
				case 3:
					num = ((!(((Marker)(sortedMarkers[num2])).time <= (double)currentTime)) ? 6 : 7);
					break;
				case 5:
					sortedMarkers.Clear();
					sortedMarkers.AddRange(activationMarkers);
					list2 = sortedMarkers;
					comparison2 = <>c.<>9__17_0;
					if (comparison2 == null)
					{
						comparison = comparison2;
						list = list2;
						num = 0;
						break;
					}
					goto IL_0151;
				case 1:
					{
						if (num2 >= 0)
						{
							num = 3;
							break;
						}
						return null;
					}
					IL_0139:
					num = 1;
					break;
					IL_0151:
					comparison = comparison2;
					list = list2;
					num = 2;
					break;
				}
			}
		}

		private void ApplyAnimationToAllLods(float currentTime)
		{
			switch (0)
			{
			default:
			{
				List<Renderer>.Enumerator enumerator = currentActiveRenderers.GetEnumerator();
				try
				{
					string text = default;
					Renderer current2 = default;
					Transform transform = default;
					Transform current = default;
					while (true)
					{
						switch (0)
						{
						}
						if (!enumerator.MoveNext())
						{
							return;
						}
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 2:
								text = ((AnimationApplyBehaviour)(this)).GetRelativePathFromLod((Transform)(((UnityEngine.Component)(current2)).transform), (Transform)(meshLod0Parent));
								if (!string.IsNullOrEmpty(text))
								{
									num = 1;
									continue;
								}
								break;
							default:
								current2 = enumerator.Current;
								if (!(UnityEngine.Object)(current2) == (UnityEngine.Object)(null))
								{
									num = 3;
									continue;
								}
								break;
							case 3:
								if (!(UnityEngine.Object)(((UnityEngine.Component)(current2)).gameObject) == (UnityEngine.Object)(null))
								{
									num = 2;
									continue;
								}
								break;
							case 1:
							{
								List<Transform>.Enumerator enumerator2 = allLodParents.GetEnumerator();
								try
								{
									while (true)
									{
										IL_0111:
										num = 3;
										while (true)
										{
											switch (num)
											{
											case 4:
												transform = ((Transform)(current)).Find((string)(text));
												if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
												{
													num = 0;
													continue;
												}
												break;
											case 2:
												((AnimationClip)(commonAnimClip)).SampleAnimation((GameObject)(((UnityEngine.Component)(transform)).gameObject), (currentTime));
												break;
											case 3:
												if (enumerator2.MoveNext())
												{
													num = 1;
													continue;
												}
												goto end_IL_00f4;
											default:
												current = enumerator2.Current;
												if (!(UnityEngine.Object)(current) == (UnityEngine.Object)(null))
												{
													num = 4;
													continue;
												}
												break;
											case 0:
												if ((UnityEngine.Object)(((UnityEngine.Component)(transform)).gameObject) != (UnityEngine.Object)(null))
												{
													num = 2;
													continue;
												}
												break;
											}
											goto IL_0111;
											continue;
											end_IL_00f4:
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
			}
		}

		private string GetRelativePathFromLod(Transform child, Transform lodParent)
		{
						goto __obf_state_399_default;
			__obf_state_399_default:
				if (!(UnityEngine.Object)(child) == (UnityEngine.Object)(null))
				{
					goto __obf_state_399_0;
				}
				goto IL_0056;
			__obf_state_399_4:
				return ((UnityEngine.Object)(child)).name;
			__obf_state_399_0:
				if ((UnityEngine.Object)(lodParent) == (UnityEngine.Object)(null))
				{
					goto IL_0056;
				}
				goto __obf_state_399_3;
			__obf_state_399_1:
				if ((UnityEngine.Object)(((Transform)(child)).parent) == (UnityEngine.Object)(lodParent))
				{
					goto __obf_state_399_4;
				}
				return "";
			__obf_state_399_3:
				{
					if (!(UnityEngine.Object)(child) == (UnityEngine.Object)(lodParent))
					{
						goto __obf_state_399_1;
					}
					return "";
				}
			IL_0056:
				return "";


		}

		private void UpdateRendererActivation(ActivationNodeMarker marker)
		{
			int num = 0;
			string current = default;
			Renderer renderer = default;
			Transform transform = default;
			Renderer current3 = default;
			Renderer current2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (marker.rendererPaths.Count > 0)
					{
						num = 1;
						break;
					}
					goto IL_01ec;
				default:
					if ((UnityEngine.Object)(meshLod0Parent) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 3;
					break;
				case 3:
					if (marker.rendererPaths != null)
					{
						num = 2;
						break;
					}
					goto IL_01ec;
				case 1:
					{
						marker.activeRenderers.Clear();
						List<string>.Enumerator enumerator = marker.rendererPaths.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00d5:
								num = 4;
								while (true)
								{
									switch (num)
									{
									default:
										current = enumerator.Current;
										if (!string.IsNullOrEmpty(current))
										{
											num = 3;
											continue;
										}
										break;
									case 2:
										marker.activeRenderers.Add(renderer);
										break;
									case 0:
										renderer = ((UnityEngine.Component)(transform)).GetComponent<Renderer>();
										if ((UnityEngine.Object)(renderer) != (UnityEngine.Object)(null))
										{
											num = 2;
											continue;
										}
										break;
									case 3:
										transform = ((Transform)(meshLod0Parent)).Find((string)(current));
										if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
										{
											num = 0;
											continue;
										}
										break;
									case 4:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_00a4;
									}
									goto IL_00d5;
									continue;
									end_IL_00a4:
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
						goto IL_01c4;
					}
					IL_01ec:
					num = 1;
					goto IL_0193;
					IL_0193:
					while (true)
					{
						switch (num)
						{
						case 0:
							currentActiveRenderers.Clear();
							if (marker.activeRenderers != null)
							{
								num = 2;
								continue;
							}
							return;
						case 3:
							if (marker.deactivateOtherNodes)
							{
								num = 0;
								continue;
							}
							num = 0;
							while (true)
							{
								switch (num)
								{
								default:
									if (marker.activeRenderers != null)
									{
										break;
									}
									return;
								case 1:
								{
									List<Renderer>.Enumerator enumerator2 = marker.activeRenderers.GetEnumerator();
									try
									{
										while (true)
										{
											num = 1;
											while (true)
											{
												switch (num)
												{
												case 1:
													if (!enumerator2.MoveNext())
													{
														return;
													}
													num = 2;
													continue;
												case 0:
													currentActiveRenderers.Add(current3);
													break;
												case 3:
													if (!currentActiveRenderers.Contains(current3))
													{
														num = 0;
														continue;
													}
													break;
												default:
													current3 = enumerator2.Current;
													if ((UnityEngine.Object)(current3) != (UnityEngine.Object)(null))
													{
														num = 3;
														continue;
													}
													break;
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
											((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
											break;
										}
									}
								}
								}
								num = 1;
							}
						case 2:
						{
							List<Renderer>.Enumerator enumerator2 = marker.activeRenderers.GetEnumerator();
							try
							{
								while (true)
								{
									num = 0;
									while (true)
									{
										switch (num)
										{
										case 1:
											currentActiveRenderers.Add(current2);
											break;
										default:
											current2 = enumerator2.Current;
											if ((UnityEngine.Object)(current2) != (UnityEngine.Object)(null))
											{
												num = 1;
												continue;
											}
											break;
										case 0:
											if (enumerator2.MoveNext())
											{
												num = 2;
												continue;
											}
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
									((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
									break;
								}
							}
						}
						}
						break;
					}
					marker.activeRenderers.Clear();
					goto IL_01c4;
					IL_01c4:
					num = 3;
					goto IL_0193;
				}
			}
		}

		private void ProcessTextureMarkers(float currentTime)
		{
			int num = 2;
			MaterialTextureMarker current = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (textureMarkers.Count == 0)
					{
						return;
					}
					num = 3;
					continue;
				case 3:
					if (currentTime <= 269102542)
					{
						num = 1;
						continue;
					}
					break;
				default:
					if (textureMarkers == null)
					{
						return;
					}
					num = 0;
					continue;
				case 1:
				{
					List<MaterialTextureMarker>.Enumerator enumerator = textureMarkers.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00ef:
							num = 3;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (((HashSet<MaterialTextureMarker>)(processedTextureMarkers)).Contains((MaterialTextureMarker)(current)))
									{
										num = 1;
										continue;
									}
									break;
								case 1:
									((HashSet<MaterialTextureMarker>)(processedTextureMarkers)).Remove((MaterialTextureMarker)(current));
									break;
								default:
									current = enumerator.Current;
									if (!(UnityEngine.Object)(current) == (UnityEngine.Object)(null))
									{
										num = 0;
										continue;
									}
									break;
								case 3:
									if (enumerator.MoveNext())
									{
										num = 2;
										continue;
									}
									goto end_IL_0079;
								}
								goto IL_00ef;
								continue;
								end_IL_0079:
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
			}
			switch (0)
			{
			default:
			{
				List<MaterialTextureMarker>.Enumerator enumerator = textureMarkers.GetEnumerator();
				try
				{
					MaterialTextureMarker current2 = default;
					while (true)
					{
						num = 4;
						while (true)
						{
							switch (num)
							{
							default:
								current2 = enumerator.Current;
								if (!(UnityEngine.Object)(current2) == (UnityEngine.Object)(null))
								{
									num = 1;
									continue;
								}
								break;
							case 3:
								((AnimationApplyBehaviour)(this)).ApplyTextureSettings((MaterialTextureMarker)(current2));
								((HashSet<MaterialTextureMarker>)(processedTextureMarkers)).Add((MaterialTextureMarker)(current2));
								break;
							case 4:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 2;
								continue;
							case 1:
								if ((double)currentTime >= ((Marker)(current2)).time)
								{
									num = 0;
									continue;
								}
								break;
							case 0:
								if (!((HashSet<MaterialTextureMarker>)(processedTextureMarkers)).Contains((MaterialTextureMarker)(current2)))
								{
									num = 3;
									continue;
								}
								break;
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

		private void ApplyTextureSettings(MaterialTextureMarker marker)
		{
			int num = 0;
			List<Renderer> list = default;
			Transform transform = default;
			string current = default;
			Renderer renderer = default;
			Renderer current2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (marker.targetRendererPaths.Count > 0)
					{
						num = 3;
						continue;
					}
					goto IL_0244;
				case 5:
					list = new List<Renderer>();
					num = ((!marker.applyToAllActiveRenderers) ? 2 : 7);
					continue;
				case 6:
					if (marker.textureSettings.Count == 0)
					{
						return;
					}
					num = 5;
					continue;
				case 2:
					if (marker.targetRendererPaths != null)
					{
						num = 4;
						continue;
					}
					goto IL_0244;
				case 1:
					if (marker.textureSettings == null)
					{
						return;
					}
					num = 6;
					continue;
				default:
					if ((UnityEngine.Object)(meshLod0Parent) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 1;
					continue;
				case 7:
					list.AddRange(currentActiveRenderers);
					break;
				case 3:
					{
						marker.targetRenderers = new List<Renderer>();
						List<string>.Enumerator enumerator = marker.targetRendererPaths.GetEnumerator();
						try
						{
							while (true)
							{
								IL_017e:
								num = 4;
								while (true)
								{
									switch (num)
									{
									case 3:
										transform = ((Transform)(meshLod0Parent)).Find((string)(current));
										if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
										{
											num = 1;
											continue;
										}
										break;
									case 4:
										if (!enumerator.MoveNext())
										{
											goto end_IL_012b;
										}
										num = 0;
										continue;
									case 1:
										renderer = ((UnityEngine.Component)(transform)).GetComponent<Renderer>();
										if ((UnityEngine.Object)(renderer) != (UnityEngine.Object)(null))
										{
											num = 2;
											continue;
										}
										break;
									default:
										current = enumerator.Current;
										if (!string.IsNullOrEmpty(current))
										{
											num = 3;
											continue;
										}
										break;
									case 2:
										marker.targetRenderers.Add(renderer);
										break;
									}
									goto IL_017e;
									continue;
									end_IL_012b:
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
						goto IL_023b;
					}
					IL_0244:
					num = 1;
					goto IL_021d;
					IL_021d:
					while (true)
					{
						switch (num)
						{
						case 0:
							break;
						default:
							goto end_IL_021d;
						case 2:
							goto IL_0267;
						}
						if (marker.targetRenderers == null)
						{
							goto end_IL_0009;
						}
						num = 2;
						continue;
						IL_0267:
						List<Renderer>.Enumerator enumerator2 = marker.targetRenderers.GetEnumerator();
						try
						{
							while (true)
							{
								IL_02bb:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (!enumerator2.MoveNext())
										{
											goto end_IL_027d;
										}
										num = 1;
										continue;
									case 2:
										list.Add(current2);
										break;
									default:
										current2 = enumerator2.Current;
										if ((UnityEngine.Object)(current2) != (UnityEngine.Object)(null))
										{
											num = 2;
											continue;
										}
										break;
									}
									goto IL_02bb;
									continue;
									end_IL_027d:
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
						goto end_IL_0009;
						continue;
						end_IL_021d:
						break;
					}
					marker.targetRenderers.Clear();
					goto IL_023b;
					IL_023b:
					num = 0;
					goto IL_021d;
					end_IL_0009:
					break;
				}
				break;
			}
			num = 1;
			MaterialTextureMarker.TextureSetItem current3 = default;
			Renderer current5 = default;
			string text2 = default;
			Material[] array = default;
			Renderer renderer2 = default;
			int num2 = default;
			Transform transform2 = default;
			Transform current4 = default;
			Material material = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					Log.LogError((string)($"[AnimationApplyBehaviour] MaterialTextureMarker at time {((Marker)(marker)).time} has no target renderers found."));
					return;
				default:
					num = ((list.Count == 0) ? 2 : 0);
					break;
				case 0:
				{
					List<MaterialTextureMarker.TextureSetItem>.Enumerator enumerator3 = marker.textureSettings.GetEnumerator();
					try
					{
						while (true)
						{
							switch (0)
							{
							}
							if (!enumerator3.MoveNext())
							{
								return;
							}
							num = 0;
							while (true)
							{
								switch (num)
								{
								default:
									current3 = enumerator3.Current;
									if (current3 != null)
									{
										goto IL_03a9;
									}
									break;
								case 1:
								{
									string text = ((MaterialTextureMarker.TextureSetItem)(current3)).GetActualShaderPropertyName();
									List<Renderer>.Enumerator enumerator2 = list.GetEnumerator();
									try
									{
										while (true)
										{
											switch (0)
											{
											default:
												if (!enumerator2.MoveNext())
												{
													break;
												}
												num = 1;
												while (true)
												{
													switch (num)
													{
													default:
														current5 = enumerator2.Current;
														if (!(UnityEngine.Object)(current5) == (UnityEngine.Object)(null))
														{
															num = 2;
															continue;
														}
														break;
													case 2:
														text2 = ((AnimationApplyBehaviour)(this)).GetRelativePathFromLod((Transform)(((UnityEngine.Component)(current5)).transform), (Transform)(meshLod0Parent));
														if (!string.IsNullOrEmpty(text2))
														{
															num = 0;
															continue;
														}
														break;
													case 0:
													{
														List<Transform>.Enumerator enumerator4 = allLodParents.GetEnumerator();
														try
														{
															while (true)
															{
																IL_05ff:
																num = 7;
																while (true)
																{
																	switch (num)
																	{
																	case 0:
																		array = ((Renderer)(renderer2)).sharedMaterials;
																		num2 = 0;
																		goto IL_0504;
																	case 5:
																		transform2 = ((Transform)(current4)).Find((string)(text2));
																		if (!(UnityEngine.Object)(transform2) == (UnityEngine.Object)(null))
																		{
																			num = 1;
																			continue;
																		}
																		break;
																	case 1:
																		renderer2 = ((UnityEngine.Component)(transform2)).GetComponent<Renderer>();
																		if (!(UnityEngine.Object)(renderer2) == (UnityEngine.Object)(null))
																		{
																			num = 0;
																			continue;
																		}
																		break;
																	case 2:
																		material = array[num2];
																		if (!(UnityEngine.Object)(material) == (UnityEngine.Object)(null))
																		{
																			num = 9;
																			continue;
																		}
																		goto IL_060b;
																	case 7:
																		if (!enumerator4.MoveNext())
																		{
																			goto end_IL_0478;
																		}
																		num = 6;
																		continue;
																	case 8:
																		num2 += 1;
																		goto IL_0504;
																	case 4:
																		((Material)(material)).SetTexture((string)(text), (Texture)(current3.texture));
																		goto IL_060b;
																	default:
																		current4 = enumerator4.Current;
																		if (!(UnityEngine.Object)(current4) == (UnityEngine.Object)(null))
																		{
																			num = 5;
																			continue;
																		}
																		break;
																	case 3:
																		if (num2 < array.Length)
																		{
																			num = 2;
																			continue;
																		}
																		break;
																	case 9:
																		{
																			if (((Material)(material)).HasProperty((string)(text)))
																			{
																				num = 4;
																				continue;
																			}
																			goto IL_060b;
																		}
																		IL_060b:
																		num = 8;
																		continue;
																		IL_0504:
																		num = 3;
																		continue;
																	}
																	goto IL_05ff;
																	continue;
																	end_IL_0478:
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
																((IDisposable)enumerator4/*cast due to constrained. prefix*/).Dispose();
																break;
															}
														}
														break;
													}
													}
													break;
												}
												continue;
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
								IL_03a9:
								num = 1;
							}
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
			}
		}

		private void ProcessFeatureToggleMarkers(float currentTime)
		{
			int num = 0;
			MaterialFeatureToggleMarker current = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (featureToggleMarkers == null)
					{
						return;
					}
					num = 1;
					continue;
				case 1:
					if (featureToggleMarkers.Count != 0)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					if (currentTime <= 269102542)
					{
						num = 3;
						continue;
					}
					break;
				case 3:
				{
					List<MaterialFeatureToggleMarker>.Enumerator enumerator = featureToggleMarkers.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0091:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 2:
									((HashSet<MaterialFeatureToggleMarker>)(processedFeatureToggleMarkers)).Remove((MaterialFeatureToggleMarker)(current));
									break;
								case 0:
									if (enumerator.MoveNext())
									{
										num = 3;
										continue;
									}
									goto end_IL_0079;
								default:
									current = enumerator.Current;
									if (!(UnityEngine.Object)(current) == (UnityEngine.Object)(null))
									{
										num = 1;
										continue;
									}
									break;
								case 1:
									if (((HashSet<MaterialFeatureToggleMarker>)(processedFeatureToggleMarkers)).Contains((MaterialFeatureToggleMarker)(current)))
									{
										num = 2;
										continue;
									}
									break;
								}
								goto IL_0091;
								continue;
								end_IL_0079:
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
			}
			switch (0)
			{
			default:
			{
				List<MaterialFeatureToggleMarker>.Enumerator enumerator = featureToggleMarkers.GetEnumerator();
				try
				{
					MaterialFeatureToggleMarker current2 = default;
					while (true)
					{
						num = 3;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (!((HashSet<MaterialFeatureToggleMarker>)(processedFeatureToggleMarkers)).Contains((MaterialFeatureToggleMarker)(current2)))
								{
									num = 2;
									continue;
								}
								break;
							case 3:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 4;
								continue;
							default:
								current2 = enumerator.Current;
								if (!(UnityEngine.Object)(current2) == (UnityEngine.Object)(null))
								{
									num = 0;
									continue;
								}
								break;
							case 0:
								if ((double)currentTime >= ((Marker)(current2)).time)
								{
									num = 1;
									continue;
								}
								break;
							case 2:
								((HashSet<MaterialFeatureToggleMarker>)(processedFeatureToggleMarkers)).Add((MaterialFeatureToggleMarker)(current2));
								((AnimationApplyBehaviour)(this)).ApplyFeatureToggleSettings((MaterialFeatureToggleMarker)(current2));
								break;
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

		private void ApplyFeatureToggleSettings(MaterialFeatureToggleMarker marker)
		{
			int num = 5;
			Renderer renderer = default;
			Transform transform = default;
			string current = default;
			Renderer current2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (marker.targetRendererPaths.Count > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 1;
						continue;
					}
					goto IL_0265;
				case 4:
					if (marker.featureToggles == null)
					{
						return;
					}
					num = 0;
					continue;
				case 6:
					lod0TargetRenderers.Clear();
					num = ((!marker.applyToAllActiveRenderers) ? 7 : 2);
					continue;
				case 2:
					lod0TargetRenderers.AddRange(currentActiveRenderers);
					break;
				case 0:
					if (marker.featureToggles.Count == 0)
					{
						return;
					}
					num = 6;
					continue;
				case 7:
					if (marker.targetRendererPaths != null)
					{
						num = 3;
						continue;
					}
					goto IL_0265;
				default:
					if (!(UnityEngine.Object)(meshLod0Parent) == (UnityEngine.Object)(null))
					{
						num = 4;
						continue;
					}
					return;
				case 1:
					{
						marker.targetRenderers.Clear();
						List<string>.Enumerator enumerator = marker.targetRendererPaths.GetEnumerator();
						try
						{
							while (true)
							{
								IL_01f6:
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 2:
										if (enumerator.MoveNext())
										{
											num = 3;
											continue;
										}
										goto end_IL_0144;
									case 1:
										marker.targetRenderers.Add(renderer);
										break;
									case 0:
										renderer = ((UnityEngine.Component)(transform)).GetComponent<Renderer>();
										if ((UnityEngine.Object)(renderer) != (UnityEngine.Object)(null))
										{
											num = 1;
											continue;
										}
										break;
									case 4:
										transform = ((Transform)(meshLod0Parent)).Find((string)(current));
										if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
										{
											num = 0;
											continue;
										}
										break;
									default:
										current = enumerator.Current;
										if (!string.IsNullOrEmpty(current))
										{
											num = 4;
											continue;
										}
										break;
									}
									goto IL_01f6;
									continue;
									end_IL_0144:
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
						goto IL_0277;
					}
					IL_0236:
					while (true)
					{
						switch (num)
						{
						case 1:
							break;
						default:
							goto end_IL_0236;
						case 0:
							goto IL_0280;
						}
						if (marker.targetRenderers == null)
						{
							goto end_IL_0009;
						}
						num = 0;
						continue;
						IL_0280:
						List<Renderer>.Enumerator enumerator2 = marker.targetRenderers.GetEnumerator();
						try
						{
							while (true)
							{
								IL_02c5:
								num = 0;
								while (true)
								{
									switch (num)
									{
									default:
										current2 = enumerator2.Current;
										if ((UnityEngine.Object)(current2) != (UnityEngine.Object)(null))
										{
											num = 1;
											continue;
										}
										break;
									case 1:
										lod0TargetRenderers.Add(current2);
										break;
									case 0:
										if (!enumerator2.MoveNext())
										{
											goto end_IL_0296;
										}
										num = 2;
										continue;
									}
									goto IL_02c5;
									continue;
									end_IL_0296:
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
						goto end_IL_0009;
						continue;
						end_IL_0236:
						break;
					}
					marker.targetRenderers.Clear();
					goto IL_0277;
					IL_0277:
					num = 1;
					goto IL_0236;
					IL_0265:
					num = 2;
					goto IL_0236;
					end_IL_0009:
					break;
				}
				break;
			}
			num = 0;
			MaterialFeatureToggleMarker.FeatureToggleItem current3 = default;
			Renderer current5 = default;
			string text3 = default;
			Material material = default;
			Material[] array = default;
			Renderer renderer2 = default;
			int num2 = default;
			Transform transform2 = default;
			Transform current4 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((lod0TargetRenderers.Count == 0) ? 2 : 1);
					break;
				case 2:
					Log.LogError((string)($"[AnimationApplyBehaviour] MaterialFeatureToggleMarker at time {((Marker)(marker)).time} has no target renderers found."));
					return;
				case 1:
				{
					List<MaterialFeatureToggleMarker.FeatureToggleItem>.Enumerator enumerator3 = marker.featureToggles.GetEnumerator();
					try
					{
						while (true)
						{
							switch (0)
							{
							}
							if (!enumerator3.MoveNext())
							{
								return;
							}
							num = 1;
							while (true)
							{
								switch (num)
								{
								default:
									current3 = enumerator3.Current;
									if (current3 != null)
									{
										goto IL_03d2;
									}
									break;
								case 0:
								{
									string text = ((MaterialFeatureToggleMarker.FeatureToggleItem)(current3)).GetActualShaderKeywordToggleStr();
									string text2 = ((MaterialFeatureToggleMarker.FeatureToggleItem)(current3)).GetActualShaderKeyword();
									List<Renderer>.Enumerator enumerator2 = lod0TargetRenderers.GetEnumerator();
									try
									{
										while (true)
										{
											switch (0)
											{
											default:
												if (!enumerator2.MoveNext())
												{
													break;
												}
												num = 2;
												while (true)
												{
													switch (num)
													{
													default:
														current5 = enumerator2.Current;
														if (!(UnityEngine.Object)(current5) == (UnityEngine.Object)(null))
														{
															num = 1;
															continue;
														}
														break;
													case 1:
														text3 = ((AnimationApplyBehaviour)(this)).GetRelativePathFromLod((Transform)(((UnityEngine.Component)(current5)).transform), (Transform)(meshLod0Parent));
														if (!string.IsNullOrEmpty(text3))
														{
															num = 0;
															continue;
														}
														break;
													case 0:
													{
														List<Transform>.Enumerator enumerator4 = allLodParents.GetEnumerator();
														try
														{
															while (true)
															{
																IL_065f:
																num = 15;
																while (true)
																{
																	switch (num)
																	{
																	case 12:
																		((Material)(material)).DisableKeyword((string)(text2));
																		goto IL_052c;
																	case 7:
																		if (!string.IsNullOrEmpty(text))
																		{
																			num = 4;
																			continue;
																		}
																		goto IL_05b7;
																	case 14:
																		array = ((Renderer)(renderer2)).sharedMaterials;
																		num2 = 0;
																		goto IL_0523;
																	case 13:
																		transform2 = ((Transform)(current4)).Find((string)(text3));
																		if (!(UnityEngine.Object)(transform2) == (UnityEngine.Object)(null))
																		{
																			num = 1;
																			continue;
																		}
																		break;
																	case 16:
																		material = array[num2];
																		if (!(UnityEngine.Object)(material) == (UnityEngine.Object)(null))
																		{
																			num = 11;
																			continue;
																		}
																		goto IL_052c;
																	case 15:
																		if (enumerator4.MoveNext())
																		{
																			num = 8;
																			continue;
																		}
																		goto end_IL_04b1;
																	case 9:
																		num2 += ExprUtility.Xor((-2097817526), (-2097817525));
																		goto IL_0523;
																	case 4:
																		((Material)(material)).SetFloat((string)(text), (1908845755));
																		goto IL_05b7;
																	case 2:
																		if (!string.IsNullOrEmpty(text2))
																		{
																			num = 6;
																			continue;
																		}
																		goto IL_052c;
																	case 5:
																		if (!string.IsNullOrEmpty(text2))
																		{
																			num = 12;
																			continue;
																		}
																		goto IL_052c;
																	case 10:
																		if (num2 < array.Length)
																		{
																			num = 16;
																			continue;
																		}
																		break;
																	case 11:
																		num = ((!current3.isEnabled) ? 0 : 7);
																		continue;
																	default:
																		current4 = enumerator4.Current;
																		if (!(UnityEngine.Object)(current4) == (UnityEngine.Object)(null))
																		{
																			num = 13;
																			continue;
																		}
																		break;
																	case 6:
																		((Material)(material)).EnableKeyword((string)(text2));
																		goto IL_052c;
																	case 3:
																		((Material)(material)).SetFloat((string)(text), (1913848805));
																		goto IL_05fe;
																	case 0:
																		if (!string.IsNullOrEmpty(text))
																		{
																			num = 3;
																			continue;
																		}
																		goto IL_05fe;
																	case 1:
																		{
																			renderer2 = ((UnityEngine.Component)(transform2)).GetComponent<Renderer>();
																			if (!(UnityEngine.Object)(renderer2) == (UnityEngine.Object)(null))
																			{
																				num = 14;
																				continue;
																			}
																			break;
																		}
																		IL_052c:
																		num = 9;
																		continue;
																		IL_05fe:
																		num = 5;
																		continue;
																		IL_05b7:
																		num = 2;
																		continue;
																		IL_0523:
																		num = 10;
																		continue;
																	}
																	goto IL_065f;
																	continue;
																	end_IL_04b1:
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
																((IDisposable)enumerator4/*cast due to constrained. prefix*/).Dispose();
																break;
															}
														}
														break;
													}
													}
													break;
												}
												continue;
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
								IL_03d2:
								num = 0;
							}
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
			}
		}

		public override void OnBehaviourPlay(Playable playable, FrameData info)
		{
			((PlayableBehaviour)(this)).OnBehaviourPlay((playable), (info));
			((HashSet<MaterialTextureMarker>)(processedTextureMarkers)).Clear();
			((HashSet<MaterialFeatureToggleMarker>)(processedFeatureToggleMarkers)).Clear();
			(UnityEngine.Object)(charMatController) != (UnityEngine.Object)(null);
		}

		public override void OnPlayableDestroy(Playable playable)
		{
			(UnityEngine.Object)(charMatController) != (UnityEngine.Object)(null);
			isInit = (byte)(0) != 0;
		}
	}
}
