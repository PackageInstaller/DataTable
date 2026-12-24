namespace Slate.ActionClips
{
	[Name("StoryFlow 后处理模板")]
	[Description("区间内注册场景后处理模板；空态反注册（实例保留，跨段同模板自动 Reuse）。")]
	[Attachable(new System.Type[] { typeof(StoryFlowPostProcessTrack) })]
	[Category("StoryFlow 序列器")]
	public class StoryFlowPostProcessClip : StoryFlowDirectorActionClipBase, ICutscenePreload, IPrepareAbleClip
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CEditorPostprocessTemplateTable, ValueDropdownItem> <>9__6_0;

			internal ValueDropdownItem <PostprocessConfig>b__6_0(CEditorPostprocessTemplateTable x)
			{
				return new ValueDropdownItem(StoryFlowSequencer.StoryFlowStringUtility.Format((string)("{0}-{1}"), (((CEditorPostprocessTemplateTable)(x)).ID), (string)(((CEditorPostprocessTemplateTable)(x)).Detail)), ((CEditorPostprocessTemplateTable)(x)).ID);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Prepare>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public StoryFlowPostProcessClip <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				StoryFlowPostProcessClip storyFlowPostProcessClip = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00c9;
						default:
							StoryFlowSceneManager.EnsureInstance();
							((Slate.ActionClip)(storyFlowPostProcessClip)).OnEnter();
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00c9;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00c9:
							num2 = 1;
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
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public int templateId;

		public bool onlyOne;

		public bool normalizeInstance = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		private bool _entered;

		public override bool isValid => (uint)templateId > (uint)(0);

		private IEnumerable PostprocessConfig()
		{
			int num = 2;
			List<CEditorPostprocessTemplateTable> list = default;
			Func<CEditorPostprocessTemplateTable, ValueDropdownItem> func = default;
			while (true)
			{
				List<CEditorPostprocessTemplateTable> list2;
				Func<CEditorPostprocessTemplateTable, ValueDropdownItem> func2;
				switch (num)
				{
				case 1:
					list2 = list;
					func2 = (<>c.<>9__6_0 = (CEditorPostprocessTemplateTable x) => new ValueDropdownItem(StoryFlowSequencer.StoryFlowStringUtility.Format((string)("{0}-{1}"), (((CEditorPostprocessTemplateTable)(x)).ID), (string)(((CEditorPostprocessTemplateTable)(x)).Detail)), ((CEditorPostprocessTemplateTable)(x)).ID));
					goto IL_006f;
				default:
					list2 = ((TbCEditorPostprocessTemplateTable)(((Tables)(CfgManager.tables)).TbCEditorPostprocessTemplateTable)).DataList;
					func2 = <>c.<>9__6_0;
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
						return ((IEnumerable<CEditorPostprocessTemplateTable>)(list)).Select((Func<CEditorPostprocessTemplateTable, ValueDropdownItem>)(func));
					}
					IL_006f:
					func = func2;
					list = list2;
					num = 0;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<Prepare>d__7))]
		public unsafe ETTask Prepare()
		{
			<Prepare>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(StoryFlowPostProcessClip.<Prepare>d__7*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEnter()
		{
			int num = 5;
			GameObject gameObject2 = default;
			CEditorPostprocessTemplateTable cEditorPostprocessTemplateTable = default;
			StoryFlowSceneManager storyFlowSceneManager = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					gameObject2 = DialogueUtil.GetPreloadedAsset<GameObject>((string)(((CEditorPostprocessTemplateTable)(cEditorPostprocessTemplateTable)).FileName));
					if ((UnityEngine.Object)(gameObject2) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 2;
					break;
				default:
					if (!_entered)
					{
						num = 4;
						break;
					}
					return;
				case 4:
					storyFlowSceneManager = StoryFlowSceneManager.EnsureInstance();
					num = ((!((StoryFlowSceneManager)(storyFlowSceneManager)).IsPostprocessTemplateRegistered((templateId))) ? 0 : 3);
					break;
				case 0:
					cEditorPostprocessTemplateTable = ((TbCEditorPostprocessTemplateTable)(((Tables)(CfgManager.tables)).TbCEditorPostprocessTemplateTable)).GetOrDefault((templateId));
					if (cEditorPostprocessTemplateTable == null)
					{
						return;
					}
					num = 1;
					break;
				case 3:
					StoryFlowSequencerDebug.Log((string)(StoryFlowSequencer.StoryFlowStringUtility.Format((string)("StoryFlowPostProcessClip reuse post process template, id: {0}"), (templateId))), (UnityEngine.Object)(null));
					((StoryFlowSceneManager)(storyFlowSceneManager)).ReusePostprocessTemplate((templateId), (this), ((normalizeInstance ? ((byte)1) : ((byte)0))) != 0);
					return;
				case 2:
				{
					GameObject gameObject = UnityEngine.Object.Instantiate((GameObject)(gameObject2));
					StoryFlowSequencerDebug.Log((string)(StoryFlowSequencer.StoryFlowStringUtility.Format((string)("StoryFlowPostProcessClip register postprocess template, id: {0}, instance: {1}"), (templateId), (string)(((UnityEngine.Object)(gameObject)).name))), (UnityEngine.Object)(null));
					((StoryFlowSceneManager)(storyFlowSceneManager)).RegisterPostprocessTemplate((templateId), (this), (GameObject)(gameObject), ((normalizeInstance ? ((byte)1) : ((byte)0))) != 0, ((onlyOne ? ((byte)1) : ((byte)0))) != 0);
					_entered = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					return;
				}
				}
			}
		}

		protected override void OnExit()
		{
			StoryFlowSceneManager storyFlowSceneManager = default;
						goto __obf_state_689_default;
			__obf_state_689_default:
				storyFlowSceneManager = StoryFlowSingletonManagerBase<StoryFlowSceneManager>.current;
				if ((UnityEngine.Object)(storyFlowSceneManager) != (UnityEngine.Object)(null))
				{
					goto __obf_state_689_2;
				}
				goto IL_002a;
			__obf_state_689_2:
				((StoryFlowSceneManager)(storyFlowSceneManager)).UnregisterPostprocessTemplate((templateId), (this), (((byte)(0))) != 0);
				goto IL_002a;
			__obf_state_689_0:
				{
					_entered = (byte)(0) != 0;
					return;
				}
			IL_002a:
				goto __obf_state_689_0;


		}

		protected override void OnRootDisabled()
		{
			StoryFlowSceneManager storyFlowSceneManager = default;
						goto __obf_state_690_default;
			__obf_state_690_default:
				storyFlowSceneManager = StoryFlowSingletonManagerBase<StoryFlowSceneManager>.current;
				if ((UnityEngine.Object)(storyFlowSceneManager) != (UnityEngine.Object)(null))
				{
					goto __obf_state_690_0;
				}
				goto IL_003d;
			__obf_state_690_0:
				((StoryFlowSceneManager)(storyFlowSceneManager)).UnregisterPostprocessTemplate((templateId), (this), (((byte)(0))) != 0);
				goto IL_003d;
			__obf_state_690_2:
				{
					_entered = (byte)(0) != 0;
					return;
				}
			IL_003d:
				goto __obf_state_690_2;


		}

		protected override void OnReverse()
		{
			_entered = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		public void GetDependencies(List<string> lstRes)
		{
			int num = 2;
			CEditorPostprocessTemplateTable cEditorPostprocessTemplateTable = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (lstRes.Contains(((CEditorPostprocessTemplateTable)(cEditorPostprocessTemplateTable)).FileName))
					{
						return;
					}
					num = 3;
					continue;
				case 0:
					if (!string.IsNullOrEmpty(((CEditorPostprocessTemplateTable)(cEditorPostprocessTemplateTable)).FileName))
					{
						num = 1;
						continue;
					}
					return;
				case 3:
					lstRes.Add(((CEditorPostprocessTemplateTable)(cEditorPostprocessTemplateTable)).FileName);
					return;
				}
				cEditorPostprocessTemplateTable = ((TbCEditorPostprocessTemplateTable)(((Tables)(CfgManager.tables)).TbCEditorPostprocessTemplateTable)).GetOrDefault((templateId));
				if (cEditorPostprocessTemplateTable == null)
				{
					return;
				}
				num = 0;
			}
		}
	}
}
