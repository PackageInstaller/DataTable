namespace YIUIFramework
{
	public class YIUI3DDisplayExtend
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <CreateObject>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<GameObject> <>t__builder;

			public string resLoadPath;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				GameObject result2;
				try
				{
					ETTask<GameObject> awaiter;
					if (num != 0)
					{
						awaiter = YIUIFactory.InstantiateGameObjectAsync(resLoadPath).GetAwaiter();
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
						awaiter = (ETTask<GameObject>)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
					}
					GameObject result = awaiter.GetResult();
					if (result == null)
					{
						UnityEngine.Debug.LogError("实例化失败 " + resLoadPath + "  请检查为何没有加载成功 是否配置");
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <CreateObjectAsync>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<GameObject> <>t__builder;

			public string resLoadPath;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				GameObject result2;
				try
				{
					ETTask<GameObject> awaiter;
					if (num != 0)
					{
						awaiter = YIUIFactory.InstantiateGameObjectAsync(resLoadPath).GetAwaiter();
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
						awaiter = (ETTask<GameObject>)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
					}
					GameObject result = awaiter.GetResult();
					if (result == null)
					{
						UnityEngine.Debug.LogError("实例化失败 " + resLoadPath + "  请检查为何没有加载成功 是否配置");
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <GetDisplayObject>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<GameObject> <>t__builder;

			public YIUI3DDisplayExtend <>4__this;

			public string resLoadPath;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				YIUI3DDisplayExtend yIUI3DDisplayExtend = <>4__this;
				GameObject result2;
				try
				{
					ETTask<GameObject> awaiter;
					if (num != 0)
					{
						if (yIUI3DDisplayExtend.m_ObjPool.ContainsKey(resLoadPath))
						{
							goto IL_0098;
						}
						awaiter = yIUI3DDisplayExtend.CreateObject(resLoadPath).GetAwaiter();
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
						awaiter = (ETTask<GameObject>)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
					}
					GameObject result = awaiter.GetResult();
					yIUI3DDisplayExtend.m_ObjPool.Add(resLoadPath, result);
					goto IL_0098;
					IL_0098:
					result2 = yIUI3DDisplayExtend.m_ObjPool[resLoadPath];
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <GetDisplayObjectAsync>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<GameObject> <>t__builder;

			public YIUI3DDisplayExtend <>4__this;

			public string resLoadPath;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				YIUI3DDisplayExtend yIUI3DDisplayExtend = <>4__this;
				GameObject result2;
				try
				{
					ETTask<GameObject> awaiter;
					if (num != 0)
					{
						if (yIUI3DDisplayExtend.m_ObjPool.ContainsKey(resLoadPath))
						{
							goto IL_0098;
						}
						awaiter = yIUI3DDisplayExtend.CreateObjectAsync(resLoadPath).GetAwaiter();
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
						awaiter = (ETTask<GameObject>)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
					}
					GameObject result = awaiter.GetResult();
					yIUI3DDisplayExtend.m_ObjPool.Add(resLoadPath, result);
					goto IL_0098;
					IL_0098:
					result2 = yIUI3DDisplayExtend.m_ObjPool[resLoadPath];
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Show>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<GameObject> <>t__builder;

			public YIUI3DDisplayExtend <>4__this;

			public string resLoadPath;

			public string cameraName;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				YIUI3DDisplayExtend yIUI3DDisplayExtend = <>4__this;
				GameObject result;
				try
				{
					ETTask<GameObject> awaiter;
					if (num == 0)
					{
						awaiter = (ETTask<GameObject>)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_008d;
					}
					if (!(yIUI3DDisplayExtend.m_UI3DDisplay == null))
					{
						awaiter = yIUI3DDisplayExtend.GetDisplayObject(resLoadPath).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_008d;
					}
					UnityEngine.Debug.LogError("没有3D显示组件");
					result = null;
					goto end_IL_000e;
					IL_008d:
					GameObject result2 = awaiter.GetResult();
					if (result2 == null)
					{
						result = null;
					}
					else
					{
						Camera camera = (string.IsNullOrEmpty(cameraName) ? yIUI3DDisplayExtend.m_UI3DDisplay.ShowCamera : yIUI3DDisplayExtend.GetCamera(result2, cameraName));
						if (camera == null)
						{
							result = result2;
						}
						else
						{
							yIUI3DDisplayExtend.m_UI3DDisplay.Show(result2, camera);
							result = result2;
						}
					}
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ShowAsync>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<GameObject> <>t__builder;

			public YIUI3DDisplayExtend <>4__this;

			public string resName;

			public string cameraName;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				YIUI3DDisplayExtend yIUI3DDisplayExtend = <>4__this;
				GameObject result2;
				try
				{
					ETTask<GameObject> awaiter;
					if (num != 0)
					{
						awaiter = yIUI3DDisplayExtend.GetDisplayObjectAsync(resName).GetAwaiter();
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
						awaiter = (ETTask<GameObject>)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
					}
					GameObject result = awaiter.GetResult();
					if (result == null)
					{
						result2 = null;
					}
					else
					{
						Camera camera = (string.IsNullOrEmpty(cameraName) ? yIUI3DDisplayExtend.m_UI3DDisplay.ShowCamera : yIUI3DDisplayExtend.GetCamera(result, cameraName));
						if (camera == null)
						{
							result2 = result;
						}
						else
						{
							yIUI3DDisplayExtend.m_UI3DDisplay.Show(result, camera);
							result2 = result;
						}
					}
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

		private UI3DDisplay m_UI3DDisplay;

		private Dictionary<string, GameObject> m_ObjPool = new Dictionary<string, GameObject>();

		private Dictionary<GameObject, Dictionary<string, Camera>> m_CameraPool = new Dictionary<GameObject, Dictionary<string, Camera>>();

		public UI3DDisplay UI3DDisplay
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2256))
				{
					return WrappersManagerImpl.GetPatch(2256).__Gen_Wrap_406(this);
				}
				return m_UI3DDisplay;
			}
		}

		private YIUI3DDisplayExtend()
		{
		}

		public YIUI3DDisplayExtend(UI3DDisplay ui3DDisplay)
		{
			m_UI3DDisplay = ui3DDisplay;
		}

		[AsyncStateMachine(typeof(<Show>d__7))]
		[IDTag(0)]
		public ETTask<GameObject> Show(string resLoadPath, string cameraName = "")
		{
			if (WrappersManagerImpl.IsPatched(2257))
			{
				return WrappersManagerImpl.GetPatch(2257).__Gen_Wrap_411(this, resLoadPath, cameraName);
			}
			<Show>d__7 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder<GameObject>.Create();
			stateMachine.<>4__this = this;
			stateMachine.resLoadPath = resLoadPath;
			stateMachine.cameraName = cameraName;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[IDTag(1)]
		public GameObject Show(GameObject obj, string cameraName = "")
		{
			if (WrappersManagerImpl.IsPatched(2284))
			{
				return WrappersManagerImpl.GetPatch(2284).__Gen_Wrap_412(this, obj, cameraName);
			}
			if (m_UI3DDisplay == null)
			{
				UnityEngine.Debug.LogError("没有3D显示组件");
				return null;
			}
			if (obj == null)
			{
				UnityEngine.Debug.LogError("没有显示对象");
				return null;
			}
			Camera camera = (string.IsNullOrEmpty(cameraName) ? m_UI3DDisplay.ShowCamera : GetCamera(obj, cameraName));
			if (camera == null)
			{
				return obj;
			}
			m_UI3DDisplay.Show(obj, camera);
			return obj;
		}

		[AsyncStateMachine(typeof(<GetDisplayObject>d__9))]
		private ETTask<GameObject> GetDisplayObject(string resLoadPath)
		{
			if (WrappersManagerImpl.IsPatched(2259))
			{
				return WrappersManagerImpl.GetPatch(2259).__Gen_Wrap_407(this, resLoadPath);
			}
			<GetDisplayObject>d__9 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder<GameObject>.Create();
			stateMachine.<>4__this = this;
			stateMachine.resLoadPath = resLoadPath;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[AsyncStateMachine(typeof(<CreateObject>d__10))]
		private ETTask<GameObject> CreateObject(string resLoadPath)
		{
			if (WrappersManagerImpl.IsPatched(2261))
			{
				return WrappersManagerImpl.GetPatch(2261).__Gen_Wrap_407(this, resLoadPath);
			}
			<CreateObject>d__10 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder<GameObject>.Create();
			stateMachine.resLoadPath = resLoadPath;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		private Camera GetCamera(GameObject obj, string cameraName)
		{
			if (WrappersManagerImpl.IsPatched(2265))
			{
				return WrappersManagerImpl.GetPatch(2265).__Gen_Wrap_408(this, obj, cameraName);
			}
			if (!m_CameraPool.ContainsKey(obj))
			{
				m_CameraPool.Add(obj, new Dictionary<string, Camera>());
			}
			Dictionary<string, Camera> dictionary = m_CameraPool[obj];
			if (!dictionary.ContainsKey(cameraName))
			{
				Camera cameraByName = GetCameraByName(obj, cameraName);
				dictionary.Add(cameraName, cameraByName);
			}
			return dictionary[cameraName];
		}

		private Camera GetCameraByName(GameObject obj, string cameraName)
		{
			if (WrappersManagerImpl.IsPatched(2266))
			{
				return WrappersManagerImpl.GetPatch(2266).__Gen_Wrap_408(this, obj, cameraName);
			}
			Transform transform = obj.transform.FindChildByName(cameraName);
			if (transform == null)
			{
				UnityEngine.Debug.LogError(obj.name + " 没有找到目标摄像机 " + cameraName + " 请检查");
				return null;
			}
			Camera component = transform.GetComponent<Camera>();
			if (component == null)
			{
				UnityEngine.Debug.LogError(obj.name + " 没有找到目标摄像机组件 " + cameraName + " 请检查");
				return null;
			}
			return component;
		}

		[AsyncStateMachine(typeof(<ShowAsync>d__13))]
		public ETTask<GameObject> ShowAsync(string resName, string cameraName = "")
		{
			if (WrappersManagerImpl.IsPatched(2285))
			{
				return WrappersManagerImpl.GetPatch(2285).__Gen_Wrap_411(this, resName, cameraName);
			}
			<ShowAsync>d__13 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder<GameObject>.Create();
			stateMachine.<>4__this = this;
			stateMachine.resName = resName;
			stateMachine.cameraName = cameraName;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[AsyncStateMachine(typeof(<GetDisplayObjectAsync>d__14))]
		private ETTask<GameObject> GetDisplayObjectAsync(string resLoadPath)
		{
			if (WrappersManagerImpl.IsPatched(2287))
			{
				return WrappersManagerImpl.GetPatch(2287).__Gen_Wrap_407(this, resLoadPath);
			}
			<GetDisplayObjectAsync>d__14 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder<GameObject>.Create();
			stateMachine.<>4__this = this;
			stateMachine.resLoadPath = resLoadPath;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[AsyncStateMachine(typeof(<CreateObjectAsync>d__15))]
		private ETTask<GameObject> CreateObjectAsync(string resLoadPath)
		{
			if (WrappersManagerImpl.IsPatched(2289))
			{
				return WrappersManagerImpl.GetPatch(2289).__Gen_Wrap_407(this, resLoadPath);
			}
			<CreateObjectAsync>d__15 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder<GameObject>.Create();
			stateMachine.resLoadPath = resLoadPath;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}
	}
}
