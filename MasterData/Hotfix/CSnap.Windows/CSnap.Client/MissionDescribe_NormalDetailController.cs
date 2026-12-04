using CSnap.Core;
using CustomGamePlay;
using Entitas;
using TMPro;
using cfg.common;

namespace CSnap.Client;

public sealed class MissionDescribe_NormalDetailController : IResetable
{
	private TextMeshProUGUI mTextUI;

	private MissionDetailController mParentCtrl;

	private string mNormalDetailStr;

	public void InitMono(TextMeshProUGUI _textUI)
	{
		mTextUI = _textUI;
	}

	private void ResetMono()
	{
		mTextUI = null;
	}

	public void InitData(MissionDetailController _missionDetailController)
	{
		mParentCtrl = _missionDetailController;
	}

	private void ResetData()
	{
		mParentCtrl = null;
	}

	public void Reset()
	{
		ResetData();
		ResetMono();
		mNormalDetailStr = string.Empty;
	}

	public void ChangeMission(World _world, LevelMissionData _levelMissionData)
	{
		mNormalDetailStr = string.Empty;
		LevelMission levelMissionXls = _levelMissionData.LevelMissionXls;
		if (LocalizationManager.Instance.TryGetLanguage((ulong)levelMissionXls.MissionDesc.Value, out var value))
		{
			UIUtils.SetActive(mTextUI.gameObject, flag: true);
			if (_levelMissionData.GetAllTargetNum() == 0)
			{
				mTextUI.SetText(value);
				return;
			}
			mNormalDetailStr = value;
			RefreshMission(_world, _levelMissionData);
		}
		else
		{
			UIUtils.SetActive(mTextUI.gameObject, flag: false);
		}
	}

	public void RefreshMission(World _world, LevelMissionData _levelMissionData)
	{
		if (!string.IsNullOrEmpty(mNormalDetailStr))
		{
			mTextUI.SetText(string.Format(mNormalDetailStr, _levelMissionData.GetAllTargetNum() - _levelMissionData.GetAllCurNum()));
		}
	}
}
