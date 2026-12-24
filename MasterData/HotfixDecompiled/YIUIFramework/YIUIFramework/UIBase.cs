namespace YIUIFramework
{
	public abstract class UIBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayAllAnimByEvent>d__64 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public UIBase <>4__this;

			public UIAnimationAdapter.UIAnimEvent animEvent;

			public int addParentFrame;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <_taskList>5__2;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				UIBase uIBase = <>4__this;
				try
				{
					List<ETTask> v = default;
					if (num != 0)
					{
						<_taskList>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out v);
					}
					try
					{
						ETTask awaiter;
						if (num != 0)
						{
							v.Add(uIBase.PlayByAnimEvent(animEvent, addParentFrame));
							int num2 = ((uIBase.uIAnimationAdapter != null) ? uIBase.uIAnimationAdapter.GetPlayDelayFrame(animEvent, addParentFrame) : addParentFrame);
							if ((bool)uIBase.CDETable)
							{
								bool flag = animEvent == UIAnimationAdapter.UIAnimEvent.Hide && SkipInactiveChildrenOnHide;
								IEnumerator<UIBase> enumerator = uIBase.CDETable.AllChildUIBase.Values.GetEnumerator();
								try
								{
									while (enumerator.MoveNext())
									{
										UIBase current = enumerator.Current;
										if (!flag || (!(current.OwnerGameObject == null) && current.OwnerGameObject.activeInHierarchy))
										{
											v.Add(current.PlayAllAnimByEvent(animEvent, num2));
										}
									}
								}
								finally
								{
									if (num < 0)
									{
										enumerator?.Dispose();
									}
								}
							}
							if (uIBase.extraAnimAdapters != null)
							{
								HashSet<UIAnimationAdapter>.Enumerator enumerator2 = uIBase.extraAnimAdapters.GetEnumerator();
								try
								{
									while (enumerator2.MoveNext())
									{
										UIAnimationAdapter current2 = enumerator2.Current;
										if ((bool)current2 && !(uIBase.uIAnimationAdapter == current2))
										{
											v.Add(current2.PlayByAnimEvent(animEvent, num2));
										}
									}
								}
								finally
								{
									if (num < 0)
									{
										((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
									}
								}
							}
							awaiter = ETTaskHelper.WaitAll(v).GetAwaiter();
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
							awaiter = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
						}
						awaiter.GetResult();
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)<_taskList>5__2/*cast due to constrained. prefix*/).Dispose();
						}
					}
				}
				catch (Exception exception)
				{
					<>1__state = -2;
					<_taskList>5__2 = default;
					<>t__builder.SetException(exception);
					return;
				}
				<>1__state = -2;
				<_taskList>5__2 = default;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayAllAnimEvent>d__63 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public UIBase <>4__this;

			public UIAnimationAdapter.UIAnimEvent animEvent;

			public int addParentFrame;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				UIBase uIBase = <>4__this;
				try
				{
					ETTask awaiter;
					if (num != 0)
					{
						awaiter = uIBase.PlayAllAnimByEvent(animEvent, addParentFrame).GetAwaiter();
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
						awaiter = (ETTask)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
					}
					awaiter.GetResult();
				}
				catch (Exception exception)
				{
					<>1__state = -2;
					<>t__builder.SetException(exception);
					return;
				}
				<>1__state = -2;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayAnimation>d__59 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public UIBase <>4__this;

			public string animationName;

			public bool isAsync;

			public int delayFrame;

			public bool isInitHide;

			public int layer;

			public float crossFadeTime;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				UIBase uIBase = <>4__this;
				try
				{
					ETTask awaiter;
					if (num == 0)
					{
						awaiter = (ETTask)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_00a6;
					}
					if (!(uIBase.uIAnimationAdapter == null))
					{
						awaiter = (uIBase.uIAnimationAdapter?.Play(animationName, isAsync, delayFrame, isInitHide, layer, null, crossFadeTime)).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_00a6;
					}
					goto end_IL_000e;
					IL_00a6:
					awaiter.GetResult();
					end_IL_000e:;
				}
				catch (Exception exception)
				{
					<>1__state = -2;
					<>t__builder.SetException(exception);
					return;
				}
				<>1__state = -2;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayByAnimEvent>d__65 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public UIBase <>4__this;

			public UIAnimationAdapter.UIAnimEvent animEvent;

			public int addParentFrame;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				UIBase uIBase = <>4__this;
				try
				{
					ETTask awaiter;
					if (num == 0)
					{
						awaiter = (ETTask)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_0085;
					}
					if (!(uIBase.uIAnimationAdapter == null))
					{
						awaiter = uIBase.uIAnimationAdapter.PlayByAnimEvent(animEvent, addParentFrame).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_0085;
					}
					goto end_IL_000e;
					IL_0085:
					awaiter.GetResult();
					end_IL_000e:;
				}
				catch (Exception exception)
				{
					<>1__state = -2;
					<>t__builder.SetException(exception);
					return;
				}
				<>1__state = -2;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayByAnimEventHide>d__62 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public UIBase <>4__this;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				UIBase uIBase = <>4__this;
				try
				{
					ETTask awaiter;
					if (num != 0)
					{
						awaiter = uIBase.PlayAllAnimByEvent(UIAnimationAdapter.UIAnimEvent.Hide).GetAwaiter();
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
						awaiter = (ETTask)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
					}
					awaiter.GetResult();
				}
				catch (Exception exception)
				{
					<>1__state = -2;
					<>t__builder.SetException(exception);
					return;
				}
				<>1__state = -2;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayByAnimEventShow>d__60 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public UIBase <>4__this;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				UIBase uIBase = <>4__this;
				try
				{
					ETTask awaiter;
					if (num != 0)
					{
						awaiter = uIBase.PlayAllAnimByEvent(UIAnimationAdapter.UIAnimEvent.Show).GetAwaiter();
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
						awaiter = (ETTask)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
					}
					awaiter.GetResult();
				}
				catch (Exception exception)
				{
					<>1__state = -2;
					<>t__builder.SetException(exception);
					return;
				}
				<>1__state = -2;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayByCustomAnimEvent>d__58 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public UIBase <>4__this;

			public string customAnimEvent;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				UIBase uIBase = <>4__this;
				try
				{
					ETTask awaiter;
					if (num == 0)
					{
						awaiter = (ETTask)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_0086;
					}
					if (!(uIBase.uIAnimationAdapter == null))
					{
						awaiter = (uIBase.uIAnimationAdapter?.PlayByCustomAnimEvent(customAnimEvent)).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_0086;
					}
					goto end_IL_000e;
					IL_0086:
					awaiter.GetResult();
					end_IL_000e:;
				}
				catch (Exception exception)
				{
					<>1__state = -2;
					<>t__builder.SetException(exception);
					return;
				}
				<>1__state = -2;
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

		public UIBindCDETable m_CDETable;

		internal UIBindComponentTable m_ComponentTable;

		internal UIBindDataTable m_DataTable;

		internal UIBindEventTable m_EventTable;

		public GameObject OwnerGameObject;

		[HideInInspector]
		public RectTransform OwnerRectTransform;

		private bool m_UIBaseInit;

		private Action m_DestroyCallback;

		protected PanelMgr m_PanelMgr;

		private UIBindVo m_UIBindVo;

		internal int m_LastBaseOrder = -1;

		protected UIAnimationAdapter uIAnimationAdapter;

		private HashSet<UIAnimationAdapter> extraAnimAdapters;

		public static bool SkipInactiveChildrenOnHide = true;

		public UIBindCDETable CDETable
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1606))
				{
					return WrappersManagerImpl.GetPatch(1606).__Gen_Wrap_292(this);
				}
				return m_CDETable;
			}
		}

		protected UIBindComponentTable ComponentTable
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1665))
				{
					return WrappersManagerImpl.GetPatch(1665).__Gen_Wrap_306(this);
				}
				return m_ComponentTable;
			}
		}

		protected UIBindDataTable DataTable
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1666))
				{
					return WrappersManagerImpl.GetPatch(1666).__Gen_Wrap_233(this);
				}
				return m_DataTable;
			}
		}

		protected UIBindEventTable EventTable
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1667))
				{
					return WrappersManagerImpl.GetPatch(1667).__Gen_Wrap_250(this);
				}
				return m_EventTable;
			}
		}

		public bool UIBaseInit
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1668))
				{
					return WrappersManagerImpl.GetPatch(1668).__Gen_Wrap_21(this);
				}
				return m_UIBaseInit;
			}
		}

		public string UIPkgName
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1669))
				{
					return WrappersManagerImpl.GetPatch(1669).__Gen_Wrap_229(this);
				}
				return m_UIBindVo.PkgName;
			}
		}

		public string UIResName
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1670))
				{
					return WrappersManagerImpl.GetPatch(1670).__Gen_Wrap_229(this);
				}
				return m_UIBindVo.ResName;
			}
		}

		public string UIResLoadPath
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1671))
				{
					return WrappersManagerImpl.GetPatch(1671).__Gen_Wrap_229(this);
				}
				return m_UIBindVo.ResLoadPath;
			}
		}

		internal UIBindVo UIBindVo
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1601))
				{
					return WrappersManagerImpl.GetPatch(1601).__Gen_Wrap_291(this);
				}
				return m_UIBindVo;
			}
		}

		public bool ActiveSelf
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1625))
				{
					return WrappersManagerImpl.GetPatch(1625).__Gen_Wrap_21(this);
				}
				if (OwnerGameObject == null)
				{
					return false;
				}
				return OwnerGameObject.activeSelf;
			}
		}

		internal bool InitUIBase(UIBindVo uiBindVo, GameObject ownerGameObject)
		{
			if (WrappersManagerImpl.IsPatched(1615))
			{
				return WrappersManagerImpl.GetPatch(1615).__Gen_Wrap_296(this, uiBindVo, ownerGameObject);
			}
			if (ownerGameObject == null)
			{
				UnityEngine.Debug.LogError("null对象无法初始化");
				return false;
			}
			OwnerGameObject = ownerGameObject;
			OwnerRectTransform = ownerGameObject.GetComponent<RectTransform>();
			m_CDETable = OwnerGameObject.GetComponent<UIBindCDETable>();
			if (CDETable == null)
			{
				UnityEngine.Debug.LogError(OwnerGameObject.name + " 没有UIBindCDETable组件 这是必须的");
				return false;
			}
			m_ComponentTable = CDETable.ComponentTable;
			m_DataTable = CDETable.DataTable;
			m_EventTable = CDETable.EventTable;
			m_UIBaseInit = true;
			m_UIBindVo = uiBindVo;
			m_PanelMgr = Singleton<PanelMgr>.Inst;
			CDETable.BindUIBase(this);
			UIBaseInitialize();
			if (this is IYIUIUpdate iYIUIUpdate)
			{
				YIUIUpdateHelper.ListenUpdate(ownerGameObject, iYIUIUpdate.OnUpdate);
			}
			return true;
		}

		internal void ApplySortingOrderToChildren(int baseOrder)
		{
			if (WrappersManagerImpl.IsPatched(1607))
			{
				WrappersManagerImpl.GetPatch(1607).__Gen_Wrap_18(this, baseOrder);
				return;
			}
			m_LastBaseOrder = baseOrder;
			CDETable?.ApplySortingOrder(baseOrder);
			if (CDETable == null)
			{
				return;
			}
			List<string> list = null;
			foreach (SerializedRefKVPair<string, UIBase> item in CDETable.AllChildUIBase)
			{
				UIBase value = item.Value;
				if (value == null || value.OwnerGameObject == null)
				{
					if (list == null)
					{
						list = new List<string>();
					}
					list.Add(item.Key);
				}
				else
				{
					value.ApplySortingOrderToChildren(baseOrder);
				}
			}
			if (list == null)
			{
				return;
			}
			foreach (string item2 in list)
			{
				CDETable.AllChildUIBase.Remove(item2);
			}
		}

		public virtual void SetActive(bool value)
		{
			if (WrappersManagerImpl.IsPatched(1672))
			{
				WrappersManagerImpl.GetPatch(1672).__Gen_Wrap_22(this, value);
			}
			else if (!(OwnerGameObject == null))
			{
				OwnerGameObject.SetActive(value);
			}
		}

		internal void RegisterDestroyCallback(Action callback)
		{
			if (WrappersManagerImpl.IsPatched(1673))
			{
				WrappersManagerImpl.GetPatch(1673).__Gen_Wrap_12(this, callback);
			}
			else
			{
				m_DestroyCallback = (Action)Delegate.Combine(m_DestroyCallback, callback);
			}
		}

		internal void UnregisterDestroyCallback(Action callback)
		{
			if (WrappersManagerImpl.IsPatched(1674))
			{
				WrappersManagerImpl.GetPatch(1674).__Gen_Wrap_12(this, callback);
			}
			else
			{
				m_DestroyCallback = (Action)Delegate.Remove(m_DestroyCallback, callback);
			}
		}

		protected virtual void UIBind()
		{
			if (WrappersManagerImpl.IsPatched(1622))
			{
				WrappersManagerImpl.GetPatch(1622).__Gen_Wrap_11(this);
			}
		}

		protected virtual void Initialize()
		{
			if (WrappersManagerImpl.IsPatched(1624))
			{
				WrappersManagerImpl.GetPatch(1624).__Gen_Wrap_11(this);
			}
		}

		private void UIBaseInitialize()
		{
			if (WrappersManagerImpl.IsPatched(1616))
			{
				WrappersManagerImpl.GetPatch(1616).__Gen_Wrap_11(this);
				return;
			}
			CDETable.UIBaseOnDestroy = UIBaseOnDestroy;
			try
			{
				SealedInitialize();
				UIBind();
				InitAnimComponent();
				Initialize();
				if (ActiveSelf)
				{
					UIBaseOnEnable();
				}
				else
				{
					UIBaseOnDisable();
				}
				CDETable.UIBaseOnEnable = UIBaseOnEnable;
				CDETable.UIBaseOnDisable = UIBaseOnDisable;
				UIBaseStart();
			}
			catch (Exception)
			{
				throw;
			}
		}

		protected virtual void Start()
		{
			if (WrappersManagerImpl.IsPatched(1632))
			{
				WrappersManagerImpl.GetPatch(1632).__Gen_Wrap_11(this);
			}
		}

		private void UIBaseStart()
		{
			if (WrappersManagerImpl.IsPatched(1630))
			{
				WrappersManagerImpl.GetPatch(1630).__Gen_Wrap_11(this);
				return;
			}
			SealedStart();
			Start();
		}

		protected virtual void OnEnable()
		{
			if (WrappersManagerImpl.IsPatched(1627))
			{
				WrappersManagerImpl.GetPatch(1627).__Gen_Wrap_11(this);
			}
		}

		private void UIBaseOnEnable()
		{
			if (WrappersManagerImpl.IsPatched(1626))
			{
				WrappersManagerImpl.GetPatch(1626).__Gen_Wrap_11(this);
			}
			else
			{
				OnEnable();
			}
		}

		protected virtual void OnDisable()
		{
			if (WrappersManagerImpl.IsPatched(1629))
			{
				WrappersManagerImpl.GetPatch(1629).__Gen_Wrap_11(this);
			}
		}

		private void UIBaseOnDisable()
		{
			if (WrappersManagerImpl.IsPatched(1628))
			{
				WrappersManagerImpl.GetPatch(1628).__Gen_Wrap_11(this);
			}
			else
			{
				OnDisable();
			}
		}

		protected virtual void UnUIBind()
		{
			if (WrappersManagerImpl.IsPatched(1618))
			{
				WrappersManagerImpl.GetPatch(1618).__Gen_Wrap_11(this);
			}
		}

		protected virtual void OnDestroy()
		{
			if (WrappersManagerImpl.IsPatched(1619))
			{
				WrappersManagerImpl.GetPatch(1619).__Gen_Wrap_11(this);
			}
		}

		private void UIBaseOnDestroy()
		{
			if (WrappersManagerImpl.IsPatched(1617))
			{
				WrappersManagerImpl.GetPatch(1617).__Gen_Wrap_11(this);
				return;
			}
			UnUIBind();
			OnDestroy();
			SealedOnDestroy();
			Action destroyCallback = m_DestroyCallback;
			m_DestroyCallback = null;
			destroyCallback?.Invoke();
			YIUIFactory.Destroy(this);
			OwnerGameObject = null;
			OwnerRectTransform = null;
		}

		protected virtual void SealedInitialize()
		{
			if (WrappersManagerImpl.IsPatched(1621))
			{
				WrappersManagerImpl.GetPatch(1621).__Gen_Wrap_11(this);
			}
		}

		protected virtual void SealedStart()
		{
			if (WrappersManagerImpl.IsPatched(1631))
			{
				WrappersManagerImpl.GetPatch(1631).__Gen_Wrap_11(this);
			}
		}

		protected virtual void SealedOnDestroy()
		{
			if (WrappersManagerImpl.IsPatched(1620))
			{
				WrappersManagerImpl.GetPatch(1620).__Gen_Wrap_11(this);
			}
		}

		protected void AddUIBase(string uiName, UIBase uiBase)
		{
			if (WrappersManagerImpl.IsPatched(1675))
			{
				WrappersManagerImpl.GetPatch(1675).__Gen_Wrap_0(this, uiName, uiBase);
			}
			else if ((bool)CDETable)
			{
				CDETable.AddUIBase(uiName, uiBase);
			}
		}

		[IDTag(0)]
		public virtual void SetState(string key, int state)
		{
			if (WrappersManagerImpl.IsPatched(1676))
			{
				WrappersManagerImpl.GetPatch(1676).__Gen_Wrap_184(this, key, state);
			}
			else
			{
				m_ComponentTable.FindComponent<UIStateBinder>(key)?.ApplyState(state);
			}
		}

		[IDTag(1)]
		public virtual void SetState(StateBindTreeNode node)
		{
			if (WrappersManagerImpl.IsPatched(1677))
			{
				WrappersManagerImpl.GetPatch(1677).__Gen_Wrap_12(this, node);
			}
			else
			{
				if (node == null)
				{
					return;
				}
				if (node.RuntimeStateBindRecorderDic != null)
				{
					foreach (SerializedKVPair<string, int> item in node.RuntimeStateBindRecorderDic)
					{
						SetState(item.Key, item.Value);
					}
				}
				foreach (SerializedRefKVPair<string, StateBindTreeNode> item2 in node.stateBindTreeNodesDic)
				{
					YIUIPrefabSlot yIUIPrefabSlot = m_ComponentTable.FindComponent<YIUIPrefabSlot>(item2.Key);
					if ((bool)yIUIPrefabSlot && yIUIPrefabSlot.rumTimeChildUIBase != null)
					{
						yIUIPrefabSlot.rumTimeChildUIBase?.SetState(item2.Value);
					}
				}
			}
		}

		public void AddExtraAnimAdapter(params UIAnimationAdapter[] adapters)
		{
			if (WrappersManagerImpl.IsPatched(1678))
			{
				WrappersManagerImpl.GetPatch(1678).__Gen_Wrap_12(this, adapters);
			}
			else
			{
				if (adapters == null)
				{
					return;
				}
				if (extraAnimAdapters == null)
				{
					extraAnimAdapters = new HashSet<UIAnimationAdapter>();
				}
				foreach (UIAnimationAdapter uIAnimationAdapter in adapters)
				{
					if ((bool)uIAnimationAdapter)
					{
						extraAnimAdapters.Add(uIAnimationAdapter);
					}
				}
			}
		}

		public virtual void InitAnimComponent()
		{
			if (WrappersManagerImpl.IsPatched(1623))
			{
				WrappersManagerImpl.GetPatch(1623).__Gen_Wrap_11(this);
			}
			else if ((bool)OwnerGameObject)
			{
				uIAnimationAdapter = OwnerGameObject.GetComponent<UIAnimationAdapter>();
			}
		}

		[AsyncStateMachine(typeof(<PlayByCustomAnimEvent>d__58))]
		public virtual ETTask PlayByCustomAnimEvent(string customAnimEvent)
		{
			if (WrappersManagerImpl.IsPatched(1679))
			{
				return WrappersManagerImpl.GetPatch(1679).__Gen_Wrap_275(this, customAnimEvent);
			}
			<PlayByCustomAnimEvent>d__58 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.customAnimEvent = customAnimEvent;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[AsyncStateMachine(typeof(<PlayAnimation>d__59))]
		public virtual ETTask PlayAnimation(string animationName, bool isAsync = false, int delayFrame = 0, bool isInitHide = false, int layer = 0, float crossFadeTime = 0f)
		{
			if (WrappersManagerImpl.IsPatched(1712))
			{
				return WrappersManagerImpl.GetPatch(1712).__Gen_Wrap_314(this, animationName, isAsync, delayFrame, isInitHide, layer, crossFadeTime);
			}
			<PlayAnimation>d__59 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.animationName = animationName;
			stateMachine.isAsync = isAsync;
			stateMachine.delayFrame = delayFrame;
			stateMachine.isInitHide = isInitHide;
			stateMachine.layer = layer;
			stateMachine.crossFadeTime = crossFadeTime;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[AsyncStateMachine(typeof(<PlayByAnimEventShow>d__60))]
		public virtual ETTask PlayByAnimEventShow()
		{
			if (WrappersManagerImpl.IsPatched(1715))
			{
				return WrappersManagerImpl.GetPatch(1715).__Gen_Wrap_265(this);
			}
			<PlayByAnimEventShow>d__60 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[AsyncStateMachine(typeof(<PlayByAnimEventHide>d__62))]
		public virtual ETTask PlayByAnimEventHide()
		{
			if (WrappersManagerImpl.IsPatched(1731))
			{
				return WrappersManagerImpl.GetPatch(1731).__Gen_Wrap_265(this);
			}
			<PlayByAnimEventHide>d__62 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[AsyncStateMachine(typeof(<PlayAllAnimEvent>d__63))]
		public ETTask PlayAllAnimEvent(UIAnimationAdapter.UIAnimEvent animEvent, int addParentFrame = 0)
		{
			if (WrappersManagerImpl.IsPatched(1734))
			{
				return WrappersManagerImpl.GetPatch(1734).__Gen_Wrap_317(this, animEvent, addParentFrame);
			}
			<PlayAllAnimEvent>d__63 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.animEvent = animEvent;
			stateMachine.addParentFrame = addParentFrame;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[AsyncStateMachine(typeof(<PlayAllAnimByEvent>d__64))]
		protected virtual ETTask PlayAllAnimByEvent(UIAnimationAdapter.UIAnimEvent animEvent, int addParentFrame = 0)
		{
			if (WrappersManagerImpl.IsPatched(1717))
			{
				return WrappersManagerImpl.GetPatch(1717).__Gen_Wrap_317(this, animEvent, addParentFrame);
			}
			<PlayAllAnimByEvent>d__64 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.animEvent = animEvent;
			stateMachine.addParentFrame = addParentFrame;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[AsyncStateMachine(typeof(<PlayByAnimEvent>d__65))]
		public virtual ETTask PlayByAnimEvent(UIAnimationAdapter.UIAnimEvent animEvent, int addParentFrame = 0)
		{
			if (WrappersManagerImpl.IsPatched(1719))
			{
				return WrappersManagerImpl.GetPatch(1719).__Gen_Wrap_317(this, animEvent, addParentFrame);
			}
			<PlayByAnimEvent>d__65 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.animEvent = animEvent;
			stateMachine.addParentFrame = addParentFrame;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		public virtual void SetAnimEventOverrideDelayFrame(UIAnimationAdapter.UIAnimEvent animEvent, int delayFrame)
		{
			if (WrappersManagerImpl.IsPatched(1737))
			{
				WrappersManagerImpl.GetPatch(1737).__Gen_Wrap_318(this, animEvent, delayFrame);
			}
			else if (!(uIAnimationAdapter == null))
			{
				uIAnimationAdapter?.SetAnimEventOverrideDelayFrame(animEvent, delayFrame);
			}
		}

		public virtual void SetAnimEventDelayFrame(OverrideUIAnimDelayFrameTreeNode treeNode)
		{
			if (WrappersManagerImpl.IsPatched(1739))
			{
				WrappersManagerImpl.GetPatch(1739).__Gen_Wrap_12(this, treeNode);
			}
			else
			{
				if (treeNode == null || !uIAnimationAdapter || treeNode.animationEventOverrideDelayDic == null)
				{
					return;
				}
				foreach (SerializedKVPair<UIAnimationAdapter.UIAnimEvent, int> item in treeNode.animationEventOverrideDelayDic)
				{
					uIAnimationAdapter?.SetAnimEventOverrideDelayFrame(item.Key, item.Value);
				}
			}
		}
	}
}
