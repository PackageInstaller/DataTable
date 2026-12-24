namespace Slate
{
	[AddComponentMenu("SLATE/Play Cutscene On Start")]
	public class PlayCutsceneOnStart : MonoBehaviour
	{
		public Cutscene cutscene;

		public float startTime;

		public UnityEngine.Events.UnityEvent onFinish;

		private void Start()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					UnityEngine.Debug.LogError(("Cutscene is not provided"), (UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject));
					return;
				default:
					num = ((!(UnityEngine.Object)(cutscene) == (UnityEngine.Object)(null)) ? 1 : 2);
					break;
				case 1:
					((Cutscene)(cutscene)).Play((startTime), (Action<Cutscene.StopMode>)((Action<Cutscene.StopMode>)((Cutscene.StopMode stopMode) =>
					{
						((UnityEngine.Events.UnityEvent)(onFinish)).Invoke();
					})));
					return;
				}
			}
		}

		public static GameObject Create()
		{
			return ((UnityEngine.Component)(((GameObject)(new GameObject("Cutscene Starter"))).AddComponent<PlayCutsceneOnStart>())).gameObject;
		}
	}
}
