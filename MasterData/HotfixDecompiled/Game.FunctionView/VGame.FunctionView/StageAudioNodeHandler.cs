namespace VGame.FunctionView
{
	public class StageAudioNodeHandler : AExecTriggerNodeHandler<StageAudioNode>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass3_0
		{
			public Stage stage;

			public StageAudioPlayer player;

			public StageAudioNode node;

			public List<string> states;

			internal void <Exec>b__1(string key)
			{
				int num = 3;
				string text = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						text = StageAudioNodeHandler.FindCurrentCam((VGame.FunctionView.Stage)(stage), (string)(node.actorKey), (List<string>)(states));
						num = ((text == null) ? 1 : 2);
						continue;
					case 2:
						((StageAudioPlayer)(player)).Enter((IPCharacterEnum)((int)CurrentIP()), (string)(text));
						return;
					case 1:
						((StageAudioPlayer)(player)).Reenter((IPCharacterEnum)((int)CurrentIP()));
						return;
					}
					if (key != node.actorKey)
					{
						return;
					}
					num = 0;
				}
			}

			internal void <Exec>b__2()
			{
				StageAudioNodeHandler.StopAudio((StageAudioPlayer)(player));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass3_1
		{
			public string cam;

			public <>c__DisplayClass3_0 CS$<>8__locals1;

			internal void <Exec>b__3()
			{
				((StageAudioPlayer)(CS$<>8__locals1.player)).Enter((IPCharacterEnum)((int)CurrentIP()), (string)(cam));
			}
		}

		protected override bool RegisterDefaultOutput => (byte)(0) != 0;

		protected override void RegisterCustomPorts(StageAudioNode node)
		{
		}

		protected override void Exec(Flow flow, StageAudioNode node)
		{
			int num = 8;
			int num2 = default;
			<>c__DisplayClass3_0 obj = default;
			<>c__DisplayClass3_1 obj2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 = StageNodeUtil.GetStoryID((FlowNode)(obj.node));
					obj.stage = StageManager.GetOrCreate((num2));
					num = ((obj.stage == null) ? 11 : 0);
					break;
				default:
					obj = new <>c__DisplayClass3_0();
					obj.node = node;
					if (((FlowNode)(obj.node)).isPreparing)
					{
						return;
					}
					num = 1;
					break;
				case 9:
					obj.states = obj.node.states;
					if (obj.states != null)
					{
						num = 7;
						break;
					}
					goto IL_00b5;
				case 7:
					if (obj.states.Count == 0)
					{
						goto IL_00b5;
					}
					num = 4;
					break;
				case 11:
					Log.LogError((string)("[StageAudio] 舞台创建失败"));
					return;
				case 6:
					((VGame.FunctionView.Stage)(obj2.CS$<>8__locals1.stage)).AddStateListener((new object()), (string)(obj2.CS$<>8__locals1.node.actorKey), (List<string>)(new List<string> { obj2.cam }), ((obj2.CS$<>8__locals1.node.fireOnStart ? ((byte)1) : ((byte)0))) != 0, (System.Action)(new System.Action(obj2.<Exec>b__3)), (System.Action)(null));
					goto IL_00cd;
				case 5:
					Log.LogError((string)("[StageAudio] 状态名列表为空，本节点不会生效"));
					return;
				case 0:
					if (obj.node.AudioPlayer != null)
					{
						return;
					}
					num = 9;
					break;
				case 12:
					num = ((num3 < obj.states.Count) ? 3 : 2);
					break;
				case 10:
					num3 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0182;
				case 3:
					obj2 = new <>c__DisplayClass3_1();
					obj2.CS$<>8__locals1 = obj;
					obj2.cam = obj2.CS$<>8__locals1.states[num3];
					if (!string.IsNullOrEmpty(obj2.cam))
					{
						num = 6;
						break;
					}
					goto IL_00cd;
				case 4:
					obj.player = (obj.node.AudioPlayer = new StageAudioPlayer());
					obj.node.BoundStoryID = num2;
					num3 = 0;
					goto IL_0182;
				case 2:
					{
						((VGame.FunctionView.Stage)(obj.stage)).AddStateListener((new object()), (string)(obj.node.actorKey), (List<string>)(obj.states), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (System.Action)(null), (System.Action)(new System.Action(obj.player.Leave)));
						obj.node.ReloadedHandler = obj.<Exec>b__1;
						obj.node.DisposeHandler = obj.<Exec>b__2;
						((VGame.FunctionView.Stage)(obj.stage)).OnActorReloaded += (Action<string>)(obj.node.ReloadedHandler);
						((VGame.FunctionView.Stage)(obj.stage)).OnDisposed += (System.Action)(obj.node.DisposeHandler);
						return;
					}
					IL_0182:
					num = 12;
					break;
					IL_00b5:
					num = 5;
					break;
					IL_00cd:
					num = 10;
					break;
				}
			}
		}

		public override void OnGraphStoped(StageAudioNode node)
		{
			StageAudioNodeHandler.Unbind((StageAudioNode)(node));
			StageAudioNodeHandler.StopAudio((StageAudioPlayer)(node.AudioPlayer));
			node.AudioPlayer = null;
			StageManager.Release((StageNodeUtil.GetStoryID((FlowNode)(node))));
		}

		private static void StopAudio(StageAudioPlayer player)
		{
			if (player == null)
			{
				return;
			}
			int num = 1;
			StageAudioPlayer stageAudioPlayer2 = default;
			StageAudioPlayer stageAudioPlayer = default;
			object obj = default;
			while (true)
			{
				StageAudioPlayer stageAudioPlayer3;
				object obj2;
				switch (num)
				{
				case 2:
					stageAudioPlayer3 = stageAudioPlayer2;
					obj2 = null;
					break;
				case 3:
					stageAudioPlayer3 = stageAudioPlayer2;
					obj2 = "music_common_system";
					break;
				default:
					if (((SystemBGMDomainManager)(StandardSingleton<SystemBGMDomainManager>.Instance)).CurSystemTypeDomain != (ESystemType)(4))
					{
						stageAudioPlayer2 = player;
						num = 2;
					}
					else
					{
						stageAudioPlayer2 = player;
						num = 3;
					}
					continue;
				case 0:
					((StageAudioPlayer)(stageAudioPlayer)).StopAll((string)(obj));
					return;
				}
				obj = obj2;
				stageAudioPlayer = stageAudioPlayer3;
				num = 0;
			}
		}

		private static string FindCurrentCam(Stage stage, string actorKey, List<string> states)
		{
			string text = default;
			int num2 = default;
						goto __obf_state_263_default;
			__obf_state_263_1:
				{
					string[] array = new string[ExprUtility.Xor((-2097817526), (-2097817525))];
					array[ExprUtility.Multiply((-1691519837), (0))] = text;
					if (((VGame.FunctionView.Stage)(stage)).IsActorInStates((string)(actorKey), (IReadOnlyList<string>)(array)))
					{
						return text;
					}
					goto IL_002a;
				}
			__obf_state_263_default:
				num2 = 0;
				goto IL_00a8;
			__obf_state_263_4:
				if (num2 < states.Count)
				{
					goto __obf_state_263_3;
				}
				return null;
			__obf_state_263_0:
				num2 += 1;
				goto IL_00a8;
			__obf_state_263_3:
				{
					text = states[num2];
					if (!string.IsNullOrEmpty(text))
					{
						goto __obf_state_263_1;
					}
					goto IL_002a;
				}
			IL_00a8:
				goto __obf_state_263_4;
			IL_002a:
				goto __obf_state_263_0;


		}

		private static void Unbind(StageAudioNode node)
		{
			Stage stage = default;
						goto __obf_state_264_default;
			__obf_state_264_5:
				((VGame.FunctionView.Stage)(stage)).OnDisposed -= (System.Action)(node.DisposeHandler);
				goto IL_004f;
			__obf_state_264_default:
				if (node.BoundStoryID == 0)
				{
					return;
				}
				goto __obf_state_264_3;
			__obf_state_264_4:
				((VGame.FunctionView.Stage)(stage)).OnActorReloaded -= (Action<string>)(node.ReloadedHandler);
				goto IL_0080;
			__obf_state_264_3:
				stage = StageManager.Get((node.BoundStoryID));
				if (stage != null)
				{
					goto __obf_state_264_2;
				}
				goto IL_004f;
			__obf_state_264_0:
				if (node.DisposeHandler != null)
				{
					goto __obf_state_264_5;
				}
				goto IL_004f;
			__obf_state_264_2:
				if (node.ReloadedHandler != null)
				{
					goto __obf_state_264_4;
				}
				goto IL_0080;
			__obf_state_264_6:
				{
					node.BoundStoryID = 0;
					node.ReloadedHandler = null;
					node.DisposeHandler = null;
					return;
				}
			IL_004f:
				goto __obf_state_264_6;
			IL_0080:
				goto __obf_state_264_0;


		}
	}
}
