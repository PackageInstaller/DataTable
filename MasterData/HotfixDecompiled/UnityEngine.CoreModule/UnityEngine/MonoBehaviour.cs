namespace UnityEngine
{
	[RequiredByNativeCode]
	[NativeHeader("Runtime/Mono/MonoBehaviour.h")]
	[ExtensionOfNativeClass]
	[NativeHeader("Runtime/Scripting/DelayedCallUtility.h")]
	public class MonoBehaviour : Behaviour
	{
		private CancellationTokenSource m_CancellationTokenSource;

		public CancellationToken destroyCancellationToken
		{
			get
			{
				if (this == null)
				{
					throw new MissingReferenceException("DestroyCancellation token should be called atleast once before destroying the monobehaviour object");
				}
				if (m_CancellationTokenSource == null)
				{
					m_CancellationTokenSource = new CancellationTokenSource();
					OnCancellationTokenCreated();
				}
				return m_CancellationTokenSource.Token;
			}
		}

		public extern bool useGUILayout
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		[RequiredByNativeCode]
		private void RaiseCancellation()
		{
			m_CancellationTokenSource?.Cancel();
		}

		public bool IsInvoking()
		{
			return Internal_IsInvokingAll(this);
		}

		public void CancelInvoke()
		{
			Internal_CancelInvokeAll(this);
		}

		public void Invoke(string methodName, float time)
		{
			InvokeDelayed(this, methodName, time, 0f);
		}

		public void InvokeRepeating(string methodName, float time, float repeatRate)
		{
			if (repeatRate <= 1E-05f && repeatRate != 0f)
			{
				throw new UnityException("Invoke repeat rate has to be larger than 0.00001F)");
			}
			InvokeDelayed(this, methodName, time, repeatRate);
		}

		public void CancelInvoke(string methodName)
		{
			CancelInvoke(this, methodName);
		}

		public bool IsInvoking(string methodName)
		{
			return IsInvoking(this, methodName);
		}

		[ExcludeFromDocs]
		public Coroutine StartCoroutine(string methodName)
		{
			object value = null;
			return StartCoroutine(methodName, value);
		}

		public Coroutine StartCoroutine(string methodName, [UnityEngine.Internal.DefaultValue("null")] object value)
		{
			if (string.IsNullOrEmpty(methodName))
			{
				throw new NullReferenceException("methodName is null or empty");
			}
			if (!IsObjectMonoBehaviour(this))
			{
				throw new ArgumentException("Coroutines can only be stopped on a MonoBehaviour");
			}
			return StartCoroutineManaged(methodName, value);
		}

		public Coroutine StartCoroutine(IEnumerator routine)
		{
			if (routine == null)
			{
				throw new NullReferenceException("routine is null");
			}
			if (!IsObjectMonoBehaviour(this))
			{
				throw new ArgumentException("Coroutines can only be stopped on a MonoBehaviour");
			}
			return StartCoroutineManaged2(routine);
		}

		[Obsolete("StartCoroutine_Auto has been deprecated. Use StartCoroutine instead (UnityUpgradable) -> StartCoroutine([mscorlib] System.Collections.IEnumerator)", false)]
		public Coroutine StartCoroutine_Auto(IEnumerator routine)
		{
			return StartCoroutine(routine);
		}

		public void StopCoroutine(IEnumerator routine)
		{
			if (routine == null)
			{
				throw new NullReferenceException("routine is null");
			}
			if (!IsObjectMonoBehaviour(this))
			{
				throw new ArgumentException("Coroutines can only be stopped on a MonoBehaviour");
			}
			StopCoroutineFromEnumeratorManaged(routine);
		}

		public void StopCoroutine(Coroutine routine)
		{
			if (routine == null)
			{
				throw new NullReferenceException("routine is null");
			}
			if (!IsObjectMonoBehaviour(this))
			{
				throw new ArgumentException("Coroutines can only be stopped on a MonoBehaviour");
			}
			StopCoroutineManaged(routine);
		}

		[MethodImpl((MethodImplOptions)4096)]
		public extern void StopCoroutine(string methodName);

		[MethodImpl((MethodImplOptions)4096)]
		public extern void StopAllCoroutines();

		public static void print(object message)
		{
			Debug.Log(message);
		}

		[MethodImpl((MethodImplOptions)4096)]
		[FreeFunction("CancelInvoke")]
		private static extern void Internal_CancelInvokeAll([UnityEngine.Bindings.NotNull("NullExceptionObject")] MonoBehaviour self);

		[MethodImpl((MethodImplOptions)4096)]
		[FreeFunction("IsInvoking")]
		private static extern bool Internal_IsInvokingAll([UnityEngine.Bindings.NotNull("NullExceptionObject")] MonoBehaviour self);

		[MethodImpl((MethodImplOptions)4096)]
		[FreeFunction]
		private static extern void InvokeDelayed([UnityEngine.Bindings.NotNull("NullExceptionObject")] MonoBehaviour self, string methodName, float time, float repeatRate);

		[MethodImpl((MethodImplOptions)4096)]
		[FreeFunction]
		private static extern void CancelInvoke([UnityEngine.Bindings.NotNull("NullExceptionObject")] MonoBehaviour self, string methodName);

		[MethodImpl((MethodImplOptions)4096)]
		[FreeFunction]
		private static extern bool IsInvoking([UnityEngine.Bindings.NotNull("NullExceptionObject")] MonoBehaviour self, string methodName);

		[MethodImpl((MethodImplOptions)4096)]
		[FreeFunction]
		private static extern bool IsObjectMonoBehaviour([UnityEngine.Bindings.NotNull("NullExceptionObject")] Object obj);

		[MethodImpl((MethodImplOptions)4096)]
		private extern Coroutine StartCoroutineManaged(string methodName, object value);

		[MethodImpl((MethodImplOptions)4096)]
		private extern Coroutine StartCoroutineManaged2(IEnumerator enumerator);

		[MethodImpl((MethodImplOptions)4096)]
		private extern void StopCoroutineManaged(Coroutine routine);

		[MethodImpl((MethodImplOptions)4096)]
		private extern void StopCoroutineFromEnumeratorManaged(IEnumerator routine);

		[MethodImpl((MethodImplOptions)4096)]
		internal extern string GetScriptClassName();

		[MethodImpl((MethodImplOptions)4096)]
		private extern void OnCancellationTokenCreated();
	}
}
