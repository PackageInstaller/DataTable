using System.Collections.Generic;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class LevelPlayMediaCtrl : LevelPlaySubBaseCtrl
{
	private int _curBgmCid;

	public LevelPlayMediaCtrl()
	{
		MsgDispatcher.AddListener<int>(MsgEventType.Level_NotifyCustomBgmChange, NotifyCustomBgmChange);
		MsgDispatcher.AddListener(MsgEventType.Level_TriggerAreaChanged, RefreshLevelBGMPlay);
	}

	public void NotifyCustomBgmChange(int bgmAudioCid)
	{
		if (regionCtrl.levelRegion.ChangeCustomBgm(bgmAudioCid))
		{
			RefreshLevelBGMPlay();
		}
	}

	public void RefreshLevelBGMPlay()
	{
		int customBgmCid = regionCtrl.levelRegion.customBgmCid;
		switch (customBgmCid)
		{
		case 0:
		{
			EntityParamArea currentAreaParam = regionCtrl.areaCtrl.currentAreaParam;
			if (currentAreaParam != null && currentAreaParam.bgmAudioCid > 0)
			{
				PlayBGM(currentAreaParam.bgmAudioCid);
				break;
			}
			IReadOnlyList<int> bgmAudioId = regionCtrl.cfgRegionPack.cfgScene.BgmAudioId;
			if (bgmAudioId.Count > 0)
			{
				PlayBGM(bgmAudioId);
			}
			else
			{
				StopBGM();
			}
			break;
		}
		case -1:
			StopBGM();
			break;
		default:
			PlayBGM(customBgmCid);
			break;
		}
	}

	private void PlayBGM(IReadOnlyList<int> audioCids)
	{
		int audioCid = ((GameScenePlayUtil.IsNight(regionCtrl.levelPlayCtrl.curTimeHour) && audioCids.Count > 1) ? audioCids.get_Item(1) : audioCids.get_Item(0));
		PlayBGM(audioCid);
	}

	private void PlayBGM(int audioCid)
	{
		if (_curBgmCid != audioCid)
		{
			int curBgmCid = _curBgmCid;
			_curBgmCid = audioCid;
			ManagerCenter.Audio.AddBgm(audioCid);
			if (curBgmCid != 0)
			{
				ManagerCenter.Audio.RemoveBgm(curBgmCid);
			}
		}
	}

	private void StopBGM()
	{
		if (_curBgmCid != 0)
		{
			int curBgmCid = _curBgmCid;
			_curBgmCid = 0;
			ManagerCenter.Audio.RemoveBgm(curBgmCid);
		}
	}

	protected override void OnModuleGameplayInit()
	{
	}

	protected override void OnSceneLoaded()
	{
		RefreshLevelBGMPlay();
	}

	protected override void OnDispose()
	{
		StopBGM();
		MsgDispatcher.RemoveListener<int>(MsgEventType.Level_NotifyCustomBgmChange, NotifyCustomBgmChange);
		MsgDispatcher.RemoveListener(MsgEventType.Level_TriggerAreaChanged, RefreshLevelBGMPlay);
	}
}
