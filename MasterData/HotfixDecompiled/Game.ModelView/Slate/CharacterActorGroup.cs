namespace Slate
{
	public class CharacterActorGroup : CharacterHostActorGroup, ICutsceneGroupPrepare, ICutscenePreload
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CUnit, ValueDropdownItem> <>9__20_0;

			internal ValueDropdownItem <TargetCharacterIDConfig>b__20_0(CUnit x)
			{
				return new ValueDropdownItem($"{((CUnit)(x)).Id}|{((CUnit)(x)).Name}", ((CUnit)(x)).Id);
			}
		}

		public int CharacterID;

		[Tooltip("对象池Index")]
		public int SharedCharacterIndex;

		[ReadOnly]
		[Tooltip("Excel表格配置项，禁止修改")]
		public EBodyType BodyType;

		public string SceneCharactorPath;

		public bool ResetSceneCharactor;

		[Tooltip("若所有轨道都为None，默认替换第一个Character轨道的对象")]
		public EMaterialChangeTag MaterialChangeTag;

		private ActorStateInfo sceneCharactorInfo;

		[NonSerialized]
		public bool HasInitLocalActor;

		[NonSerialized]
		public int CacheCutsceneId;

		public Action<CharacterActorGroup> ReleaseLocalActorInstanceOverrideCallback;

		public bool IsSceneProp
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						return CharacterID < ExprUtility.Multiply((844946979), (919615360));
					case 2:
						return (byte)(1) != 0;
					}
					num = (string.IsNullOrEmpty(SceneCharactorPath) ? 1 : 2);
				}
			}
		}

		public bool IsLocalActorReleasePending { get; private set; }

		public override int CharacterId => CharacterID;

		public override int SharedIndex => SharedCharacterIndex;

		private IEnumerable TargetCharacterIDConfig()
		{
			int num = 2;
			List<CUnit> list = default;
			Func<CUnit, ValueDropdownItem> func = default;
			while (true)
			{
				List<CUnit> list2;
				Func<CUnit, ValueDropdownItem> func2;
				switch (num)
				{
				case 1:
					list2 = list;
					func2 = (<>c.<>9__20_0 = (CUnit x) => new ValueDropdownItem($"{((CUnit)(x)).Id}|{((CUnit)(x)).Name}", ((CUnit)(x)).Id));
					goto IL_006f;
				default:
					list2 = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).DataList;
					func2 = <>c.<>9__20_0;
					if (func2 == null)
					{
						func = func2;
						list = list2;
						num = 1;
						break;
					}
					goto IL_006f;
				case 0:
					{
						return ((IEnumerable<CUnit>)(list)).Select((Func<CUnit, ValueDropdownItem>)(func));
					}
					IL_006f:
					func = func2;
					list = list2;
					num = 0;
					break;
				}
			}
		}

		private CharacterActorGroup()
		{
			((CutsceneGroup)(this)).referenceMode = (CutsceneGroup.ActorReferenceMode)(1);
			((CutsceneGroup)(this)).initialTransformation = (CutsceneGroup.ActorInitialTransformation)(1);
		}

		private void OnValidate()
		{
			((CharacterActorGroup)(this)).BindBodyType();
		}

		protected override void OnRootDisabled()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (ResetSceneCharactor)
					{
						num = 0;
						break;
					}
					return;
				case 2:
					((CutsceneGroup)(this)).RequestLocalActorRelease();
					return;
				case 0:
					((CharacterActorGroup)(this)).ResetLocalActorState();
					return;
				default:
					num = (Application.isPlaying ? 2 : 3);
					break;
				}
			}
		}

		protected override GameObject AcquireActor(Cutscene cutscene)
		{
			((CutsceneGroup)(this)).TryInstantiateLocalActor();
			return refDuplicateActor;
		}

		protected override void OnAfterBindActor(GameObject characterGo, Cutscene cutscene)
		{
			CutsceneFaceBlendShapePreload.PreloadAllFaceShapesForGroup((Slate.ActorGroup)(this));
		}

		private void BindBodyType()
		{
			CUnit cUnit = default;
			CNpcCharacter cNpcCharacter = default;
			CCharacter cCharacter = default;
						goto __obf_state_297_default;
			__obf_state_297_default:
				cUnit = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetOrDefault((CharacterID));
				if (cUnit != null)
				{
					goto __obf_state_297_2;
				}
				return;
			__obf_state_297_1:
				BodyType = ((CNpcCharacter)(cNpcCharacter)).BodyType;
				return;
			__obf_state_297_2:
				((CutsceneGroup)(this)).name = (string)(((CUnit)(cUnit)).Name);
				cCharacter = cUnit as CCharacter;
				if (cCharacter != null)
				{
					goto __obf_state_297_3;
				}
				goto IL_0022;
			__obf_state_297_0:
				cNpcCharacter = cUnit as CNpcCharacter;
				if (cNpcCharacter != null)
				{
					goto __obf_state_297_1;
				}
				return;
			__obf_state_297_3:
				{
					BodyType = ((CCharacter)(cCharacter)).BodyType;
					goto IL_0022;
				}
			IL_0022:
				goto __obf_state_297_0;


		}

		public void GetDependencies(List<string> lstRes)
		{
			string text = default;
			CUnit value = default;
						goto __obf_state_298_default;
			__obf_state_298_3:
				text = ((CUnit)(value)).Prefab;
				if (!string.IsNullOrEmpty(text))
				{
					goto __obf_state_298_2;
				}
				return;
			__obf_state_298_4:
				if (!((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).DataMap.TryGetValue(CharacterID, out value) || value == null)
				{
					return;
				}
				goto __obf_state_298_3;
			__obf_state_298_2:
				if (!lstRes.Contains(text))
				{
					goto __obf_state_298_0;
				}
				return;
			__obf_state_298_0:
				lstRes.Add(text);
				return;
			__obf_state_298_default:
				if (CharacterID == 0)
				{
					return;
				}
				goto __obf_state_298_4;


		}

		public unsafe override void TryInstantiateLocalActor()
		{
			switch (0)
			{
			default:
				((CharacterActorGroup)(this)).IsLocalActorReleasePending = (((byte)(0))) != 0;
				Log.Info((string)("[CharacterActorGroup]TryInstantiateLocalActor"));
				try
				{
					int num = 8;
					Cutscene cutscene = default;
					GameObject gameObject = default;
					while (true)
					{
						switch (num)
						{
						case 1:
							cutscene = ((CutsceneGroup)(this)).root as Cutscene;
							if ((UnityEngine.Object)(cutscene) != (UnityEngine.Object)(null))
							{
								num = 9;
								break;
							}
							goto IL_00da;
						case 3:
							((CharacterActorGroup)(this)).LoadPreviewActor();
							((Cutscene)(cutscene)).AddRuntimeActorCache((CharacterID), (GameObject)(refDuplicateActor), (SharedCharacterIndex));
							goto IL_00a0;
						case 2:
							((CharacterActorGroup)(this)).LoadPreviewActor();
							goto IL_00a0;
						case 4:
							((CharacterActorGroup)(this)).TryFindCharactorInScene((Cutscene)(null));
							goto IL_0146;
						case 10:
							refDuplicateActor = gameObject;
							((Transform)(((GameObject)(refDuplicateActor)).transform)).SetParent((Transform)(((UnityEngine.Component)(cutscene)).transform));
							goto IL_00a0;
						case 9:
							if ((UnityEngine.Object)(refDuplicateActor) == (UnityEngine.Object)(null))
							{
								num = 5;
								break;
							}
							goto IL_00da;
						case 0:
							if (!HasInitLocalActor)
							{
								num = 4;
								break;
							}
							goto IL_0146;
						case 5:
							num = ((!((Cutscene)(cutscene)).TryGetRuntimeActorCache((CharacterID), out *(GameObject*)((UIntPtr)(&gameObject)), (SharedCharacterIndex), ((AutoActiveOnAcquire ? ((byte)1) : ((byte)0))) != 0)) ? 3 : 10);
							break;
						default:
							if (!string.IsNullOrEmpty(SceneCharactorPath))
							{
								num = 0;
								break;
							}
							goto IL_0146;
						case 7:
							if (!HasInitLocalActor)
							{
								num = 1;
								break;
							}
							return;
						case 6:
							{
								((CharacterHostActorGroup)(this)).EnsureProceduralAnimation((((byte)(0))) != 0);
								((CutsceneGroup)(this)).actor = (GameObject)(refDuplicateActor);
								HasInitLocalActor = (byte)(1) != 0;
								return;
							}
							IL_0146:
							num = 7;
							break;
							IL_00a0:
							num = 6;
							break;
							IL_00da:
							num = 2;
							break;
						}
					}
				}
				finally
				{
				}
			}
		}

		private void LoadPreviewActor()
		{
			CUnit value = default;
			GameObject gameObject = default;
			string text = default;
						goto __obf_state_299_default;
			__obf_state_299_3:
				if (!((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).DataMap.TryGetValue(CharacterID, out value) || value == null)
				{
					return;
				}
				goto __obf_state_299_2;
			__obf_state_299_4:
				gameObject = DialogueUtil.GetPreloadedAsset<GameObject>((string)(text));
				if ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_299_0;
			__obf_state_299_1:
				((CutsceneGroup)(this)).TryInstantiateLocalActor();
				return;
			__obf_state_299_0:
				((CutsceneGroup)(this)).actor = (GameObject)(gameObject);
				goto IL_00b9;
			__obf_state_299_2:
				text = ((CUnit)(value)).Prefab;
				if ((UnityEngine.Object)(((CutsceneGroup)(this)).actor) == (UnityEngine.Object)(null))
				{
					goto __obf_state_299_4;
				}
				goto IL_00b9;
			__obf_state_299_default:
				{
					if (!Application.isPlaying)
					{
						goto __obf_state_299_3;
					}
					return;
				}
			IL_00b9:
				goto __obf_state_299_1;


		}

		protected override void RequestLocalActorRelease()
		{
			((CharacterActorGroup)(this)).IsLocalActorReleasePending = ((HasInitLocalActor ? ((byte)1) : ((byte)0))) != 0;
		}

		public override void ReleaseLocalActorInstance()
		{
			((CharacterActorGroup)(this)).ReleaseLocalActorInstance((((byte)(0))) != 0, ((AutoInactiveOnRelease ? ((byte)1) : ((byte)0))) != 0);
		}

		public void ReleaseLocalActorInstance(bool force, bool autoInactive)
		{
			int num = 4;
			Cutscene cutscene = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					cutscene = ((CutsceneGroup)(this)).root as Cutscene;
					if ((UnityEngine.Object)(cutscene) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_00b6;
				default:
					((CharacterActorGroup)(this)).IsLocalActorReleasePending = (((byte)(0))) != 0;
					if (!HasInitLocalActor)
					{
						return;
					}
					num = 0;
					break;
				case 0:
					((CharacterHostActorGroup)(this)).EnsureProceduralAnimation((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((CharacterActorGroup)(this)).ResetLocalActorState();
					num = ((ReleaseLocalActorInstanceOverrideCallback != null) ? 3 : 5);
					break;
				case 1:
					((Cutscene)(cutscene)).ReleaseRuntimeActorCache((CharacterID), ((force ? ((byte)1) : ((byte)0))) != 0, ((autoInactive ? ((byte)1) : ((byte)0))) != 0, (SharedCharacterIndex));
					goto IL_00b6;
				case 3:
					ReleaseLocalActorInstanceOverrideCallback(this);
					goto IL_00b6;
				case 2:
					{
						refDuplicateActor = null;
						((CutsceneGroup)(this)).actor = (GameObject)(null);
						HasInitLocalActor = (byte)(0) != 0;
						return;
					}
					IL_00b6:
					num = 2;
					break;
				}
			}
		}

		public void SetLocalActor(GameObject pGo, bool initLocalActor = true)
		{
			((CharacterActorGroup)(this)).IsLocalActorReleasePending = (((byte)(0))) != 0;
			((CutsceneGroup)(this)).actor = (GameObject)(pGo);
			refDuplicateActor = pGo;
			HasInitLocalActor = initLocalActor;
		}

		public void TryFindCharactorInScene(Cutscene cutscene = null)
		{
			int num = 8;
			Transform transform = default;
			GameObject gameObject = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
					{
						num = 16;
						break;
					}
					return;
				case 5:
					((CharacterActorGroup)(this)).SetLocalActor((GameObject)(((UnityEngine.Component)(transform)).gameObject), (((byte)(1))) != 0);
					((CutsceneGroup)(this)).RefreshActorLightmapData();
					return;
				case 14:
					sceneCharactorInfo.ObjectActiveState = ((GameObject)(gameObject)).activeSelf;
					sceneCharactorInfo.Position = ((Transform)(((GameObject)(gameObject)).transform)).localPosition;
					sceneCharactorInfo.Rotation = ((Transform)(((GameObject)(gameObject)).transform)).localRotation;
					sceneCharactorInfo.Scale = ((Transform)(((GameObject)(gameObject)).transform)).localScale;
					goto IL_0170;
				case 1:
					cutscene = ((CutsceneGroup)(this)).root as Cutscene;
					if ((UnityEngine.Object)(cutscene) == (UnityEngine.Object)(null))
					{
						return;
					}
					goto IL_031e;
				case 17:
					if (HasInitLocalActor)
					{
						return;
					}
					num = 2;
					break;
				case 3:
				{
					ActorStateInfo actorStateInfo = new ActorStateInfo();
					actorStateInfo.ObjectActiveState = ((GameObject)(gameObject)).activeSelf;
					actorStateInfo.Position = ((Transform)(((GameObject)(gameObject)).transform)).localPosition;
					actorStateInfo.Rotation = ((Transform)(((GameObject)(gameObject)).transform)).localRotation;
					actorStateInfo.Scale = ((Transform)(((GameObject)(gameObject)).transform)).localScale;
					cutscene.ChangedCharacterDict.TryAdd(gameObject, actorStateInfo);
					goto IL_0334;
				}
				case 6:
					if ((UnityEngine.Object)(cutscene) == (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_031e;
				case 12:
					((StoryFlowSceneManager)(StoryFlowSingletonManagerBase<StoryFlowSceneManager>.current)).BorrowSceneObject((GameObject)(gameObject));
					goto IL_0170;
				case 9:
					if (!(UnityEngine.Object)(cutscene.StoryScene) == (UnityEngine.Object)(null))
					{
						num = 17;
						break;
					}
					return;
				case 4:
					if (!cutscene.ChangedCharacterDict.ContainsKey(gameObject))
					{
						num = 3;
						break;
					}
					goto IL_0334;
				default:
					if (string.IsNullOrEmpty(SceneCharactorPath))
					{
						return;
					}
					num = 6;
					break;
				case 15:
					sceneCharactorInfo = new ActorStateInfo();
					goto IL_02c9;
				case 11:
					if (cutscene.ChangedCharacterDict != null)
					{
						num = 4;
						break;
					}
					goto IL_0334;
				case 7:
					if (StoryFlowSingletonManagerBase<StoryFlowSceneManager>.hasInstance)
					{
						num = 12;
						break;
					}
					goto IL_0170;
				case 13:
					if (sceneCharactorInfo == null)
					{
						num = 15;
						break;
					}
					goto IL_02c9;
				case 2:
					transform = ((Transform)(((GameObject)(cutscene.StoryScene)).transform)).Find((string)(SceneCharactorPath));
					if ((UnityEngine.Object)(transform) == (UnityEngine.Object)(null))
					{
						num = 10;
						break;
					}
					goto IL_013c;
				case 16:
					gameObject = ((UnityEngine.Component)(transform)).gameObject;
					num = (ResetSceneCharactor ? 13 : 11);
					break;
				case 10:
					{
						int num2 = SceneCharactorPath.IndexOf((char)47);
						transform = ((Transform)(((GameObject)(cutscene.StoryScene)).transform)).Find((string)(SceneCharactorPath.Substring(num2 + (1))));
						if ((UnityEngine.Object)(transform) == (UnityEngine.Object)(null))
						{
							return;
						}
						goto IL_013c;
					}
					IL_0334:
					num = 7;
					break;
					IL_013c:
					num = 0;
					break;
					IL_02c9:
					num = 14;
					break;
					IL_031e:
					num = 9;
					break;
					IL_0170:
					num = 5;
					break;
				}
			}
		}

		public void ResetLocalActorState()
		{
			CharMateialTransfer charMateialTransfer = default;
						goto __obf_state_300_default;
			__obf_state_300_3:
				((CharMateialTransfer)(charMateialTransfer)).ChangeCharMaterial((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				return;
			__obf_state_300_2:
				if (!ResetSceneCharactor)
				{
					return;
				}
				goto __obf_state_300_4;
			__obf_state_300_default:
				if (sceneCharactorInfo != null)
				{
					goto __obf_state_300_1;
				}
				return;
			__obf_state_300_4:
				((GameObject)(((CutsceneGroup)(this)).actor)).SetActive(((sceneCharactorInfo.ObjectActiveState ? ((byte)1) : ((byte)0))) != 0);
				((Transform)(((GameObject)(((CutsceneGroup)(this)).actor)).transform)).localPosition = (sceneCharactorInfo.Position);
				((Transform)(((GameObject)(((CutsceneGroup)(this)).actor)).transform)).localRotation = (sceneCharactorInfo.Rotation);
				((Transform)(((GameObject)(((CutsceneGroup)(this)).actor)).transform)).localScale = (sceneCharactorInfo.Scale);
				sceneCharactorInfo = null;
				charMateialTransfer = ((GameObject)(((CutsceneGroup)(this)).actor)).GetComponentInChildren<CharMateialTransfer>((((byte)(1))) != 0);
				if ((UnityEngine.Object)(charMateialTransfer) != (UnityEngine.Object)(null))
				{
					goto __obf_state_300_3;
				}
				return;
			__obf_state_300_1:
				if ((UnityEngine.Object)(((CutsceneGroup)(this)).actor) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_300_2;


		}
	}
}
