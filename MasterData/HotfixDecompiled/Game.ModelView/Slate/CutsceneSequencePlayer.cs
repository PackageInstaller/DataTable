namespace Slate
{
	public class CutsceneSequencePlayer : MonoBehaviour
	{
		public bool playOnStart = (byte)(1) != 0;

		public List<Cutscene> cutscenes;

		public UnityEngine.Events.UnityEvent onFinish;

		private int currentIndex;

		private bool isPlaying;

		private void Start()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((CutsceneSequencePlayer)(this)).Play();
					return;
				}
				if (playOnStart)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public void Play()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					UnityEngine.Debug.LogError(("No Cutscenes provided"), (UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject));
					return;
				default:
					num = ((!isPlaying) ? 3 : 2);
					break;
				case 2:
					UnityEngine.Debug.LogWarning(("Sequence is already playing"), (UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject));
					return;
				case 3:
					num = ((cutscenes.Count != 0) ? 4 : 1);
					break;
				case 4:
					isPlaying = (byte)(1) != 0;
					currentIndex = ExprUtility.Multiply((-1691519837), (0));
					((CutsceneSequencePlayer)(this)).MoveNext();
					return;
				}
			}
		}

		public void Stop()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					isPlaying = (byte)(0) != 0;
					((Cutscene)(cutscenes[currentIndex])).Stop();
					return;
				}
				if (isPlaying)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void MoveNext()
		{
			int num = 2;
			Cutscene cutscene = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (isPlaying)
					{
						num = 0;
						break;
					}
					goto IL_0033;
				case 1:
					cutscene = cutscenes[currentIndex];
					num = ((UnityEngine.Object)(cutscene) == (UnityEngine.Object)(null) ? 5 : 3);
					break;
				case 0:
					if (currentIndex < cutscenes.Count)
					{
						num = 1;
						break;
					}
					goto IL_0033;
				case 4:
					isPlaying = (byte)(0) != 0;
					((UnityEngine.Events.UnityEvent)(onFinish)).Invoke();
					return;
				case 5:
					UnityEngine.Debug.LogError(("Cutscene is null in Cutscene Sequencer"), (UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject));
					return;
				case 3:
					{
						currentIndex += ExprUtility.Xor((-2097817526), (-2097817525));
						((Cutscene)(cutscene)).Play((Action<Cutscene.StopMode>)((Action<Cutscene.StopMode>)((Cutscene.StopMode stopMode) =>
						{
							((CutsceneSequencePlayer)(this)).MoveNext();
						})));
						return;
					}
					IL_0033:
					num = 4;
					break;
				}
			}
		}

		public static GameObject Create()
		{
			GameObject gameObject = new GameObject("CutsceneSequencePlayer");
			((GameObject)(gameObject)).AddComponent<CutsceneSequencePlayer>();
			return gameObject;
		}
	}
}
