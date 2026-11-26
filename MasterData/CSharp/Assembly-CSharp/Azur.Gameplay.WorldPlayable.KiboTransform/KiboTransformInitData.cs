using System;
using System.Collections.Generic;
using Azur.Gameplay.PlayTimer;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.WorldPlayable.KiboTransform;

public struct KiboTransformInitData
{
	public int monsterId;

	public EPlayTimerMode timerMode;

	public int challengeTime;

	public int warningTime;

	public int maxGoals;

	public string challengeWordsKey;

	public string challengeTargetCond;

	public float showTargetUIDelay;

	public int cameraType;

	public string outlinePrefabPath;

	public string sfxSpeedUp;

	public string sfxWin;

	public List<int> chestCounts;

	public ESegmentRewardsMode segmentRewardsMode;

	public bool isInitCompleted;

	public string playAudioName;

	public Func<Vector3> getRestartPosition;

	public Action onCameraShow;

	public Action onSuccess;

	public Action onStop;

	public Action onFinish;

	public Action<EntityHandle> onSeedHit;

	public Action<int> onScoreChanged;
}
