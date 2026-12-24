namespace VGame.FunctionView
{
	public class CultivationDisplayInitNodeHandler : AExecTriggerNodeHandler<CultivationDisplayInitNode>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Prepare>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public CultivationDisplayInitNode node;

			public CultivationDisplayInitNodeHandler <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationDisplayInitNodeHandler cultivationDisplayInitNodeHandler = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 1 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0104;
						case 0:
							((CultivationDisplayInitNodeHandler)(cultivationDisplayInitNodeHandler)).InitStationTemplateAndCharacters((CultivationDisplayInitNode)(node));
							goto IL_014c;
						case 5:
							((ETTask)(eTTask)).GetResult();
							if (!((FlowNode)(node)).prepared)
							{
								num2 = 0;
								continue;
							}
							goto IL_014c;
						case 4:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0104;
						case 2:
							{
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_0104:
							num2 = 5;
							continue;
							IL_014c:
							num2 = 2;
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
					<>1__state = -2;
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

		private readonly List<(int characterID, GameObject go)> _acquiredCharacters = new List<(int, GameObject)>();

		private bool _clearedAcquiredCharacters;

		[AsyncStateMachine(typeof(<Prepare>d__2))]
		public unsafe override ETTask<bool> Prepare(Flow flow, CultivationDisplayInitNode node)
		{
			<Prepare>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.node = node;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(CultivationDisplayInitNodeHandler.<Prepare>d__2*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void Exec(Flow flow, CultivationDisplayInitNode node)
		{
			FlowOutput output = node.output;
			TraceRt.ViewEnter((351848043));
			((FlowOutput)(output)).Call((flow));
			TraceRt.ViewExit();
		}

		public override void OnGraphStarted(CultivationDisplayInitNode node)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_clearedAcquiredCharacters)
					{
						return;
					}
					break;
				case 1:
					_acquiredCharacters.Clear();
					_clearedAcquiredCharacters = (byte)(1) != 0;
					return;
				}
				num = 1;
			}
		}

		public override void OnGraphPrepareStart(CultivationDisplayInitNode node)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_clearedAcquiredCharacters)
					{
						return;
					}
					break;
				case 1:
					_acquiredCharacters.Clear();
					_clearedAcquiredCharacters = (byte)(1) != 0;
					return;
				}
				num = 1;
			}
		}

		public override void OnGraphStoped(CultivationDisplayInitNode node)
		{
			switch (0)
			{
			}
			List<(int, GameObject)>.Enumerator enumerator = _acquiredCharacters.GetEnumerator();
			try
			{
				while (true)
				{
					IL_0076:
					int num = 0;
					while (true)
					{
						switch (num)
						{
						case 0:
							if (!enumerator.MoveNext())
							{
								goto end_IL_002e;
							}
							num = 1;
							continue;
						}
						var (num2, gameObject) = enumerator.Current;
						CultivationDisplayInitNodeHandler.RemoveInteractableTrigger((GameObject)(gameObject));
						DialogueUtil.ReturnObjectToPool((num2), (GameObject)(gameObject), (((byte)(1))) != 0);
						goto IL_0076;
						continue;
						end_IL_002e:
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
			_acquiredCharacters.Clear();
			_clearedAcquiredCharacters = (byte)(0) != 0;
		}

		private unsafe static void RemoveInteractableTrigger(GameObject go)
		{
			CultivationInteractableTrigger cultivationInteractableTrigger = default;
			BoxCollider boxCollider = default;
						goto __obf_state_156_default;
			__obf_state_156_2:
				UnityEngine.Object.Destroy((UnityEngine.Object)(cultivationInteractableTrigger));
				goto IL_0077;
			__obf_state_156_3:
				if (((GameObject)(go)).TryGetComponent(out *(CultivationInteractableTrigger*)((UIntPtr)(&cultivationInteractableTrigger))))
				{
					goto __obf_state_156_2;
				}
				goto IL_0077;
			__obf_state_156_0:
				if (((GameObject)(go)).TryGetComponent(out *(BoxCollider*)((UIntPtr)(&boxCollider))))
				{
					goto __obf_state_156_4;
				}
				return;
			__obf_state_156_default:
				if ((UnityEngine.Object)(go) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_156_3;
			__obf_state_156_4:
				{
					UnityEngine.Object.Destroy((UnityEngine.Object)(boxCollider));
					return;
				}
			IL_0077:
				goto __obf_state_156_0;


		}

		private void InitStationTemplateAndCharacters(CultivationDisplayInitNode node)
		{
			int num = 5;
			CCultivationStandby cCultivationStandby = default;
			IStoryDataProvider storyDataProvider = default;
			CSignBoardCharacter cSignBoardCharacter = default;
			cfg.Cultivation.EActionStage eActionStage = default;
			IPCharacterEnum current = default;
			int num2 = default;
			int num3 = default;
			bool isSignBoard = default;
			cfg.Cultivation.EFormInTeam eFormInTeam = default;
			int num4 = default;
			SignBoardCharacterInfo current2 = default;
			GameObject gameObject = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					Log.LogError((string)("[CultivationDisplayInitNode] StandbyCfg not found"));
					return;
				case 4:
					cCultivationStandby = CultivationDisplayUtility.GetStandbyCfg();
					num = ((cCultivationStandby != null) ? 0 : 3);
					break;
				case 0:
					storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
					if (storyDataProvider == null)
					{
						return;
					}
					num = 2;
					break;
				case 1:
					Log.LogError((string)("[CultivationDisplayInitNode] StationTemplateManager not found"));
					return;
				default:
					num = ((UnityEngine.Object)(StationTemplateManager.instance) ? 4 : 1);
					break;
				case 2:
				{
					StoryComponent storyComponent = ((Entity)(((Node)(node)).ClientScene())).GetComponent<StoryComponent>();
					List<ActorSlotSignUpInfo> list = new List<ActorSlotSignUpInfo>();
					List<IPCharacterEnum>.Enumerator enumerator = ((IStoryDataProvider)(storyDataProvider)).GetCharacters().GetEnumerator();
					try
					{
						while (true)
						{
							IL_03f6:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
								{
									if (!enumerator.MoveNext())
									{
										goto end_IL_02f7;
									}
									num = 0;
									while (true)
									{
										switch (num)
										{
										case 4:
											break;
										case 1:
											goto IL_0146;
										default:
											goto IL_01a6;
										case 3:
											goto IL_01db;
										case 2:
											goto end_IL_00f7;
										}
										if (((CSignBoardCharacter)(cSignBoardCharacter)).SignBoardCharacterList.Count == 0)
										{
											goto end_IL_02f9;
										}
										num = 2;
										continue;
										IL_01db:
										eActionStage = CultivationDisplayUtility.GetActionStage((cfg.Cultivation.EScheduleStageType)((int)((IStoryDataProvider)(storyDataProvider)).GetScheduleStage()));
										cSignBoardCharacter = ((TBSignBoardCharacterInfo)(((Tables)(CfgManager.tables)).TBSignBoardCharacterInfo)).GetOrDefault((IPCharacterEnum)((int)current));
										if (cSignBoardCharacter == null)
										{
											goto end_IL_02f9;
										}
										num = 4;
										continue;
										IL_0146:
										num2 = ((StoryComponent)(storyComponent)).GetCharacterID((num3));
										isSignBoard = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
										eFormInTeam = ((IStoryDataProvider)(storyDataProvider)).GetCharacterTeamStateByIP((IPCharacterEnum)((int)current));
										if (eFormInTeam == (cfg.Cultivation.EFormInTeam)(1))
										{
											num = 3;
											continue;
										}
										goto IL_0376;
										IL_01a6:
										current = enumerator.Current;
										num4 = ((IStoryDataProvider)(storyDataProvider)).GetCharacterPositionByIP((IPCharacterEnum)((int)current));
										num3 = ((StoryComponent)(storyComponent)).GetCharacterSlotIndexByPosition((num4));
										if (num3 == -1)
										{
											goto end_IL_02f9;
										}
										num = 1;
										continue;
										end_IL_00f7:
										break;
									}
									List<SignBoardCharacterInfo>.Enumerator enumerator2 = ((CSignBoardCharacter)(cSignBoardCharacter)).SignBoardCharacterList.GetEnumerator();
									try
									{
										while (true)
										{
											IL_025d:
											num = 1;
											while (true)
											{
												switch (num)
												{
												case 0:
													num2 = ((SignBoardCharacterInfo)(current2)).SignBoardChracterId;
													isSignBoard = (byte)(1) != 0;
													goto end_IL_0248;
												case 1:
													if (enumerator2.MoveNext())
													{
														num = 2;
														continue;
													}
													goto end_IL_0248;
												}
												current2 = enumerator2.Current;
												if (((SignBoardCharacterInfo)(current2)).ActionStage == eActionStage)
												{
													num = 0;
													continue;
												}
												goto IL_025d;
												continue;
												end_IL_0248:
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
									goto IL_0399;
								}
								case 1:
									gameObject = DialogueUtil.GetObjectFromPool((num2), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (ExprUtility.Xor((-2097817526), (-2097817525))), (((byte)(0))) != 0);
									if (!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
									{
										num = 3;
										continue;
									}
									break;
								default:
									if (eFormInTeam == (cfg.Cultivation.EFormInTeam)2)
									{
										break;
									}
									goto IL_0399;
								case 3:
									{
										_acquiredCharacters.Add((num2, gameObject));
										((StoryComponent)(storyComponent)).SetCharacterGameObject((num3), (GameObject)(gameObject));
										list.Add(new ActorSlotSignUpInfo
										{
											go = gameObject,
											CharacterID = num2,
											slotIndex = num4,
											isSignBoard = isSignBoard
										});
										break;
									}
									IL_0399:
									num = 1;
									continue;
									IL_0376:
									num = 2;
									continue;
									end_IL_02f9:
									break;
								}
								goto IL_03f6;
								continue;
								end_IL_02f7:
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
					while (true)
					{
						switch (num)
						{
						default:
							DialogueUtil.TryCallPreExecution((ICutsceneNode)(null), (((byte)(0))) != 0);
							((StorySceneManager)(StationTemplateManager.instance)).SetStationTemplateID((((CCultivationStandby)(cCultivationStandby)).TemplateID), (((byte)(1))) != 0, (SwitchStationTemplateMode)(ExprUtility.Multiply((-1691519837), (0))));
							((StorySceneManager)(StationTemplateManager.instance)).SetCameraRef((Camera)(Camera.main));
							((StorySceneManager)(StationTemplateManager.instance)).SetStationTemplateOriginalTransform((Vector3.zero), (Quaternion.identity));
							((StorySceneManager)(StationTemplateManager.instance)).SetCharacterSlots((List<ActorSlotSignUpInfo>)(list), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0);
							if (((FlowNode)(node)).isPreparing)
							{
								break;
							}
							return;
						case 1:
						{
							int num5 = 1;
							TraceRt.ViewEnter((340159541));
							((FlowNode)(node)).prepared = (((byte)num5)) != 0;
							TraceRt.ViewExit();
							return;
						}
						}
						num = 1;
					}
				}
				}
			}
		}
	}
}
