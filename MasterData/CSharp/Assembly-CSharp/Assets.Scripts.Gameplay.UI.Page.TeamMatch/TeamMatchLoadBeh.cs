using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.UI;
using Gameplay.Manager.UIManager;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using UnityEngine;

namespace Assets.Scripts.Gameplay.UI.Page.TeamMatch;

public class TeamMatchLoadBeh : ITeamMatchModuleBeh
{
	private TeamMatchDataBeh m_dataBeh;

	private ModuleMultipleSlider m_gbLoad;

	public ModuleBehType BehType => ModuleBehType.Load;

	public TeamMatchLoadBeh(TeamMatchDataBeh dataBeh)
	{
		m_dataBeh = dataBeh;
	}

	public void Destroy()
	{
		SetTeamMatchLoadingWeather(active: true);
	}

	public void Enter()
	{
		SetTeamMatchLoadingWeather(active: false);
		ShowNode(isShow: true);
		m_gbLoad.gameObject.GetComponent<Animation>().Stop();
		m_gbLoad.gameObject.GetComponent<Animation>().Play();
		EventAdapter<TeamMatchEvents>.instance.Listen(TeamMatchEvents.LoadRatioUpdate, OnLoadRatioUpdate);
		OnLoadRatioUpdate(TeamMatchEvents.LoadRatioUpdate, VarList.Get().AddFloat(0f));
	}

	public void Exit()
	{
		ShowNode(isShow: false);
		EventAdapter<TeamMatchEvents>.instance.Cancel(TeamMatchEvents.LoadRatioUpdate, OnLoadRatioUpdate);
		SetTeamMatchLoadingWeather(active: true);
	}

	private void SetTeamMatchLoadingWeather(bool active)
	{
		AzurWorld.visbleMgr.SetWeatherActive(active, VisibleConst.EWeatherHideReason.TeamMatchLoading);
	}

	public void ShowNode(bool isShow)
	{
		m_gbLoad.gameObject.SetActive(isShow);
	}

	public void InitUI(ModuleMultipleSlider gbLoad)
	{
		m_gbLoad = gbLoad;
	}

	private void OnLoadRatioUpdate(TeamMatchEvents eventEnum, VarList param)
	{
		m_gbLoad.SetRatio(param.GetFloat(0), OnPlayEnd);
	}

	private void OnPlayEnd()
	{
		UIManager.Close("PageMultipleTeam");
		SetTeamMatchLoadingWeather(active: true);
		TimerMgr.instance.Once((float _) =>
		{
			PageMainCityOptions pageMainCityOptions = ClassManager.Get<PageMainCityOptions>();
			pageMainCityOptions.delayOpen = true;
			UIManager.OpenRoot(UIPageName.pageMainCity, pageMainCityOptions);
			ExternalManager.DispatchEvent(EExternalEventType.ChallengeEnter);
			UIManager.Open(UIPageName.pageChallengeMain, null, (bool r) =>
			{
				EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnChallengeTargetOpen);
			});
		}, 0.5f);
	}

	public int GetTime()
	{
		return 0;
	}

	public void SecoUpdate(int value)
	{
	}
}
