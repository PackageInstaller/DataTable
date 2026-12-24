namespace YIUIFramework
{
	public static class YIUIFactory
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <InstantiateGameObjectAsync>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<GameObject> <>t__builder;

			public string resloadPath;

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
						awaiter = YIUILoader.Instance.InstantiateGameObjectAsync(resloadPath, "UI").GetAwaiter();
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
						UnityEngine.Debug.LogError("没有加载到这个资源 " + resloadPath);
						result2 = null;
					}
					else
					{
						result.AddComponent<YIUIReleaseInstantiate>();
						result2 = result;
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

		[AsyncStateMachine(typeof(<InstantiateGameObjectAsync>d__0))]
		public static ETTask<GameObject> InstantiateGameObjectAsync(string resloadPath)
		{
			if (WrappersManagerImpl.IsPatched(1596))
			{
				return WrappersManagerImpl.GetPatch(1596).__Gen_Wrap_290(resloadPath);
			}
			<InstantiateGameObjectAsync>d__0 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder<GameObject>.Create();
			stateMachine.resloadPath = resloadPath;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[IDTag(0)]
		internal static void Destroy(GameObject obj)
		{
			if (WrappersManagerImpl.IsPatched(1599))
			{
				WrappersManagerImpl.GetPatch(1599).__Gen_Wrap_11(obj);
			}
			else
			{
				YIUILoader.Instance.ReleaseInstantiate(obj);
			}
		}

		[IDTag(1)]
		internal static void Destroy(UIBase uiBase)
		{
			if (WrappersManagerImpl.IsPatched(1600))
			{
				WrappersManagerImpl.GetPatch(1600).__Gen_Wrap_11(uiBase);
			}
			else if (uiBase.OwnerGameObject == null)
			{
				UnityEngine.Debug.LogError("此UI 是空对象 请检查" + uiBase.UIBindVo.PkgName + " " + uiBase.UIBindVo.ResName);
			}
			else
			{
				Destroy(uiBase.OwnerGameObject);
			}
		}

		private static void SetParent(RectTransform self, RectTransform parent, UIBase uIBase)
		{
			if (WrappersManagerImpl.IsPatched(1602))
			{
				WrappersManagerImpl.GetPatch(1602).__Gen_Wrap_0(self, parent, uIBase);
				return;
			}
			self.SetParent(parent, worldPositionStays: false);
			self.AutoReset();
			if (!uIBase.CDETable.FollowPanelSorting || !parent)
			{
				return;
			}
			UIBindCDETable componentInParent = parent.GetComponentInParent<UIBindCDETable>();
			if (!(componentInParent == null))
			{
				componentInParent.AddUIBase(uIBase.OwnerGameObject.GetInstanceID().ToString(), uIBase);
				UIBase uIBase2 = componentInParent.UIBase;
				if (uIBase2 != null && uIBase2.m_LastBaseOrder >= 0)
				{
					uIBase.ApplySortingOrderToChildren(uIBase2.m_LastBaseOrder);
				}
			}
		}

		public static T CreateCommon<T>(string pkgName, string resName, GameObject obj) where T : UIBase
		{
			UIBindVo? bindVoByPath = UIBindHelper.GetBindVoByPath(pkgName, resName);
			if (!bindVoByPath.HasValue)
			{
				return null;
			}
			return CreateByObjVo<T>(bindVoByPath.Value, obj);
		}

		public static T CreateCommon<T>(string resLoadPath) where T : UIBase
		{
			UIBindVo? bindVoByType = UIBindHelper.GetBindVoByType(typeof(T));
			if (!bindVoByType.HasValue)
			{
				return null;
			}
			UIBindVo value = bindVoByType.Value;
			GameObject obj = YIUILoader.Instance.InstantiateGameObject(resLoadPath);
			return CreateByObjVo<T>(value, obj);
		}

		public static T CreateCommon<T>() where T : UIBase
		{
			UIBindVo? bindVoByType = UIBindHelper.GetBindVoByType(typeof(T));
			if (!bindVoByType.HasValue)
			{
				return null;
			}
			UIBindVo value = bindVoByType.Value;
			GameObject obj = YIUILoader.Instance.InstantiateGameObject(bindVoByType?.ResLoadPath);
			return CreateByObjVo<T>(value, obj);
		}

		public static T CreateCommon<T>(GameObject obj) where T : UIBase
		{
			UIBindVo? bindVoByType = UIBindHelper.GetBindVoByType(typeof(T));
			if (!bindVoByType.HasValue)
			{
				return null;
			}
			return CreateByObjVo<T>(bindVoByType.Value, obj);
		}

		public static T GetOrCreateCommon<T>(GameObject obj) where T : UIBase
		{
			UIBindCDETable component = obj.GetComponent<UIBindCDETable>();
			if (component.UIBase == null)
			{
				return CreateCommon<T>(obj);
			}
			if (!component.UIBase.UIBaseInit)
			{
				UIBindVo? bindVoByType = UIBindHelper.GetBindVoByType(typeof(T));
				if (!bindVoByType.HasValue)
				{
					return null;
				}
				CreateByObjVo(bindVoByType.Value, obj, component.UIBase as T);
			}
			return component.UIBase as T;
		}

		internal static UIBase CreatePanel(PanelInfo panelInfo)
		{
			if (WrappersManagerImpl.IsPatched(1608))
			{
				return WrappersManagerImpl.GetPatch(1608).__Gen_Wrap_295(panelInfo);
			}
			return Create(panelInfo.PkgName, panelInfo.ResName);
		}

		public static T Create<T>() where T : UIBase
		{
			UIBindVo? bindVoByType = UIBindHelper.GetBindVoByType<T>();
			if (!bindVoByType.HasValue)
			{
				return null;
			}
			return (T)Create(bindVoByType.Value);
		}

		[IDTag(1)]
		private static UIBase Create(string pkgName, string resName)
		{
			if (WrappersManagerImpl.IsPatched(1611))
			{
				return WrappersManagerImpl.GetPatch(1611).__Gen_Wrap_279(pkgName, resName);
			}
			if (string.IsNullOrEmpty(pkgName) || string.IsNullOrEmpty(resName))
			{
				UnityEngine.Debug.LogError("Create 失败 pkgName 或 resName 为空 pkgName=" + pkgName + " resName=" + resName);
				return null;
			}
			UIBindVo? bindVoByPath = UIBindHelper.GetBindVoByPath(pkgName, resName);
			if (bindVoByPath.HasValue)
			{
				return Create(bindVoByPath.Value);
			}
			return null;
		}

		[IDTag(0)]
		private static UIBase Create(UIBindVo vo)
		{
			if (WrappersManagerImpl.IsPatched(1613))
			{
				return WrappersManagerImpl.GetPatch(1613).__Gen_Wrap_294(vo);
			}
			GameObject gameObject = YIUILoader.Instance.InstantiateGameObject(vo.ResLoadPath);
			if (gameObject == null)
			{
				UnityEngine.Debug.LogError("没有加载到这个资源 " + vo.ResLoadPath);
				return null;
			}
			return CreateByObjVo<UIBase>(vo, gameObject);
		}

		private static T CreateByObjVo<T>(UIBindVo vo, GameObject obj, T uiBase = null) where T : UIBase
		{
			UIBindCDETable component = obj.GetComponent<UIBindCDETable>();
			if (component == null)
			{
				UnityEngine.Debug.LogError(obj.name + " 没有 UIBindCDETable 组件 无法创建 请检查");
				return null;
			}
			bool activeSelf = component.gameObject.activeSelf;
			if (!activeSelf)
			{
				component.gameObject.SetActive(value: true);
			}
			component.CreateComponent();
			if (uiBase == null)
			{
				uiBase = (T)Activator.CreateInstance(vo.CreatorType);
			}
			uiBase.InitUIBase(vo, obj);
			if (!activeSelf)
			{
				component.gameObject.SetActive(value: false);
			}
			return uiBase;
		}

		public static void CreateComponent(this UIBindCDETable cdeTable)
		{
			if (WrappersManagerImpl.IsPatched(1614))
			{
				WrappersManagerImpl.GetPatch(1614).__Gen_Wrap_11(cdeTable);
				return;
			}
			foreach (UIBindCDETable item in cdeTable.AllChildCdeTable)
			{
				if (item == null)
				{
					UnityEngine.Debug.LogError(cdeTable.name + " 存在null对象的childCde 检查是否因为删除或丢失或未重新生成");
					continue;
				}
				bool activeSelf = item.gameObject.activeSelf;
				if (!activeSelf)
				{
					item.gameObject.SetActive(value: true);
				}
				UIBindVo? bindVoByPath = UIBindHelper.GetBindVoByPath(item.PkgName, item.ResName);
				if (!bindVoByPath.HasValue)
				{
					if (!activeSelf)
					{
						item.gameObject.SetActive(value: false);
					}
					continue;
				}
				UIBase uIBase = (UIBase)Activator.CreateInstance(bindVoByPath.Value.CreatorType);
				item.CreateComponent();
				uIBase.InitUIBase(bindVoByPath.Value, item.gameObject);
				cdeTable.AddUIBase(item.gameObject.name, uIBase);
				if (!activeSelf)
				{
					item.gameObject.SetActive(value: false);
				}
			}
		}

		private static void CollectDirectChildCdeTables(Transform node, UIBindCDETable self, List<UIBindCDETable> result)
		{
			if (WrappersManagerImpl.IsPatched(1634))
			{
				WrappersManagerImpl.GetPatch(1634).__Gen_Wrap_0(node, self, result);
				return;
			}
			for (int i = 0; i < node.childCount; i++)
			{
				Transform child = node.GetChild(i);
				UIBindCDETable component = child.GetComponent<UIBindCDETable>();
				if (component != null && component != self)
				{
					result.Add(component);
				}
				else
				{
					CollectDirectChildCdeTables(child, self, result);
				}
			}
		}

		public static async ETTask<T> InstantiateAsync<T>(RectTransform parent = null) where T : UIBase
		{
			UIBindVo? bindVoByType = UIBindHelper.GetBindVoByType<T>();
			if (!bindVoByType.HasValue)
			{
				return null;
			}
			return await InstantiateAsync<T>(bindVoByType.Value, parent);
		}

		public static async ETTask<T> InstantiateAsync<T>(UIBindVo vo, RectTransform parent = null) where T : UIBase
		{
			T val = await CreateAsync<T>(vo);
			SetParent(val.OwnerRectTransform, parent ? parent : Singleton<PanelMgr>.Inst.UICache, val);
			return val;
		}

		public static async ETTask<T> InstantiateAsync<T>(Type uiType, RectTransform parent = null) where T : UIBase
		{
			UIBindVo? bindVoByType = UIBindHelper.GetBindVoByType(uiType);
			if (!bindVoByType.HasValue)
			{
				return null;
			}
			return await InstantiateAsync<T>(bindVoByType.Value, parent);
		}

		public static async ETTask<T> InstantiateAsync<T>(string pkgName, string resName, RectTransform parent = null) where T : UIBase
		{
			if (string.IsNullOrEmpty(pkgName) || string.IsNullOrEmpty(resName))
			{
				UnityEngine.Debug.LogError("InstantiateAsync 失败 pkgName 或 resName 为空 pkgName=" + pkgName + " resName=" + resName);
				return null;
			}
			UIBindVo? bindVoByPath = UIBindHelper.GetBindVoByPath(pkgName, resName);
			if (!bindVoByPath.HasValue)
			{
				return null;
			}
			return await InstantiateAsync<T>(bindVoByPath.Value, parent);
		}

		private static async ETTask<T> CreateAsync<T>(UIBindVo vo) where T : UIBase
		{
			if (string.IsNullOrEmpty(vo.ResLoadPath))
			{
				UnityEngine.Debug.LogError("CreateAsync 失败 ResLoadPath 为空 ResName=" + vo.ResName);
				return null;
			}
			GameObject gameObject = await YIUILoader.Instance.InstantiateGameObjectAsync(vo.ResLoadPath, vo.ResName);
			if (gameObject == null)
			{
				UnityEngine.Debug.LogError("没有加载到这个资源 " + vo.ResLoadPath);
				return null;
			}
			return CreateByObjVo<T>(vo, gameObject);
		}

		internal static async ETTask<T> CreatePanelAsync<T>(PanelInfo panelInfo, ParamVo paramVo) where T : BasePanel
		{
			if (panelInfo == null || string.IsNullOrEmpty(panelInfo.Name))
			{
				UnityEngine.Debug.LogError("CreatePanelAsync 失败 panelInfo 或 panelInfo.Name 为空");
				return null;
			}
			UIBindVo? bindVoByPanelName = UIBindHelper.GetBindVoByPanelName(panelInfo.Name);
			if (!bindVoByPanelName.HasValue)
			{
				return null;
			}
			UIBindVo vo = bindVoByPanelName.Value;
			T uiBase = (T)Activator.CreateInstance(vo.CreatorType);
			GameObject gameObject = await YIUILoader.Instance.InstantiatePanelGameObjectAsync(vo.ResName, vo.ResLoadPath, uiBase, paramVo);
			if (gameObject == null)
			{
				UnityEngine.Debug.LogError("没有加载到这个资源 " + vo.ResLoadPath);
				return null;
			}
			return CreateByObjVo(vo, gameObject, uiBase);
		}

		public static T Instantiate<T>(RectTransform parent = null) where T : UIBase
		{
			UIBindVo? bindVoByType = UIBindHelper.GetBindVoByType<T>();
			if (!bindVoByType.HasValue)
			{
				return null;
			}
			return Instantiate<T>(bindVoByType.Value, parent);
		}

		public static T InstantiateResetToFullScreen<T>(RectTransform parent = null) where T : UIBase
		{
			T val = Instantiate<T>(parent);
			if (val != null && (bool)val.OwnerRectTransform)
			{
				val.OwnerRectTransform.ResetToFullScreen();
			}
			return val;
		}

		public static T InstantiateResetToFullScreen<T>(string rewriteResLoadPath, RectTransform parent = null) where T : UIBase
		{
			T val = Instantiate<T>(rewriteResLoadPath, parent);
			if (val != null && (bool)val.OwnerRectTransform)
			{
				val.OwnerRectTransform.ResetToFullScreen();
			}
			return val;
		}

		public static T Instantiate<T>(string rewriteResLoadPath, RectTransform parent = null) where T : UIBase
		{
			UIBindVo? bindVoByType = UIBindHelper.GetBindVoByType<T>();
			if (!bindVoByType.HasValue)
			{
				return null;
			}
			UIBindVo value = bindVoByType.Value;
			return Instantiate<T>(new UIBindVo
			{
				CodeType = value.CodeType,
				BaseType = value.BaseType,
				CreatorType = value.CreatorType,
				PkgName = value.PkgName,
				ResName = value.ResName,
				ResLoadPath = rewriteResLoadPath
			}, parent);
		}

		public static T Instantiate<T>(UIBindVo vo, RectTransform parent = null) where T : UIBase
		{
			T val = (T)Create(vo);
			if (val == null)
			{
				return null;
			}
			SetParent(val.OwnerRectTransform, parent ? parent : Singleton<PanelMgr>.Inst.UICache, val);
			return val;
		}

		[IDTag(1)]
		public static UIBase Instantiate(Type uiType, RectTransform parent = null)
		{
			if (WrappersManagerImpl.IsPatched(1635))
			{
				return WrappersManagerImpl.GetPatch(1635).__Gen_Wrap_279(uiType, parent);
			}
			UIBindVo? bindVoByType = UIBindHelper.GetBindVoByType(uiType);
			if (!bindVoByType.HasValue)
			{
				return null;
			}
			return Instantiate(bindVoByType.Value, parent);
		}

		[IDTag(0)]
		public static UIBase Instantiate(UIBindVo vo, RectTransform parent = null)
		{
			if (WrappersManagerImpl.IsPatched(1638))
			{
				return WrappersManagerImpl.GetPatch(1638).__Gen_Wrap_300(vo, parent);
			}
			UIBase uIBase = Create(vo);
			if (uIBase == null)
			{
				return null;
			}
			SetParent(uIBase.OwnerRectTransform, parent ? parent : Singleton<PanelMgr>.Inst.UICache, uIBase);
			return uIBase;
		}

		[IDTag(2)]
		public static UIBase Instantiate(string pkgName, string resName, RectTransform parent = null)
		{
			if (WrappersManagerImpl.IsPatched(1641))
			{
				return WrappersManagerImpl.GetPatch(1641).__Gen_Wrap_301(pkgName, resName, parent);
			}
			UIBindVo? bindVoByPath = UIBindHelper.GetBindVoByPath(pkgName, resName);
			if (!bindVoByPath.HasValue)
			{
				return null;
			}
			return Instantiate(bindVoByPath.Value, parent);
		}
	}
}
