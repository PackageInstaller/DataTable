namespace StoryFlowSys
{
	public static class StationTemplateManager
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Action<string> <>9__9_0;

			public static Action<string> <>9__9_1;

			public static Action<string> <>9__9_2;

			public static StoryPoseBaseResolver.TryResolve <>9__9_3;

			public static Func<int, string> <>9__9_4;

			public static Func<int, float> <>9__9_5;

			public static Func<int, StationTemplateType> <>9__9_6;

			public static Func<int, string> <>9__9_7;

			public static Func<string, string> <>9__9_8;

			public static Func<int, string> <>9__9_9;

			internal void <DelegateInsert>b__9_0(string msg)
			{
				Log.LogInfo((string)(msg));
			}

			internal void <DelegateInsert>b__9_1(string msg)
			{
				Log.LogWarning((string)(msg));
			}

			internal void <DelegateInsert>b__9_2(string msg)
			{
				Log.LogError((string)(msg));
			}

			internal unsafe bool <DelegateInsert>b__9_3(Transform target, out StoryPoseBase poseBase)
			{
				int num = 1;
				TransformAnimHub.Info info = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						return (byte)(0) != 0;
					default:
						poseBase = default;
						num = (TransformAnimHub.TryGetLatest((Transform)(target), out *(TransformAnimHub.Info*)((UIntPtr)(&info))) ? 2 : 0);
						break;
					case 2:
						poseBase.controlsPosition = info.controlsPosition;
						poseBase.controlsRotation = info.controlsRotation;
						poseBase.position = info.position;
						poseBase.rotation = info.rotation;
						return (byte)(1) != 0;
					}
				}
			}

			internal string <DelegateInsert>b__9_4(int id)
			{
				int num = 0;
				CEditorStationTemplate cEditorStationTemplate = default;
				while (true)
				{
					switch (num)
					{
					default:
						cEditorStationTemplate = ((TbCEditorStationTemplate)(((Tables)(CfgManager.tables)).TbCEditorStationTemplate)).GetOrDefault((id));
						if (cEditorStationTemplate == null)
						{
							return null;
						}
						break;
					case 1:
						return ((CEditorStationTemplate)(cEditorStationTemplate)).FileName;
					}
					num = 1;
				}
			}

			internal unsafe float <DelegateInsert>b__9_5(int id)
			{
				switch (0)
				{
				default:
				{
					List<CCharacter>.Enumerator enumerator = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCCharacters().GetEnumerator();
					try
					{
						CCharacter current = default;
						while (true)
						{
							IL_00c1:
							int num = 3;
							while (true)
							{
								switch (num)
								{
								case 2:
								{
									FP fP = ((CCharacter)(current)).Height;
									return ((FP*)((nint)(&fP)))->AsFloat();
								}
								default:
									current = enumerator.Current;
									if (((CUnit)(current)).Id == id)
									{
										num = 0;
										continue;
									}
									break;
								case 3:
									if (!enumerator.MoveNext())
									{
										goto end_IL_004a;
									}
									num = 1;
									continue;
								case 0:
									if (((CCharacter)(current)).AvatarType == AvatarType.AVA_STORY)
									{
										num = 2;
										continue;
									}
									break;
								}
								goto IL_00c1;
								continue;
								end_IL_004a:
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
					return -1069793968;
				}
				}
			}

			internal StationTemplateType <DelegateInsert>b__9_6(int id)
			{
				int num = 1;
				CEditorStationTemplate cEditorStationTemplate = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						return (StationTemplateType)(21);
					case 2:
						return StorySceneToolsKit.GetStationTemplateTypeFromName((string)(((CEditorStationTemplate)(cEditorStationTemplate)).Type));
					}
					cEditorStationTemplate = ((TbCEditorStationTemplate)(((Tables)(CfgManager.tables)).TbCEditorStationTemplate)).GetOrDefault((id));
					num = ((cEditorStationTemplate != null) ? 2 : 0);
				}
			}

			internal string <DelegateInsert>b__9_7(int id)
			{
				int num = 1;
				CEditorStationTemplate cEditorStationTemplate = default;
				while (true)
				{
					switch (num)
					{
					default:
						cEditorStationTemplate = ((TbCEditorStationTemplate)(((Tables)(CfgManager.tables)).TbCEditorStationTemplate)).GetOrDefault((id));
						if (cEditorStationTemplate == null)
						{
							return "";
						}
						break;
					case 0:
						return ((CEditorStationTemplate)(cEditorStationTemplate)).DerTags;
					}
					num = 0;
				}
			}

			internal string <DelegateInsert>b__9_8(string boneName)
			{
				CEditorHangingBoneName cEditorHangingBoneName = default;
								goto __obf_state_273_default;
				__obf_state_273_1:
					cEditorHangingBoneName = ((TbCEditorHangingBoneName)(((Tables)(CfgManager.tables)).TbCEditorHangingBoneName)).GetOrDefault((string)(boneName));
					if (cEditorHangingBoneName == null)
					{
						return null;
					}
					goto __obf_state_273_0;
				__obf_state_273_default:
					if (string.IsNullOrEmpty(boneName))
					{
						return null;
					}
					goto __obf_state_273_1;
				__obf_state_273_0:
					return ((CEditorHangingBoneName)(cEditorHangingBoneName)).BoneName;


			}

			internal string <DelegateInsert>b__9_9(int id)
			{
				int num = 1;
				CEditorCameraAsset cEditorCameraAsset = default;
				while (true)
				{
					switch (num)
					{
					default:
						cEditorCameraAsset = ((TbCEditorCameraAsset)(((Tables)(CfgManager.tables)).TbCEditorCameraAsset)).GetOrDefault((id));
						if (cEditorCameraAsset == null)
						{
							return null;
						}
						break;
					case 0:
						return ((CEditorCameraAsset)(cEditorCameraAsset)).UnityName;
					}
					num = 0;
				}
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass16_0
		{
			public string targetTag;

			internal bool <AddCameraGroupDependency>b__0(LogicCameraGroupInfo x)
			{
				return x.targetSlotsTag == targetTag;
			}
		}

		public const string AnimTransPlayableConfigPath = "Common_AnimTransPlayableConfig";

		private static AnimTransPlayableConfig _cachedAnimTransPlayableConfig;

		public static StorySceneManager instance => StationTemplateManager.GetInstance();

		public static void EnsureConfigDelegates()
		{
			if (!StoryFlowConfigManager.HasRegister || !StoryFlowResourceManager.HasRegister)
			{
				StationTemplateManager.DelegateInsert();
			}
		}

		unsafe static StationTemplateManager()
		{
			StationTemplateManager.EnsureConfigDelegates();
			StoryFlowConfigManager.GetAnimTransPlayableConfigOverwrite = (Func<AnimTransPlayableConfig>)(new Func<AnimTransPlayableConfig>(GetAnimTransPlayableConfig));
			StationSlotLightingRuntime.Initialize();
			StationTemplateManager.LoadAnimTransPlayableConfig((string)("Common_AnimTransPlayableConfig"), ref _cachedAnimTransPlayableConfig);
		}

		public static void DestroyInstance()
		{
			StationSlotLightingRuntime.Shutdown();
			StoryFlowSys.MonoSingleton<StorySceneManager>.DestroyInstance();
		}

		public static StorySceneManager GetInstance()
		{
			StationSlotLightingRuntime.Initialize();
			return StoryFlowSys.MonoSingleton<StorySceneManager>.instance;
		}

		public static bool HasInstance()
		{
			return StoryFlowSys.MonoSingleton<StorySceneManager>.HasInstance();
		}

		private unsafe static void DelegateInsert()
		{
			int num = 19;
			Func<int, string> func10 = default;
			Func<string, string> func7 = default;
			StoryPoseBaseResolver.TryResolve resolver = default;
			Func<int, string> func3 = default;
			Action<string> warningAction = default;
			Action<string> errorAction = default;
			Func<int, float> func4 = default;
			Action<string> logAction = default;
			Func<int, string> func = default;
			Func<int, StationTemplateType> func6 = default;
			while (true)
			{
				Func<string, string> func8;
				Func<int, StationTemplateType> func5;
				Func<int, string> func9;
				Func<int, string> func2;
				Action<string> action2;
				StoryPoseBaseResolver.TryResolve tryResolve;
				Func<int, float> func12;
				Action<string> action;
				Action<string> action3;
				Func<int, string> func11;
				switch (num)
				{
				case 8:
					StoryFlowConfigManager.GetDerCamGroupTagOverwrite = (Func<int, string>)(func10);
					func8 = <>c.<>9__9_8;
					if (func8 == null)
					{
						func7 = func8;
						num = 14;
						break;
					}
					goto IL_037d;
				case 2:
					func5 = (<>c.<>9__9_6 = (int id) =>
					{
						int num2 = 1;
						CEditorStationTemplate cEditorStationTemplate = default;
						while (true)
						{
							switch (num2)
							{
							default:
								cEditorStationTemplate = ((TbCEditorStationTemplate)(((Tables)(CfgManager.tables)).TbCEditorStationTemplate)).GetOrDefault((id));
								num2 = ((cEditorStationTemplate != null) ? 2 : 0);
								break;
							case 0:
								return (StationTemplateType)(21);
							case 2:
								return StorySceneToolsKit.GetStationTemplateTypeFromName((string)(((CEditorStationTemplate)(cEditorStationTemplate)).Type));
							}
						}
					});
					goto IL_0349;
				case 16:
					func9 = (<>c.<>9__9_7 = (int id) =>
					{
						int num2 = 1;
						CEditorStationTemplate cEditorStationTemplate = default;
						while (true)
						{
							switch (num2)
							{
							default:
								cEditorStationTemplate = ((TbCEditorStationTemplate)(((Tables)(CfgManager.tables)).TbCEditorStationTemplate)).GetOrDefault((id));
								if (cEditorStationTemplate == null)
								{
									return "";
								}
								break;
							case 0:
								return ((CEditorStationTemplate)(cEditorStationTemplate)).DerTags;
							}
							num2 = 0;
						}
					});
					goto IL_0363;
				case 20:
					StoryPoseBaseResolver.Resolver = resolver;
					func2 = <>c.<>9__9_4;
					if (func2 == null)
					{
						func3 = func2;
						num = 1;
						break;
					}
					goto IL_0315;
				case 11:
					StoryDebug.WarningAction = warningAction;
					action2 = <>c.<>9__9_2;
					if (action2 == null)
					{
						errorAction = action2;
						num = 15;
						break;
					}
					goto IL_02e2;
				case 17:
					tryResolve = (<>c.<>9__9_3 = delegate(Transform target, out StoryPoseBase poseBase)
					{
						int num2 = 1;
						TransformAnimHub.Info info = default;
						while (true)
						{
							switch (num2)
							{
							case 0:
								return (byte)(0) != 0;
							default:
								poseBase = default;
								num2 = (TransformAnimHub.TryGetLatest((Transform)(target), out *(TransformAnimHub.Info*)((UIntPtr)(&info))) ? 2 : 0);
								break;
							case 2:
								poseBase.controlsPosition = info.controlsPosition;
								poseBase.controlsRotation = info.controlsRotation;
								poseBase.position = info.position;
								poseBase.rotation = info.rotation;
								return (byte)(1) != 0;
							}
						}
					});
					goto IL_02fb;
				case 12:
					StoryFlowConfigManager.GetStationTemplateFileNameByIDOverwrite = (Func<int, string>)(func3);
					func12 = <>c.<>9__9_5;
					if (func12 == null)
					{
						func4 = func12;
						num = 0;
						break;
					}
					goto IL_032f;
				case 9:
					action = (<>c.<>9__9_0 = (string msg) =>
					{
						Log.LogInfo((string)(msg));
					});
					goto IL_02b2;
				case 10:
					action3 = (<>c.<>9__9_1 = (string msg) =>
					{
						Log.LogWarning((string)(msg));
					});
					goto IL_02ca;
				case 6:
					StoryDebug.LogAction = logAction;
					action3 = <>c.<>9__9_1;
					if (action3 == null)
					{
						warningAction = action3;
						num = 10;
						break;
					}
					goto IL_02ca;
				case 18:
					StoryFlowConfigManager.GetBoneNameMappingOverwrite = (Func<string, string>)(func7);
					func11 = <>c.<>9__9_9;
					if (func11 == null)
					{
						func = func11;
						num = 7;
						break;
					}
					goto IL_0397;
				case 15:
					action2 = (<>c.<>9__9_2 = (string msg) =>
					{
						Log.LogError((string)(msg));
					});
					goto IL_02e2;
				case 0:
					func12 = (<>c.<>9__9_5 = (int id) =>
					{
						switch (0)
						{
						default:
						{
							List<CCharacter>.Enumerator enumerator = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCCharacters().GetEnumerator();
							try
							{
								CCharacter current = default;
								while (true)
								{
									IL_00c1:
									int num2 = 3;
									while (true)
									{
										switch (num2)
										{
										case 2:
										{
											FP fP = ((CCharacter)(current)).Height;
											return ((FP*)((nint)(&fP)))->AsFloat();
										}
										default:
											current = enumerator.Current;
											if (((CUnit)(current)).Id == id)
											{
												num2 = 0;
												continue;
											}
											break;
										case 3:
											if (enumerator.MoveNext())
											{
												num2 = 1;
												continue;
											}
											goto end_IL_004a;
										case 0:
											if (((CCharacter)(current)).AvatarType == AvatarType.AVA_STORY)
											{
												num2 = 2;
												continue;
											}
											break;
										}
										goto IL_00c1;
										continue;
										end_IL_004a:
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
							return -1069793968;
						}
						}
					});
					goto IL_032f;
				case 1:
					func2 = (<>c.<>9__9_4 = (int id) =>
					{
						int num2 = 0;
						CEditorStationTemplate cEditorStationTemplate = default;
						while (true)
						{
							switch (num2)
							{
							default:
								cEditorStationTemplate = ((TbCEditorStationTemplate)(((Tables)(CfgManager.tables)).TbCEditorStationTemplate)).GetOrDefault((id));
								if (cEditorStationTemplate == null)
								{
									return (string)null;
								}
								break;
							case 1:
								return ((CEditorStationTemplate)(cEditorStationTemplate)).FileName;
							}
							num2 = 1;
						}
					});
					goto IL_0315;
				case 4:
					StoryDebug.ErrorAction = errorAction;
					tryResolve = <>c.<>9__9_3;
					if (tryResolve == null)
					{
						resolver = tryResolve;
						num = 17;
						break;
					}
					goto IL_02fb;
				case 14:
					func8 = (<>c.<>9__9_8 = (string boneName) =>
					{
						CEditorHangingBoneName cEditorHangingBoneName = default;
												goto __obf_state_274_default;
						__obf_state_274_1:
							cEditorHangingBoneName = ((TbCEditorHangingBoneName)(((Tables)(CfgManager.tables)).TbCEditorHangingBoneName)).GetOrDefault((string)(boneName));
							if (cEditorHangingBoneName == null)
							{
								return (string)null;
							}
							goto __obf_state_274_0;
						__obf_state_274_default:
							if (string.IsNullOrEmpty(boneName))
							{
								return (string)null;
							}
							goto __obf_state_274_1;
						__obf_state_274_0:
							return ((CEditorHangingBoneName)(cEditorHangingBoneName)).BoneName;


					});
					goto IL_037d;
				case 7:
					func11 = (<>c.<>9__9_9 = (int id) =>
					{
						int num2 = 1;
						CEditorCameraAsset cEditorCameraAsset = default;
						while (true)
						{
							switch (num2)
							{
							default:
								cEditorCameraAsset = ((TbCEditorCameraAsset)(((Tables)(CfgManager.tables)).TbCEditorCameraAsset)).GetOrDefault((id));
								if (cEditorCameraAsset == null)
								{
									return (string)null;
								}
								break;
							case 0:
								return ((CEditorCameraAsset)(cEditorCameraAsset)).UnityName;
							}
							num2 = 0;
						}
					});
					goto IL_0397;
				case 5:
					StoryFlowConfigManager.GetStationTemplateTypeByIDOverwrite = (Func<int, StationTemplateType>)(func6);
					func9 = <>c.<>9__9_7;
					if (func9 == null)
					{
						func10 = func9;
						num = 16;
						break;
					}
					goto IL_0363;
				case 3:
					StoryFlowConfigManager.GetCharacterHeightByCharacterIDOverwrite = (Func<int, float>)(func4);
					func5 = <>c.<>9__9_6;
					if (func5 == null)
					{
						func6 = func5;
						num = 2;
						break;
					}
					goto IL_0349;
				default:
					Log.LogInfo((string)("StationTemplateManager Init"));
					StoryFlowResourceManager.RegisterResourceLoader((IResourceLoader)(new GamePlayResourceLoader()));
					action = <>c.<>9__9_0;
					if (action == null)
					{
						logAction = action;
						num = 9;
						break;
					}
					goto IL_02b2;
				case 13:
					{
						StoryFlowConfigManager.GetCameraNameByIDOverwrite = (Func<int, string>)(func);
						StoryFlowConfigManager.HasRegister = (byte)(1) != 0;
						StoryFlowResourceManager.HasRegister = (byte)(1) != 0;
						return;
					}
					IL_037d:
					func7 = func8;
					num = 18;
					break;
					IL_0315:
					func3 = func2;
					num = 12;
					break;
					IL_0363:
					func10 = func9;
					num = 8;
					break;
					IL_0397:
					func = func11;
					num = 13;
					break;
					IL_02ca:
					warningAction = action3;
					num = 11;
					break;
					IL_02b2:
					logAction = action;
					num = 6;
					break;
					IL_0349:
					func6 = func5;
					num = 5;
					break;
					IL_032f:
					func4 = func12;
					num = 3;
					break;
					IL_02fb:
					resolver = tryResolve;
					num = 20;
					break;
					IL_02e2:
					errorAction = action2;
					num = 4;
					break;
				}
			}
		}

		private static void LoadAnimTransPlayableConfig(string path, ref AnimTransPlayableConfig cache)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					Log.LogError((string)(ZString.Concat((string)("[StationTemplateManager] LoadAnimTransPlayableConfig 加载失败，path="), (string)(path))));
					return;
				}
				cache = ((ETTask<object>)(DialogueUtil.Load<object>((string)(path)))).GetResult() as AnimTransPlayableConfig;
				if ((UnityEngine.Object)(cache) == (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public unsafe static AnimTransPlayableConfig GetAnimTransPlayableConfig()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					StationTemplateManager.LoadAnimTransPlayableConfig((string)("Common_AnimTransPlayableConfig"), ref _cachedAnimTransPlayableConfig);
					break;
				default:
					if ((UnityEngine.Object)(_cachedAnimTransPlayableConfig) == (UnityEngine.Object)(null))
					{
						goto IL_0048;
					}
					break;
				}
				break;
				IL_0048:
				num = 0;
			}
			return _cachedAnimTransPlayableConfig;
		}

		public static void InitActorComponent(GameObject actorObject, int characterID)
		{
			StorySceneManager.InitActorComponent((GameObject)(actorObject), (characterID), (AnimTransPlayableConfig)(null), (LookAtSettingScrpitableObject)(null));
		}

		public static void InitActorComponent(GameObject actorObject)
		{
			StorySceneManager.InitActorComponent((GameObject)(actorObject), (AnimTransPlayableConfig)(null), (LookAtSettingScrpitableObject)(null));
		}

		public static void UnInitActorComponent(GameObject actorObject)
		{
			StorySceneManager.UnInitActorComponent((GameObject)(actorObject));
		}

		public static List<LogicCameraGroupInfo> GetTargetSlotsListV3(int templateID = 10000)
		{
			return StorySceneManager.GetTargetSlotsListV3((templateID));
		}

		public static void AddCameraGroupDependency(int camTemplateID, string targetTag, List<string> lstRes)
		{
			int num = 9;
			LogicCameraGroupInfo logicCameraGroupInfo = default;
			string text = default;
			List<LogicCameraGroupInfo> list2 = default;
			<>c__DisplayClass16_0 obj = default;
			object obj2 = default;
			while (true)
			{
				object obj3;
				switch (num)
				{
				case 6:
					if (logicCameraGroupInfo.templateID == camTemplateID)
					{
						return;
					}
					num = 1;
					break;
				case 3:
					lstRes.Add(text);
					return;
				case 0:
					obj3 = list2.Find(obj.<AddCameraGroupDependency>b__0);
					goto IL_0150;
				default:
					obj = new <>c__DisplayClass16_0();
					obj.targetTag = targetTag;
					if (camTemplateID <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 2;
					break;
				case 1:
					text = StoryFlowConfigManager.GetStationTemplateFileNameByID((logicCameraGroupInfo.templateID));
					if (!string.IsNullOrEmpty(text))
					{
						num = 4;
						break;
					}
					return;
				case 4:
					if (!lstRes.Contains(text))
					{
						num = 3;
						break;
					}
					return;
				case 7:
					obj3 = null;
					goto IL_0150;
				case 8:
					logicCameraGroupInfo = (LogicCameraGroupInfo)obj2;
					if (logicCameraGroupInfo == null)
					{
						return;
					}
					num = 6;
					break;
				case 2:
					if (string.IsNullOrEmpty(obj.targetTag))
					{
						return;
					}
					num = 5;
					break;
				case 5:
					{
						List<LogicCameraGroupInfo> list = StationTemplateManager.GetTargetSlotsListV3((camTemplateID));
						if (list == null)
						{
							list2 = list;
							num = 7;
						}
						else
						{
							list2 = list;
							num = 0;
						}
						break;
					}
					IL_0150:
					obj2 = obj3;
					num = 8;
					break;
				}
			}
		}

		public static void SetCanFreezeAllCharacterAnimTrans(bool canFreeze)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((StorySceneManager)(StationTemplateManager.GetInstance())).canFreezeAllCharacterAnimTrans = ((canFreeze ? ((byte)1) : ((byte)0))) != 0;
					return;
				}
				if (StationTemplateManager.HasInstance())
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public static void FreezeAnimTrans()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((StorySceneManager)(StationTemplateManager.GetInstance())).FreezeAllCharacterAnimTrans();
					return;
				}
				if (StationTemplateManager.HasInstance())
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public static void UnFreezeAnimTrans()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (StationTemplateManager.HasInstance())
					{
						break;
					}
					return;
				case 0:
					((StorySceneManager)(StationTemplateManager.GetInstance())).UnFreezeAllCharacterAnimTrans();
					return;
				}
				num = 0;
			}
		}
	}
}
