namespace YIUIBind
{
	[Serializable]
	[AddComponentMenu("YIUIBind/★★★UI Data Table 数据表★★★")]
	[DisallowMultipleComponent]
	public sealed class UIBindDataTable : MonoBehaviour
	{
		[SerializeField]
		internal Dict_String_UIData m_DataDic = new Dict_String_UIData();

		public Dict_String_UIData DataDic
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1061))
				{
					return WrappersManagerImpl.GetPatch(1061).__Gen_Wrap_249(this);
				}
				return m_DataDic;
			}
		}

		private void Awake()
		{
			if (WrappersManagerImpl.IsPatched(1062))
			{
				WrappersManagerImpl.GetPatch(1062).__Gen_Wrap_11(this);
			}
			else
			{
				InitDataTable();
			}
		}

		public UIData FindData(string dataName)
		{
			if (WrappersManagerImpl.IsPatched(879))
			{
				return WrappersManagerImpl.GetPatch(879).__Gen_Wrap_234(this, dataName);
			}
			if (string.IsNullOrEmpty(dataName))
			{
				return null;
			}
			if (!m_DataDic.TryGetValue(dataName, out var value))
			{
				return null;
			}
			return value;
		}

		public T FindDataValue<T>(string dataName) where T : UIDataValue
		{
			UIData uIData = FindData(dataName);
			if (uIData == null)
			{
				YIUIFramework.Logger.LogErrorContext(this, name + " 未找到这个数据请检查 " + dataName);
				return null;
			}
			if (uIData.DataValue == null)
			{
				YIUIFramework.Logger.LogErrorContext(this, name + " 数据没有初始化没有值 " + dataName);
				return null;
			}
			return (T)uIData.DataValue;
		}

		private void InitDataTable()
		{
			if (WrappersManagerImpl.IsPatched(1063))
			{
				WrappersManagerImpl.GetPatch(1063).__Gen_Wrap_11(this);
			}
			else
			{
				InitializeBinds(transform);
			}
		}

		private static void InitializeBinds(Transform transform)
		{
			if (WrappersManagerImpl.IsPatched(1064))
			{
				WrappersManagerImpl.GetPatch(1064).__Gen_Wrap_11(transform);
				return;
			}
			List<UIDataBind> list = YIUIFramework.ListPool<UIDataBind>.Get();
			transform.GetComponents(list);
			foreach (UIDataBind item in list)
			{
				item.Initialize(refresh: true);
			}
			YIUIFramework.ListPool<UIDataBind>.Put(list);
			foreach (Transform item2 in transform)
			{
				InitializeBindsDeep(item2);
			}
		}

		private static void InitializeBindsDeep(Transform transform)
		{
			if (WrappersManagerImpl.IsPatched(1065))
			{
				WrappersManagerImpl.GetPatch(1065).__Gen_Wrap_11(transform);
			}
			else
			{
				if (transform.HasComponent<UIBindDataTable>())
				{
					return;
				}
				List<UIDataBind> list = YIUIFramework.ListPool<UIDataBind>.Get();
				transform.GetComponents(list);
				foreach (UIDataBind item in list)
				{
					item.Initialize(refresh: true);
				}
				YIUIFramework.ListPool<UIDataBind>.Put(list);
				foreach (Transform item2 in transform)
				{
					InitializeBindsDeep(item2);
				}
			}
		}
	}
}
