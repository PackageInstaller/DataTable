namespace VGame.YIUI.ClaimReward
{
	internal sealed class ClaimRewardBackground
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ApplyAsync>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public string prefabPath;

			public ClaimRewardBackground <>4__this;

			private int <token>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ClaimRewardBackground claimRewardBackground = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 7);
					GameObject gameObject = default;
					RectTransform rectTransform = default;
					ETTask<GameObject> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 12:
							num2 = ((!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null)) ? 14 : 0);
							continue;
						default:
							num2 = (string.IsNullOrEmpty(prefabPath) ? 1 : 13);
							continue;
						case 9:
							if (string.Equals(claimRewardBackground.m_Path, prefabPath, (StringComparison)ExprUtility.Add((2018297415), (-2018297411))))
							{
								break;
							}
							goto IL_01d6;
						case 8:
							((RectTransform)(rectTransform)).ResetToFullScreen();
							goto IL_0152;
						case 0:
							Log.LogWarning((string)("[ClaimReward] 背景加载失败，回退默认背景 path={0}"), (string)(prefabPath));
							((ClaimRewardBackground)(claimRewardBackground)).Release();
							break;
						case 13:
							if ((UnityEngine.Object)(claimRewardBackground.m_Instance) != (UnityEngine.Object)(null))
							{
								num2 = 9;
								continue;
							}
							goto IL_01d6;
						case 6:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							((ClaimRewardBackground)(claimRewardBackground)).DestroyInstance((GameObject)(gameObject));
							break;
						case 2:
							if (!(UnityEngine.Object)(claimRewardBackground.m_Root) == (UnityEngine.Object)(null))
							{
								num2 = 12;
								continue;
							}
							goto IL_0109;
						case 3:
							eTTask = (ETTask<GameObject>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00dc;
						case 10:
							<token>5__2 = (claimRewardBackground.m_Token += 1);
							eTTask = ((ETTask<GameObject>)(YIUIFactory.InstantiateGameObjectAsync((string)(prefabPath)))).GetAwaiter();
							if (!((ETTask<GameObject>)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_00dc;
						case 11:
							gameObject = ((ETTask<GameObject>)(eTTask)).GetResult();
							if (<token>5__2 == claimRewardBackground.m_Token)
							{
								num2 = 2;
								continue;
							}
							goto IL_0109;
						case 1:
							((ClaimRewardBackground)(claimRewardBackground)).Release();
							break;
						case 14:
							((ClaimRewardBackground)(claimRewardBackground)).Release();
							((Transform)(((GameObject)(gameObject)).transform)).SetParent((Transform)(claimRewardBackground.m_Root), (((byte)(0))) != 0);
							((Transform)(((GameObject)(gameObject)).transform)).SetAsLastSibling();
							rectTransform = ((GameObject)(gameObject)).transform as RectTransform;
							if ((object)rectTransform != null)
							{
								num2 = 8;
								continue;
							}
							goto IL_0152;
						case 5:
							{
								claimRewardBackground.m_Instance = gameObject;
								claimRewardBackground.m_Path = prefabPath;
								((ClaimRewardBackground)(claimRewardBackground)).SetDefaultBgVisible((((byte)(0))) != 0);
								break;
							}
							IL_0152:
							num2 = 5;
							continue;
							IL_01d6:
							num2 = 10;
							continue;
							IL_00dc:
							num2 = 11;
							continue;
							IL_0109:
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

		private readonly RectTransform m_Root;

		private readonly RectTransform m_DefaultBg;

		private GameObject m_Instance;

		private string m_Path;

		private int m_Token;

		public ClaimRewardBackground(RectTransform customRoot, RectTransform defaultBg)
		{
			m_Root = customRoot;
			m_DefaultBg = defaultBg;
		}

		[AsyncStateMachine(typeof(<ApplyAsync>d__6))]
		public unsafe ETTask ApplyAsync(string prefabPath)
		{
			<ApplyAsync>d__6 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.prefabPath = prefabPath;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void Release()
		{
			m_Token += ExprUtility.Xor((-2097817526), (-2097817525));
			((ClaimRewardBackground)(this)).DestroyInstance((GameObject)(m_Instance));
			m_Instance = null;
			m_Path = null;
			((ClaimRewardBackground)(this)).SetDefaultBgVisible((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
		}

		private void DestroyInstance(GameObject go)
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
					UnityEngine.Object.Destroy((UnityEngine.Object)(go));
					return;
				}
				num = 1;
			}
		}

		private void SetDefaultBgVisible(bool visible)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(m_DefaultBg) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					((GameObject)(((UnityEngine.Component)(m_DefaultBg)).gameObject)).SetActive(((visible ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 0;
			}
		}
	}
}
