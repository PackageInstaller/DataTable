using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.UI;
using CriWare;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.UI;

public class GachaShowOptions
{
	public string timelinePath;

	public Transform timelineRoot;

	public Transform videoRoot;

	public int rarity;

	public List<int> rarityOrder;

	public bool isTen;

	public bool isObtainMode;

	public Action<PlayableDirector> onTimelinLoaded;

	public Action onTimelinePlayEnd;

	public Action onShowStaticResult;

	public Action onShowUI;

	public Action<bool> showSkip;

	public Action<bool> showMask;

	public CriManaMovieMaterial criManaMovieControllerForUI;

	public ModuleVideoLines moduleVideoLines;

	public UIEntity uIEntity;

	public string videoPath;

	public int itemId;

	public int itemType;

	public string videoSoundPath;

	public int videoLength;

	public string videoBgmSoundPath;

	public bool isBlueGoldUpgrad;

	public bool isPurpleGoldUpgrad;

	public AudioSourceWrap runtimeVideoSoundWrap;

	public AudioSourceWrap runtimeVideoBgmSoundWrap;

	public void Reset()
	{
		videoPath = null;
		itemId = 0;
		itemType = 0;
		videoSoundPath = null;
		videoLength = 0;
		videoBgmSoundPath = null;
		runtimeVideoSoundWrap.ManualFree();
		runtimeVideoBgmSoundWrap.ManualFree();
	}
}
