namespace VGame.Mono
{
	public class CoroutineRunner : MonoBehaviour
	{
		private static CoroutineRunner _instance;

		public static CoroutineRunner Instance
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if ((UnityEngine.Object)(_instance) == (UnityEngine.Object)(null))
						{
							goto IL_0032;
						}
						break;
					case 1:
					{
						GameObject gameObject = new GameObject("[CoroutineRunner]");
						((UnityEngine.Object)(gameObject)).hideFlags = (HideFlags)(ExprUtility.Xor((331571430), (331571419)));
						UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object)(gameObject));
						_instance = ((GameObject)(gameObject)).AddComponent<CoroutineRunner>();
						break;
					}
					}
					break;
					IL_0032:
					num = 1;
				}
				return _instance;
			}
		}

		private void OnDestroy()
		{
			switch (0)
			{
			}
			if ((UnityEngine.Object)(_instance) == (UnityEngine.Object)(this))
			{
				_instance = null;
			}
		}

		public Coroutine Run(IEnumerator coroutine)
		{
			return ((MonoBehaviour)(this)).StartCoroutine((IEnumerator)(coroutine));
		}

		public void Stop(Coroutine coroutine)
		{
			if (coroutine != null)
			{
				switch (0)
				{
				}
				((MonoBehaviour)(this)).StopCoroutine((Coroutine)(coroutine));
			}
		}
	}
}
