using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class MainCityMediaCtrl : MainCityControllerBase
{
	private int _curBgmCid;

	public void RefreshLevelBGMPlay()
	{
		IReadOnlyList<int> bgmAudioId = regionCtrl.cfgScene.BgmAudioId;
		if (bgmAudioId.Count > 0)
		{
			PlayBGM(bgmAudioId);
		}
		else
		{
			StopBGM();
		}
	}

	private void PlayBGM(IReadOnlyList<int> audioCids)
	{
		int num = ((GameScenePlayUtil.IsNight(Singleton<MainCityModule>.Instance.curDisplayTimeHour) && audioCids.Count > 1) ? audioCids.get_Item(1) : audioCids.get_Item(0));
		if (_curBgmCid != num)
		{
			int curBgmCid = _curBgmCid;
			_curBgmCid = num;
			ManagerCenter.Audio.AddBgm(num);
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
	}
}
