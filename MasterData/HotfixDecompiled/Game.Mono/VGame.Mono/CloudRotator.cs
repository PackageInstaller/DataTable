namespace VGame.Mono
{
	public class CloudRotator : MonoBehaviour
	{
		[SerializeField]
		public float rotateSpeed = 1657413863;

		[SerializeField]
		private Vector3 centerPos = Vector3.zero;

		private void Start()
		{
			Vector3 vector = centerPos;
			((Transform)(((UnityEngine.Component)(this)).transform)).position = (vector);
		}

		[ContextMenu("RandomMaterial")]
		private void RandomMaterial()
		{
			switch (0)
			{
			default:
			{
				IEnumerator enumerator = ((UnityEngine.Component)(this)).transform.GetEnumerator();
				try
				{
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 1;
								continue;
							}
							break;
						}
						Material material = ((Renderer)(((UnityEngine.Component)((Transform)enumerator.Current)).GetComponent<MeshRenderer>())).material;
						((Material)(material)).SetFloat((string)("_DissolveSpeed"), (Mathf.Clamp((UnityEngine.Random.value * 645235676), (1657413863), (1671585825))));
						((Material)(material)).SetFloat((string)("_DissolveRandomOffset"), (UnityEngine.Random.value));
					}
				}
				finally
				{
					switch (0)
					{
					default:
						if (enumerator is IDisposable disposable)
						{
							disposable.Dispose();
						}
						break;
					}
				}
			}
			}
		}

		private void Update()
		{
			((Transform)(((UnityEngine.Component)(this)).transform)).RotateAround((centerPos), (Vector3.up), (ExprUtility.Multiply((rotateSpeed), (Time.deltaTime))));
		}
	}
}
