namespace Slate.ActionClips
{
	[Category("Control")]
	public class JumpToSection : DirectorActionClip
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Jump>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncVoidMethodBuilder <>t__builder;

			public JumpToSection <>4__this;

			private Cutscene <cutscene>5__2;

			private object <>u__1;

			private void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				JumpToSection jumpToSection = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 7 : 2);
					ETTask awaiter = default;
					int num4 = default;
					while (true)
					{
						int num3;
						switch (num2)
						{
						default:
							<cutscene>5__2 = ((Slate.ActionClip)(jumpToSection)).root as Cutscene;
							if ((UnityEngine.Object)(<cutscene>5__2) == (UnityEngine.Object)(null))
							{
								goto end_IL_0037;
							}
							num2 = 3;
							continue;
						case 3:
							awaiter = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(awaiter)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_00e6;
						case 6:
							num2 = ((num4 == 0) ? 4 : 9);
							continue;
						case 4:
							Log.LogInfo((string)("[{0}]jump to sectionVariant={1}"), (Time.frameCount), (string)(jumpToSection.SectionVariant));
							((Cutscene)(<cutscene>5__2)).JumpToSection((string)(jumpToSection.SectionVariant));
							goto end_IL_0037;
						case 1:
							((ETTask)(awaiter)).GetResult();
							num2 = (string.IsNullOrEmpty(jumpToSection.SectionVariant) ? 5 : 0);
							continue;
						case 8:
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						case 0:
						{
							int variantTriggerCount = jumpToSection._variantTriggerCount;
							jumpToSection._variantTriggerCount = ExprUtility.Add((variantTriggerCount), (ExprUtility.Xor((-2097817526), (-2097817525))));
							num3 = ((variantTriggerCount < jumpToSection.VariantTriggerNum) ? 1 : 0);
							break;
						}
						case 9:
							Log.LogInfo((string)("[{0}]jump to section={1}"), (Time.frameCount), (string)(jumpToSection.Section));
							((Cutscene)(<cutscene>5__2)).JumpToSection((string)(jumpToSection.Section));
							goto end_IL_0037;
						case 5:
							num3 = 1;
							break;
						case 7:
							{
								awaiter = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00e6;
							}
							IL_00e6:
							num2 = 1;
							continue;
						}
						num4 = num3;
						num2 = 6;
						continue;
						end_IL_0037:
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception exception = ex;
					<>1__state = -2;
					<cutscene>5__2 = null;
					<>t__builder.SetException(exception);
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<cutscene>5__2 = null;
				<>t__builder.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				<>t__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public string debugname;

		public string Section;

		public string SectionVariant;

		public int VariantTriggerNum = 3;

		private int _variantTriggerCount;

		public override float length => 1657413863;

		protected override void OnRootEnabled()
		{
			((Slate.ActionClip)(this)).OnRootEnabled();
			_variantTriggerCount = 0;
		}

		protected override void OnEnter()
		{
						goto __obf_state_523_default;
			__obf_state_523_default:
				((Slate.ActionClip)(this)).OnEnter();
				if (Application.isPlaying)
				{
					goto __obf_state_523_0;
				}
				goto IL_003b;
			__obf_state_523_0:
				((JumpToSection)(this)).Jump();
				goto IL_003b;
			__obf_state_523_2:
				{
					UnityEngine.Debug.Log(($"[{Time.frameCount}]JumpToSection Enter,{debugname}"));
					return;
				}
			IL_003b:
				goto __obf_state_523_2;


		}

		protected override void OnReverseEnter()
		{
			((Slate.ActionClip)(this)).OnReverseEnter();
			UnityEngine.Debug.Log(($"[{Time.frameCount}]JumpToSection ReverseEnter,{debugname}"));
		}

		[AsyncStateMachine(typeof(<Jump>d__10))]
		private void Jump()
		{
			<Jump>d__10 stateMachine = default;
			stateMachine.<>t__builder = AsyncVoidMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
		}

		protected override void OnRootDisabled()
		{
			((Slate.ActionClip)(this)).OnRootDisabled();
			_variantTriggerCount = 0;
		}
	}
}
