namespace VGame.FunctionView
{
	[Event(SceneType.Current)]
	public class PlayFlyEffectEvent : EventWithRes<Evt_PlayFlyEffect>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Run>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Evt_PlayFlyEffect a;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 6 : 9);
					GameObject gameObject = default;
					GameObject gameObject2 = default;
					object obj4 = default;
					UnitView unitView2 = default;
					GameObjectComponent gameObjectComponent3 = default;
					GameObjectComponent gameObjectComponent2 = default;
					UnitView unitView = default;
					object obj2 = default;
					ETTask eTTask = default;
					while (true)
					{
						object obj3;
						object obj;
						switch (num2)
						{
						case 1:
							if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
							{
								num2 = 10;
								continue;
							}
							goto IL_00d2;
						case 0:
						{
							gameObject2 = (GameObject)obj4;
							GameObjectComponent gameObjectComponent4 = ((Entity)(unitView2)).GetComponent<GameObjectComponent>();
							if (gameObjectComponent4 == null)
							{
								gameObjectComponent3 = gameObjectComponent4;
								num2 = 2;
							}
							else
							{
								gameObjectComponent3 = gameObjectComponent4;
								num2 = 13;
							}
							continue;
						}
						case 7:
							obj3 = ((GameObjectComponent)(gameObjectComponent2)).GameObject;
							goto IL_02e8;
						default:
						{
							UnitView unitView3 = UnitViewRegistry.ViewOf((a.SelfId));
							unitView = UnitViewRegistry.ViewOf((a.FromId));
							unitView2 = UnitViewRegistry.ViewOf((a.ToId));
							if (unitView3 != null && unitView != null && unitView2 != null)
							{
								num2 = 8;
								continue;
							}
							goto IL_00d2;
						}
						case 3:
							gameObject = (GameObject)obj2;
							if ((UnityEngine.Object)(gameObject2) != (UnityEngine.Object)(null))
							{
								num2 = 1;
								continue;
							}
							goto IL_00d2;
						case 10:
						{
							Transform transform = PlayFlyEffectEvent.ResolveEffectPoint((UnitView)(unitView), (Transform)(((GameObject)(gameObject2)).transform), (a.FromId), (a.Param.fromPointID), (string)("起点"));
							Transform transform2 = PlayFlyEffectEvent.ResolveEffectPoint((UnitView)(unitView2), (Transform)(((GameObject)(gameObject)).transform), (a.ToId), (a.Param.toPointID), (string)("终点"));
							FlyEffectPlayer.Play((a.SelfId), (Transform)(transform), (Transform)(transform2), in *(FlyEffectParam*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref a.Param)));
							goto IL_00d2;
						}
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00a4;
						case 12:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_00a4;
						case 11:
							obj3 = null;
							goto IL_02e8;
						case 5:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							obj = null;
							goto IL_0312;
						case 13:
							obj = ((GameObjectComponent)(gameObjectComponent3)).GameObject;
							goto IL_0312;
						case 8:
						{
							GameObjectComponent gameObjectComponent = ((Entity)(unitView)).GetComponent<GameObjectComponent>();
							if (gameObjectComponent == null)
							{
								gameObjectComponent2 = gameObjectComponent;
								num2 = 11;
							}
							else
							{
								gameObjectComponent2 = gameObjectComponent;
								num2 = 7;
							}
							continue;
						}
						case 4:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00d2:
							num2 = 12;
							continue;
							IL_0312:
							obj2 = obj;
							num2 = 3;
							continue;
							IL_00a4:
							num2 = 4;
							continue;
							IL_02e8:
							obj4 = obj3;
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

		protected override bool IsEventLoaderPinned => (byte)(1) != 0;

		protected override void GetDependentRes(Scene scene, Evt_PlayFlyEffect evt, List<string> lstRes)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
				{
					Evt_PlayFlyEffect evt_PlayFlyEffect = evt;
					TraceRt.ViewEnter((98861798));
					((EventWithRes<Evt_PlayFlyEffect>)(this)).GetDependentRes((Scene)(scene), (evt_PlayFlyEffect), (List<string>)(lstRes));
					TraceRt.ViewExit();
					if (!string.IsNullOrWhiteSpace(evt.Param.path))
					{
						break;
					}
					return;
				}
				case 0:
					lstRes.Add(evt.Param.path);
					return;
				}
				num = 0;
			}
		}

		[AsyncStateMachine(typeof(<Run>d__3))]
		protected unsafe override ETTask Run(Scene scene, Evt_PlayFlyEffect a)
		{
			<Run>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.a = a;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PlayFlyEffectEvent.<Run>d__3*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static Transform ResolveEffectPoint(UnitView view, Transform root, int unitId, int pointID, string endpoint)
		{
			if (pointID == 0)
			{
				return root;
			}
			int num = 1;
			VirtualSkeletonPointComponent virtualSkeletonPointComponent = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 0:
					obj2 = ((VirtualSkeletonPointComponent)(virtualSkeletonPointComponent)).GetEffectPointByID((pointID));
					goto IL_0084;
				case 3:
					obj2 = null;
					goto IL_0084;
				case 2:
				{
					Transform transform = (Transform)obj;
					if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
					{
						return transform;
					}
					num = 4;
					continue;
				}
				case 4:
					{
						Log.Warning((string)(ZString.Format((string)("飞行特效{0}挂点不存在，回退到角色根节点: unit={1} pointID={2}"), (string)(endpoint), (unitId), (pointID))));
						return root;
					}
					IL_0084:
					obj = obj2;
					num = 2;
					continue;
				}
				VirtualSkeletonPointComponent virtualSkeletonPointComponent2 = ((Entity)(view)).GetComponent<VirtualSkeletonPointComponent>();
				if (virtualSkeletonPointComponent2 == null)
				{
					virtualSkeletonPointComponent = virtualSkeletonPointComponent2;
					num = 3;
				}
				else
				{
					virtualSkeletonPointComponent = virtualSkeletonPointComponent2;
					num = 0;
				}
			}
		}
	}
}
