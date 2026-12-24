namespace UnityEngine
{
	[ExcludeFromDocs]
	public class AsyncInstantiateOperation<T> : CustomYieldInstruction where T : Object
	{
		internal AsyncInstantiateOperation m_op;

		public override bool keepWaiting => !m_op.isDone;

		public bool isDone => m_op.isDone;

		public float progress => m_op.progress;

		public bool allowSceneActivation
		{
			get
			{
				return m_op.allowSceneActivation;
			}
			set
			{
				m_op.allowSceneActivation = value;
			}
		}

		public T[] Result
		{
			get
			{
				Object[] from = m_op.Result;
				return UnsafeUtility.As<Object[], T[]>(ref from);
			}
		}

		public event Action<AsyncOperation> completed
		{
			add
			{
				m_op.completed += value;
			}
			remove
			{
				m_op.completed -= value;
			}
		}

		internal AsyncInstantiateOperation(AsyncInstantiateOperation op)
		{
			m_op = op;
		}

		public AsyncInstantiateOperation GetOperation()
		{
			return m_op;
		}

		public static implicit operator AsyncInstantiateOperation(AsyncInstantiateOperation<T> generic)
		{
			return generic.m_op;
		}

		public bool IsWaitingForSceneActivation()
		{
			return m_op.IsWaitingForSceneActivation();
		}

		public void WaitForCompletion()
		{
			m_op.WaitForCompletion();
		}

		public void Cancel()
		{
			m_op.Cancel();
		}
	}
}
