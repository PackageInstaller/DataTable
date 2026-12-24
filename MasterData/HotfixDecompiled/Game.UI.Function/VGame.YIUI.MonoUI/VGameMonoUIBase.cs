namespace VGame.YIUI.MonoUI
{
	public class VGameMonoUIBase : MonoBehaviour
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <InstantiateAsync>d__22<T> : IAsyncStateMachine where T : VGameMonoUIBase
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<T> <>t__builder;

			public string resLoadPath;

			public Transform parent;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				T result;
				try
				{
					ETTask<GameObject> awaiter;
					if (num == 0)
					{
						awaiter = (ETTask<GameObject>)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_00b5;
					}
					if (!string.IsNullOrEmpty(resLoadPath))
					{
						awaiter = ((ETTask<GameObject>)(((YIUILoader)(YIUILoader.Instance)).InstantiateGameObjectAsync((string)(resLoadPath), (string)(null)))).GetAwaiter();
						if (!((ETTask<GameObject>)(awaiter)).IsCompleted)
						{
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_00b5;
					}
					UnityEngine.Debug.LogError(("[MonoUI] InstantiateAsync 资源路径为空"));
					result = null;
					goto end_IL_0007;
					IL_00b5:
					GameObject gameObject = ((ETTask<GameObject>)(awaiter)).GetResult();
					if ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
					{
						UnityEngine.Debug.LogError(("[MonoUI] InstantiateAsync 失败 path=" + resLoadPath));
						result = null;
					}
					else
					{
						if ((UnityEngine.Object)(parent) != (UnityEngine.Object)(null))
						{
							((Transform)(((GameObject)(gameObject)).transform)).SetParent((Transform)(parent), (((byte)(0))) != 0);
						}
						T component = gameObject.GetComponent<T>();
						if ((object)component != null)
						{
							result = component;
						}
						else
						{
							string[] array = new string[6];
							array[0] = "[MonoUI] ";
							array[1] = ((UnityEngine.Object)(gameObject)).name;
							array[2] = " 上找不到 ";
							array[3] = typeof(T).Name;
							array[4] = " path=";
							array[5] = resLoadPath;
							UnityEngine.Debug.LogError((string.Concat(array)));
							VGameMonoUIBase.DestroyUI((GameObject)(gameObject));
							result = null;
						}
					}
					end_IL_0007:;
				}
				catch (Exception exception)
				{
					<>1__state = -2;
					<>t__builder.SetException(exception);
					return;
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<>t__builder.SetResult(result);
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <InternalCloseTween>d__43 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public VGameMonoUIBase <>4__this;

			public bool tween;

			public bool setActive;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				VGameMonoUIBase vGameMonoUIBase = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 10 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							((ETTask)(eTTask)).GetResult();
							goto IL_014b;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							num2 = ((num == (1)) ? 6 : 11);
							break;
						case 8:
							if (setActive)
							{
								num2 = 3;
								break;
							}
							goto end_IL_0037;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0104;
						case 9:
							((ETTask)(eTTask)).GetResult();
							goto IL_014b;
						case 7:
							eTTask = ((ETTask)(((VGameMonoUIBase)(vGameMonoUIBase)).OnCloseTween())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								break;
							}
							goto IL_01b9;
						case 10:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01b9;
						case 11:
							((VGameMonoUIBase)(vGameMonoUIBase)).OnCloseTweenStart();
							num2 = ((!tween) ? 5 : 7);
							break;
						case 2:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							((VGameMonoUIBase)(vGameMonoUIBase)).OnCloseTweenEnd();
							goto end_IL_0037;
						case 5:
							{
								eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 2;
									break;
								}
								goto IL_0104;
							}
							IL_014b:
							num2 = 8;
							break;
							IL_01b9:
							num2 = 9;
							break;
							IL_0104:
							num2 = 1;
							break;
						}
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
		private struct <InternalOpenTween>d__42 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public VGameMonoUIBase <>4__this;

			public bool tween;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				VGameMonoUIBase vGameMonoUIBase = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 7 : 5);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							((VGameMonoUIBase)(vGameMonoUIBase)).OnOpenTweenStart();
							num2 = (tween ? 9 : 3);
							continue;
						case 3:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_006f;
						case 4:
							((ETTask)(eTTask)).GetResult();
							goto IL_017e;
						case 10:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							((ETTask)(eTTask)).GetResult();
							goto IL_017e;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01de;
						case 0:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							num2 = ((num == (1)) ? 6 : 1);
							continue;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_006f;
						case 9:
							eTTask = ((ETTask)(((VGameMonoUIBase)(vGameMonoUIBase)).OnOpenTween())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 10;
								continue;
							}
							goto IL_01de;
						case 8:
							{
								((VGameMonoUIBase)(vGameMonoUIBase)).OnOpenTweenEnd();
								break;
							}
							IL_006f:
							num2 = 2;
							continue;
							IL_01de:
							num2 = 4;
							continue;
							IL_017e:
							num2 = 8;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnCloseTween>d__37 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public VGameMonoUIBase <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				VGameMonoUIBase vGameMonoUIBase = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 6 : 4);
					UIAnimationAdapter uIAnimationAdapter = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							uIAnimationAdapter = ((VGameMonoUIBase)(vGameMonoUIBase)).AnimAdapter;
							num2 = ((!(UnityEngine.Object)(uIAnimationAdapter) == (UnityEngine.Object)(null)) ? 3 : 5);
							continue;
						case 7:
							((ETTask)(eTTask)).GetResult();
							break;
						case 9:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 8:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = ((ETTask)(((UIAnimationAdapter)(uIAnimationAdapter)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)(ExprUtility.Xor((-2097817526), (-2097817525))), (0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 9;
								continue;
							}
							goto IL_008d;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00a6;
						case 5:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_00a6;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_008d;
						default:
							num2 = ((num == (1)) ? 2 : 1);
							continue;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00a6:
							num2 = 7;
							continue;
							IL_008d:
							num2 = 0;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__33 : IAsyncStateMachine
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
					int num2 = ((num != 0) ? 1 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00cc;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00cc;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_00cc:
							num2 = 0;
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
				<>1__state = -2;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpenTween>d__36 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public VGameMonoUIBase <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				VGameMonoUIBase vGameMonoUIBase = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 8 : 2);
					ETTask eTTask = default;
					UIAnimationAdapter uIAnimationAdapter = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_01ea;
						default:
							num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 9 : 4);
							continue;
						case 7:
							eTTask = ((ETTask)(((UIAnimationAdapter)(uIAnimationAdapter)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)(0), (0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_00f3;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01ea;
						case 4:
							uIAnimationAdapter = ((VGameMonoUIBase)(vGameMonoUIBase)).AnimAdapter;
							num2 = ((UnityEngine.Object)(uIAnimationAdapter) == (UnityEngine.Object)(null) ? 0 : 7);
							continue;
						case 5:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
							((ETTask)(eTTask)).GetResult();
							break;
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00f3;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_01ea:
							num2 = 6;
							continue;
							IL_00f3:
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

		private GameObject _ownerGameObject;

		private RectTransform _ownerRectTransform;

		private UIAnimationAdapter _animAdapter;

		private bool _animAdapterCached;

		public GameObject OwnerGameObject
		{
			get
			{
								goto __obf_state_1139_default;
				__obf_state_1139_2:
					_ownerGameObject = ((UnityEngine.Component)(this)).gameObject;
					goto IL_0022;
				__obf_state_1139_default:
					if ((UnityEngine.Object)(_ownerGameObject) == (UnityEngine.Object)(null))
					{
						goto __obf_state_1139_2;
					}
					goto IL_0022;
				__obf_state_1139_0:
					{
						return _ownerGameObject;
					}
				IL_0022:
					goto __obf_state_1139_0;


			}
		}

		public RectTransform OwnerRectTransform
		{
			get
			{
								goto __obf_state_1140_default;
				__obf_state_1140_0:
					_ownerRectTransform = ((GameObject)(((VGameMonoUIBase)(this)).OwnerGameObject)).GetComponent<RectTransform>();
					goto IL_003f;
				__obf_state_1140_default:
					if ((UnityEngine.Object)(_ownerRectTransform) == (UnityEngine.Object)(null))
					{
						goto __obf_state_1140_0;
					}
					goto IL_003f;
				__obf_state_1140_2:
					{
						return _ownerRectTransform;
					}
				IL_003f:
					goto __obf_state_1140_2;


			}
		}

		public bool ActiveSelf
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						return ((GameObject)(((VGameMonoUIBase)(this)).OwnerGameObject)).activeSelf;
					case 0:
						return (byte)(0) != 0;
					}
					num = ((UnityEngine.Object)(((VGameMonoUIBase)(this)).OwnerGameObject) != (UnityEngine.Object)(null) ? 1 : 0);
				}
			}
		}

		public bool Inited { get; private set; }

		public bool Opened { get; internal set; }

		public UIAnimationAdapter AnimAdapter
		{
			get
			{
								goto __obf_state_1141_default;
				__obf_state_1141_1:
					_animAdapterCached = (byte)(1) != 0;
					_animAdapter = ((UnityEngine.Component)(this)).GetComponent<UIAnimationAdapter>();
					goto IL_001a;
				__obf_state_1141_default:
					if (!_animAdapterCached)
					{
						goto __obf_state_1141_1;
					}
					goto IL_001a;
				__obf_state_1141_2:
					{
						return _animAdapter;
					}
				IL_001a:
					goto __obf_state_1141_2;


			}
		}

		public virtual void GetDependentRes(List<string> lstRes)
		{
		}

		public static T Instantiate<T>(string resLoadPath, Transform parent = null) where T : VGameMonoUIBase
		{
			if (string.IsNullOrEmpty(resLoadPath))
			{
				UnityEngine.Debug.LogError(("[MonoUI] Instantiate 资源路径为空"));
				return null;
			}
			GameObject gameObject = ((YIUILoader)(YIUILoader.Instance)).InstantiateGameObject((string)(resLoadPath));
			if ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
			{
				UnityEngine.Debug.LogError(("[MonoUI] Instantiate 失败 path=" + resLoadPath));
				return null;
			}
			if ((UnityEngine.Object)(parent) != (UnityEngine.Object)(null))
			{
				((Transform)(((GameObject)(gameObject)).transform)).SetParent((Transform)(parent), (((byte)(0))) != 0);
			}
			T component = gameObject.GetComponent<T>();
			if ((object)component != null)
			{
				return component;
			}
			string[] array = new string[6];
			array[0] = "[MonoUI] ";
			array[1] = ((UnityEngine.Object)(gameObject)).name;
			array[2] = " 上找不到 ";
			array[3] = typeof(T).Name;
			array[ExprUtility.Add((2018297415), (-2018297411))] = " path=";
			array[5] = resLoadPath;
			UnityEngine.Debug.LogError((string.Concat(array)));
			VGameMonoUIBase.DestroyUI((GameObject)(gameObject));
			return null;
		}

		[AsyncStateMachine(typeof(<InstantiateAsync>d__22<>))]
		public static ETTask<T> InstantiateAsync<T>(string resLoadPath, Transform parent = null) where T : VGameMonoUIBase
		{
			<InstantiateAsync>d__22<T> stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder<T>.Create();
			stateMachine.resLoadPath = resLoadPath;
			stateMachine.parent = parent;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		public static void DestroyUI(GameObject go)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(go) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
					AssetScopeBinder.Release((GameObject)(go));
					UnityEngine.Object.Destroy((UnityEngine.Object)(go));
					return;
				}
				num = 1;
			}
		}

		public static void DestroyUI(VGameMonoUIBase ui)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(ui) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
					VGameMonoUIBase.DestroyUI((GameObject)(((VGameMonoUIBase)(ui)).OwnerGameObject));
					return;
				}
				num = 1;
			}
		}

		protected virtual void Awake()
		{
			((VGameMonoUIBase)(this)).UIInitialize();
		}

		public void UIInitialize()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (((VGameMonoUIBase)(this)).Inited)
					{
						return;
					}
					break;
				case 1:
					((VGameMonoUIBase)(this)).Inited = (((byte)(1))) != 0;
					try
					{
						switch (0)
						{
						default:
							((VGameMonoUIBase)(this)).UIBind();
							break;
						}
					}
					catch (Exception ex)
					{
						switch (0)
						{
						default:
						{
							Exception arg = ex;
							UnityEngine.Debug.LogError(($"[MonoUI] {GetType().Name} UIBind 异常: {arg}"));
							break;
						}
						}
					}
					try
					{
						switch (0)
						{
						}
						((VGameMonoUIBase)(this)).Initialize();
						return;
					}
					catch (Exception ex2)
					{
						switch (0)
						{
						}
						Exception arg2 = ex2;
						UnityEngine.Debug.LogError(($"[MonoUI] {GetType().Name} Initialize 异常: {arg2}"));
						return;
					}
				}
				num = 1;
			}
		}

		protected virtual void UIBind()
		{
		}

		protected virtual void Initialize()
		{
		}

		protected virtual void OnEnable()
		{
		}

		protected virtual void OnDisable()
		{
		}

		protected virtual void UnUIBind()
		{
		}

		protected virtual void OnDestroy()
		{
			try
			{
				switch (0)
				{
				}
				((VGameMonoUIBase)(this)).UnUIBind();
			}
			catch (Exception ex)
			{
				switch (0)
				{
				}
				Exception arg = ex;
				UnityEngine.Debug.LogError(($"[MonoUI] {GetType().Name} UnUIBind 异常: {arg}"));
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__33))]
		public unsafe virtual ETTask<bool> OnOpen()
		{
			<OnOpen>d__33 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public virtual void OnClose()
		{
		}

		public virtual void SetActive(bool value)
		{
						goto __obf_state_1142_default;
			__obf_state_1142_2:
				((GameObject)(((VGameMonoUIBase)(this)).OwnerGameObject)).SetActive(((value ? ((byte)1) : ((byte)0))) != 0);
				return;
			__obf_state_1142_0:
				if (((GameObject)(((VGameMonoUIBase)(this)).OwnerGameObject)).activeSelf != value)
				{
					goto __obf_state_1142_2;
				}
				return;
			__obf_state_1142_default:
				if (!(UnityEngine.Object)(((VGameMonoUIBase)(this)).OwnerGameObject) == (UnityEngine.Object)(null))
				{
					goto __obf_state_1142_0;
				}
				return;


		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__36))]
		public unsafe virtual ETTask OnOpenTween()
		{
			<OnOpenTween>d__36 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__37))]
		public unsafe virtual ETTask OnCloseTween()
		{
			<OnCloseTween>d__37 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected virtual void OnOpenTweenStart()
		{
			((VGameMonoUIBase)(this)).SetActive((((byte)(1))) != 0);
		}

		protected virtual void OnOpenTweenEnd()
		{
		}

		protected virtual void OnCloseTweenStart()
		{
		}

		protected virtual void OnCloseTweenEnd()
		{
			((VGameMonoUIBase)(this)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		[AsyncStateMachine(typeof(<InternalOpenTween>d__42))]
		internal unsafe ETTask InternalOpenTween(bool tween = true)
		{
			<InternalOpenTween>d__42 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.tween = tween;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<InternalCloseTween>d__43))]
		internal unsafe ETTask InternalCloseTween(bool tween = true, bool setActive = true)
		{
			<InternalCloseTween>d__43 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.tween = tween;
			obj.setActive = setActive;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
