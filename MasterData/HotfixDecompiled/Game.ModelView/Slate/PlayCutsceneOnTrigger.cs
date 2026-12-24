namespace Slate
{
	[AddComponentMenu("SLATE/Play Cutscene On Trigger")]
	public class PlayCutsceneOnTrigger : MonoBehaviour
	{
		public Cutscene cutscene;

		public float startTime;

		public bool checkSpecificTagOnly = (byte)(1) != 0;

		public string tagName = "Player";

		public bool once;

		public UnityEngine.Events.UnityEvent onFinish;

		private void OnTriggerEnter(Collider other)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((UnityEngine.Object)(cutscene) == (UnityEngine.Object)(null) ? 5 : 0);
					break;
				case 1:
					if (!string.IsNullOrEmpty(tagName))
					{
						num = 2;
						break;
					}
					goto IL_00ad;
				case 2:
					if (((GameObject)(((UnityEngine.Component)(other)).gameObject)).tag != tagName)
					{
						return;
					}
					goto IL_00ad;
				case 5:
					UnityEngine.Debug.LogError(("Cutscene is not provided"), (UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject));
					return;
				case 0:
					if (checkSpecificTagOnly)
					{
						num = 1;
						break;
					}
					goto IL_00ad;
				case 4:
					{
						((Behaviour)(this)).enabled = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
						((Cutscene)(cutscene)).Play((startTime), (Action<Cutscene.StopMode>)((Action<Cutscene.StopMode>)((Cutscene.StopMode stopMode) =>
						{
							int num2 = 1;
							while (true)
							{
								switch (num2)
								{
								default:
									((UnityEngine.Events.UnityEvent)(onFinish)).Invoke();
									num2 = ((!once) ? 2 : 0);
									break;
								case 0:
									UnityEngine.Object.Destroy((UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject));
									return;
								case 2:
									((Behaviour)(this)).enabled = (((byte)(1))) != 0;
									return;
								}
							}
						})));
						return;
					}
					IL_00ad:
					num = 4;
					break;
				}
			}
		}

		private void Reset()
		{
			((Collider)(Slate.UnityObjectUtility.GetAddComponent<BoxCollider>((GameObject)(((UnityEngine.Component)(this)).gameObject)))).isTrigger = (((byte)(1))) != 0;
		}

		public static GameObject Create()
		{
			return ((UnityEngine.Component)(((GameObject)(new GameObject("Cutscene Trigger"))).AddComponent<PlayCutsceneOnTrigger>())).gameObject;
		}
	}
}
