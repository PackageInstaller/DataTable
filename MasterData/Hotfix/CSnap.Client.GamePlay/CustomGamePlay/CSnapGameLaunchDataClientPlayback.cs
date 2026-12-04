using System;
using CSnap.Gameplay;
using UnityEngine;

namespace CustomGamePlay;

[Serializable]
[RequireComponent(typeof(CSnapGameFrameworkClient))]
public class CSnapGameLaunchDataClientPlayback : MonoBehaviour
{
	public string PlaybackFilePath = "";

	private void Awake()
	{
		GameRecordUtil.RecordFilePath = PlaybackFilePath;
	}

	public void SetFilePath(string newPath)
	{
		PlaybackFilePath = newPath;
		GameRecordUtil.RecordFilePath = PlaybackFilePath;
	}
}
