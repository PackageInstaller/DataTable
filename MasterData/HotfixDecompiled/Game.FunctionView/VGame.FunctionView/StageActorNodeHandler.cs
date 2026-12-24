namespace VGame.FunctionView
{
	public class StageActorNodeHandler : AExecTriggerNodeHandler<StageActorNode>, IStageDependencyProvider
	{
		private unsafe static bool TryGetConfig(StageContext context, StageActorNode node, out StageActorConfig config)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((StageContext)(context)).TryGetActor((string)(node.actorKey), out config);
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				config = null;
				num = ((context == null) ? 1 : 2);
			}
		}

		private unsafe static bool TryGetPreloadConfig(StageActorNode node, out StageActorConfig config)
		{
			return StageActorNodeHandler.TryGetConfig((StageContext)(StageManager.GetPreloadContext((StageNodeUtil.GetStoryID((FlowNode)(node))))), (StageActorNode)(node), out config);
		}

		public unsafe override void OnNodePreload(StageActorNode node, List<string> lstRes)
		{
			int num = 0;
			StageActorConfig stageActorConfig = default;
			List<string> list2 = default;
			List<string> list3 = default;
			object obj = default;
			while (true)
			{
				List<string> list;
				string text;
				switch (num)
				{
				case 6:
					StageNodeUtil.AddRes((List<string>)(lstRes), (string)(stageActorConfig.ControllerPath));
					if (stageActorConfig.ActorType == EStageActorType.Character)
					{
						num = 4;
						break;
					}
					goto IL_0058;
				case 8:
					if (!string.IsNullOrEmpty(stageActorConfig.PrefabPath))
					{
						list2 = lstRes;
						num = 7;
					}
					else
					{
						list2 = lstRes;
						num = 5;
					}
					break;
				case 2:
					StageNodeUtil.AddRes((List<string>)(lstRes), (string)(stageActorConfig.PrefabPath));
					return;
				case 5:
					list = list2;
					text = DialogueUtil.GetCharacterPrefabPath((stageActorConfig.CharacterID));
					goto IL_0146;
				default:
					if (StageActorNodeHandler.TryGetPreloadConfig((StageActorNode)(node), out *(StageActorConfig*)((UIntPtr)(&stageActorConfig))))
					{
						num = 6;
						break;
					}
					return;
				case 3:
					if (stageActorConfig.ActorType == (EStageActorType)2)
					{
						num = 2;
						break;
					}
					return;
				case 1:
					StageNodeUtil.AddRes((List<string>)(list3), (string)(obj));
					goto IL_0058;
				case 4:
					if (stageActorConfig.CharacterID > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 8;
						break;
					}
					goto IL_0058;
				case 7:
					{
						list = list2;
						text = stageActorConfig.PrefabPath;
						goto IL_0146;
					}
					IL_0058:
					num = 3;
					break;
					IL_0146:
					obj = text;
					list3 = list;
					num = 1;
					break;
				}
			}
		}

		public unsafe void GetStageDependencies(StageActorNode node, List<string> lstRes)
		{
			int num = 8;
			RuntimeAnimatorController runtimeAnimatorController = default;
			StageActorConfig stageActorConfig = default;
			AnimationClip animationClip = default;
			AnimationClip[] array = default;
			int num2 = default;
			AnimationClip[] array2 = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 2:
					runtimeAnimatorController = DialogueUtil.GetPreloadedAsset<RuntimeAnimatorController>((string)(stageActorConfig.ControllerPath));
					if (!(UnityEngine.Object)(runtimeAnimatorController) != (UnityEngine.Object)(null))
					{
						obj = null;
						break;
					}
					num = 0;
					continue;
				case 6:
					animationClip = array[num2];
					if ((UnityEngine.Object)(animationClip) != (UnityEngine.Object)(null))
					{
						num = 3;
						continue;
					}
					goto IL_0085;
				case 7:
					array2 = (AnimationClip[])obj2;
					if (array2 != null)
					{
						num = 4;
						continue;
					}
					return;
				case 0:
					obj = ((RuntimeAnimatorController)(runtimeAnimatorController)).animationClips;
					break;
				case 1:
					num2 += 1;
					goto IL_0040;
				case 5:
					if (num2 < array.Length)
					{
						num = 6;
						continue;
					}
					return;
				default:
					if (!StageActorNodeHandler.TryGetPreloadConfig((StageActorNode)(node), out *(StageActorConfig*)((UIntPtr)(&stageActorConfig))))
					{
						return;
					}
					num = 2;
					continue;
				case 4:
					array = array2;
					num2 = 0;
					goto IL_0040;
				case 3:
					{
						StageNodeUtil.AddRes((List<string>)(lstRes), (string)(((UnityEngine.Object)(animationClip)).name));
						goto IL_0085;
					}
					IL_0040:
					num = 5;
					continue;
					IL_0085:
					num = 1;
					continue;
				}
				obj2 = obj;
				num = 7;
			}
		}

		protected override void RegisterCustomPorts(StageActorNode node)
		{
			StageActorNode stageActorNode = node;
			StageActorNode stageActorNode2 = node;
			FlowHandler flowHandler = (Flow flow) =>
			{
				((StageActorNodeHandler)(this)).Reload((flow), (StageActorNode)(node));
			};
			TraceRt.ViewEnter((362977519));
			FlowInput reloadInput = ((FlowNode)(stageActorNode2)).AddFlowInput((string)("Reload"), (FlowHandler)(flowHandler), (string)(""));
			TraceRt.ViewExit();
			stageActorNode.reloadInput = reloadInput;
			StageActorNode stageActorNode3 = node;
			StageActorNode stageActorNode4 = node;
			TraceRt.ViewEnter((253354238));
			FlowOutput reloadedOutput = ((FlowNode)(stageActorNode4)).AddFlowOutput((string)("Reloaded"), (string)(""));
			TraceRt.ViewExit();
			stageActorNode3.reloadedOutput = reloadedOutput;
		}

		protected unsafe override void Exec(Flow flow, StageActorNode node)
		{
			int num = 2;
			object obj2 = default;
			StageActorConfig stageActorConfig = default;
			Stage stage = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 4:
					num = ((!StageActorNodeHandler.TryGetConfig((StageContext)(obj2), (StageActorNode)(node), out *(StageActorConfig*)((UIntPtr)(&stageActorConfig)))) ? 6 : 5);
					break;
				case 1:
					DialogueUtil.TryCallPreExecution((ICutsceneNode)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					stage = StageManager.GetOrCreate((StageNodeUtil.GetStoryID((FlowNode)(node))));
					if (stage == null)
					{
						obj = null;
						goto IL_010d;
					}
					num = 3;
					break;
				case 6:
					Log.LogWarning((string)("[Stage] 演员 {0} 无配置（可选演员，跳过申请）"), (string)(node.actorKey));
					goto IL_0050;
				case 5:
					((VGame.FunctionView.Stage)(stage)).AcquireActor((string)(node.actorKey), (StageActorConfig)(stageActorConfig));
					goto IL_0050;
				default:
					if (!((FlowNode)(node)).isPreparing)
					{
						num = 1;
						break;
					}
					return;
				case 3:
					obj = ((VGame.FunctionView.Stage)(stage)).Context;
					goto IL_010d;
				case 0:
					{
						FlowOutput output = node.output;
						TraceRt.ViewEnter((42539806));
						((FlowOutput)(output)).Call((flow));
						TraceRt.ViewExit();
						return;
					}
					IL_010d:
					obj2 = obj;
					num = 4;
					break;
					IL_0050:
					num = 0;
					break;
				}
			}
		}

		private unsafe void Reload(Flow flow, StageActorNode node)
		{
			Stage stage = default;
			StageActorConfig stageActorConfig = default;
			StageActor stageActor = default;
						goto __obf_state_262_default;
			__obf_state_262_default:
				stage = StageManager.Get((StageNodeUtil.GetStoryID((FlowNode)(node))));
				if (stage == null)
				{
					return;
				}
				goto __obf_state_262_2;
			__obf_state_262_5:
				if (!string.IsNullOrEmpty(stageActorConfig.SyncActorKey))
				{
					goto __obf_state_262_4;
				}
				goto IL_0076;
			__obf_state_262_7:
				if (((VGame.FunctionView.Stage)(stage)).AcquireActor((string)(node.actorKey), (StageActorConfig)(stageActorConfig)) != null)
				{
					goto __obf_state_262_5;
				}
				goto IL_0076;
			__obf_state_262_3:
				((VGame.FunctionView.Stage)(stage)).ReleaseActor((string)(node.actorKey));
				goto IL_0076;
			__obf_state_262_1:
				((VGame.FunctionView.Stage)(stage)).ReplaceActor((string)(node.actorKey), (StageActorConfig)(stageActorConfig));
				goto IL_0076;
			__obf_state_262_2:
				{
					bool flag = StageActorNodeHandler.TryGetConfig((StageContext)(((VGame.FunctionView.Stage)(stage)).Context), (StageActorNode)(node), out *(StageActorConfig*)((UIntPtr)(&stageActorConfig)));
					bool flag2 = ((VGame.FunctionView.Stage)(stage)).TryGetActor((string)(node.actorKey), out *(StageActor*)((UIntPtr)(&stageActor)));
					if (!(flag & flag2))
					{
						if (!flag)
						{
							if (flag2)
							{
								goto __obf_state_262_3;
							}
							goto IL_0076;
						}
						goto __obf_state_262_7;
					}
					goto __obf_state_262_1;
				}
			__obf_state_262_4:
				((VGame.FunctionView.Stage)(stage)).SyncActorState((string)(node.actorKey), (string)(stageActorConfig.SyncActorKey));
				goto IL_0076;
			__obf_state_262_0:
				{
					FlowOutput reloadedOutput = node.reloadedOutput;
					TraceRt.ViewEnter((0x5DADECB0 ^ 1127033447));
					((FlowOutput)(reloadedOutput)).Call((flow));
					TraceRt.ViewExit();
					return;
				}
			IL_0076:
				goto __obf_state_262_0;


		}

		public override void OnGraphStoped(StageActorNode node)
		{
			StageManager.Release((StageNodeUtil.GetStoryID((FlowNode)(node))));
		}
	}
}
