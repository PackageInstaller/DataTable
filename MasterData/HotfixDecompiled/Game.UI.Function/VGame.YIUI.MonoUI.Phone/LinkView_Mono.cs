namespace VGame.YIUI.MonoUI.Phone
{
	public class LinkView_Mono : VGameMonoUIBase
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass14_0
		{
			public ETTask loadTask;

			internal void <ShowLinkAsync>b__0()
			{
				((ETTask)(loadTask)).SetResult();
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayCloseAndHide>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public LinkView_Mono <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LinkView_Mono linkView_Mono = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							((ETTask)(eTTask)).GetResult();
							goto IL_0095;
						default:
							if ((UnityEngine.Object)(linkView_Mono.u_ComLinkViewUIAnimationAdapter) != (UnityEngine.Object)(null))
							{
								num2 = 4;
								continue;
							}
							goto IL_0095;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							eTTask = ((ETTask)(((UIAnimationAdapter)(linkView_Mono.u_ComLinkViewUIAnimationAdapter)).Play((string)("LinkView_LinkHide"), (((byte)(0))) != 0, (0), (((byte)(0))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0058;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0058;
						case 2:
							{
								((VGameMonoUIBase)(linkView_Mono)).SetActive((((byte)(0))) != 0);
								break;
							}
							IL_0058:
							num2 = 5;
							continue;
							IL_0095:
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
		private struct <ShowLinkAsync>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public LinkView_Mono <>4__this;

			public string picturePath;

			public int gen;

			private <>c__DisplayClass14_0 <>8__1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LinkView_Mono linkView_Mono = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 9 : 13);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 11:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 12:
							eTTask = ((ETTask)(<>8__1.loadTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_0319;
						default:
							num2 = ((num != (1)) ? 7 : 5);
							continue;
						case 2:
							if ((UnityEngine.Object)(linkView_Mono.u_ComLinkViewUIAnimationAdapter) != (UnityEngine.Object)(null))
							{
								num2 = 10;
								continue;
							}
							goto IL_0331;
						case 1:
							if (!string.IsNullOrWhiteSpace(picturePath))
							{
								num2 = 0;
								continue;
							}
							goto IL_01f5;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0319;
						case 6:
							((ETTask)(eTTask)).GetResult();
							goto IL_0331;
						case 7:
							<>8__1 = new <>c__DisplayClass14_0();
							<>8__1.loadTask = null;
							if ((UnityEngine.Object)(linkView_Mono.u_ComLinkContentRawImage) != (UnityEngine.Object)(null))
							{
								num2 = 1;
								continue;
							}
							goto IL_01f5;
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00c2;
						case 3:
							if (gen == linkView_Mono._linkShowGen)
							{
								num2 = 16;
								continue;
							}
							break;
						case 0:
							<>8__1.loadTask = ETTask.Create((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							VGame.YIUI.TextureLoader.SetTextureByName((RawImage)(linkView_Mono.u_ComLinkContentRawImage), (string)(picturePath), (string)("LinkView_Mono"), (((byte)(0))) != 0, (System.Action)((System.Action)(() =>
							{
								((ETTask)(<>8__1.loadTask)).SetResult();
							})));
							goto IL_01f5;
						case 15:
							((ETTask)(eTTask)).GetResult();
							goto IL_01e9;
						case 14:
							if (<>8__1.loadTask != null)
							{
								num2 = 12;
								continue;
							}
							goto IL_01e9;
						case 8:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 10:
							((VGameAudioManager)(VGameAudioManager.Instance)).Play((SoundType)(ExprUtility.Multiply((-1691519837), (0))), (string)("Play_ui_system_photograph_skip"), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (null), (-1), (-1), (GameObject)(null), (string)(null), (((byte)(1))) != 0);
							eTTask = ((ETTask)(((UIAnimationAdapter)(linkView_Mono.u_ComLinkViewUIAnimationAdapter)).Play((string)("LinkView_LinkLoading"), (((byte)(1))) != 0, (0), (((byte)(1))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 11;
								continue;
							}
							goto IL_00c2;
						case 16:
							if (((VGameMonoUIBase)(linkView_Mono)).ActiveSelf)
							{
								num2 = 14;
								continue;
							}
							break;
						case 4:
							{
								((LinkView_Mono)(linkView_Mono)).OnLinkPictureLoaded((gen));
								break;
							}
							IL_0331:
							num2 = 3;
							continue;
							IL_01e9:
							num2 = 4;
							continue;
							IL_00c2:
							num2 = 6;
							continue;
							IL_0319:
							num2 = 15;
							continue;
							IL_01f5:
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<>8__1 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>8__1 = null;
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

		public const string ResPath = "VGameUI/Phone_New/Prefabs/LinkView_Mono.prefab";

		public const string PkgName = "Phone";

		public const string ResName = "LinkView";

		public UIAnimationAdapter u_ComLinkViewUIAnimationAdapter;

		public RawImage u_ComLinkContentRawImage;

		public ProceduralImage u_ComLinkProgressImage;

		private const string AnimLinkLoading = "LinkView_LinkLoading";

		private const string AnimLinkComplete = "LinkView_LinkComplete";

		private const string AnimLinkHide = "LinkView_LinkHide";

		private const string SfxPhotographSkip = "Play_ui_system_photograph_skip";

		private int _linkShowGen;

		public override void GetDependentRes(List<string> lstRes)
		{
		}

		public void SetPicture(string picturePath)
		{
						goto __obf_state_1174_default;
			__obf_state_1174_default:
				if (!(UnityEngine.Object)(u_ComLinkContentRawImage) == (UnityEngine.Object)(null))
				{
					goto __obf_state_1174_2;
				}
				return;
			__obf_state_1174_2:
				if (string.IsNullOrWhiteSpace(picturePath))
				{
					return;
				}
				goto __obf_state_1174_1;
			__obf_state_1174_1:
				VGame.YIUI.TextureLoader.SetTextureByName((RawImage)(u_ComLinkContentRawImage), (string)(picturePath), (string)("LinkView_Mono"), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (System.Action)(null));
				return;


		}

		public void ShowLink(string picturePath)
		{
			((ETTask)(((LinkView_Mono)(this)).ShowLinkAsync((string)(picturePath), (_linkShowGen = ExprUtility.Add((_linkShowGen), (1)))))).Coroutine();
		}

		[AsyncStateMachine(typeof(<ShowLinkAsync>d__14))]
		private unsafe ETTask ShowLinkAsync(string picturePath, int gen)
		{
			<ShowLinkAsync>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.picturePath = picturePath;
			obj.gen = gen;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnLinkPictureLoaded(int gen)
		{
						goto __obf_state_1175_default;
			__obf_state_1175_1:
				if ((UnityEngine.Object)(u_ComLinkViewUIAnimationAdapter) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1175_3;
				}
				return;
			__obf_state_1175_3:
				((ETTask)(((UIAnimationAdapter)(u_ComLinkViewUIAnimationAdapter)).Play((string)("LinkView_LinkComplete"), (((byte)(0))) != 0, (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).Coroutine();
				return;
			__obf_state_1175_0:
				if (!((VGameMonoUIBase)(this)).ActiveSelf)
				{
					return;
				}
				goto __obf_state_1175_1;
			__obf_state_1175_default:
				if (gen != _linkShowGen)
				{
					return;
				}
				goto __obf_state_1175_0;


		}

		[AsyncStateMachine(typeof(<PlayCloseAndHide>d__16))]
		public unsafe ETTask PlayCloseAndHide()
		{
			<PlayCloseAndHide>d__16 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
