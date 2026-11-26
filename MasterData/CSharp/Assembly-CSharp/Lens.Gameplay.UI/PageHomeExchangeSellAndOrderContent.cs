using System;
using Azur.Gameplay;
using Azur.Gameplay.Timeline;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.UI;

[CSPage("PageHomeExchangeSellAndOrderContent")]
public class PageHomeExchangeSellAndOrderContent : Page
{
	public enum PageType
	{
		Exchange,
		Order
	}

	public class Exchange_uiTimelineState
	{
		public const string Front = "Front";

		public const string Back = "Back";

		public const string None = "None";

		public const string FinishOrder = "FinishOrder";
	}

	public static readonly string PageName = "PageHomeExchangeSellAndOrderContent";

	private const string ScenePath = "Assets/ResourcesAssets/Program/UIScene/Standlone/HomeExchange/pre_home_exchange_ui_01.prefab";

	private const string MobileScenePath = "Assets/ResourcesAssets/Program/UIScene/Mobile/HomeExchange/pre_home_exchange_ui_01.prefab";

	private bool _inited;

	private HomeExchangeScene _scene;

	private TimelineModule _timeline;

	public override void Created()
	{
		_timeline = AddModule<TimelineModule>(this);
		string initState = "Back";
		PageHomeExchangeOption pageHomeExchangeOption = ClassManager.Get<PageHomeExchangeOption>();
		pageHomeExchangeOption.ContentPage = this;
		if (options == null)
		{
			UIManager.Open(PageHomeExchangeSell.PageName, pageHomeExchangeOption);
		}
		else if (options is PageHomeExchangeSellAndOrderOption { pageType: var pageType })
		{
			switch (pageType)
			{
			case PageType.Exchange:
				UIManager.Open(PageHomeExchangeSell.PageName, pageHomeExchangeOption);
				break;
			case PageType.Order:
				UIManager.Open(PageHomeExchangeOrder.PageName, pageHomeExchangeOption);
				initState = "Front";
				break;
			}
		}
		else
		{
			UIManager.Open(PageHomeExchangeSell.PageName, pageHomeExchangeOption);
		}
		string scenePath = (AppConfigManager.IsMobilePlatformForUI ? "Assets/ResourcesAssets/Program/UIScene/Mobile/HomeExchange/pre_home_exchange_ui_01.prefab" : "Assets/ResourcesAssets/Program/UIScene/Standlone/HomeExchange/pre_home_exchange_ui_01.prefab");
		_inited = false;
		_timeline.InitTimeline(new InitLoadParams
		{
			TimelinePath = "Assets/ResourcesAssets/Timeline/UI/Exchange/ui_scene/700008",
			StateConfigPath = "UI/Exchange/ui_scene/700008/timeline_exchange_ui_stateMachine.asset",
			InitState = initState,
			ScenePath = scenePath,
			MainActor = new ActorLoadSpec
			{
				AssetType = EAssetType.Actor,
				UnitId = 101003
			}
		}, OnTimelineLoaded);
		_timeline.TimelineNextStateResolver = GetNextTimelineState;
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		UISceneManager.SetSceneVisible();
		UISceneManager.SetUISceneEntryType(EUISceneType.HomeExchangeShop);
	}

	public override void OnClose()
	{
		base.OnClose();
		UIManager.Close(PageHomeExchangeSell.PageName);
		UIManager.Close(PageHomeExchangeOrder.PageName);
		_timeline?.Destroy();
		UISceneManager.SetSceneVisible();
	}

	public override void OnShow()
	{
		base.OnShow();
		UISceneManager.SetSceneVisible();
		UISceneManager.SetUISceneEntryType(EUISceneType.HomeExchangeShop);
	}

	public override void OnHide()
	{
		base.OnHide();
		UISceneManager.SetSceneVisible();
	}

	public void PlayTimeline(string state)
	{
		if (_inited)
		{
			_timeline.Play(state);
		}
	}

	public bool IsPlayingFinishOrder()
	{
		return _timeline.CurClipName.Equals("uifinish", StringComparison.Ordinal);
	}

	private void OnTimelineLoaded()
	{
		_timeline.SetRootPosition(new Vector3(400f, 0f, 400f));
		if (_timeline.SceneObj != null)
		{
			RealWeatherController componentInChildren = _timeline.SceneObj.GetComponentInChildren<RealWeatherController>();
			if (componentInChildren != null)
			{
				componentInChildren.SetTime(GameTime.GetSceneTimeOfDay());
			}
		}
		if (options == null)
		{
			_timeline.Play("Back");
		}
		else if (options is PageHomeExchangeSellAndOrderOption { pageType: var pageType })
		{
			switch (pageType)
			{
			case PageType.Exchange:
				_timeline.Play("Back");
				break;
			case PageType.Order:
				_timeline.Play("Front");
				break;
			}
		}
		else
		{
			_timeline.Play("Back");
		}
		TryCloseCutinAfterLoad();
		_inited = true;
	}

	private void TryCloseCutinAfterLoad()
	{
		UIManager.CloseCutin();
	}

	private string GetNextTimelineState(string state, string clipName)
	{
		if (clipName == "uifinish")
		{
			return "Front";
		}
		return null;
	}

	public void ClosePage()
	{
		UIManager.Close(PageName);
	}
}
