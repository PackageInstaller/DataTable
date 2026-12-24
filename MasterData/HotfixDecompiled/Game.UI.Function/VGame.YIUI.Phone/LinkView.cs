namespace VGame.YIUI.Phone
{
	public sealed class LinkView : LinkViewBase
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass6_0
		{
			public ETTask loadTask;

			internal void <ShowLinkAsync>b__0()
			{
				((ETTask)(loadTask)).SetResult();
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayCloseAndHide>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public LinkView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LinkView linkView = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 4 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = ((ETTask)(((UIAnimationAdapter)(((LinkViewBase)(linkView)).u_ComLinkViewUIAnimationAdapter)).Play((string)("LinkView_LinkHide"), (((byte)(0))) != 0, (0), (((byte)(0))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0194;
						default:
							if ((UnityEngine.Object)(((LinkViewBase)(linkView)).u_ComLinkViewUIAnimationAdapter) != (UnityEngine.Object)(null))
							{
								num2 = 0;
								continue;
							}
							goto IL_00f0;
						case 3:
							((ETTask)(eTTask)).GetResult();
							goto IL_00f0;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0194;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							{
								((UIBase)(linkView)).SetActive((((byte)(0))) != 0);
								break;
							}
							IL_0194:
							num2 = 3;
							continue;
							IL_00f0:
							num2 = 5;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ShowLinkAsync>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public LinkView <>4__this;

			public string picturePath;

			public int gen;

			private <>c__DisplayClass6_0 <>8__1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LinkView linkView = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 13);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 15:
							eTTask = ((ETTask)(<>8__1.loadTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_028f;
						case 13:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0133;
						case 0:
							if (!((UIBase)(linkView)).ActiveSelf)
							{
								break;
							}
							num2 = 16;
							continue;
						case 7:
							((ETTask)(eTTask)).GetResult();
							goto IL_029b;
						case 4:
							if (gen == linkView._linkShowGen)
							{
								num2 = 0;
								continue;
							}
							break;
						case 8:
							if ((UnityEngine.Object)(((LinkViewBase)(linkView)).u_ComLinkViewUIAnimationAdapter) != (UnityEngine.Object)(null))
							{
								num2 = 11;
								continue;
							}
							goto IL_0164;
						case 9:
							((ETTask)(eTTask)).GetResult();
							goto IL_0164;
						case 11:
							eTTask = ((ETTask)(((UIAnimationAdapter)(((LinkViewBase)(linkView)).u_ComLinkViewUIAnimationAdapter)).Play((string)("LinkView_LinkLoading"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 10;
								continue;
							}
							goto IL_0133;
						default:
							num2 = ((num == (1)) ? 12 : 1);
							continue;
						case 10:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 14:
							if (!string.IsNullOrWhiteSpace(picturePath))
							{
								num2 = 5;
								continue;
							}
							goto IL_0199;
						case 3:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							<>8__1 = new <>c__DisplayClass6_0();
							<>8__1.loadTask = null;
							if ((UnityEngine.Object)(((LinkViewBase)(linkView)).u_ComLinkContentRawImage) != (UnityEngine.Object)(null))
							{
								num2 = 14;
								continue;
							}
							goto IL_0199;
						case 16:
							if (<>8__1.loadTask != null)
							{
								num2 = 15;
								continue;
							}
							goto IL_029b;
						case 5:
							<>8__1.loadTask = ETTask.Create((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							VGame.YIUI.TextureLoader.SetTextureByName((RawImage)(((LinkViewBase)(linkView)).u_ComLinkContentRawImage), (string)(picturePath), (string)("LinkView"), (((byte)(0))) != 0, (System.Action)((System.Action)(() =>
							{
								((ETTask)(<>8__1.loadTask)).SetResult();
							})));
							goto IL_0199;
						case 12:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_028f;
						case 6:
							{
								((LinkView)(linkView)).OnLinkPictureLoaded((gen));
								break;
							}
							IL_029b:
							num2 = 6;
							continue;
							IL_0199:
							num2 = 8;
							continue;
							IL_028f:
							num2 = 7;
							continue;
							IL_0133:
							num2 = 9;
							continue;
							IL_0164:
							num2 = 4;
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

		private const string AnimLinkLoading = "LinkView_LinkLoading";

		private const string AnimLinkComplete = "LinkView_LinkComplete";

		private const string AnimLinkHide = "LinkView_LinkHide";

		private int _linkShowGen;

		public void SetPicture(string picturePath)
		{
						goto __obf_state_407_default;
			__obf_state_407_default:
				if ((UnityEngine.Object)(((LinkViewBase)(this)).u_ComLinkContentRawImage) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_407_2;
			__obf_state_407_2:
				if (string.IsNullOrWhiteSpace(picturePath))
				{
					return;
				}
				goto __obf_state_407_0;
			__obf_state_407_0:
				VGame.YIUI.TextureLoader.SetTextureByName((RawImage)(((LinkViewBase)(this)).u_ComLinkContentRawImage), (string)(picturePath), (string)("LinkView"), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (System.Action)(null));
				return;


		}

		public void ShowLink(string picturePath)
		{
			((ETTask)(((LinkView)(this)).ShowLinkAsync((string)(picturePath), (_linkShowGen += 1)))).Coroutine();
		}

		[AsyncStateMachine(typeof(<ShowLinkAsync>d__6))]
		private unsafe ETTask ShowLinkAsync(string picturePath, int gen)
		{
			<ShowLinkAsync>d__6 obj = default;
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
						goto __obf_state_408_default;
			__obf_state_408_default:
				if (gen != _linkShowGen)
				{
					return;
				}
				goto __obf_state_408_2;
			__obf_state_408_0:
				((ETTask)(((UIAnimationAdapter)(((LinkViewBase)(this)).u_ComLinkViewUIAnimationAdapter)).Play((string)("LinkView_LinkComplete"), (((byte)(0))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).Coroutine();
				return;
			__obf_state_408_2:
				if (((UIBase)(this)).ActiveSelf)
				{
					goto __obf_state_408_1;
				}
				return;
			__obf_state_408_1:
				if ((UnityEngine.Object)(((LinkViewBase)(this)).u_ComLinkViewUIAnimationAdapter) != (UnityEngine.Object)(null))
				{
					goto __obf_state_408_0;
				}
				return;


		}

		[AsyncStateMachine(typeof(<PlayCloseAndHide>d__8))]
		public unsafe ETTask PlayCloseAndHide()
		{
			<PlayCloseAndHide>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
