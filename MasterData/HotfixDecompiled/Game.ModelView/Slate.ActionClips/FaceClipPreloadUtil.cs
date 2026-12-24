namespace Slate.ActionClips
{
	internal static class FaceClipPreloadUtil
	{
		public static ActorGroup ResolveOwningActorGroup(Transform clipTransform)
		{
			Transform transform = default;
						goto __obf_state_620_default;
			__obf_state_620_default:
				if (!(UnityEngine.Object)(clipTransform) == (UnityEngine.Object)(null))
				{
					goto __obf_state_620_0;
				}
				return null;
			__obf_state_620_1:
				transform = ((Transform)(transform)).parent;
				goto IL_007c;
			__obf_state_620_0:
				transform = clipTransform;
				goto IL_007c;
			__obf_state_620_2:
				{
					ActorGroup actorGroup = ((UnityEngine.Component)(transform)).GetComponent<Slate.ActorGroup>();
					if (!(UnityEngine.Object)(actorGroup) != (UnityEngine.Object)(null))
					{
						goto __obf_state_620_1;
					}
					return actorGroup;
				}
			__obf_state_620_3:
				{
					if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
					{
						goto __obf_state_620_2;
					}
					return null;
				}
			IL_007c:
				goto __obf_state_620_3;


		}

		public static GameObject ResolveFaceModelActor(ActionClip clip)
		{
			int num = 2;
			GameObject gameObject = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 1:
					obj = ((Slate.ActionClip)(clip)).GetActor();
					goto IL_0084;
				default:
					if ((UnityEngine.Object)(clip) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					obj = null;
					goto IL_0084;
				case 3:
					gameObject = (GameObject)obj2;
					if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_0060;
				case 0:
					{
						if (!(UnityEngine.Object)(((GameObject)(gameObject)).GetComponent<Cutscene>()) == (UnityEngine.Object)(null))
						{
							goto IL_0060;
						}
						return gameObject;
					}
					IL_0084:
					obj2 = obj;
					num = 3;
					break;
					IL_0060:
					return null;
				}
			}
		}

		public static void AppendBlendShapesFromClip(AnimationClip clip, List<string> outNames)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					UnityEngine.Debug.Log(("BSLOG [AppendFromClip] clip=null → contributing 0 BS names. If this fires during PreloadAllFaceShapesForGroup the .anim asset hasn't been preloaded yet (DialogueUtil.GetPreloadedAsset miss). Subsequent clip OnEnter will resolve the asset and report more BS deps → causes extra mesh rebuild."));
					return;
				default:
					num = (((UnityEngine.Object)(clip) == (UnityEngine.Object)(null) || outNames == null) ? 3 : 0);
					break;
				case 3:
					if (!(UnityEngine.Object)(clip) == (UnityEngine.Object)(null) || outNames == null)
					{
						return;
					}
					num = 4;
					break;
				case 4:
					if (!BlendShapeOptPrefs.VerboseLogging)
					{
						return;
					}
					num = 1;
					break;
				case 0:
					FaceClipPreloadUtil.AppendBlendShapesByClipName((string)(((UnityEngine.Object)(clip)).name), (List<string>)(outNames));
					return;
				}
			}
		}

		public static void AppendBlendShapesByClipName(string clipName, List<string> outNames)
		{
			int num2 = default;
			string[] array = default;
			AnimationClipBlendShapeIndex animationClipBlendShapeIndex = default;
						goto __obf_state_621_default;
			__obf_state_621_3:
				if (num2 >= array.Length)
				{
					return;
				}
				goto __obf_state_621_1;
			__obf_state_621_1:
				outNames.Add(array[num2]);
				num2 += 1;
				goto IL_00af;
			__obf_state_621_2:
				animationClipBlendShapeIndex = AnimationClipBlendShapeIndex.Instance;
				if (!(UnityEngine.Object)(animationClipBlendShapeIndex) == (UnityEngine.Object)(null))
				{
					goto __obf_state_621_0;
				}
				return;
			__obf_state_621_default:
				if (!string.IsNullOrEmpty(clipName) && outNames != null)
				{
					goto __obf_state_621_2;
				}
				return;
			__obf_state_621_0:
				{
					array = ((AnimationClipBlendShapeIndex)(animationClipBlendShapeIndex)).Lookup((string)(clipName));
					num2 = 0;
					goto IL_00af;
				}
			IL_00af:
				goto __obf_state_621_3;


		}

		public unsafe static void EnsureFaceShapesLoadedSync(ICutscenePreloadBlendShape bsClip)
		{
			if (bsClip == null)
			{
				return;
			}
			int num = 17;
			ActorGroup actorGroup = default;
			int num3 = default;
			List<string> list = default;
			string text = default;
			DynamicBlendShapeRig dynamicBlendShapeRig = default;
			int num4 = default;
			object obj6 = default;
			object[] array10 = default;
			object[] array9 = default;
			int num8 = default;
			object obj4 = default;
			object[] array4 = default;
			object[] array6 = default;
			int num6 = default;
			Mesh mesh = default;
			object obj8 = default;
			object obj = default;
			object[] array = default;
			object[] array2 = default;
			int num2 = default;
			object obj2 = default;
			while (true)
			{
				string text2;
				object obj3;
				object[] array3;
				object[] array5;
				int num5;
				object obj5;
				switch (num)
				{
				case 15:
				{
					string[] array7 = new string[13];
					array7[0] = "BSLOG [EnsureLoaded] clip=";
					array7[ExprUtility.Xor((-2097817526), (-2097817525))] = bsClip.GetType().Name;
					array7[2] = " actor=";
					array7[3] = ((UnityEngine.Object)(((CutsceneGroup)(actorGroup)).actor)).name;
					array7[4] = " group='";
					array7[5] = ((CutsceneGroup)(actorGroup)).name;
					array7[6] = "': ";
					array7[7] = $"{num3}/{list.Count} shapes not pre-loaded → triggering rebuild. ";
					array7[8] = "missing=[";
					array7[9] = text;
					array7[ExprUtility.Add((-201418147), (201418157))] = "] all=[";
					array7[ExprUtility.Multiply((-1698596379), (-1555418321))] = string.Join(",", list);
					array7[ExprUtility.Xor((-2121671537), (-2121671549))] = "]";
					UnityEngine.Debug.LogWarning((string.Concat(array7)), (UnityEngine.Object)(dynamicBlendShapeRig));
					goto IL_0347;
				}
				case 10:
					num = ((num4 < list.Count) ? 20 : 18);
					break;
				case 23:
					text2 = list[num4];
					goto IL_05a2;
				case 16:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					text = null;
					num4 = 0;
					goto IL_0274;
				case 6:
					obj3 = obj6;
					array3 = array10;
					array5 = array9;
					num5 = num8;
					obj5 = "<null SMR>";
					goto IL_058c;
				case 12:
					if (BlendShapeOptPrefs.VerboseLogging)
					{
						num = 16;
						break;
					}
					goto IL_0347;
				case 3:
					if (!(UnityEngine.Object)(((CutsceneGroup)(actorGroup)).actor) == (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					return;
				case 13:
					obj3 = obj4;
					array3 = array4;
					array5 = array6;
					num5 = num6;
					obj5 = ((UnityEngine.Object)(mesh)).name;
					goto IL_058c;
				default:
					list = new List<string>();
					((ICutscenePreloadBlendShape)(bsClip)).GetBlendShapeDependencies(out *(Slate.ActorGroup*)((UIntPtr)(&actorGroup)), (List<string>)(list));
					if ((UnityEngine.Object)(actorGroup) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 3;
					break;
				case 4:
					if (!((DynamicBlendShapeRig)(dynamicBlendShapeRig)).IsActiveRuntime)
					{
						return;
					}
					num = 1;
					break;
				case 11:
					text2 = text + "," + list[num4];
					goto IL_05a2;
				case 18:
					if (num3 > 0)
					{
						num = 15;
						break;
					}
					goto IL_0347;
				case 21:
					text = (string)obj8;
					goto IL_0316;
				case 8:
				{
					object obj7 = obj6;
					object[] array11 = array10;
					object[] array12 = array9;
					int num9 = num8;
					Mesh mesh2 = ((SkinnedMeshRenderer)(dynamicBlendShapeRig.Renderer)).sharedMesh;
					if ((object)mesh2 == null)
					{
						mesh = mesh2;
						num6 = num9;
						array6 = array12;
						array4 = array11;
						obj4 = obj7;
						num = 0;
					}
					else
					{
						mesh = mesh2;
						num6 = num9;
						array6 = array12;
						array4 = array11;
						obj4 = obj7;
						num = 13;
					}
					break;
				}
				case 1:
					if (BlendShapeOptPrefs.VerboseLogging)
					{
						num = 9;
						break;
					}
					goto IL_01e1;
				case 14:
					num4 += 1;
					goto IL_0274;
				case 0:
					obj3 = obj4;
					array3 = array4;
					array5 = array6;
					num5 = num6;
					obj5 = null;
					goto IL_058c;
				case 20:
					if (!((DynamicBlendShapeRig)(dynamicBlendShapeRig)).IsLoaded((string)(list[num4])))
					{
						num = 19;
						break;
					}
					goto IL_0316;
				case 9:
				{
					object[] array8 = new object[6];
					array8[0] = bsClip.GetType().Name;
					array8[1] = ((UnityEngine.Object)(((CutsceneGroup)(actorGroup)).actor)).name;
					array8[2] = ((CutsceneGroup)(actorGroup)).name;
					array8[3] = ((UnityEngine.Object)(dynamicBlendShapeRig)).name;
					array8[4] = ((DynamicBlendShapeRig)(dynamicBlendShapeRig)).IsActiveRuntime;
					int num7 = 5;
					if (!(UnityEngine.Object)(dynamicBlendShapeRig.Renderer) != (UnityEngine.Object)(null))
					{
						num8 = num7;
						array9 = array8;
						array10 = array8;
						obj6 = "BSLOG [EnsureLoaded.entry] clip={0} actor={1} group='{2}' rig={3} IsActive={4} smrMesh={5}";
						num = 6;
					}
					else
					{
						num8 = num7;
						array9 = array8;
						array10 = array8;
						obj6 = "BSLOG [EnsureLoaded.entry] clip={0} actor={1} group='{2}' rig={3} IsActive={4} smrMesh={5}";
						num = 8;
					}
					break;
				}
				case 7:
					dynamicBlendShapeRig = ((GameObject)(((CutsceneGroup)(actorGroup)).actor)).GetComponentInChildren<DynamicBlendShapeRig>();
					if (!(UnityEngine.Object)(dynamicBlendShapeRig) == (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					return;
				case 2:
					if (list.Count == 0)
					{
						return;
					}
					num = 7;
					break;
				case 19:
					num3 += 1;
					num = ((text == null) ? 23 : 11);
					break;
				case 22:
				{
					object format = obj;
					object[] args = array;
					array2[num2] = obj2;
					UnityEngine.Debug.Log((string.Format((string)format, args)));
					goto IL_01e1;
				}
				case 5:
					{
						((DynamicBlendShapeRig)(dynamicBlendShapeRig)).LoadShapesSync((IEnumerable<string>)(list));
						return;
					}
					IL_0347:
					num = 5;
					break;
					IL_058c:
					obj2 = obj5;
					num2 = num5;
					array2 = array5;
					array = array3;
					obj = obj3;
					num = 22;
					break;
					IL_01e1:
					num = 12;
					break;
					IL_0274:
					num = 10;
					break;
					IL_0316:
					num = 14;
					break;
					IL_05a2:
					obj8 = text2;
					num = 21;
					break;
				}
			}
		}

		public unsafe static void ClearFaceWeights(ICutscenePreloadBlendShape bsClip)
		{
			if (bsClip == null)
			{
				return;
			}
			int num = 3;
			DynamicBlendShapeRig dynamicBlendShapeRig = default;
			ActorGroup actorGroup = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					dynamicBlendShapeRig = ((GameObject)(((CutsceneGroup)(actorGroup)).actor)).GetComponentInChildren<DynamicBlendShapeRig>();
					if (!(UnityEngine.Object)(dynamicBlendShapeRig) == (UnityEngine.Object)(null))
					{
						num = 2;
						continue;
					}
					return;
				case 0:
					if ((UnityEngine.Object)(((CutsceneGroup)(actorGroup)).actor) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 1;
					continue;
				case 2:
					if (!((DynamicBlendShapeRig)(dynamicBlendShapeRig)).IsActiveRuntime)
					{
						return;
					}
					num = 4;
					continue;
				case 4:
					((DynamicBlendShapeRig)(dynamicBlendShapeRig)).ClearAllWeights();
					return;
				}
				List<string> list = new List<string>();
				((ICutscenePreloadBlendShape)(bsClip)).GetBlendShapeDependencies(out *(Slate.ActorGroup*)((UIntPtr)(&actorGroup)), (List<string>)(list));
				if ((UnityEngine.Object)(actorGroup) == (UnityEngine.Object)(null))
				{
					return;
				}
				num = 0;
			}
		}
	}
}
