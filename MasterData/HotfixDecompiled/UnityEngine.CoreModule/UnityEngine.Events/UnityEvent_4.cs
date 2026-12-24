namespace UnityEngine.Events
{
	[Serializable]
	public class UnityEvent<T0, T1, T2> : UnityEventBase
	{
		private object[] m_InvokeArray = null;

		[RequiredByNativeCode]
		public UnityEvent()
		{
		}

		protected override MethodInfo FindMethod_Impl(string name, Type targetObjType)
		{
			return UnityEventBase.GetValidMethodInfo(targetObjType, name, new Type[3]
			{
				typeof(T0),
				typeof(T1),
				typeof(T2)
			});
		}

		internal override BaseInvokableCall GetDelegate(object target, MethodInfo theFunction)
		{
			return new InvokableCall<T0, T1, T2>(target, theFunction);
		}

		public void Invoke(T0 arg0, T1 arg1, T2 arg2)
		{
			List<BaseInvokableCall> list = PrepareInvoke();
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i] is InvokableCall<T0, T1, T2> invokableCall)
				{
					invokableCall.Invoke(arg0, arg1, arg2);
					continue;
				}
				if (list[i] is InvokableCall invokableCall2)
				{
					invokableCall2.Invoke();
					continue;
				}
				BaseInvokableCall baseInvokableCall = list[i];
				if (m_InvokeArray == null)
				{
					m_InvokeArray = new object[3];
				}
				m_InvokeArray[0] = arg0;
				m_InvokeArray[1] = arg1;
				m_InvokeArray[2] = arg2;
				baseInvokableCall.Invoke(m_InvokeArray);
			}
		}
	}
}
