namespace Slate
{
	public static class CutsceneFaceBlendShapePreload
	{
		private static readonly string[] AlwaysOnFaceShapes;

		private static readonly string[] LookAtEyeShapeSubstrings;

		public unsafe static void CollectForGroup(ActorGroup group, HashSet<string> outNames)
		{
			int num = 1;
			CutsceneTrack current = default;
			ICutscenePreloadBlendShape cutscenePreloadBlendShape = default;
			ActionClip current2 = default;
			int num2 = default;
			SubCutscene subCutscene = default;
			ActorGroup actorGroup = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!(UnityEngine.Object)(group) == (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					return;
				case 2:
					if (((CutsceneGroup)(group)).tracks != null && outNames != null)
					{
						num = 0;
						break;
					}
					return;
				case 0:
				{
					List<string> list = new List<string>();
					List<CutsceneTrack>.Enumerator enumerator = ((CutsceneGroup)(group)).tracks.GetEnumerator();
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
							num = 3;
							while (true)
							{
								switch (num)
								{
								case 2:
									if (((CutsceneTrack)(current)).clips != null)
									{
										num = 0;
										continue;
									}
									break;
								default:
									current = enumerator.Current;
									if (!(UnityEngine.Object)(current) == (UnityEngine.Object)(null))
									{
										num = 1;
										continue;
									}
									break;
								case 1:
									if (((CutsceneTrack)(current)).isTrackActive)
									{
										num = 2;
										continue;
									}
									break;
								case 0:
								{
									List<ActionClip>.Enumerator enumerator2 = ((CutsceneTrack)(current)).clips.GetEnumerator();
									try
									{
										while (true)
										{
											IL_0259:
											num = 10;
											while (true)
											{
												switch (num)
												{
												case 2:
													cutscenePreloadBlendShape = current2 as ICutscenePreloadBlendShape;
													if (cutscenePreloadBlendShape != null)
													{
														num = 0;
														continue;
													}
													goto IL_02ba;
												case 8:
													((HashSet<string>)(outNames)).Add((string)(list[num2]));
													num2 = ExprUtility.Add((num2), (1));
													goto IL_01b1;
												case 4:
													if (((Behaviour)(current2)).enabled)
													{
														num = 2;
														continue;
													}
													break;
												case 5:
													if (num2 >= list.Count)
													{
														goto IL_02ba;
													}
													num = 8;
													continue;
												case 1:
													subCutscene = current2 as SubCutscene;
													if ((object)subCutscene != null)
													{
														num = 6;
														continue;
													}
													break;
												case 6:
													if ((UnityEngine.Object)(subCutscene.subCutscene) != (UnityEngine.Object)(null))
													{
														num = 3;
														continue;
													}
													break;
												case 0:
													list.Clear();
													((ICutscenePreloadBlendShape)(cutscenePreloadBlendShape)).GetBlendShapeDependencies(out *(Slate.ActorGroup*)((UIntPtr)(&actorGroup)), (List<string>)(list));
													if ((UnityEngine.Object)(actorGroup) == (UnityEngine.Object)(group))
													{
														num = 7;
														continue;
													}
													goto IL_02ba;
												case 10:
													if (!enumerator2.MoveNext())
													{
														goto end_IL_011d;
													}
													num = 9;
													continue;
												case 3:
													CutsceneFaceBlendShapePreload.CollectFromSubCutscene((Cutscene)(subCutscene.subCutscene), (Slate.ActorGroup)(group), (HashSet<string>)(outNames));
													break;
												default:
													current2 = enumerator2.Current;
													if (!(UnityEngine.Object)(current2) == (UnityEngine.Object)(null))
													{
														num = 4;
														continue;
													}
													break;
												case 7:
													{
														num2 = ExprUtility.Multiply((-1691519837), (0));
														goto IL_01b1;
													}
													IL_02ba:
													num = 1;
													continue;
													IL_01b1:
													num = 5;
													continue;
												}
												goto IL_0259;
												continue;
												end_IL_011d:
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
		}

		private static void CollectFromSubCutscene(Cutscene sub, ActorGroup matchGroup, HashSet<string> outNames)
		{
			int num = 2;
			ActorGroup actorGroup = default;
			CutsceneGroup current = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (sub.groups == null)
					{
						return;
					}
					num = 0;
					break;
				default:
					if (!(UnityEngine.Object)(sub) == (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					return;
				case 0:
				{
					List<CutsceneGroup>.Enumerator enumerator = sub.groups.GetEnumerator();
					try
					{
						while (true)
						{
							num = 2;
							while (true)
							{
								int num3;
								switch (num)
								{
								case 5:
									CutsceneFaceBlendShapePreload.CollectForGroup((Slate.ActorGroup)(actorGroup), (HashSet<string>)(outNames));
									break;
								case 0:
									num3 = 1;
									goto IL_01d7;
								default:
									current = enumerator.Current;
									if (!(UnityEngine.Object)(current) == (UnityEngine.Object)(null))
									{
										num = 3;
										continue;
									}
									break;
								case 1:
									actorGroup = current as ActorGroup;
									if ((object)actorGroup != null)
									{
										num = 5;
										continue;
									}
									break;
								case 6:
									if (!string.IsNullOrEmpty(((CutsceneGroup)(matchGroup)).name))
									{
										num = 8;
										continue;
									}
									goto IL_0154;
								case 9:
									num3 = ExprUtility.Multiply((-1691519837), (0));
									goto IL_01d7;
								case 8:
									num3 = ((((CutsceneGroup)(current)).name == ((CutsceneGroup)(matchGroup)).name) ? 1 : 0);
									goto IL_01d7;
								case 4:
									if ((UnityEngine.Object)(matchGroup) != (UnityEngine.Object)(null))
									{
										num = 6;
										continue;
									}
									goto IL_0154;
								case 3:
									num = ((UnityEngine.Object)(current) == (UnityEngine.Object)(matchGroup) ? 0 : 4);
									continue;
								case 2:
									if (enumerator.MoveNext())
									{
										num = 7;
										continue;
									}
									return;
								case 10:
									{
										if (num2 != 0)
										{
											num = 1;
											continue;
										}
										break;
									}
									IL_0154:
									num = 9;
									continue;
									IL_01d7:
									num2 = num3;
									num = 10;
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

		public static void PreloadAllFaceShapesForGroup(ActorGroup group)
		{
			int num = 6;
			GameObject gameObject = default;
			HashSet<string> hashSet = default;
			int num2 = default;
			DynamicBlendShapeRig dynamicBlendShapeRig = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					gameObject = ((CutsceneGroup)(group)).actor;
					num = ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null) ? 15 : 1);
					break;
				case 13:
					if (((HashSet<string>)(hashSet)).Count == 0)
					{
						return;
					}
					num = 8;
					break;
				case 7:
					((HashSet<string>)(hashSet)).Add((string)(AlwaysOnFaceShapes[num2]));
					num2 += 1;
					goto IL_02f8;
				case 4:
				{
					string[] array3 = new string[5];
					array3[0] = "BSLOG [Preload] skip '";
					array3[1] = ((CutsceneGroup)(group)).name;
					array3[2] = "' actor=";
					array3[3] = ((UnityEngine.Object)(gameObject)).name;
					array3[4] = ": rig not active (Edit Mode unbooted? GlobalEnabled=false?)";
					UnityEngine.Debug.Log((string.Concat(array3)));
					return;
				}
				case 15:
					if (BlendShapeOptPrefs.VerboseLogging)
					{
						num = 9;
						break;
					}
					return;
				case 2:
					hashSet = new HashSet<string>();
					CutsceneFaceBlendShapePreload.CollectForGroup((Slate.ActorGroup)(group), (HashSet<string>)(hashSet));
					num2 = 0;
					goto IL_02f8;
				case 0:
				{
					string[] array2 = new string[5];
					array2[ExprUtility.Multiply((-1691519837), (0))] = "BSLOG [Preload] skip '";
					array2[1] = ((CutsceneGroup)(group)).name;
					array2[2] = "' actor=";
					array2[3] = ((UnityEngine.Object)(gameObject)).name;
					array2[4] = ": no DynamicBlendShapeRig in children";
					UnityEngine.Debug.Log((string.Concat(array2)));
					return;
				}
				case 18:
					num = ((num2 < AlwaysOnFaceShapes.Length) ? 7 : 16);
					break;
				case 9:
					UnityEngine.Debug.Log(("BSLOG [Preload] skip '" + ((CutsceneGroup)(group)).name + "': actor null"));
					return;
				default:
					num = ((UnityEngine.Object)(group) == (UnityEngine.Object)(null) ? 14 : 3);
					break;
				case 1:
					dynamicBlendShapeRig = ((GameObject)(gameObject)).GetComponentInChildren<DynamicBlendShapeRig>();
					num = ((UnityEngine.Object)(dynamicBlendShapeRig) == (UnityEngine.Object)(null) ? 17 : 5);
					break;
				case 17:
					if (BlendShapeOptPrefs.VerboseLogging)
					{
						num = 0;
						break;
					}
					return;
				case 11:
					UnityEngine.Debug.Log(("BSLOG [Preload] skip: group null"));
					return;
				case 14:
					if (!BlendShapeOptPrefs.VerboseLogging)
					{
						return;
					}
					num = 11;
					break;
				case 12:
					if (BlendShapeOptPrefs.VerboseLogging)
					{
						num = 4;
						break;
					}
					return;
				case 16:
					CutsceneFaceBlendShapePreload.CollectFEyesAnimatorShapes((GameObject)(gameObject), (HashSet<string>)(hashSet));
					CutsceneFaceBlendShapePreload.CollectFutureLookAtShapes((GameObject)(gameObject), (HashSet<string>)(hashSet));
					if (BlendShapeOptPrefs.VerboseLogging)
					{
						num = 10;
						break;
					}
					goto IL_02ac;
				case 10:
				{
					object[] array = new object[4];
					array[0] = ((CutsceneGroup)(group)).name;
					array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((UnityEngine.Object)(gameObject)).name;
					array[2] = ((HashSet<string>)(hashSet)).Count;
					array[3] = string.Join(",", hashSet);
					UnityEngine.Debug.Log((string.Format("BSLOG [Preload] '{0}' actor={1}: collected {2} BS deps from group's clips → LoadShapesSync\n  names=[{3}]", array)));
					goto IL_02ac;
				}
				case 5:
					num = ((!((DynamicBlendShapeRig)(dynamicBlendShapeRig)).IsActiveRuntime) ? 12 : 2);
					break;
				case 8:
					{
						((DynamicBlendShapeRig)(dynamicBlendShapeRig)).LoadShapesSync((IEnumerable<string>)(hashSet));
						return;
					}
					IL_02f8:
					num = 18;
					break;
					IL_02ac:
					num = 13;
					break;
				}
			}
		}

		private static void CollectFEyesAnimatorShapes(GameObject actor, HashSet<string> outNames)
		{
			int num = 4;
			int num3 = default;
			FEyesAnimator fEyesAnimator = default;
			FEyesAnimator[] array6 = default;
			FEyesAnimator.EyeSetup eyeSetup = default;
			object obj = default;
			object[] array3 = default;
			object[] array2 = default;
			int num5 = default;
			int num2 = default;
			object obj3 = default;
			object[] array8 = default;
			object[] array9 = default;
			int num7 = default;
			object obj4 = default;
			while (true)
			{
				object obj2;
				object[] array4;
				object[] array5;
				int num6;
				string text;
				switch (num)
				{
				case 15:
					UnityEngine.Debug.Log(($"BSLOG [Preload.FEyes] anim[{num3}] on '{((UnityEngine.Object)(fEyesAnimator)).name}' has {fEyesAnimator.EyeSetups.Count} EyeSetup(s)"));
					goto IL_03b5;
				case 21:
					if (fEyesAnimator.EyeSetups == null)
					{
						goto IL_04d0;
					}
					num = 11;
					continue;
				case 19:
					fEyesAnimator = array6[num3];
					if (!(UnityEngine.Object)(fEyesAnimator) == (UnityEngine.Object)(null))
					{
						num = 21;
						continue;
					}
					goto IL_04d0;
				case 11:
					if (BlendShapeOptPrefs.VerboseLogging)
					{
						num = 15;
						continue;
					}
					goto IL_03b5;
				case 24:
					if (!(UnityEngine.Object)(eyeSetup.BlendshapeMesh) == (UnityEngine.Object)(null))
					{
						num = 3;
						continue;
					}
					goto IL_0335;
				case 23:
					obj2 = obj;
					array4 = array3;
					array5 = array2;
					num6 = num5;
					text = "<null>";
					break;
				case 8:
					UnityEngine.Debug.Log(($"BSLOG [Preload.FEyes] anim[{num3}].EyeSetup[{num2}] null"));
					goto IL_0335;
				case 14:
					array6 = ((GameObject)(actor)).GetComponentsInChildren<FEyesAnimator>((((byte)(1))) != 0);
					if (BlendShapeOptPrefs.VerboseLogging)
					{
						num = 0;
						continue;
					}
					goto IL_0288;
				case 22:
					obj2 = obj;
					array4 = array3;
					array5 = array2;
					num6 = num5;
					text = ((UnityEngine.Object)(eyeSetup.BlendshapeMesh)).name;
					break;
				case 13:
					eyeSetup = fEyesAnimator.EyeSetups[num2];
					num = ((eyeSetup != null) ? 9 : 7);
					continue;
				case 16:
					if (num3 >= array6.Length)
					{
						return;
					}
					num = 19;
					continue;
				case 3:
					CutsceneFaceBlendShapePreload.AddShapeFromIndex((SkinnedMeshRenderer)(eyeSetup.BlendshapeMesh), (eyeSetup.EyeUpShape), (HashSet<string>)(outNames));
					CutsceneFaceBlendShapePreload.AddShapeFromIndex((SkinnedMeshRenderer)(eyeSetup.BlendshapeMesh), (eyeSetup.EyeDownShape), (HashSet<string>)(outNames));
					CutsceneFaceBlendShapePreload.AddShapeFromIndex((SkinnedMeshRenderer)(eyeSetup.BlendshapeMesh), (eyeSetup.EyeLeftShape), (HashSet<string>)(outNames));
					CutsceneFaceBlendShapePreload.AddShapeFromIndex((SkinnedMeshRenderer)(eyeSetup.BlendshapeMesh), (eyeSetup.EyeRightShape), (HashSet<string>)(outNames));
					goto IL_0335;
				case 1:
				{
					object format = obj3;
					object[] array7 = array8;
					array9[num7] = obj4;
					array7[3] = eyeSetup.EyeUpShape;
					array7[4] = eyeSetup.EyeDownShape;
					array7[5] = eyeSetup.EyeLeftShape;
					array7[6] = eyeSetup.EyeRightShape;
					UnityEngine.Debug.Log((string.Format((string)format, array7)));
					goto IL_03c1;
				}
				case 20:
					num3 += 1;
					goto IL_00f9;
				case 9:
					if (BlendShapeOptPrefs.VerboseLogging)
					{
						num = 18;
						continue;
					}
					goto IL_03c1;
				case 6:
					num3 = 0;
					goto IL_00f9;
				case 2:
					num2 += 1;
					goto IL_00e1;
				case 10:
					if (BlendShapeOptPrefs.VerboseLogging)
					{
						num = 5;
						continue;
					}
					goto IL_0310;
				default:
					if ((UnityEngine.Object)(actor) == (UnityEngine.Object)(null) || outNames == null)
					{
						return;
					}
					num = 14;
					continue;
				case 0:
					UnityEngine.Debug.Log(($"BSLOG [Preload.FEyes] actor={((UnityEngine.Object)(actor)).name}: found {array6.Length} FEyesAnimator(s)"));
					goto IL_0288;
				case 5:
					UnityEngine.Debug.Log(($"BSLOG [Preload.FEyes] anim[{num3}] null or EyeSetups null"));
					goto IL_0310;
				case 18:
				{
					object[] array = new object[7];
					array[ExprUtility.Multiply((-1691519837), (0))] = num3;
					array[1] = num2;
					int num4 = 2;
					if (!(UnityEngine.Object)(eyeSetup.BlendshapeMesh) != (UnityEngine.Object)(null))
					{
						num5 = num4;
						array2 = array;
						array3 = array;
						obj = "BSLOG [Preload.FEyes] anim[{0}].EyeSetup[{1}] mesh={2} Up={3} Down={4} Left={5} Right={6}";
						num = 23;
					}
					else
					{
						num5 = num4;
						array2 = array;
						array3 = array;
						obj = "BSLOG [Preload.FEyes] anim[{0}].EyeSetup[{1}] mesh={2} Up={3} Down={4} Left={5} Right={6}";
						num = 22;
					}
					continue;
				}
				case 12:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00e1;
				case 17:
					if (num2 < fEyesAnimator.EyeSetups.Count)
					{
						num = 13;
						continue;
					}
					goto IL_0310;
				case 7:
					{
						if (BlendShapeOptPrefs.VerboseLogging)
						{
							num = 8;
							continue;
						}
						goto IL_0335;
					}
					IL_0288:
					num = 6;
					continue;
					IL_04d0:
					num = 10;
					continue;
					IL_0335:
					num = 2;
					continue;
					IL_0310:
					num = 20;
					continue;
					IL_00e1:
					num = 17;
					continue;
					IL_00f9:
					num = 16;
					continue;
					IL_03c1:
					num = 24;
					continue;
					IL_03b5:
					num = 12;
					continue;
				}
				obj4 = text;
				num7 = num6;
				array9 = array5;
				array8 = array4;
				obj3 = obj2;
				num = 1;
			}
		}

		private static void AddShapeFromIndex(SkinnedMeshRenderer smr, int originalIndex, HashSet<string> outNames)
		{
			int num = 3;
			string text = default;
			object arg = default;
			object obj6 = default;
			object obj4 = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				object obj3;
				object obj5;
				string text2;
				switch (num)
				{
				case 5:
					((HashSet<string>)(outNames)).Add((string)(text));
					return;
				default:
					if (originalIndex < 0)
					{
						return;
					}
					num = 4;
					continue;
				case 2:
					if (!string.IsNullOrEmpty(text))
					{
						num = 5;
						continue;
					}
					return;
				case 6:
					obj = "BSLOG [Preload.FEyes] resolve idx={0} on '{1}' → '{2}'";
					obj3 = originalIndex;
					obj5 = ((UnityEngine.Object)(smr)).name;
					text2 = text;
					if (text2 == null)
					{
						arg = text2;
						obj6 = obj5;
						obj4 = obj3;
						obj2 = obj;
						num = 0;
						continue;
					}
					break;
				case 1:
					UnityEngine.Debug.Log((string.Format((string)obj2, obj4, obj6, arg)));
					goto IL_004c;
				case 0:
					obj = obj2;
					obj3 = obj4;
					obj5 = obj6;
					text2 = "<null>";
					break;
				case 4:
					{
						text = BlendShapeBridge.GetNameByOriginalIndex((SkinnedMeshRenderer)(smr), (originalIndex));
						if (BlendShapeOptPrefs.VerboseLogging)
						{
							num = 6;
							continue;
						}
						goto IL_004c;
					}
					IL_004c:
					num = 2;
					continue;
				}
				arg = text2;
				obj6 = obj5;
				obj4 = obj3;
				obj2 = obj;
				num = 1;
			}
		}

		private static void CollectFutureLookAtShapes(GameObject actor, HashSet<string> outNames)
		{
			int num = 21;
			int num5 = default;
			SkinnedMeshRenderer[] array5 = default;
			int num4 = default;
			IList<string> list = default;
			DynamicBlendShapeRig dynamicBlendShapeRig = default;
			int num10 = default;
			int num8 = default;
			string text = default;
			bool[] array11 = default;
			SkinnedMeshRenderer skinnedMeshRenderer = default;
			object obj5 = default;
			object[] array10 = default;
			object[] array9 = default;
			int num11 = default;
			object obj4 = default;
			string[] array6 = default;
			int num6 = default;
			Mesh mesh = default;
			int num7 = default;
			object obj2 = default;
			object[] array2 = default;
			object[] array4 = default;
			int num3 = default;
			while (true)
			{
				object obj3;
				object[] array7;
				object[] array8;
				int num9;
				string text2;
				object obj;
				object[] array;
				object[] array3;
				int num2;
				switch (num)
				{
				case 3:
					if (num5 >= array5.Length)
					{
						goto IL_00bd;
					}
					num = 10;
					break;
				case 1:
					num4 = 0;
					goto IL_05cf;
				case 10:
					if ((UnityEngine.Object)(array5[num5]) != (UnityEngine.Object)(null))
					{
						num = 34;
						break;
					}
					goto IL_03d7;
				case 25:
					list = dynamicBlendShapeRig.Manifest.OriginalShapeNames;
					goto IL_04b5;
				case 34:
					if (((UnityEngine.Object)(array5[num5])).name.Contains("Face"))
					{
						num = 16;
						break;
					}
					goto IL_03d7;
				default:
					if (!(UnityEngine.Object)(actor) == (UnityEngine.Object)(null) && outNames != null)
					{
						num = 7;
						break;
					}
					return;
				case 33:
					num10 = ExprUtility.Add((num10), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_02af;
				case 2:
					if (num8 > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 18;
						break;
					}
					return;
				case 30:
					if (num4 >= LookAtEyeShapeSubstrings.Length)
					{
						goto IL_05e9;
					}
					num = 20;
					break;
				case 22:
					if (num10 >= list.Count)
					{
						goto IL_0509;
					}
					num = 9;
					break;
				case 8:
					((HashSet<string>)(outNames)).Add((string)(text));
					array11[num4] = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					num8 += 1;
					goto IL_05e9;
				case 18:
					if (BlendShapeOptPrefs.VerboseLogging)
					{
						num = 15;
						break;
					}
					return;
				case 7:
					skinnedMeshRenderer = null;
					array5 = ((GameObject)(actor)).GetComponentsInChildren<SkinnedMeshRenderer>((((byte)(1))) != 0);
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0394;
				case 31:
				{
					object format = obj5;
					object[] array12 = array10;
					array9[num11] = obj4;
					array12[2] = num8;
					array12[3] = LookAtEyeShapeSubstrings.Length;
					UnityEngine.Debug.Log((string.Format((string)format, array12)));
					return;
				}
				case 6:
					if (num8 < LookAtEyeShapeSubstrings.Length)
					{
						goto IL_0429;
					}
					goto IL_0509;
				case 9:
					text = list[num10];
					if (!string.IsNullOrEmpty(text))
					{
						num = 1;
						break;
					}
					goto IL_0429;
				case 0:
					if (dynamicBlendShapeRig.Manifest.OriginalShapeNames.Count > 0)
					{
						num = 25;
						break;
					}
					goto IL_0167;
				case 32:
					if ((UnityEngine.Object)(((SkinnedMeshRenderer)(skinnedMeshRenderer)).sharedMesh) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 19;
					break;
				case 23:
					num8 = ExprUtility.Multiply((-1691519837), (0));
					array11 = new bool[LookAtEyeShapeSubstrings.Length];
					num10 = 0;
					goto IL_02af;
				case 20:
					if (!array11[num4])
					{
						num = 29;
						break;
					}
					goto IL_015b;
				case 5:
					if (dynamicBlendShapeRig.Manifest.OriginalShapeNames != null)
					{
						num = 0;
						break;
					}
					goto IL_0167;
				case 19:
					dynamicBlendShapeRig = ((GameObject)(actor)).GetComponentInChildren<DynamicBlendShapeRig>();
					if ((UnityEngine.Object)(dynamicBlendShapeRig) != (UnityEngine.Object)(null))
					{
						num = 17;
						break;
					}
					goto IL_0167;
				case 12:
					array6[num6] = ((Mesh)(mesh)).GetBlendShapeName((num6));
					num6 = ExprUtility.Add((num6), (1));
					goto IL_046d;
				case 17:
					if ((UnityEngine.Object)(dynamicBlendShapeRig.Manifest) != (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_0167;
				case 26:
					mesh = ((SkinnedMeshRenderer)(skinnedMeshRenderer)).sharedMesh;
					num7 = ((Mesh)(mesh)).blendShapeCount;
					array6 = new string[num7];
					num6 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_046d;
				case 11:
					num4 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_05cf;
				case 24:
					obj3 = obj2;
					array7 = array2;
					array8 = array4;
					num9 = num3;
					text2 = "sharedMesh";
					goto IL_0692;
				case 27:
					num5 = ExprUtility.Add((num5), (1));
					goto IL_0394;
				case 15:
					obj = "BSLOG [Preload.LookAt] face='{0}' source='{1}' matched {2}/{3} EyeSetup substrings";
					array = new object[4];
					array[0] = ((UnityEngine.Object)(skinnedMeshRenderer)).name;
					array3 = array;
					num2 = 1;
					if ((UnityEngine.Object)(dynamicBlendShapeRig) != (UnityEngine.Object)(null))
					{
						num3 = num2;
						array4 = array3;
						array2 = array;
						obj2 = obj;
						num = 28;
						break;
					}
					goto IL_066a;
				case 14:
					if (!(UnityEngine.Object)(skinnedMeshRenderer) == (UnityEngine.Object)(null))
					{
						num = 32;
						break;
					}
					return;
				case 4:
					obj3 = obj2;
					array7 = array2;
					array8 = array4;
					num9 = num3;
					text2 = "manifest";
					goto IL_0692;
				case 13:
					if (num6 >= num7)
					{
						list = array6;
						goto IL_04b5;
					}
					num = 12;
					break;
				case 16:
					skinnedMeshRenderer = array5[num5];
					goto IL_00bd;
				case 29:
					if (text.Contains(LookAtEyeShapeSubstrings[num4]))
					{
						num = 8;
						break;
					}
					goto IL_015b;
				case 28:
					{
						obj = obj2;
						array = array2;
						array3 = array4;
						num2 = num3;
						if (!(UnityEngine.Object)(dynamicBlendShapeRig.Manifest) != (UnityEngine.Object)(null))
						{
							goto IL_066a;
						}
						num3 = num2;
						array4 = array3;
						array2 = array;
						obj2 = obj;
						num = 4;
						break;
					}
					IL_05e9:
					num = 6;
					break;
					IL_00bd:
					num = 14;
					break;
					IL_03d7:
					num = 27;
					break;
					IL_066a:
					num3 = num2;
					array4 = array3;
					array2 = array;
					obj2 = obj;
					num = 24;
					break;
					IL_0692:
					obj4 = text2;
					num11 = num9;
					array9 = array8;
					array10 = array7;
					obj5 = obj3;
					num = 31;
					break;
					IL_02af:
					num = 22;
					break;
					IL_046d:
					num = 13;
					break;
					IL_05cf:
					num = 30;
					break;
					IL_015b:
					num = 11;
					break;
					IL_0167:
					num = 26;
					break;
					IL_0429:
					num = 33;
					break;
					IL_0394:
					num = 3;
					break;
					IL_04b5:
					num = 23;
					break;
					IL_0509:
					num = 2;
					break;
				}
			}
		}

		static CutsceneFaceBlendShapePreload()
		{
			string[] array = new string[7];
			array[0] = "ARkit_Blink_L";
			array[1] = "ARkit_Blink_R";
			array[2] = "Eye_Close";
			array[3] = "Eye_BanBi";
			array[4] = "Eye_HuaChi";
			array[5] = "Eye_Wink_L";
			array[6] = "Eye_Wink_R";
			AlwaysOnFaceShapes = array;
			string[] array2 = new string[8];
			array2[ExprUtility.Multiply((-1691519837), (0))] = "LookOut_L";
			array2[1] = "LoockIn_L";
			array2[2] = "Lookup_L";
			array2[3] = "LookDown_L";
			array2[4] = "LookOut_R";
			array2[5] = "LoockIn_R";
			array2[6] = "Lookup_R";
			array2[7] = "LookDown_R";
			LookAtEyeShapeSubstrings = array2;
		}
	}
}
