namespace VGame.YIUI.CAnimDebug
{
	[PanelEvent]
	public sealed class CAnimDebugPanel : CAnimDebugPanelBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 1 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_006d;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_006d;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_006d:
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

		private Dictionary<int, string> cutPlayingAnimDic = new Dictionary<int, string>();

		private StringBuilder sb;

		private int StoryId;

		protected override void Initialize()
		{
		}

		protected override void Start()
		{
			sb = new StringBuilder();
			((CAnimDebugPanel)(this)).Refresh();
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_PlayCBodyAnim>)(new Action<Evt_PlayCBodyAnim>(OnPlayCBodyAnim)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_ClearCBodyAnim>)(new Action<Evt_ClearCBodyAnim>(OnClearCBodyAnim)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_StoryBegin>)(new Action<Evt_StoryBegin>(OnStoryBegin)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((UnityEngine.Events.UnityEvent)(((Button)(((CAnimDebugPanelBase)(this)).u_ComButtonButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnButtonClicked)));
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_PlayCBodyAnim>)(new Action<Evt_PlayCBodyAnim>(OnPlayCBodyAnim)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_ClearCBodyAnim>)(new Action<Evt_ClearCBodyAnim>(OnClearCBodyAnim)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_StoryBegin>)(new Action<Evt_StoryBegin>(OnStoryBegin)));
			sb = null;
			((UnityEngine.Events.UnityEvent)(((Button)(((CAnimDebugPanelBase)(this)).u_ComButtonButton)).onClick)).RemoveListener((UnityAction)(new UnityAction(OnButtonClicked)));
		}

		private void OnStoryBegin(Evt_StoryBegin obj)
		{
			StoryId = obj.StoryID;
		}

		private void OnButtonClicked()
		{
			GUIUtility.systemCopyBuffer = (string)(((TMP_Text)(((CAnimDebugPanelBase)(this)).u_ComDebugInfoTextMeshProUGUI)).text);
		}

		private void OnPlayCBodyAnim(Evt_PlayCBodyAnim obj)
		{
			cutPlayingAnimDic[obj.CharacterID] = obj.AnimName;
			((CAnimDebugPanel)(this)).Refresh();
		}

		private void OnClearCBodyAnim(Evt_ClearCBodyAnim obj)
		{
			cutPlayingAnimDic.Clear();
			((CAnimDebugPanel)(this)).Refresh();
		}

		private void Refresh()
		{
			int num = 0;
			KeyValuePair<int, string> current = default;
			CUnit value = default;
			while (true)
			{
				switch (num)
				{
				default:
					sb.Clear();
					sb.AppendLine($"当前播放的剧情：{StoryId}");
					sb.AppendLine("当前播放的动画：");
					if (cutPlayingAnimDic.Count > 0)
					{
						num = 1;
						break;
					}
					num = 1;
					goto IL_0165;
				case 1:
					{
						Dictionary<int, string>.Enumerator enumerator = cutPlayingAnimDic.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00be:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0095;
										}
										num = 2;
										continue;
									default:
										current = enumerator.Current;
										if (((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).DataMap.TryGetValue(current.Key, out value))
										{
											num = 0;
											continue;
										}
										break;
									case 0:
										sb.AppendLine("角色：" + ((CUnit)(value)).Name + "\n动画：" + current.Value);
										break;
									}
									goto IL_00be;
									continue;
									end_IL_0095:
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
						goto IL_0188;
					}
					IL_0165:
					switch (num)
					{
					case 0:
						((TMP_Text)(((CAnimDebugPanelBase)(this)).u_ComDebugInfoTextMeshProUGUI)).SetText((string)(sb.ToString()), (((byte)(1))) != 0);
						return;
					}
					sb.AppendLine("暂无动画");
					goto IL_0188;
					IL_0188:
					num = 0;
					goto IL_0165;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__13))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
