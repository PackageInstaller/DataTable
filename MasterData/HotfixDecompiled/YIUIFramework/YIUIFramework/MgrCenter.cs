namespace YIUIFramework
{
	public class MgrCenter : MonoSingleton<MgrCenter>
	{
		private class MgrCore
		{
			[StructLayout(LayoutKind.Auto)]
			[CompilerGenerated]
			private struct <Add>d__5 : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder<bool> <>t__builder;

				public MgrCore <>4__this;

				public IManager manager;

				private Stopwatch <sw>5__2;

				private object <>u__1;

				private void MoveNext()
				{
					int num = <>1__state;
					MgrCore mgrCore = <>4__this;
					bool result;
					try
					{
						ETTask<bool> awaiter;
						if (num == 0)
						{
							awaiter = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0126;
						}
						if (mgrCore.m_MgrList.Contains(manager))
						{
							Logger.LogError("已存在Mgr " + manager.GetType().Name + " 请勿重复注册");
							result = false;
						}
						else
						{
							if (!mgrCore.m_CacheInitMgr.Contains(manager))
							{
								mgrCore.m_CacheInitMgr.Add(manager);
								if (manager is IManagerAsyncInit managerAsyncInit)
								{
									<sw>5__2 = new Stopwatch();
									<sw>5__2.Start();
									awaiter = managerAsyncInit.ManagerAsyncInit().GetAwaiter();
									if (!awaiter.IsCompleted)
									{
										num = (<>1__state = 0);
										<>u__1 = awaiter;
										<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
										return;
									}
									goto IL_0126;
								}
								goto IL_01a5;
							}
							Logger.LogError(manager.GetType().Name + " 请等待异步初始化中的管理器  请检查是否调用错误");
							result = false;
						}
						goto end_IL_000e;
						IL_01a5:
						mgrCore.m_CacheInitMgr.Remove(manager);
						Logger.Log("<color=navy>MgrCenter: 管理器[<color=Brown>" + manager.GetType().Name + "</color>]启动完毕</color>");
						mgrCore.m_MgrList.Add(manager);
						if (manager is DisposerMonoSingleton)
						{
							result = true;
						}
						else
						{
							if (manager is IManagerUpdate item)
							{
								mgrCore.m_MgrUpdateList.Add(item);
							}
							if (manager is IManagerLateUpdate item2)
							{
								mgrCore.m_MgrLateUpdateList.Add(item2);
							}
							if (manager is IManagerFixedUpdate item3)
							{
								mgrCore.m_MgrFixedUpdateList.Add(item3);
							}
							result = true;
						}
						goto end_IL_000e;
						IL_0126:
						bool result2 = awaiter.GetResult();
						<sw>5__2.Stop();
						Logger.Log($"<color=green>MgrCenter: 管理器[<color=Brown>{manager.GetType().Name}</color>]初始化耗时 {<sw>5__2.ElapsedMilliseconds} 毫秒</color>");
						if (result2)
						{
							<sw>5__2 = null;
							goto IL_01a5;
						}
						Logger.LogError("MgrCenter: 管理器[<color=Brown>" + manager.GetType().Name + "</color>]初始化失败");
						result = false;
						end_IL_000e:;
					}
					catch (Exception exception)
					{
						<>1__state = -2;
						<>t__builder.SetException(exception);
						return;
					}
					<>1__state = -2;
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

			private List<IManager> m_MgrList = new List<IManager>();

			private List<IManagerUpdate> m_MgrUpdateList = new List<IManagerUpdate>();

			private List<IManagerLateUpdate> m_MgrLateUpdateList = new List<IManagerLateUpdate>();

			private List<IManagerFixedUpdate> m_MgrFixedUpdateList = new List<IManagerFixedUpdate>();

			private HashSet<IManager> m_CacheInitMgr = new HashSet<IManager>();

			[AsyncStateMachine(typeof(<Add>d__5))]
			public ETTask<bool> Add(IManager manager)
			{
				if (WrappersManagerImpl.IsPatched(2801))
				{
					return WrappersManagerImpl.GetPatch(2801).__Gen_Wrap_358(this, manager);
				}
				<Add>d__5 stateMachine = default;
				stateMachine.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
				stateMachine.<>4__this = this;
				stateMachine.manager = manager;
				stateMachine.<>1__state = -1;
				stateMachine.<>t__builder.Start(ref stateMachine);
				return stateMachine.<>t__builder.Task;
			}

			public void Update()
			{
				if (WrappersManagerImpl.IsPatched(2809))
				{
					WrappersManagerImpl.GetPatch(2809).__Gen_Wrap_11(this);
					return;
				}
				for (int i = 0; i < m_MgrUpdateList.Count; i++)
				{
					IManagerUpdate managerUpdate = m_MgrUpdateList[i];
					if (!managerUpdate.Disposed && managerUpdate.Enabled)
					{
						try
						{
							managerUpdate.ManagerUpdate();
						}
						catch (Exception ex)
						{
							Logger.LogError("管理器=" + managerUpdate.GetType().Name + ", err=" + ex.Message + ex.StackTrace);
						}
					}
				}
				CheckDisposed();
			}

			public void LateUpdate()
			{
				if (WrappersManagerImpl.IsPatched(2813))
				{
					WrappersManagerImpl.GetPatch(2813).__Gen_Wrap_11(this);
					return;
				}
				for (int i = 0; i < m_MgrLateUpdateList.Count; i++)
				{
					IManagerLateUpdate managerLateUpdate = m_MgrLateUpdateList[i];
					if (!managerLateUpdate.Disposed && managerLateUpdate.Enabled)
					{
						try
						{
							managerLateUpdate.ManagerLateUpdate();
						}
						catch (Exception ex)
						{
							Logger.LogError("管理器=" + managerLateUpdate.GetType().Name + ", err=" + ex.Message + ex.StackTrace);
						}
					}
				}
			}

			public void FixedUpdate()
			{
				if (WrappersManagerImpl.IsPatched(2815))
				{
					WrappersManagerImpl.GetPatch(2815).__Gen_Wrap_11(this);
					return;
				}
				for (int i = 0; i < m_MgrFixedUpdateList.Count; i++)
				{
					IManagerFixedUpdate managerFixedUpdate = m_MgrFixedUpdateList[i];
					if (!managerFixedUpdate.Disposed && managerFixedUpdate.Enabled)
					{
						try
						{
							managerFixedUpdate.ManagerFixedUpdate();
						}
						catch (Exception ex)
						{
							Logger.LogError("管理器=" + managerFixedUpdate.GetType().Name + ", err=" + ex.Message + ex.StackTrace);
						}
					}
				}
			}

			private void CheckDisposed()
			{
				if (WrappersManagerImpl.IsPatched(2810))
				{
					WrappersManagerImpl.GetPatch(2810).__Gen_Wrap_11(this);
					return;
				}
				for (int num = m_MgrList.Count - 1; num >= 0; num--)
				{
					IManager manager = m_MgrList[num];
					if (manager.Disposed)
					{
						Remove(manager);
					}
				}
			}

			private void Remove(IManager manager)
			{
				if (WrappersManagerImpl.IsPatched(2811))
				{
					WrappersManagerImpl.GetPatch(2811).__Gen_Wrap_12(this, manager);
				}
				else if (manager != null)
				{
					Logger.Log("<color=navy>MgrCenter: 管理器[<color=Brown>" + manager.GetType().Name + "</color>]移除</color>");
					m_MgrList.Remove(manager);
					if (manager is IManagerUpdate item)
					{
						m_MgrUpdateList.Remove(item);
					}
					if (manager is IManagerLateUpdate item2)
					{
						m_MgrLateUpdateList.Remove(item2);
					}
					if (manager is IManagerFixedUpdate item3)
					{
						m_MgrFixedUpdateList.Remove(item3);
					}
				}
			}

			public void Dispose()
			{
				if (WrappersManagerImpl.IsPatched(2817))
				{
					WrappersManagerImpl.GetPatch(2817).__Gen_Wrap_11(this);
					return;
				}
				Logger.Log("<color=navy>MgrCenter: 关闭MgrCenter</color>");
				for (int num = m_MgrList.Count - 1; num >= 0; num--)
				{
					m_MgrList[num].Dispose();
				}
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Register>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public MgrCenter <>4__this;

			public IManager manager;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				MgrCenter mgrCenter = <>4__this;
				bool result2;
				try
				{
					ETTask<bool> awaiter;
					if (num != 0)
					{
						awaiter = mgrCenter.g_MgrCore.Add(manager).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					else
					{
						awaiter = (ETTask<bool>)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
					}
					bool result = awaiter.GetResult();
					if (!result)
					{
						mgrCenter.m_FailInited.Enqueue(manager);
					}
					result2 = result;
				}
				catch (Exception exception)
				{
					<>1__state = -2;
					<>t__builder.SetException(exception);
					return;
				}
				<>1__state = -2;
				<>t__builder.SetResult(result2);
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

		private MgrCore g_MgrCore = new MgrCore();

		private Queue<IManager> m_FailInited = new Queue<IManager>();

		[AsyncStateMachine(typeof(<Register>d__2))]
		public ETTask<bool> Register(IManager manager)
		{
			if (WrappersManagerImpl.IsPatched(2799))
			{
				return WrappersManagerImpl.GetPatch(2799).__Gen_Wrap_358(this, manager);
			}
			<Register>d__2 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			stateMachine.<>4__this = this;
			stateMachine.manager = manager;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		public IManager GetFailInitedMgr()
		{
			if (WrappersManagerImpl.IsPatched(2805))
			{
				return WrappersManagerImpl.GetPatch(2805).__Gen_Wrap_548(this);
			}
			return m_FailInited.Dequeue();
		}

		public int GetFailInitedCount()
		{
			if (WrappersManagerImpl.IsPatched(2806))
			{
				return WrappersManagerImpl.GetPatch(2806).__Gen_Wrap_88(this);
			}
			return m_FailInited.Count;
		}

		public List<IManager> GetFailInitedMgrList()
		{
			if (WrappersManagerImpl.IsPatched(2807))
			{
				return WrappersManagerImpl.GetPatch(2807).__Gen_Wrap_549(this);
			}
			List<IManager> list = new List<IManager>();
			int failInitedCount = GetFailInitedCount();
			for (int i = 0; i < failInitedCount; i++)
			{
				list.Add(GetFailInitedMgr());
			}
			return list;
		}

		private void Update()
		{
			if (WrappersManagerImpl.IsPatched(2808))
			{
				WrappersManagerImpl.GetPatch(2808).__Gen_Wrap_11(this);
			}
			else
			{
				g_MgrCore?.Update();
			}
		}

		private void LateUpdate()
		{
			if (WrappersManagerImpl.IsPatched(2812))
			{
				WrappersManagerImpl.GetPatch(2812).__Gen_Wrap_11(this);
			}
			else
			{
				g_MgrCore?.LateUpdate();
			}
		}

		private void FixedUpdate()
		{
			if (WrappersManagerImpl.IsPatched(2814))
			{
				WrappersManagerImpl.GetPatch(2814).__Gen_Wrap_11(this);
			}
			else
			{
				g_MgrCore?.FixedUpdate();
			}
		}

		protected override void OnDispose()
		{
			if (WrappersManagerImpl.IsPatched(2816))
			{
				WrappersManagerImpl.GetPatch(2816).__Gen_Wrap_11(this);
				return;
			}
			g_MgrCore?.Dispose();
			g_MgrCore = null;
		}

		public void <>iFixBaseProxy_OnDispose()
		{
			base.OnDispose();
		}
	}
}
