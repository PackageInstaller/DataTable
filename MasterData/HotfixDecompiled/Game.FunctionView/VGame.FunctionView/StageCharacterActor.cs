namespace VGame.FunctionView
{
	public sealed class StageCharacterActor : StageActor
	{
		private int _characterID;

		private string _prefabPath;

		private MagClothHandler _disabledMagCloth;

		private int _layer = -1;

		private List<KeyValuePair<GameObject, int>> _origLayers;

		private CharMaterialController _faceLodController;

		private int _origFaceLod;

		private int _faceLod = -1;

		private List<string> _showNodes;

		private List<string> _hideNodes;

		private List<KeyValuePair<GameObject, bool>> _origNodeActive;

		public int CharacterID => _characterID;

		public override bool Matches(StageActorConfig config)
		{
			int num;
			if (config != null)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_00fd;
			IL_00fd:
			num = 3;
			goto IL_000b;
			IL_000b:
			object obj = default;
			object obj3 = default;
			object obj4 = default;
			while (true)
			{
				object obj2;
				string text2;
				string text;
				switch (num)
				{
				case 7:
					obj2 = obj;
					text2 = _prefabPath;
					if (text2 == null)
					{
						obj3 = text2;
						obj4 = obj2;
						num = 8;
						continue;
					}
					goto IL_0174;
				case 2:
					if ((string)obj4 == (string)obj3)
					{
						num = 1;
						continue;
					}
					break;
				case 11:
					if (config.CharacterID == _characterID)
					{
						num = 10;
						continue;
					}
					break;
				case 10:
					text = config.PrefabPath;
					if (text == null)
					{
						obj = text;
						num = 4;
						continue;
					}
					goto IL_015b;
				case 8:
					obj2 = obj4;
					text2 = string.Empty;
					goto IL_0174;
				default:
					if (config.ActorType == EStageActorType.Character)
					{
						num = 11;
						continue;
					}
					break;
				case 0:
					if (config.FaceLod == _faceLod)
					{
						num = 9;
						continue;
					}
					break;
				case 4:
					text = string.Empty;
					goto IL_015b;
				case 1:
					if (config.Layer == _layer)
					{
						num = 0;
						continue;
					}
					break;
				case 9:
					if (StageNodeVisibility.SameList((IList<string>)(config.ShowNodes), (IList<string>)(_showNodes)))
					{
						num = 6;
						continue;
					}
					break;
				case 6:
					return StageNodeVisibility.SameList((IList<string>)(config.HideNodes), (IList<string>)(_hideNodes));
				case 3:
					{
						return (byte)(0) != 0;
					}
					IL_015b:
					obj = text;
					num = 7;
					continue;
					IL_0174:
					obj3 = text2;
					obj4 = obj2;
					num = 2;
					continue;
				}
				break;
			}
			goto IL_00fd;
		}

		public unsafe override bool Setup(StageActorConfig config, Transform parent)
		{
			int num = 29;
			GameObject gameObject = default;
			CharacterCacheInfo value = default;
			int num5 = default;
			int num3 = default;
			object obj4 = default;
			object obj2 = default;
			List<string> list = default;
			string text = default;
			object obj7 = default;
			object obj6 = default;
			object obj5 = default;
			int num9 = default;
			int num8 = default;
			int num7 = default;
			Transform transform = default;
			CharMaterialController charMaterialController = default;
			int num10 = default;
			MagClothHandler magClothHandler = default;
			while (true)
			{
				string text2;
				object obj;
				object obj3;
				int num2;
				int num4;
				int num6;
				switch (num)
				{
				case 17:
				{
					Go = gameObject;
					string key = Key;
					int characterID = _characterID;
					int num11 = ((UnityEngine.Object)(gameObject)).GetInstanceID();
					if (DialogueUtil.CharacterCache.TryGetValue(_characterID, out value))
					{
						num5 = num11;
						num3 = characterID;
						obj4 = key;
						obj2 = "[StageDbg] Setup {0} char={1} inst={2} cache={3} graph={4}";
						num = 18;
					}
					else
					{
						num5 = num11;
						num3 = characterID;
						obj4 = key;
						obj2 = "[StageDbg] Setup {0} char={1} inst={2} cache={3} graph={4}";
						num = 1;
					}
					break;
				}
				case 14:
					_origNodeActive = new List<KeyValuePair<GameObject, bool>>();
					list = StageNodeVisibility.Apply((GameObject)(gameObject), (IList<string>)(_showNodes), (IList<string>)(_hideNodes), (List<KeyValuePair<GameObject, bool>>)(_origNodeActive));
					if (list != null)
					{
						num = 15;
						break;
					}
					goto IL_0380;
				case 22:
					text = (string)obj7;
					num = ((!string.IsNullOrEmpty(text)) ? 26 : 24);
					break;
				case 20:
					num = ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null) ? 31 : 17);
					break;
				case 9:
					if (_hideNodes != null)
					{
						num = 27;
						break;
					}
					goto IL_0380;
				case 24:
					Log.LogError((string)("[Stage] 角色 {0} 无 Prefab 配置"), (_characterID));
					return (byte)(0) != 0;
				case 27:
					if (_hideNodes.Count > 0)
					{
						goto IL_00d2;
					}
					goto IL_0380;
				case 15:
					Log.LogWarning((string)("[Stage] 角色 {0} 显隐配置的子节点不存在: {1}"), (_characterID), (string)(ZString.Join((string)(", "), (List<string>)(list))));
					goto IL_0380;
				case 11:
					if (_faceLod >= 0)
					{
						num = 28;
						break;
					}
					goto IL_0616;
				case 25:
					Log.LogInfo((string)(obj6), (string)(obj5), (num9), (num8), (((byte)num7)) != 0, (((UnityEngine.Object)(((GameObject)(gameObject)).GetComponent<CharacterPerformGraph>()) != (UnityEngine.Object)(null) ? ((byte)1) : ((byte)0))) != 0);
					transform = ((GameObject)(gameObject)).transform;
					((Transform)(transform)).SetParent((Transform)(parent), (((byte)(0))) != 0);
					((Transform)(transform)).localPosition = (Vector3.zero);
					((Transform)(transform)).localRotation = (Quaternion.identity);
					((Transform)(transform)).localScale = (Vector3.one);
					DialogueUtil.ClearObjectState((GameObject)(gameObject));
					if (!DialogueUtil.IsStoryItem((_characterID)))
					{
						num = 21;
						break;
					}
					goto IL_0152;
				case 10:
					charMaterialController = ((GameObject)(gameObject)).GetComponentInChildren<CharMaterialController>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					StageCharacterActor.ResetFaceBlendShapes((CharMaterialController)(charMaterialController), (config.FaceBlendShapesToReset));
					if ((UnityEngine.Object)(charMaterialController) != (UnityEngine.Object)(null))
					{
						num = 11;
						break;
					}
					goto IL_0616;
				case 30:
					((StageActor)(this)).SetupAnimator((GameObject)(gameObject));
					_layer = config.Layer;
					if (config.Layer >= 0)
					{
						num = 13;
						break;
					}
					goto IL_042e;
				case 0:
					_showNodes = config.ShowNodes;
					_hideNodes = config.HideNodes;
					if (_showNodes != null)
					{
						num = 6;
						break;
					}
					goto IL_0533;
				case 5:
					if (((CharMaterialController)(charMaterialController)).SwitchFaceLod((_faceLod)))
					{
						num = 12;
						break;
					}
					goto IL_0616;
				case 13:
					_origLayers = new List<KeyValuePair<GameObject, int>>();
					StageActor.SetLayerRecursive((GameObject)(gameObject), (config.Layer), (List<KeyValuePair<GameObject, int>>)(_origLayers));
					goto IL_042e;
				case 6:
					if (_showNodes.Count > ExprUtility.Multiply((-1691519837), (0)))
					{
						goto IL_00d2;
					}
					goto IL_0533;
				default:
					_characterID = config.CharacterID;
					_prefabPath = config.PrefabPath;
					num = (string.IsNullOrEmpty(_prefabPath) ? 7 : 16);
					break;
				case 28:
					num10 = StageCharacterActor.ReadDisplayedFaceLod((CharMaterialController)(charMaterialController));
					if (num10 >= 0)
					{
						num = 5;
						break;
					}
					goto IL_0616;
				case 23:
					((MagClothHandler)(magClothHandler)).EnableMagicCloth((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					_disabledMagCloth = magClothHandler;
					goto IL_0576;
				case 26:
					gameObject = null;
					if ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
					{
						num = 19;
						break;
					}
					goto IL_01eb;
				case 2:
					_faceLod = config.FaceLod;
					if (_faceLod < 0)
					{
						num = 4;
						break;
					}
					goto IL_0374;
				case 4:
					if (config.FaceBlendShapesToReset != null)
					{
						goto IL_0374;
					}
					goto IL_0616;
				case 21:
					((CharacterMainManager)(GameObjectExt.GetOrAddComponent<CharacterMainManager>((GameObject)(gameObject)))).Initialize((_characterID));
					goto IL_0152;
				case 16:
					text2 = _prefabPath;
					goto IL_0682;
				case 31:
					Log.LogError((string)("[Stage] 角色 {0} 从对象池获取失败: {1}"), (_characterID), (string)(text));
					return (byte)(0) != 0;
				case 12:
					_faceLodController = charMaterialController;
					_origFaceLod = num10;
					goto IL_0616;
				case 7:
					text2 = DialogueUtil.GetCharacterPrefabPath((_characterID));
					goto IL_0682;
				case 3:
					if (((GameObject)(gameObject)).TryGetComponent(out *(MagClothHandler*)((UIntPtr)(&magClothHandler))))
					{
						num = 23;
						break;
					}
					goto IL_0576;
				case 18:
					obj = obj2;
					obj3 = obj4;
					num2 = num3;
					num4 = num5;
					num6 = ((UnityEngine.Object)(value.gameObject) == (UnityEngine.Object)(gameObject) ? 1 : 0);
					goto IL_06b8;
				case 19:
					gameObject = GameObjectPoolHelper.GetObjectFromPool((string)(text), (((byte)(1))) != 0, (1));
					goto IL_01eb;
				case 1:
					obj = obj2;
					obj3 = obj4;
					num2 = num3;
					num4 = num5;
					num6 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_06b8;
				case 8:
					{
						Log.LogInfo((string)("[StageDbg] Setup done {0} inst={1} active={2} worldZ={3}"), (string)(Key), (((UnityEngine.Object)(gameObject)).GetInstanceID()), ((((GameObject)(gameObject)).activeInHierarchy ? ((byte)1) : ((byte)0))) != 0, (((Transform)(transform)).position.z));
						return (byte)(1) != 0;
					}
					IL_06b8:
					num7 = num6;
					num8 = num4;
					num9 = num2;
					obj5 = obj3;
					obj6 = obj;
					num = 25;
					break;
					IL_0682:
					obj7 = text2;
					num = 22;
					break;
					IL_0616:
					num = 0;
					break;
					IL_0374:
					num = 10;
					break;
					IL_01eb:
					num = 20;
					break;
					IL_0576:
					num = 30;
					break;
					IL_00d2:
					num = 14;
					break;
					IL_0533:
					num = 9;
					break;
					IL_042e:
					num = 2;
					break;
					IL_0380:
					num = 8;
					break;
					IL_0152:
					num = 3;
					break;
				}
			}
		}

		private static void ResetFaceBlendShapes(CharMaterialController cmc, string[] shapeNames)
		{
			SkinnedMeshRenderer skinnedMeshRenderer = default;
			string text = default;
			CharMaterialController.CharacterRendererData characterRendererData = default;
			CharMaterialController.CharacterRendererData[] characterRenderers = default;
			int num3 = default;
			string[] array = default;
			int num2 = default;
						goto __obf_state_261_default;
			__obf_state_261_15:
				BlendShapeBridge.SetWeightByName((SkinnedMeshRenderer)(skinnedMeshRenderer), (string)(text), (1913848805));
				goto IL_0078;
			__obf_state_261_4:
				characterRendererData = characterRenderers[num3];
				if (characterRendererData != null)
				{
					goto __obf_state_261_10;
				}
				goto IL_00cb;
			__obf_state_261_default:
				if (!(UnityEngine.Object)(cmc) == (UnityEngine.Object)(null) && shapeNames != null)
				{
					goto __obf_state_261_9;
				}
				return;
			__obf_state_261_2:
				text = array[num2];
				if (BlendShapeBridge.GetWeightByName((SkinnedMeshRenderer)(skinnedMeshRenderer), (string)(text)) != 1913848805)
				{
					goto __obf_state_261_15;
				}
				goto IL_0078;
			__obf_state_261_9:
				if (shapeNames.Length == 0)
				{
					return;
				}
				goto __obf_state_261_12;
			__obf_state_261_7:
				((CharMaterialController)(cmc)).GetLodRenderers();
				goto IL_01ae;
			__obf_state_261_10:
				if (characterRendererData.materialType == (CharMaterialController.MaterialType)(1))
				{
					goto __obf_state_261_5;
				}
				goto IL_00cb;
			__obf_state_261_12:
				if (cmc.CharacterRenderers != null)
				{
					goto __obf_state_261_1;
				}
				goto IL_01fc;
			__obf_state_261_5:
				skinnedMeshRenderer = characterRendererData.renderer as SkinnedMeshRenderer;
				if (!(UnityEngine.Object)(skinnedMeshRenderer) == (UnityEngine.Object)(null))
				{
					goto __obf_state_261_11;
				}
				goto IL_00cb;
			__obf_state_261_11:
				if (!(UnityEngine.Object)(((SkinnedMeshRenderer)(skinnedMeshRenderer)).sharedMesh) == (UnityEngine.Object)(null))
				{
					goto __obf_state_261_13;
				}
				goto IL_00cb;
			__obf_state_261_3:
				if (cmc.CharacterRenderers == null)
				{
					return;
				}
				goto __obf_state_261_17;
			__obf_state_261_0:
				if (num2 >= array.Length)
				{
					goto IL_00cb;
				}
				goto __obf_state_261_2;
			__obf_state_261_13:
				array = shapeNames;
				num2 = 0;
				goto IL_0189;
			__obf_state_261_17:
				characterRenderers = cmc.CharacterRenderers;
				num3 = 0;
				goto IL_0144;
			__obf_state_261_1:
				if (cmc.CharacterRenderers.Length != 0)
				{
					goto IL_01ae;
				}
				goto IL_01fc;
			__obf_state_261_6:
				num3 += 1;
				goto IL_0144;
			__obf_state_261_16:
				if (num3 < characterRenderers.Length)
				{
					goto __obf_state_261_4;
				}
				return;
			__obf_state_261_14:
				{
					num2 += 1;
					goto IL_0189;
				}
			IL_0144:
				goto __obf_state_261_16;
			IL_0189:
				goto __obf_state_261_0;
			IL_0078:
				goto __obf_state_261_14;
			IL_00cb:
				goto __obf_state_261_6;
			IL_01fc:
				goto __obf_state_261_7;
			IL_01ae:
				goto __obf_state_261_3;


		}

		private static int ReadDisplayedFaceLod(CharMaterialController cmc)
		{
			int num = 0;
			Renderer[] array = default;
			CharLodController charLodController = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					array = ((CharLodController)(charLodController)).GetLodRenderers((ExprUtility.Xor((-2097817526), (-2097817525))));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0161;
				case 4:
					if ((UnityEngine.Object)(array[num2]) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_013d;
				case 2:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0161;
				case 7:
					return 1;
				case 3:
					if (((GameObject)(((UnityEngine.Component)(array[num2])).gameObject)).activeSelf)
					{
						num = 7;
						break;
					}
					goto IL_013d;
				case 8:
					if (!((CharLodController)(charLodController)).CanUseLod)
					{
						goto IL_0077;
					}
					num = 5;
					break;
				default:
					charLodController = ((UnityEngine.Component)(cmc)).GetComponent<CharLodController>();
					if (!(UnityEngine.Object)(charLodController) == (UnityEngine.Object)(null))
					{
						num = 8;
						break;
					}
					goto IL_0077;
				case 1:
					num = ((num2 >= array.Length) ? 6 : 4);
					break;
				case 6:
					{
						return ExprUtility.Multiply((-1691519837), (0));
					}
					IL_0161:
					num = 1;
					break;
					IL_0077:
					return -1;
					IL_013d:
					num = 2;
					break;
				}
			}
		}

		public override void Release()
		{
			int num = 6;
			GameObject go = default;
			KeyValuePair<GameObject, int> current = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					_disabledMagCloth = null;
					Animator = null;
					Go = null;
					ControllerPath = null;
					_layer = -1;
					_faceLod = -1;
					_prefabPath = null;
					StageNodeVisibility.Restore((List<KeyValuePair<GameObject, bool>>)(_origNodeActive));
					_origNodeActive = null;
					_showNodes = null;
					_hideNodes = null;
					if (_origLayers != null)
					{
						num = 4;
						break;
					}
					goto IL_0235;
				case 5:
					((StageActor)(this)).RestoreAnimator();
					if ((UnityEngine.Object)(_faceLodController) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_002d;
				case 0:
					((CharMaterialController)(_faceLodController)).SwitchFaceLod((_origFaceLod));
					goto IL_002d;
				default:
					go = Go;
					if ((UnityEngine.Object)(go) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 5;
					break;
				case 3:
					_faceLodController = null;
					if ((UnityEngine.Object)(_disabledMagCloth) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_00eb;
				case 1:
					((MagClothHandler)(_disabledMagCloth)).ResetForPoolReturn();
					goto IL_00eb;
				case 4:
					{
						List<KeyValuePair<GameObject, int>>.Enumerator enumerator = _origLayers.GetEnumerator();
						try
						{
							while (true)
							{
								IL_01e5:
								num = 2;
								while (true)
								{
									switch (num)
									{
									default:
										current = enumerator.Current;
										if ((UnityEngine.Object)(current.Key) != (UnityEngine.Object)(null))
										{
											num = 0;
											continue;
										}
										break;
									case 0:
										((GameObject)(current.Key)).layer = (current.Value);
										break;
									case 2:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0184;
										}
										num = 1;
										continue;
									}
									goto IL_01e5;
									continue;
									end_IL_0184:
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
						num = 0;
						goto IL_0225;
					}
					IL_002d:
					num = 3;
					break;
					IL_00eb:
					num = 2;
					break;
					IL_0225:
					switch (num)
					{
					case 1:
						((Transform)(((GameObject)(go)).transform)).localScale = (Vector3.one);
						GameObjectPoolHelper.ReturnObjectToPool((GameObject)(go), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						return;
					}
					_origLayers = null;
					goto IL_0235;
					IL_0235:
					num = 1;
					goto IL_0225;
				}
			}
		}
	}
}
