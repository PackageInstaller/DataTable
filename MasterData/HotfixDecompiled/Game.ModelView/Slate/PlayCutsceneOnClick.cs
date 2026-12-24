namespace Slate
{
	[AddComponentMenu("SLATE/Play Cutscene On Click")]
	public class PlayCutsceneOnClick : MonoBehaviour
	{
		public Cutscene cutscene;

		public float startTime;

		public UnityEngine.Events.UnityEvent onFinish;

		private void OnMouseDown()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((UnityEngine.Object)(cutscene) == (UnityEngine.Object)(null) ? 2 : 1);
					break;
				case 2:
					UnityEngine.Debug.LogError(("Cutscene is not provided"), (UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject));
					return;
				case 1:
					((Cutscene)(cutscene)).Play((startTime), (Action<Cutscene.StopMode>)((Action<Cutscene.StopMode>)((Cutscene.StopMode stopMode) =>
					{
						((UnityEngine.Events.UnityEvent)(onFinish)).Invoke();
					})));
					return;
				}
			}
		}

		private void Reset()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((GameObject)(((UnityEngine.Component)(this)).gameObject)).AddComponent<BoxCollider>();
					return;
				}
				if ((UnityEngine.Object)(((UnityEngine.Component)(this)).GetComponent<Collider>()) == (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public static GameObject Create()
		{
			GameObject gameObject = GameObject.CreatePrimitive((PrimitiveType)(3));
			((UnityEngine.Object)(gameObject)).name = (string)("Cutscene Click Trigger");
			((GameObject)(gameObject)).AddComponent<PlayCutsceneOnClick>();
			return gameObject;
		}
	}
}
