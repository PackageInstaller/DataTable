namespace VGame.Mono.FacialExpression
{
	internal sealed class DecalModule
	{
		private const string EyeLeftSlot = "Eye_L_Decal";

		private const string EyeRightSlot = "Eye_R_Decal";

		private ExpressionController _owner;

		private readonly CharacterRenderFeature.EyeDecal.Settings _eyeDecal = new CharacterRenderFeature.EyeDecal.Settings();

		private Renderer[] _lastLodRenders;

		private bool _eyesActive;

		public void Init(DecalSettings settings, ExpressionController ctrl, List<DecalProjector> outDecals, Dictionary<string, float> outBlendShapes)
		{
			switch (0)
			{
			default:
			{
				_owner = ctrl;
				List<Vector2Exp>.Enumerator enumerator = settings.decalSlot.GetEnumerator();
				int num;
				try
				{
					DecalProjector decalProjector = default;
					Vector2Exp current = default;
					while (true)
					{
						IL_016b:
						num = 0;
						while (true)
						{
							switch (num)
							{
							case 1:
								((DecalProjector)(decalProjector)).fadeFactor = (1913848805);
								if (current.isUVAdjust)
								{
									num = 5;
									continue;
								}
								goto IL_00a7;
							case 3:
								num = ((!(current.slotName == "Eye_L_Decal")) ? 8 : 9);
								continue;
							case 0:
								if (!enumerator.MoveNext())
								{
									goto end_IL_003c;
								}
								num = 6;
								continue;
							case 9:
								_eyeDecal.Left = decalProjector;
								((Behaviour)(decalProjector)).enabled = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
								goto IL_0200;
							default:
								current = enumerator.Current;
								decalProjector = ((ExpressionController)(ctrl)).GetDecal((string)(current.slotName));
								if ((UnityEngine.Object)(decalProjector) != (UnityEngine.Object)(null))
								{
									num = 3;
									continue;
								}
								break;
							case 5:
								((DecalProjector)(decalProjector)).uvBias = (current.offset);
								((DecalProjector)(decalProjector)).uvScale = (current.tilling);
								goto IL_00a7;
							case 2:
								_eyeDecal.Right = decalProjector;
								((Behaviour)(decalProjector)).enabled = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
								goto IL_0200;
							case 4:
								((Behaviour)(decalProjector)).enabled = (((byte)(1))) != 0;
								goto IL_0200;
							case 7:
								outDecals.Add(decalProjector);
								break;
							case 8:
								{
									num = ((current.slotName == "Eye_R_Decal") ? 2 : 4);
									continue;
								}
								IL_00a7:
								num = 7;
								continue;
								IL_0200:
								num = 1;
								continue;
							}
							goto IL_016b;
							continue;
							end_IL_003c:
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
				num = 3;
				SkinnedMeshRenderer skinnedMeshRenderer = default;
				FloatExp current2 = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						((DecalModule)(this)).SetEyeDecalsActive(((((Behaviour)(ctrl)).isActiveAndEnabled ? ((byte)1) : ((byte)0))) != 0);
						skinnedMeshRenderer = ((ExpressionController)(ctrl)).FaceMesh;
						if ((UnityEngine.Object)(skinnedMeshRenderer) != (UnityEngine.Object)(null))
						{
							num = 2;
							break;
						}
						return;
					case 1:
						_eyeDecal.Right = null;
						goto IL_02e1;
					default:
						if ((UnityEngine.Object)(_eyeDecal.Right) == (UnityEngine.Object)(_eyeDecal.Left))
						{
							num = 1;
							break;
						}
						goto IL_02e1;
					case 2:
						{
							List<FloatExp>.Enumerator enumerator2 = settings.blendShapes.GetEnumerator();
							try
							{
								while (true)
								{
									num = 4;
									while (true)
									{
										switch (num)
										{
										case 2:
											outBlendShapes.Add(current2.propertyName, BlendShapeBridge.GetWeightByName((SkinnedMeshRenderer)(skinnedMeshRenderer), (string)(current2.propertyName)));
											goto IL_0351;
										case 3:
											BlendShapeBridge.PreloadShape((SkinnedMeshRenderer)(skinnedMeshRenderer), (string)(current2.propertyName));
											BlendShapeBridge.SetWeightByName((SkinnedMeshRenderer)(skinnedMeshRenderer), (string)(current2.propertyName), (current2.value));
											break;
										default:
											current2 = enumerator2.Current;
											if (BlendShapeBridge.HasShape((SkinnedMeshRenderer)(skinnedMeshRenderer), (string)(current2.propertyName)))
											{
												num = 0;
												continue;
											}
											break;
										case 0:
											if (!outBlendShapes.ContainsKey(current2.propertyName))
											{
												num = 2;
												continue;
											}
											goto IL_0351;
										case 4:
											{
												if (!enumerator2.MoveNext())
												{
													return;
												}
												num = 1;
												continue;
											}
											IL_0351:
											num = 3;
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
									((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
									break;
								}
							}
						}
						IL_02e1:
						num = 0;
						break;
					}
				}
			}
			}
		}

		public void Update(List<DecalProjector> decals, DecalSettings settings, ExpressionController ctrl, float weight)
		{
			switch (0)
			{
			default:
			{
				List<DecalProjector>.Enumerator enumerator = decals.GetEnumerator();
				int num;
				try
				{
					DecalProjector current = default;
					while (true)
					{
						IL_005c:
						num = 2;
						while (true)
						{
							switch (num)
							{
							default:
								current = enumerator.Current;
								if ((UnityEngine.Object)(current) != (UnityEngine.Object)(null))
								{
									num = 0;
									continue;
								}
								break;
							case 0:
								((DecalProjector)(current)).fadeFactor = (weight);
								break;
							case 2:
								if (!enumerator.MoveNext())
								{
									goto end_IL_002d;
								}
								num = 1;
								continue;
							}
							goto IL_005c;
							continue;
							end_IL_002d:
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
				num = 3;
				SkinnedMeshRenderer skinnedMeshRenderer = default;
				FloatExp current2 = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						((DecalModule)(this)).SyncReceivers();
						goto IL_011d;
					case 1:
						skinnedMeshRenderer = ((ExpressionController)(ctrl)).FaceMesh;
						if ((UnityEngine.Object)(skinnedMeshRenderer) != (UnityEngine.Object)(null))
						{
							num = 2;
							break;
						}
						return;
					default:
						if (_eyesActive)
						{
							num = 0;
							break;
						}
						goto IL_011d;
					case 2:
						{
							List<FloatExp>.Enumerator enumerator2 = settings.blendShapes.GetEnumerator();
							try
							{
								while (true)
								{
									num = 2;
									while (true)
									{
										switch (num)
										{
										default:
											current2 = enumerator2.Current;
											if (BlendShapeBridge.HasShape((SkinnedMeshRenderer)(skinnedMeshRenderer), (string)(current2.propertyName)))
											{
												num = 3;
												continue;
											}
											break;
										case 0:
											BlendShapeBridge.SetWeightByName((SkinnedMeshRenderer)(skinnedMeshRenderer), (string)(current2.propertyName), (current2.value));
											break;
										case 3:
											if (Mathf.Abs((ExprUtility.Subtract((BlendShapeBridge.GetWeightByName((SkinnedMeshRenderer)(skinnedMeshRenderer), (string)(current2.propertyName))), (current2.value)))) > 755033775)
											{
												num = 0;
												continue;
											}
											break;
										case 2:
											if (enumerator2.MoveNext())
											{
												num = 1;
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
						IL_011d:
						num = 1;
						break;
					}
				}
			}
			}
		}

		public void CleanUp(ExpressionController ctrl, List<DecalProjector> decals, Dictionary<string, float> outBlendShapes)
		{
			int num = 2;
			SkinnedMeshRenderer skinnedMeshRenderer = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 1:
					skinnedMeshRenderer = (SkinnedMeshRenderer)obj2;
					if ((UnityEngine.Object)(skinnedMeshRenderer) != (UnityEngine.Object)(null))
					{
						num = 3;
						continue;
					}
					break;
				default:
					((DecalModule)(this)).SetEyeDecalsActive((((byte)(0))) != 0);
					_eyeDecal.Left = null;
					_eyeDecal.Right = null;
					_eyeDecal.Receivers.Clear();
					_lastLodRenders = null;
					if ((UnityEngine.Object)(ctrl) != (UnityEngine.Object)(null))
					{
						num = 0;
						continue;
					}
					obj = null;
					goto IL_00b9;
				case 0:
					obj = ((ExpressionController)(ctrl)).FaceMesh;
					goto IL_00b9;
				case 3:
					{
						Dictionary<string, float>.Enumerator enumerator = outBlendShapes.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0116:
								num = 1;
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
										goto end_IL_00d7;
									}
									KeyValuePair<string, float> current = enumerator.Current;
									BlendShapeBridge.SetWeightByName((SkinnedMeshRenderer)(skinnedMeshRenderer), (string)(current.Key), (current.Value));
									goto IL_0116;
									continue;
									end_IL_00d7:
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
					IL_00b9:
					obj2 = obj;
					num = 1;
					continue;
				}
				break;
			}
			switch (0)
			{
			default:
			{
				List<DecalProjector>.Enumerator enumerator2 = decals.GetEnumerator();
				try
				{
					DecalProjector current2 = default;
					while (true)
					{
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 2:
								((DecalProjector)(current2)).fadeFactor = (1913848805);
								((DecalProjector)(current2)).uvBias = (Vector2.zero);
								((Behaviour)(current2)).enabled = (((byte)(0))) != 0;
								break;
							default:
								current2 = enumerator2.Current;
								if ((UnityEngine.Object)(current2) != (UnityEngine.Object)(null))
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
		}

		internal void SetEyeDecalsActive(bool active)
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 6:
					_lastLodRenders = null;
					((DecalModule)(this)).SyncReceivers();
					CharacterRenderFeature.EyeDecal.Add((CharacterRenderFeature.EyeDecal.Settings)(_eyeDecal));
					return;
				case 5:
					_eyesActive = active;
					num = ((!active) ? 3 : 6);
					break;
				default:
					if (_eyesActive == active)
					{
						return;
					}
					num = 1;
					break;
				case 1:
					if ((UnityEngine.Object)(_eyeDecal.Left) == (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_0061;
				case 0:
					if (!_eyesActive)
					{
						return;
					}
					goto IL_0061;
				case 2:
					if ((UnityEngine.Object)(_eyeDecal.Right) == (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_0061;
				case 3:
					{
						CharacterRenderFeature.EyeDecal.Remove((CharacterRenderFeature.EyeDecal.Settings)(_eyeDecal));
						return;
					}
					IL_0061:
					num = 5;
					break;
				}
			}
		}

		private void SyncReceivers()
		{
			int num = 11;
			int num5 = default;
			bool flag = default;
			int num2 = default;
			CharMaterialController.CharacterRendererData characterRendererData2 = default;
			object obj4 = default;
			CharMaterialController charMaterialController = default;
			Renderer[] array = default;
			CharMaterialController.CharacterRendererData[] characterRenderers = default;
			object obj = default;
			CharMaterialController.CharacterRendererData characterRendererData = default;
			int num4 = default;
			object obj3 = default;
			while (true)
			{
				object obj2;
				int num3;
				switch (num)
				{
				case 2:
					num5 = ExprUtility.Add((num5), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0430;
				case 22:
					if ((UnityEngine.Object)(((ExpressionController)(_owner)).FaceMesh) != (UnityEngine.Object)(null))
					{
						num = 25;
						break;
					}
					return;
				case 28:
					if (ExprUtility.And(((_eyeDecal.Receivers.Count == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0), (flag ? 1 : 0)) != 0)
					{
						num = 24;
						break;
					}
					return;
				case 21:
					num2 += 1;
					goto IL_03ae;
				case 24:
					num2 = 0;
					goto IL_03ae;
				case 1:
					_eyeDecal.Receivers.Add(characterRendererData2.renderer);
					goto IL_02e1;
				case 12:
					if (!(UnityEngine.Object)(obj4) == (UnityEngine.Object)(null))
					{
						num = 15;
						break;
					}
					goto IL_02e1;
				case 27:
					if (charMaterialController.CharacterRenderers != null)
					{
						num = 13;
						break;
					}
					goto IL_0424;
				case 10:
					if (_eyeDecal.Receivers.Count == 0)
					{
						num = 20;
						break;
					}
					return;
				case 14:
					_lastLodRenders = array;
					_eyeDecal.Receivers.Clear();
					characterRenderers = charMaterialController.CharacterRenderers;
					num = ((array == null) ? 17 : 16);
					break;
				case 0:
					if ((UnityEngine.Object)(obj) != (UnityEngine.Object)(null))
					{
						num = 9;
						break;
					}
					goto IL_04b7;
				default:
					if ((UnityEngine.Object)(_owner) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					obj2 = null;
					goto IL_04d8;
				case 9:
					if (DecalModule.IsEyeDecalReceiver((CharMaterialController.MaterialType)((int)characterRendererData.materialType)))
					{
						num = 6;
						break;
					}
					goto IL_04b7;
				case 15:
					if (!DecalModule.IsEyeDecalReceiver((CharMaterialController.MaterialType)((int)characterRendererData2.materialType)))
					{
						goto IL_02e1;
					}
					if (flag)
					{
						num = 26;
						break;
					}
					goto IL_04ab;
				case 26:
					if (!DecalModule.ContainsRenderer((array), (Renderer)(characterRendererData2.renderer)))
					{
						goto IL_02e1;
					}
					goto IL_04ab;
				case 7:
					num = ((num5 < characterRenderers.Length) ? 18 : 28);
					break;
				case 23:
					if (num2 >= characterRenderers.Length)
					{
						return;
					}
					num = 19;
					break;
				case 8:
					if (_eyeDecal.Receivers.Count > ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					goto IL_027a;
				case 18:
					characterRendererData2 = characterRenderers[num5];
					obj4 = characterRendererData2?.renderer;
					num = 12;
					break;
				case 25:
					_eyeDecal.Receivers.Add(((ExpressionController)(_owner)).FaceMesh);
					return;
				case 13:
					array = ((CharMaterialController)(charMaterialController)).GetCurrLodRenders();
					if (array == _lastLodRenders)
					{
						num = 8;
						break;
					}
					goto IL_027a;
				case 17:
					num3 = 0;
					goto IL_04e6;
				case 4:
					flag = (byte)num4 != 0;
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0430;
				case 16:
					num3 = (((nuint)array.LongLength > (nuint)(0)) ? 1 : 0);
					goto IL_04e6;
				case 5:
					charMaterialController = (CharMaterialController)obj3;
					if ((UnityEngine.Object)(charMaterialController) != (UnityEngine.Object)(null))
					{
						num = 27;
						break;
					}
					goto IL_0424;
				case 20:
					if ((UnityEngine.Object)(_owner) != (UnityEngine.Object)(null))
					{
						num = 22;
						break;
					}
					return;
				case 6:
					_eyeDecal.Receivers.Add(characterRendererData.renderer);
					goto IL_04b7;
				case 3:
					obj2 = _owner.charMatCtl;
					goto IL_04d8;
				case 19:
					{
						characterRendererData = characterRenderers[num2];
						obj = characterRendererData?.renderer;
						num = 0;
						break;
					}
					IL_04b7:
					num = 21;
					break;
					IL_04e6:
					num4 = num3;
					num = 4;
					break;
					IL_03ae:
					num = 23;
					break;
					IL_027a:
					num = 14;
					break;
					IL_0424:
					num = 10;
					break;
					IL_0430:
					num = 7;
					break;
					IL_04ab:
					num = 1;
					break;
					IL_02e1:
					num = 2;
					break;
					IL_04d8:
					obj3 = obj2;
					num = 5;
					break;
				}
			}
		}

		private static bool IsEyeDecalReceiver(CharMaterialController.MaterialType type)
		{
						goto __obf_state_482_default;
			__obf_state_482_1:
				if (type != (CharMaterialController.MaterialType)(1001))
				{
					goto __obf_state_482_2;
				}
				goto IL_004f;
			__obf_state_482_2:
				return type == (CharMaterialController.MaterialType)6;
			__obf_state_482_default:
				if (type != (CharMaterialController.MaterialType)(1))
				{
					goto __obf_state_482_1;
				}
				goto IL_004f;
			__obf_state_482_0:
				{
					return (byte)(1) != 0;
				}
			IL_004f:
				goto __obf_state_482_0;


		}

		private static bool ContainsRenderer(Renderer[] list, Renderer target)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((!(UnityEngine.Object)(list[num2]) == (UnityEngine.Object)(target)) ? 5 : 1);
					break;
				default:
					num2 = 0;
					goto IL_0056;
				case 1:
					return (byte)(1) != 0;
				case 5:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0056;
				case 4:
					num = ((num2 < list.Length) ? 2 : 3);
					break;
				case 3:
					{
						return (byte)(0) != 0;
					}
					IL_0056:
					num = 4;
					break;
				}
			}
		}
	}
}
