#define LOG_PUBLISH
using CSnap.Core;
using CSnap.Gameplay;
using CustomGamePlay;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class MissionTitleController : MonoBehaviour
{
	[Header("任务类型图标")]
	public Image MissionIcon;

	[Header("任务标题")]
	public TextMeshProUGUI MissionTitle;

	[Header("任务奖励组")]
	public Image MissionRewardPar;

	[Header("任务奖励文本")]
	public TextMeshProUGUI MissionReward;

	private MissionDescribe_SingleMissionController mParentCtrl;

	private LevelMissionData mLevelMissionData;

	private LevelMission mLeveLMissionXls;

	public void Init(MissionDescribe_SingleMissionController _singleMissionController, LevelMissionData _levelMissionData)
	{
		Clear();
		if (_levelMissionData != null)
		{
			LevelMission levelMissionXls = _levelMissionData.LevelMissionXls;
			if (levelMissionXls != null)
			{
				mParentCtrl = _singleMissionController;
				mLevelMissionData = _levelMissionData;
				mLeveLMissionXls = levelMissionXls;
				ShowMissionName();
				ShowMissionReward();
				ShowMissionIcon();
			}
		}
	}

	private void ShowMissionName()
	{
		if (!mLeveLMissionXls.Desc.HasValue)
		{
			Log.Error($"[LevelMission]任务没有配置标题！！！MissionId:[{mLevelMissionData.Id}]");
			MissionTitle.SetText(string.Empty);
		}
		else
		{
			LocalizationManager.Instance.TryGetLanguage((ulong)mLeveLMissionXls.Desc.Value, out var value);
			MissionTitle.SetText(value);
		}
	}

	private void ShowMissionReward()
	{
		if (mLeveLMissionXls.MissionDropType.Count > 0 && mLeveLMissionXls.MissionDropType.get_Item(0) != -1 && mLeveLMissionXls.MissionDropNum.Count > 0 && mLeveLMissionXls.MissionDropNum.get_Item(0).Count > 0)
		{
			MissionRewardPar.gameObject.SetActive(value: true);
			int value = mLeveLMissionXls.MissionDropNum.get_Item(0).get_Item(0);
			MissionReward.text = IntToStringCache.ToStringCached(value);
		}
		else
		{
			MissionRewardPar.gameObject.SetActive(value: false);
			MissionReward.text = string.Empty;
		}
	}

	private void ShowMissionIcon()
	{
		LevelMissionNavigation navigationXls = mLevelMissionData.SuccessConditionList.get_Item(0).ConditionBaseList.get_Item(0).NavigationXls;
		if (navigationXls == null || navigationXls.Icon == null || navigationXls.Icon.Count == 0 || string.IsNullOrEmpty(navigationXls.Icon.get_Item(0)))
		{
			MissionIcon.gameObject.SetActive(value: false);
			return;
		}
		Sprite sprite = AssetFacade4Battle.LoadSprite(navigationXls.Icon.get_Item(0));
		if (null == sprite)
		{
			MissionIcon.gameObject.SetActive(value: false);
			return;
		}
		MissionIcon.gameObject.SetActive(value: true);
		MissionIcon.sprite = sprite;
	}

	public void Clear()
	{
		mLevelMissionData = null;
		mLeveLMissionXls = null;
		mParentCtrl = null;
	}
}
