namespace YIUIFramework
{
	[Serializable]
	[AddComponentMenu("YIUIBind/★★★★★UI CDE Table 总表★★★★★")]
	[DisallowMultipleComponent]
	public sealed class UIBindCDETable : MonoBehaviour
	{
		public UIBindComponentTable ComponentTable;

		public UIBindDataTable DataTable;

		public UIBindEventTable EventTable;

		public string PkgName;

		public string ResName;

		public string ResLoadPath;

		[HideInInspector]
		public UIBase UIBase;

		[SerializeField]
		internal List<UIBindCDETable> AllChildCdeTable = new List<UIBindCDETable>();

		[NonSerialized]
		public RefDict_String_UIBase AllChildUIBase = new RefDict_String_UIBase();

		internal Action UIBaseOnEnable;

		internal Action UIBaseOnDisable;

		internal Action UIBaseOnDestroy;

		[SerializeField]
		[HideInInspector]
		internal bool IsSplitData;

		[SerializeField]
		internal UIPanelSplitData PanelSplitData = new UIPanelSplitData();

		[SerializeField]
		[SerializeReference]
		internal List<SortingDataBase> SortingDatas = new List<SortingDataBase>();

		[SerializeField]
		public bool FollowPanelSorting;

		internal void AddUIBase(string uiName, UIBase uiBase)
		{
			if (WrappersManagerImpl.IsPatched(1469))
			{
				WrappersManagerImpl.GetPatch(1469).__Gen_Wrap_0(this, uiName, uiBase);
			}
			else if (!AllChildUIBase.ContainsKey(uiName))
			{
				AllChildUIBase.Add(uiName, uiBase);
			}
		}

		internal UIBase FindUIBase(string uiName)
		{
			if (WrappersManagerImpl.IsPatched(1470))
			{
				return WrappersManagerImpl.GetPatch(1470).__Gen_Wrap_279(this, uiName);
			}
			if (AllChildUIBase == null)
			{
				Log.LogError(name + " AllChildUIBase, 查找 " + uiName + " 失败");
				return null;
			}
			if (!AllChildUIBase.ContainsKey(uiName))
			{
				Log.LogError($"{name} 不存在 {uiName} 请检查, 当前已注册组件数量: {AllChildUIBase.Count}");
				return null;
			}
			return AllChildUIBase[uiName];
		}

		public T FindUIBase<T>(string uiName) where T : UIBase
		{
			UIBase uIBase = FindUIBase(uiName);
			if (uIBase == null)
			{
				return null;
			}
			if (uIBase is T result)
			{
				return result;
			}
			return null;
		}

		internal void BindUIBase(UIBase uiBase)
		{
			if (WrappersManagerImpl.IsPatched(1471))
			{
				WrappersManagerImpl.GetPatch(1471).__Gen_Wrap_12(this, uiBase);
			}
			else
			{
				UIBase = uiBase;
			}
		}

		private void OnEnable()
		{
			if (WrappersManagerImpl.IsPatched(1472))
			{
				WrappersManagerImpl.GetPatch(1472).__Gen_Wrap_11(this);
			}
			else
			{
				UIBaseOnEnable?.Invoke();
			}
		}

		private void OnDisable()
		{
			if (WrappersManagerImpl.IsPatched(1473))
			{
				WrappersManagerImpl.GetPatch(1473).__Gen_Wrap_11(this);
			}
			else
			{
				UIBaseOnDisable?.Invoke();
			}
		}

		private void OnDestroy()
		{
			if (WrappersManagerImpl.IsPatched(1474))
			{
				WrappersManagerImpl.GetPatch(1474).__Gen_Wrap_11(this);
			}
			else
			{
				UIBaseOnDestroy?.Invoke();
			}
		}

		internal void ApplySortingOrder(int baseOrder)
		{
			if (WrappersManagerImpl.IsPatched(1475))
			{
				WrappersManagerImpl.GetPatch(1475).__Gen_Wrap_18(this, baseOrder);
			}
			else if (SortingDatas != null)
			{
				for (int i = 0; i < SortingDatas.Count; i++)
				{
					SortingDatas[i]?.Apply(baseOrder);
				}
			}
		}
	}
}
