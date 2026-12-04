using Cysharp.Threading.Tasks;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

internal class FindObjTask
{
	public AutoResetUniTaskCompletionSource<GameObject> ts { get; set; }

	public string path { get; set; }

	public float startTime { get; set; }

	public float pauseStartTime { get; set; }

	public float pausedDuration { get; set; }

	public bool isPausedByStory { get; set; }
}
