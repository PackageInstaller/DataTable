using System;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Tools;

[Serializable]
public class VideoPlayPlayable : PlayableBehaviour
{
	private const string VIDEO_DIR = "AVProVideoSamples/";

	private const string FILE_EXT = ".mp4";

	private const float TIME_SYNC_THRESHOLD = 500f;

	public string videoPath = "BigBuckBunny_360p30";

	private Texture playerTex;

	private bool isPlaying;

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		base.ProcessFrame(playable, info, playerData);
		float time = (float)playable.GetTime();
		TempSyncVideo(time);
		if (!isPlaying)
		{
			OpenUI();
		}
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		base.OnBehaviourPause(playable, info);
		DestroyVideoControl();
	}

	private void TempSyncVideo(float time)
	{
	}

	public static string GetFullVideoPath(string shortPath)
	{
		return "AVProVideoSamples/" + shortPath + ".mp4";
	}

	private void CreateVideoControl()
	{
	}

	private void DestroyVideoControl()
	{
		CloseUI();
	}

	private void OpenUI()
	{
		isPlaying = true;
	}

	private void CloseUI()
	{
		isPlaying = false;
	}

	public override void OnGraphStop(Playable playable)
	{
		base.OnGraphStop(playable);
		CloseUI();
	}

	public override void OnPlayableDestroy(Playable playable)
	{
		base.OnPlayableDestroy(playable);
		DestroyVideoControl();
	}
}
