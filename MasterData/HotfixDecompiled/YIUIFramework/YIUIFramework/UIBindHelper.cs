namespace YIUIFramework
{
	public static class UIBindHelper
	{
		private static Dictionary<Type, UIBindVo> g_UITypeToPkgInfo;

		private static Dictionary<string, Dictionary<string, UIBindVo>> g_UIPathToPkgInfo = new Dictionary<string, Dictionary<string, UIBindVo>>();

		private static Dictionary<string, UIBindVo> g_UIPanelNameToPkgInfo = new Dictionary<string, UIBindVo>();

		public static Type BasePanelType = typeof(BasePanel);

		public static Func<UIBindVo[]> InternalGameGetUIBindVoFunc { internal get; set; }

		public static bool IsInit { get; private set; }

		private static void InitUITypeToPkgInfo(int length)
		{
			if (WrappersManagerImpl.IsPatched(2069))
			{
				WrappersManagerImpl.GetPatch(2069).__Gen_Wrap_363(length);
			}
			else
			{
				g_UITypeToPkgInfo = new Dictionary<Type, UIBindVo>(length);
			}
		}

		private static void SetUIBindVo(UIBindVo vo)
		{
			if (WrappersManagerImpl.IsPatched(2070))
			{
				WrappersManagerImpl.GetPatch(2070).__Gen_Wrap_364(vo);
			}
			else
			{
				g_UITypeToPkgInfo[vo.CreatorType] = vo;
			}
		}

		private static bool TryGetUIBindVo(Type uiType, out UIBindVo vo)
		{
			if (WrappersManagerImpl.IsPatched(1637))
			{
				return WrappersManagerImpl.GetPatch(1637).__Gen_Wrap_297(uiType, out vo);
			}
			return g_UITypeToPkgInfo.TryGetValue(uiType, out vo);
		}

		public static bool InitAllBind(bool forceInit = false)
		{
			if (WrappersManagerImpl.IsPatched(2071))
			{
				return WrappersManagerImpl.GetPatch(2071).__Gen_Wrap_365(forceInit);
			}
			if (IsInit && !forceInit)
			{
				UnityEngine.Debug.LogError("已经初始化过了 请检查");
				return false;
			}
			UIBindVo[] array = InternalGameGetUIBindVoFunc?.Invoke();
			InitUITypeToPkgInfo(array.Length);
			if (array == null || array.Length == 0)
			{
				UnityEngine.Debug.LogError("没有找到绑定信息 或者 没有绑定信息 请检查");
				return false;
			}
			g_UIPathToPkgInfo = new Dictionary<string, Dictionary<string, UIBindVo>>();
			g_UIPanelNameToPkgInfo = new Dictionary<string, UIBindVo>(array.Length);
			for (int i = 0; i < array.Length; i++)
			{
				UIBindVo uIBindVo = array[i];
				SetUIBindVo(uIBindVo);
				AddPkgInfoToPathDic(uIBindVo);
				if (uIBindVo.CodeType == BasePanelType)
				{
					g_UIPanelNameToPkgInfo[uIBindVo.CreatorType.Name] = uIBindVo;
				}
			}
			IsInit = true;
			return true;
		}

		private static void AddPkgInfoToPathDic(UIBindVo vo)
		{
			if (WrappersManagerImpl.IsPatched(2074))
			{
				WrappersManagerImpl.GetPatch(2074).__Gen_Wrap_364(vo);
				return;
			}
			string pkgName = vo.PkgName;
			string name = vo.CreatorType.Name;
			if (!g_UIPathToPkgInfo.ContainsKey(pkgName))
			{
				g_UIPathToPkgInfo.Add(pkgName, new Dictionary<string, UIBindVo>());
			}
			Dictionary<string, UIBindVo> dictionary = g_UIPathToPkgInfo[pkgName];
			if (dictionary.ContainsKey(name))
			{
				UnityEngine.Debug.LogError("重复资源 请检查 " + pkgName + " " + name);
			}
			else
			{
				dictionary.Add(name, vo);
			}
		}

		public static UIBindVo? GetBindVoByType(Type uiType)
		{
			if (WrappersManagerImpl.IsPatched(1636))
			{
				return WrappersManagerImpl.GetPatch(1636).__Gen_Wrap_298(uiType);
			}
			if (uiType == null)
			{
				UnityEngine.Debug.LogError("空 无法取到这个包信息 请检查");
				return null;
			}
			if (g_UITypeToPkgInfo == null)
			{
				UnityEngine.Debug.LogError("g_UITypeToPkgInfo 未初始化 请先调用 InitAllBind");
				return null;
			}
			if (TryGetUIBindVo(uiType, out var vo))
			{
				return vo;
			}
			UnityEngine.Debug.LogError("未获取到这个UI包信息 请检查  " + uiType.Name);
			return null;
		}

		public static UIBindVo? GetBindVoByType<T>()
		{
			return GetBindVoByType(typeof(T));
		}

		public static UIBindVo? GetBindVoByPath(string pkgName, string resName)
		{
			if (WrappersManagerImpl.IsPatched(1612))
			{
				return WrappersManagerImpl.GetPatch(1612).__Gen_Wrap_293(pkgName, resName);
			}
			if (string.IsNullOrEmpty(pkgName) || string.IsNullOrEmpty(resName))
			{
				UnityEngine.Debug.LogError("空名称 无法取到这个包信息 请检查 pkgName=" + pkgName + " resName=" + resName);
				return null;
			}
			if (g_UIPathToPkgInfo == null)
			{
				UnityEngine.Debug.LogError("g_UIPathToPkgInfo 未初始化 请先调用 InitAllBind");
				return null;
			}
			if (!g_UIPathToPkgInfo.ContainsKey(pkgName))
			{
				UnityEngine.Debug.LogError("不存在这个包信息 请检查 " + pkgName);
				return null;
			}
			if (g_UIPathToPkgInfo[pkgName].TryGetValue(resName, out var value))
			{
				return value;
			}
			UnityEngine.Debug.LogError("未获取到这个包信息 请检查  " + pkgName + " " + resName);
			return null;
		}

		internal static UIBindVo? GetBindVoByPanelName(string panelName)
		{
			if (WrappersManagerImpl.IsPatched(1906))
			{
				return WrappersManagerImpl.GetPatch(1906).__Gen_Wrap_298(panelName);
			}
			if (string.IsNullOrWhiteSpace(panelName))
			{
				UnityEngine.Debug.LogError("空名称 无法取到这个包信息 请检查");
				return null;
			}
			if (g_UIPanelNameToPkgInfo == null)
			{
				UnityEngine.Debug.LogError("g_UIPanelNameToPkgInfo 未初始化 请先调用 InitAllBind");
				return null;
			}
			if (g_UIPanelNameToPkgInfo.TryGetValue(panelName, out var value))
			{
				return value;
			}
			UnityEngine.Debug.LogError("未获取到这个包信息 请检查  " + panelName);
			return null;
		}

		public static void Reset()
		{
			if (WrappersManagerImpl.IsPatched(2076))
			{
				WrappersManagerImpl.GetPatch(2076).__Gen_Wrap_221();
				return;
			}
			if (g_UITypeToPkgInfo != null)
			{
				g_UITypeToPkgInfo.Clear();
				g_UITypeToPkgInfo = null;
			}
			if (g_UIPathToPkgInfo != null)
			{
				g_UIPathToPkgInfo.Clear();
				g_UIPathToPkgInfo = null;
			}
			if (g_UIPanelNameToPkgInfo != null)
			{
				g_UIPanelNameToPkgInfo.Clear();
				g_UIPanelNameToPkgInfo = null;
			}
			IsInit = false;
		}
	}
}
