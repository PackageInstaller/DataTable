namespace Slate.ActionClips
{
	[Name("StoryFlow 角色光照模板")]
	[Description("区间内为角色设置 Cutscene 光照层；支持黑板变量覆写模板 ID；空态清除本 Clip 设置的层。")]
	[Attachable(new System.Type[] { typeof(StoryFlowCharLightTrack) })]
	[Category("StoryFlow 序列器")]
	public class StoryFlowCharLightClip : StoryFlowActorActionClipBase, ICutscenePreload, IPrepareAbleClip
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CEditorLightTemplateTable, ValueDropdownItem> <>9__2_0;

			internal ValueDropdownItem <LightTemplateConfig>b__2_0(CEditorLightTemplateTable x)
			{
				return new ValueDropdownItem(StoryFlowSequencer.StoryFlowStringUtility.Format((string)("{0}-{1}"), (((CEditorLightTemplateTable)(x)).ID), (string)(((CEditorLightTemplateTable)(x)).Detail)), ((CEditorLightTemplateTable)(x)).ID);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEnterAsync>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public StoryFlowCharLightClip <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				StoryFlowCharLightClip storyFlowCharLightClip = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 13 : 2);
					CharMaterialController charMaterialController = default;
					CEditorLightTemplateTable cEditorLightTemplateTable = default;
					ETTask eTTask = default;
					IDirectable directable = default;
					CharacterLightData characterLightData = default;
					object obj2 = default;
					while (true)
					{
						object obj;
						switch (num2)
						{
						case 6:
							charMaterialController = CharMaterialController.FindBodyController((GameObject)(((Slate.ActionClip)(storyFlowCharLightClip)).actor));
							if ((UnityEngine.Object)(charMaterialController) != (UnityEngine.Object)(null))
							{
								num2 = 4;
								continue;
							}
							goto IL_0176;
						case 1:
							cEditorLightTemplateTable = ((TbCEditorLightTemplateTable)(((Tables)(CfgManager.tables)).TbCEditorLightTemplateTable)).GetOrDefault((storyFlowCharLightClip.templateId));
							if (cEditorLightTemplateTable == null)
							{
								break;
							}
							num2 = 10;
							continue;
						case 12:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 5:
							obj = null;
							goto IL_0333;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 12;
								continue;
							}
							goto IL_0117;
						case 8:
							if (storyFlowCharLightClip.useBlackBoardTemplateID)
							{
								num2 = 0;
								continue;
							}
							goto IL_02fd;
						case 3:
							((ETTask)(eTTask)).GetResult();
							if ((UnityEngine.Object)(((Slate.ActionClip)(storyFlowCharLightClip)).actor) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 8;
							continue;
						case 0:
						{
							IDirectable directable2 = ((Slate.ActionClip)(storyFlowCharLightClip)).parent;
							if (directable2 == null)
							{
								directable = directable2;
								num2 = 5;
							}
							else
							{
								directable = directable2;
								num2 = 9;
							}
							continue;
						}
						case 4:
							((CharMaterialController)(charMaterialController)).SetCutsceneLightLayer((((UnityEngine.Object)(storyFlowCharLightClip)).GetInstanceID()), (CharacterLightData)(characterLightData));
							goto IL_0176;
						case 7:
						{
							DialogueActorGroup dialogueActorGroup = obj2 as DialogueActorGroup;
							int num3 = ((IBlackboard)(((Graph)((((Slate.ActionClip)(storyFlowCharLightClip)).root as Cutscene).sourceGraph)).blackboard)).GetVariableValue<int>((string)(StoryFlowSequencer.StoryFlowStringUtility.Format((string)("light_{0}"), (dialogueActorGroup.CharacterID))));
							StoryFlowSequencerDebug.Log((string)(StoryFlowSequencer.StoryFlowStringUtility.Format((string)("templateID override {0} -> {1}"), (storyFlowCharLightClip.templateId), (num3))), (UnityEngine.Object)(null));
							storyFlowCharLightClip.templateId = num3;
							goto IL_02fd;
						}
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0117;
						case 10:
							characterLightData = (CharacterLightData)DialogueUtil.GetPreloadedAsset<object>((string)(((CEditorLightTemplateTable)(cEditorLightTemplateTable)).FileName));
							if (!(UnityEngine.Object)(characterLightData) == (UnityEngine.Object)(null))
							{
								num2 = 6;
								continue;
							}
							break;
						case 9:
							obj = ((Slate.IDirectable)(directable)).parent;
							goto IL_0333;
						case 11:
							{
								StoryFlowSequencerDebug.Log((string)(StoryFlowSequencer.StoryFlowStringUtility.Format((string)("StoryFlowCharLightClip templateId={0} actor={1}"), (storyFlowCharLightClip.templateId), (string)(((UnityEngine.Object)(((Slate.ActionClip)(storyFlowCharLightClip)).actor)).name))), (UnityEngine.Object)(null));
								break;
							}
							IL_0333:
							obj2 = obj;
							num2 = 7;
							continue;
							IL_0176:
							num2 = 11;
							continue;
							IL_02fd:
							num2 = 1;
							continue;
							IL_0117:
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
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Prepare>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public StoryFlowCharLightClip <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				StoryFlowCharLightClip storyFlowCharLightClip = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0062;
						default:
							eTTask = ((ETTask)(((Slate.ActionClip)(storyFlowCharLightClip)).OnEnterAsync())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0062;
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
							IL_0062:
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

		public bool useBlackBoardTemplateID;

		public override bool isValid => (uint)templateId > (uint)(0);

		private IEnumerable LightTemplateConfig()
		{
			int num = 2;
			List<CEditorLightTemplateTable> list = default;
			Func<CEditorLightTemplateTable, ValueDropdownItem> func = default;
			while (true)
			{
				List<CEditorLightTemplateTable> list2;
				Func<CEditorLightTemplateTable, ValueDropdownItem> func2;
				switch (num)
				{
				case 1:
					list2 = list;
					func2 = (<>c.<>9__2_0 = (CEditorLightTemplateTable x) => new ValueDropdownItem(StoryFlowSequencer.StoryFlowStringUtility.Format((string)("{0}-{1}"), (((CEditorLightTemplateTable)(x)).ID), (string)(((CEditorLightTemplateTable)(x)).Detail)), ((CEditorLightTemplateTable)(x)).ID));
					goto IL_006f;
				default:
					list2 = ((TbCEditorLightTemplateTable)(((Tables)(CfgManager.tables)).TbCEditorLightTemplateTable)).DataList;
					func2 = <>c.<>9__2_0;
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
						return ((IEnumerable<CEditorLightTemplateTable>)(list)).Select((Func<CEditorLightTemplateTable, ValueDropdownItem>)(func));
					}
					IL_006f:
					func = func2;
					list = list2;
					num = 0;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<Prepare>d__3))]
		public unsafe ETTask Prepare()
		{
			<Prepare>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(StoryFlowCharLightClip.<Prepare>d__3*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnEnterAsync>d__4))]
		protected unsafe override ETTask OnEnterAsync()
		{
			<OnEnterAsync>d__4 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(StoryFlowCharLightClip.<OnEnterAsync>d__4*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnExit()
		{
			((StoryFlowCharLightClip)(this)).ClearOwnerLightLayer();
		}

		protected override void OnRootDisabled()
		{
			((StoryFlowCharLightClip)(this)).ClearOwnerLightLayer();
		}

		private void ClearOwnerLightLayer()
		{
			CharMaterialController charMaterialController = default;
						goto __obf_state_673_default;
			__obf_state_673_2:
				((CharMaterialController)(charMaterialController)).ClearCutsceneLightLayer((((UnityEngine.Object)(this)).GetInstanceID()));
				return;
			__obf_state_673_1:
				charMaterialController = CharMaterialController.FindBodyController((GameObject)(((Slate.ActionClip)(this)).actor));
				if ((UnityEngine.Object)(charMaterialController) != (UnityEngine.Object)(null))
				{
					goto __obf_state_673_2;
				}
				return;
			__obf_state_673_default:
				if (!(UnityEngine.Object)(((Slate.ActionClip)(this)).actor) == (UnityEngine.Object)(null))
				{
					goto __obf_state_673_1;
				}
				return;


		}

		public void GetDependencies(List<string> lstRes)
		{
			int num = 2;
			CEditorLightTemplateTable cEditorLightTemplateTable = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (lstRes.Contains(((CEditorLightTemplateTable)(cEditorLightTemplateTable)).FileName))
					{
						return;
					}
					num = 0;
					continue;
				case 0:
					lstRes.Add(((CEditorLightTemplateTable)(cEditorLightTemplateTable)).FileName);
					return;
				}
				cEditorLightTemplateTable = ((TbCEditorLightTemplateTable)(((Tables)(CfgManager.tables)).TbCEditorLightTemplateTable)).GetOrDefault((templateId));
				if (cEditorLightTemplateTable != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}
	}
}
