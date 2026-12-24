namespace VGame.FunctionView
{
	public class CultivationDisplayGlobalNodeHandler : CutsceneNodeBaseHandler<CultivationDisplayGlobalNode>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Prepare>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public CultivationDisplayGlobalNodeHandler <>4__this;

			public CultivationDisplayGlobalNode node;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationDisplayGlobalNodeHandler cultivationDisplayGlobalNodeHandler = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 5 : 6);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							((CultivationDisplayGlobalNodeHandler)(cultivationDisplayGlobalNodeHandler)).RegisterEvents((CultivationDisplayGlobalNode)(node));
							num2 = (((FlowNode)(node)).prepared ? 0 : 2);
							continue;
						case 3:
							((ETTask)(eTTask)).GetResult();
							goto IL_006f;
						case 7:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							((CutsceneNodeBase)(node)).hasEnter = (((byte)(1))) != 0;
							((CultivationDisplayGlobalNodeHandler)(cultivationDisplayGlobalNodeHandler)).InitAsGlobalCutscene((CultivationDisplayGlobalNode)(node), ((CultivationDisplayUtility.ConsumeCutNextGlobalCamera() ? ((byte)1) : ((byte)0))) != 0);
							if (((FlowNode)(node)).isPreparing)
							{
								num2 = 4;
								continue;
							}
							goto IL_006f;
						case 0:
							flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							break;
						case 4:
							eTTask = ((ETTask)(((Cutscene)(((CutsceneNodeBase)(node)).cutscene)).Prepare((((byte)(1))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_01e8;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01e8;
						case 1:
							{
								CultivationDisplayGlobalNode cultivationDisplayGlobalNode = node;
								int num3 = 1;
								TraceRt.ViewEnter((440992843));
								((FlowNode)(cultivationDisplayGlobalNode)).prepared = (((byte)num3)) != 0;
								TraceRt.ViewExit();
								flag = (((FlowNode)(node)).isPreparing ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
								break;
							}
							IL_006f:
							num2 = 1;
							continue;
							IL_01e8:
							num2 = 3;
							continue;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		protected override bool RegisterDefaultOutput => (byte)(0) != 0;

		public override void OnNodePreload(CultivationDisplayGlobalNode node, List<string> lstRes)
		{
			int num = 0;
			string item = default;
			int num2 = default;
			List<DerivativeCameraGroupInfo> list = default;
			string text2 = default;
			CCultivationStandby cCultivationStandby = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					lstRes.Add(item);
					goto IL_003c;
				case 7:
					LoadStorySceneUtil.AddScenePrefabDependencies((CBasesScene)(((TbScene)(((Tables)(CfgManager.tables)).TbScene)).GetOrDefault((num2))), (List<string>)(lstRes));
					goto IL_00f3;
				case 4:
					list = new List<DerivativeCameraGroupInfo>();
					StorySceneToolsKit.GetDefaultDerCamGroupIDs((string)(text2), (List<DerivativeCameraGroupInfo>)(list));
					if (list != null)
					{
						num = 6;
						continue;
					}
					break;
				case 1:
					num2 = ((CCultivationStandby)(cCultivationStandby)).SceneID;
					if (num2 > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 7;
						continue;
					}
					goto IL_00f3;
				case 3:
					cCultivationStandby = CultivationDisplayUtility.GetStandbyCfg();
					if (cCultivationStandby != null)
					{
						num = 1;
						continue;
					}
					return;
				case 2:
					text2 = StoryFlowConfigManager.GetDerCamGroupTag((((CCultivationStandby)(cCultivationStandby)).TemplateID));
					if (text2 != null)
					{
						num = 4;
						continue;
					}
					return;
				default:
					item = ((CultivationDisplayGlobalNode)(node)).GetGlobalCutscenePath();
					if (!lstRes.Contains(item))
					{
						num = 5;
						continue;
					}
					goto IL_003c;
				case 6:
					{
						List<DerivativeCameraGroupInfo>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0187:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 2:
										lstRes.Add(text);
										break;
									default:
										text = StoryFlowConfigManager.GetStationTemplateFileNameByID((enumerator.Current.templateID));
										if (!string.IsNullOrEmpty(text))
										{
											num = 2;
											continue;
										}
										break;
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_015d;
										}
										num = 1;
										continue;
									}
									goto IL_0187;
									continue;
									end_IL_015d:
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
					IL_003c:
					num = 3;
					continue;
					IL_00f3:
					num = 2;
					continue;
				}
				break;
			}
			num = 0;
			string item2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					lstRes.Add(item2);
					return;
				}
				item2 = StoryFlowConfigManager.GetStationTemplateFileNameByID((((CCultivationStandby)(cCultivationStandby)).TemplateID));
				if (!lstRes.Contains(item2))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public override CutsceneResourceManifest GetCutsceneDependencies(CultivationDisplayGlobalNode flowNode, List<string> lstRes, List<Func<ETTask>> lstExtra)
		{
			int num = 2;
			Cutscene cutscene = default;
			object obj = default;
			CutsceneResourceManifest result;
			GameObject gameObject2 = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 0:
					obj2 = null;
					goto IL_00d5;
				case 4:
					cutscene = (Cutscene)obj;
					result = null;
					if ((UnityEngine.Object)(cutscene) != (UnityEngine.Object)(null))
					{
						num = 1;
						continue;
					}
					break;
				case 3:
					obj2 = ((GameObject)(gameObject2)).GetComponent<Cutscene>();
					goto IL_00d5;
				case 1:
					((CultivationDisplayGlobalNodeHandler)(this)).InitGlobalCutsceneInfo((Cutscene)(cutscene), (((byte)(0))) != 0);
					result = CutsceneNodeBaseHandler<CultivationDisplayGlobalNode>.CollectCutsceneManifest((CutsceneNodeBase)(flowNode), (Cutscene)(cutscene), (List<string>)(lstRes), (List<Func<ETTask>>)(lstExtra));
					break;
				default:
					{
						string text = ((CultivationDisplayGlobalNode)(flowNode)).GetGlobalCutscenePath();
						((CutsceneNodeBase)(flowNode)).cutscenePrefab = (GameObject)(AssetCache.GetCachedAsset<GameObject>((string)(text)));
						GameObject gameObject = ((CutsceneNodeBase)(flowNode)).cutscenePrefab;
						if ((object)gameObject == null)
						{
							gameObject2 = gameObject;
							num = 0;
						}
						else
						{
							gameObject2 = gameObject;
							num = 3;
						}
						continue;
					}
					IL_00d5:
					obj = obj2;
					num = 4;
					continue;
				}
				break;
			}
			return result;
		}

		[AsyncStateMachine(typeof(<Prepare>d__4))]
		public unsafe override ETTask<bool> Prepare(Flow flow, CultivationDisplayGlobalNode node)
		{
			<Prepare>d__4 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.node = node;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(CultivationDisplayGlobalNodeHandler.<Prepare>d__4*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void Exec(Flow flow, CultivationDisplayGlobalNode node)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((Cutscene)(((CutsceneNodeBase)(node)).cutscene)).Play((-406687305));
					return;
				}
				if ((UnityEngine.Object)(((CutsceneNodeBase)(node)).cutscene) != (UnityEngine.Object)(null))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		public override void OnGraphStoped(CultivationDisplayGlobalNode node)
		{
			((CultivationDisplayGlobalNodeHandler)(this)).OnNodeFinish((CultivationDisplayGlobalNode)(node), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
		}

		public void OnNodeFinish(CultivationDisplayGlobalNode node, bool graphStopped = false)
		{
			((CultivationDisplayGlobalNodeHandler)(this)).UnRegisterEvents((CultivationDisplayGlobalNode)(node));
			int num = ExprUtility.Multiply((-1691519837), (0));
			TraceRt.ViewEnter((46911558));
			((FlowNode)(node)).prepared = (((byte)num)) != 0;
			TraceRt.ViewExit();
			DialogueUtil.SetCutscenePreExecutionCallback((Action<Scene, ICutsceneNode, bool, ICutsceneNode>)(new Action<Scene, ICutsceneNode, bool, ICutsceneNode>(OnCutscenePreExecute)), (Scene)(((Node)(node)).ClientScene()), (ICutsceneNode)(node), (((byte)(1))) != 0);
		}

		private void OnCutscenePreExecute(Scene sceneCache, ICutsceneNode unloadNode, bool bUnloadScene, ICutsceneNode curNode = null)
		{
			int num = 3;
			int num3 = default;
			CultivationDisplayGlobalNode cultivationDisplayGlobalNode = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 1:
					num2 = (((DialogueUtil.JudgeNodeSceneReasonIsSame((ICutsceneNode)(unloadNode), (ICutsceneNode)(curNode)) ? 1 : 0) == 0) ? 1 : 0);
					goto IL_0101;
				case 2:
					bUnloadScene = (byte)num3 != 0;
					DialogueUtil.UnloadCutsceneNode((Scene)(((Node)(cultivationDisplayGlobalNode)).ClientScene()), (ICutsceneNode)(cultivationDisplayGlobalNode), ((bUnloadScene ? ((byte)1) : ((byte)0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (-1));
					((CutsceneNodeBase)(cultivationDisplayGlobalNode)).cutscene = (Cutscene)(null);
					((ICutsceneNode)(unloadNode)).hasEnter = (((byte)(0))) != 0;
					return;
				case 4:
					if (!((ICutsceneNode)(unloadNode)).hasEnter)
					{
						return;
					}
					num = ((!bUnloadScene) ? 0 : 1);
					continue;
				case 0:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0101;
					}
					IL_0101:
					num3 = num2;
					num = 2;
					continue;
				}
				cultivationDisplayGlobalNode = unloadNode as CultivationDisplayGlobalNode;
				if (cultivationDisplayGlobalNode != null)
				{
					num = 4;
					continue;
				}
				return;
			}
		}

		private void RegisterEvents(CultivationDisplayGlobalNode node)
		{
			int num = 0;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					eventDispatcherComponent = YIUIComponent.EventDispatcher;
					if (eventDispatcherComponent != null)
					{
						break;
					}
					return;
				case 1:
					((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_CultivationInteract_StopCutscene>)(new Action<Evt_CultivationInteract_StopCutscene>(node.OnCultivationInteractStopCutscene)), (((byte)(0))) != 0);
					return;
				}
				num = 1;
			}
		}

		private void UnRegisterEvents(CultivationDisplayGlobalNode node)
		{
			int num = 1;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					eventDispatcherComponent = YIUIComponent.EventDispatcher;
					if (eventDispatcherComponent != null)
					{
						break;
					}
					return;
				case 0:
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_CultivationInteract_StopCutscene>)(new Action<Evt_CultivationInteract_StopCutscene>(node.OnCultivationInteractStopCutscene)));
					return;
				}
				num = 0;
			}
		}

		private void InitAsGlobalCutscene(CultivationDisplayGlobalNode node, bool cutOnEnter)
		{
						goto __obf_state_155_default;
			__obf_state_155_default:
				if ((UnityEngine.Object)(((CutsceneNodeBase)(node)).cutscene) == (UnityEngine.Object)(null))
				{
					goto __obf_state_155_0;
				}
				goto IL_001a;
			__obf_state_155_0:
				NodeHandlerTools.InstantiateCutscene((CutsceneNodeBase)(node), (Action<CutsceneNodeBase>)(null), (string)(((CultivationDisplayGlobalNode)(node)).GetGlobalCutscenePath()), (((byte)(0))) != 0);
				goto IL_001a;
			__obf_state_155_2:
				{
					((CultivationDisplayGlobalNodeHandler)(this)).InitGlobalCutsceneInfo((Cutscene)(((CutsceneNodeBase)(node)).cutscene), ((cutOnEnter ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
			IL_001a:
				goto __obf_state_155_2;


		}

		private void InitGlobalCutsceneInfo(Cutscene cutscene, bool cutOnEnter = false)
		{
			int num = 0;
			CCameraTransTrack cCameraTransTrack = default;
			CCultivationStandby cCultivationStandby = default;
			CSingleCameraTransClip cSingleCameraTransClip = default;
			IStoryDataProvider storyDataProvider = default;
			DialogueActorGroup dialogueActorGroup = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					cCameraTransTrack.CamTemplateID = ((CCultivationStandby)(cCultivationStandby)).TemplateID;
					cSingleCameraTransClip = ((CCameraTransTrack)(cCameraTransTrack)).FindFirstCameraTransClip();
					if ((UnityEngine.Object)(cSingleCameraTransClip) != (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_0073;
				default:
					if ((UnityEngine.Object)(cutscene) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 7;
					break;
				case 5:
					cSingleCameraTransClip.CamID = ((CCultivationStandby)(cCultivationStandby)).InitialCamID;
					if (cutOnEnter)
					{
						num = 4;
						break;
					}
					goto IL_0073;
				case 7:
					((Cutscene)(cutscene)).defaultWrapMode = (Cutscene.WrapMode)(1);
					cutscene.SkipDialogueSetCharacterSlots = (byte)(1) != 0;
					cCameraTransTrack = ((CutsceneGroup)(((Cutscene)(cutscene)).directorGroup)).FindTrack((System.Type)(typeof(CCameraTransTrack))) as CCameraTransTrack;
					if ((UnityEngine.Object)(cCameraTransTrack) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 6;
					break;
				case 4:
					cSingleCameraTransClip.lensCutBlendType = (CinemachineBlendDefinition.Style)(0);
					cSingleCameraTransClip.lensCutBlendTime = 1913848805;
					goto IL_0073;
				case 1:
					storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
					if (storyDataProvider == null)
					{
						return;
					}
					num = 2;
					break;
				case 6:
					cCultivationStandby = CultivationDisplayUtility.GetStandbyCfg();
					if (cCultivationStandby != null)
					{
						num = 3;
						break;
					}
					return;
				case 2:
					{
						bool flag = CultivationUtil.GetActionStage((cfg.Cultivation.EScheduleStageType)((int)((IStoryDataProvider)(storyDataProvider)).GetScheduleStage())) == (cfg.Cultivation.EActionStage)2;
						List<CutsceneGroup>.Enumerator enumerator = cutscene.groups.GetEnumerator();
						try
						{
							while (true)
							{
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 2:
										if (!enumerator.MoveNext())
										{
											return;
										}
										num = 0;
										continue;
									case 1:
										((CutsceneGroup)(dialogueActorGroup)).isActive = ((((flag ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0;
										break;
									default:
										dialogueActorGroup = enumerator.Current as DialogueActorGroup;
										if ((object)dialogueActorGroup != null)
										{
											num = 1;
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
					IL_0073:
					num = 1;
					break;
				}
			}
		}

		public void OnCultivationInteractStopCutscene(CultivationDisplayGlobalNode node, Evt_CultivationInteract_StopCutscene evt)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (evt.CharacterPosition != -1)
					{
						break;
					}
					return;
				case 1:
					((CultivationDisplayGlobalNodeHandler)(this)).OnNodeFinish((CultivationDisplayGlobalNode)(node), (((byte)(0))) != 0);
					return;
				}
				num = 1;
			}
		}
	}
}
