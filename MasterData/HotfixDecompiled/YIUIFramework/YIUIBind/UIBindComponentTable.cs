namespace YIUIBind
{
	[AddComponentMenu("YIUIBind/★★★UI Component Table 组件表★★★")]
	[DisallowMultipleComponent]
	public sealed class UIBindComponentTable : MonoBehaviour
	{
		[SerializeField]
		internal Dict_String_Component m_AllBindDic = new Dict_String_Component();

		public Dict_String_Component AllBindDic
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(856))
				{
					return WrappersManagerImpl.GetPatch(856).__Gen_Wrap_224(this);
				}
				return m_AllBindDic;
			}
		}

		private UnityEngine.Component FindComponent(string comName)
		{
			if (WrappersManagerImpl.IsPatched(857))
			{
				return WrappersManagerImpl.GetPatch(857).__Gen_Wrap_225(this, comName);
			}
			m_AllBindDic.TryGetValue(comName, out var value);
			return value;
		}

		public bool HasComponent(UnityEngine.Component com)
		{
			if (WrappersManagerImpl.IsPatched(858))
			{
				return WrappersManagerImpl.GetPatch(858).__Gen_Wrap_226(this, com);
			}
			return m_AllBindDic.ContainsValue(com);
		}

		public bool TryGetComponent<T>(string comName, out T com) where T : UnityEngine.Component
		{
			bool result = m_AllBindDic.TryGetValue(comName, out var value);
			com = value as T;
			return result;
		}

		public T FindComponent<T>(string comName) where T : UnityEngine.Component
		{
			UnityEngine.Component component = FindComponent(comName);
			if (!component)
			{
				return null;
			}
			if (component is T result)
			{
				return result;
			}
			return null;
		}
	}
}
