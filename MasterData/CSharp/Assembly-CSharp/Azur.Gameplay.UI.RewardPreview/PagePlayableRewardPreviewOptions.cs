using System.Collections.Generic;
using UnityEngine.Events;

namespace Azur.Gameplay.UI.RewardPreview;

public class PagePlayableRewardPreviewOptions : UIOptions
{
	public uint lastScore;

	public bool useRewardTierForDoneCheck;

	public int completedRewardTier;

	public List<int> scoreThresholds;

	public string titleWordsKey;

	public string descWordsKey;

	public int rewardCount = 3;

	public List<string> rewardDescWordsKeys;

	public string rewardDescWordsKeyTemplate;

	public List<string> rewardIconPaths;

	public UnityAction onSubmitCallback;

	public UnityAction onCloseCallback;

	public bool showRewardBox = true;

	public override void OnReset()
	{
		base.OnReset();
		lastScore = 0u;
		useRewardTierForDoneCheck = false;
		completedRewardTier = 0;
		scoreThresholds = null;
		titleWordsKey = null;
		descWordsKey = null;
		rewardCount = 3;
		rewardDescWordsKeys = null;
		rewardDescWordsKeyTemplate = null;
		rewardIconPaths = null;
		onSubmitCallback = null;
		onCloseCallback = null;
		showRewardBox = true;
	}
}
