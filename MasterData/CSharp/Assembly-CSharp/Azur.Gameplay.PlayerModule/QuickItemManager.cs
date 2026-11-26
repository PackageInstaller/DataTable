using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using UnityEngine;

namespace Azur.Gameplay.PlayerModule;

public class QuickItemManager : BasePlay<EQuickItemEvent>
{
	public enum EPageMainCityModuleHideReason
	{
		ShowModuleQuickItemBar,
		ShowPageQuickItemBag
	}

	private PageMainCity m_pageMainCity;

	private int m_refreshDelayTimeId = -1;

	private HashSet<EPageMainCityModuleHideReason> m_pageMainCityModuleHideReasonSet = new HashSet<EPageMainCityModuleHideReason>();

	private bool _isClickMainQuickItemBar;

	private readonly HashSet<ModuleQuickItemBar> m_shownQuickItemBars = new HashSet<ModuleQuickItemBar>();

	private bool m_isHasInitEvents;

	public const int QuickItemManagerSystemId = 1019;

	private Dictionary<int, Action<int>> m_itemType2UseItemActionDic;

	public bool isClickMainQuickItemBar
	{
		get
		{
			return _isClickMainQuickItemBar;
		}
		set
		{
			if (AzurWorld.QuickItemMgr.isQuickItemManagerSystemUnlock)
			{
				if (AzurWorld.PlayableUnitMgr.runningPlayableIds.Count > 0)
				{
					AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.Get("notice_task_disablesystemfunction", TDBaseTable<TDSystemUnlockTable, TDSystemUnlock, int>.GetData(1019).name.value));
				}
				else if (AzurWorld.StoryMgr.IsPlaying || AzurWorld.FreedomDialogMgr.IsPlayStoryFreedom())
				{
					AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.Get("notice_task_disablesystemfunction", TDBaseTable<TDSystemUnlockTable, TDSystemUnlock, int>.GetData(1019).name.value));
				}
				else
				{
					_isClickMainQuickItemBar = value;
				}
			}
		}
	}

	public bool isShowQuickItemBar => m_shownQuickItemBars.Count > 0;

	public bool isQuickItemManagerSystemUnlock => StoreManager.GetStore<SystemUnlockStore>()?.GetSystemIsOpen(1019) ?? false;

	public float useQuickItemCD { get; private set; } = 3f;

	public double lastUseQuickItemTime { get; private set; }

	public bool isWaitShowUseTip { get; private set; }

	protected override void OnCreate()
	{
		RegisterEvents();
		InitItemType2UseItemActionDic();
	}

	protected override void OnUpdate(float deltaTime)
	{
		OnUpdateClickQuickItemBar(deltaTime);
	}

	protected override void OnDispose()
	{
		m_pageMainCity = null;
		if (m_refreshDelayTimeId >= 0)
		{
			TimerMgr.instance.Stop(m_refreshDelayTimeId);
			m_refreshDelayTimeId = -1;
		}
		m_pageMainCityModuleHideReasonSet.Clear();
		m_pageMainCityModuleHideReasonSet = null;
		m_shownQuickItemBars.Clear();
		UnRegisterEvents();
		DisposeItemType2UseItemActionDic();
	}

	public void SetQuickItemBarShown(ModuleQuickItemBar quickItemBar, bool isShown)
	{
		if (quickItemBar != null)
		{
			if (isShown)
			{
				m_shownQuickItemBars.Add(quickItemBar);
			}
			else
			{
				m_shownQuickItemBars.Remove(quickItemBar);
			}
		}
	}

	private void RegisterEvents()
	{
		UIManager.RegisterEvent(EUIStatus.Showed, OnUIShowed);
	}

	private void UnRegisterEvents()
	{
		UIManager.UnregisterEvent(EUIStatus.Showed, OnUIShowed);
	}

	private void OnUIShowed(EUIStatus euiStatus, VarList varList)
	{
		if (varList.GetString(0) == "PageQuickItemBar")
		{
			(m_pageMainCity.moduleCtrl.GetSubModule("moduleQuickItemBar")?.script as ModuleQuickItemBar)?.HideSelf();
		}
	}

	public void AddPageMainCityModuleHideReason(EPageMainCityModuleHideReason reason)
	{
		m_pageMainCityModuleHideReasonSet.Add(reason);
		if (m_refreshDelayTimeId >= 0)
		{
			TimerMgr.instance.Stop(m_refreshDelayTimeId);
			m_refreshDelayTimeId = -1;
		}
		RefreshAllUIVisibilityRelatedQuickItem();
	}

	public void RemovePageMainCityModuleHideReason(EPageMainCityModuleHideReason reason, float refreshDelayTime = 0f)
	{
		m_pageMainCityModuleHideReasonSet.Remove(reason);
		if (m_refreshDelayTimeId >= 0)
		{
			TimerMgr.instance.Stop(m_refreshDelayTimeId);
			m_refreshDelayTimeId = -1;
		}
		if (refreshDelayTime == 0f)
		{
			RefreshAllUIVisibilityRelatedQuickItem();
			return;
		}
		m_refreshDelayTimeId = TimerMgr.instance.Once((float deltaTime) =>
		{
			RefreshAllUIVisibilityRelatedQuickItem();
		}, refreshDelayTime);
	}

	private void RefreshAllUIVisibilityRelatedQuickItem()
	{
		RefreshPageMainCityModuleVisibility();
		RefreshShortcutVisibility();
	}

	private void RefreshPageMainCityModuleVisibility()
	{
		m_pageMainCity = UIManager.GetPage("pageMainCity") as PageMainCity;
		if (m_pageMainCity != null && m_pageMainCity.moduleCtrl != null)
		{
			bool flag = m_pageMainCityModuleHideReasonSet.Count > 0;
			SetModuleVisibilityScale(m_pageMainCity.moduleCtrl.GetSubModule("modulePlayerHp"), flag);
			UISubModule subModule = m_pageMainCity.moduleCtrl.GetSubModule("moduleBattleControl");
			if (subModule != null && AppConfigManager.IsPcPlatformForUI)
			{
				SetModuleVisibilityScale(subModule, flag);
			}
			m_pageMainCity.moduleCtrl.GetSubModule("moduleStarHealing")?.obj.TrySetActive(!flag);
			UISubModule subModule2 = m_pageMainCity.moduleCtrl.GetSubModule("moduleQuickItemBarEntrance");
			if (subModule2?.obj != null)
			{
				PetCatchManager petCatchManagerMgr = AzurWorld.PetCatchManagerMgr;
				bool flag2 = petCatchManagerMgr != null && petCatchManagerMgr.GetRealTimePetCatchInstance()?.IsActive == true;
				subModule2.obj.TrySetActive(!flag && !flag2);
			}
			UISubModule subModule3 = m_pageMainCity.moduleCtrl.GetSubModule("moduleHero");
			if (subModule3?.script != null && subModule3.script is ModuleHero moduleHero)
			{
				moduleHero.SetHeroListFormationNodeVisible(!flag);
			}
			m_pageMainCity.GetBindComponent("LeftBottomLayout")?.gameObject.TrySetActive(!flag);
		}
	}

	private static void SetModuleVisibilityScale(UISubModule module, bool isHidden)
	{
		if (!(module?.obj == null))
		{
			Vector3 vector = (isHidden ? new Vector3(0f, 0f, 1f) : Vector3.one);
			if (module.hasCachedPos)
			{
				module.cachedScale = vector;
			}
			else
			{
				module.obj.transform.localScale = vector;
			}
		}
	}

	private void RefreshShortcutVisibility()
	{
		bool flag = m_pageMainCityModuleHideReasonSet.Count > 0;
		ModuleShortcutGuidePcUiPanelEventArgs arg = new ModuleShortcutGuidePcUiPanelEventArgs
		{
			m_shortcutGuidePcUiPanel = ShortcutGuidePcUIPanel.PageQuickItemBar
		};
		if (flag)
		{
			ExternalManager.DispatchEvent(EExternalEventType.ShortcutGuidePcShowUiPanel, arg);
		}
		else
		{
			ExternalManager.DispatchEvent(EExternalEventType.ShortcutGuidePcHideUiPanel, arg);
		}
	}

	private void OnUpdateClickQuickItemBar(float deltaTime)
	{
		if (!isClickMainQuickItemBar)
		{
			return;
		}
		if (!isQuickItemManagerSystemUnlock)
		{
			isClickMainQuickItemBar = false;
			return;
		}
		Page page = UIManager.GetPage("pageBattlePetCatch");
		if (page != null && page.isShowed)
		{
			OnClickMainQuickItemBarInPageBattlePetCatch();
		}
		else
		{
			OnClickMainQuickItemBarInPageMainCity();
		}
		isClickMainQuickItemBar = false;
	}

	private void OnClickMainQuickItemBarInPageBattlePetCatch()
	{
		Page page = UIManager.GetPage("PageQuickItemBar");
		bool flag = page == null || !page.isShowed;
		if (!flag)
		{
			UIManager.Close("PageQuickItemBar");
		}
		else
		{
			AddPageMainCityModuleHideReason(EPageMainCityModuleHideReason.ShowModuleQuickItemBar);
			UIManager.Open("PageQuickItemBar");
		}
		VarList args = VarList.Get() < flag;
		Dispatch(EQuickItemEvent.QuickItemBarShowOrHide, args);
	}

	private void OnClickMainQuickItemBarInPageMainCity()
	{
		m_pageMainCity = UIManager.GetPage("pageMainCity") as PageMainCity;
		if (m_pageMainCity == null)
		{
			MJLog.LogError("[快捷道具栏] no pageMainCity", ELogModule.Home);
			return;
		}
		if (!(m_pageMainCity.moduleCtrl.GetSubModule("moduleQuickItemBar")?.script is ModuleQuickItemBar moduleQuickItemBar))
		{
			MJLog.LogError("[快捷道具栏] pageMainCity 没有 ModuleQuickItemBar", ELogModule.Home);
			return;
		}
		bool flag = !moduleQuickItemBar.isShow;
		if (flag)
		{
			moduleQuickItemBar.ShowSelf();
		}
		else
		{
			moduleQuickItemBar.HideSelf();
		}
		VarList args = VarList.Get() < flag;
		Dispatch(EQuickItemEvent.QuickItemBarShowOrHide, args);
	}

	private void InitItemType2UseItemActionDic()
	{
		m_itemType2UseItemActionDic = new Dictionary<int, Action<int>>();
		m_itemType2UseItemActionDic.Add(180, UseScanItem);
		m_itemType2UseItemActionDic.Add(355, UseFoodItem);
		lastUseQuickItemTime = TimeUtility.NowServer;
	}

	private void DisposeItemType2UseItemActionDic()
	{
		m_itemType2UseItemActionDic?.Clear();
		m_itemType2UseItemActionDic = null;
		lastUseQuickItemTime = TimeUtility.NowServer;
	}

	public void UseQuickItem(int itemType, int itemId)
	{
		double nowServer = TimeUtility.NowServer;
		if (nowServer - lastUseQuickItemTime < (double)useQuickItemCD)
		{
			if (!isWaitShowUseTip)
			{
				WorldAdapter.ShowFlyMsg("ui_notice_quickItemBar_cd", isWordsKey: true);
			}
			return;
		}
		lastUseQuickItemTime = nowServer;
		if (m_itemType2UseItemActionDic.ContainsKey(itemType))
		{
			m_itemType2UseItemActionDic.get_Item(itemType)?.Invoke(itemId);
			return;
		}
		AzurWorld.BagMgr.UseBagItem_QuickItemBar(itemId, 0uL, () =>
		{
			ShowUseTipAndEffect(itemId);
		});
	}

	private void UseScanItem(int itemId)
	{
		if (UIManager.GetPage("pageBattlePetCatch") is PageBattlePetCatch pageBattlePetCatch)
		{
			pageBattlePetCatch.onQuickItemBarUseScanItem(itemId);
			return;
		}
		AzurWorld.BagMgr.UseBagItem_QuickItemBar(itemId, 0uL, () =>
		{
			ShowUseTipAndEffect(itemId);
		});
	}

	private void UseFoodItem(int itemId)
	{
		Page page = UIManager.GetPage("pageBattlePetCatch");
		if (page == null)
		{
			AzurWorld.BagMgr.UseBagItem_QuickItemBar(itemId, 0uL, () =>
			{
				ShowUseTipAndEffect(itemId);
			});
		}
		else if (itemId == 355301)
		{
			if (page is PageBattlePetCatch pageBattlePetCatch)
			{
				pageBattlePetCatch.onQuickItemBarUseMercyMealItem();
			}
		}
		else if (itemId == 355302)
		{
			if (page is PageBattlePetCatch pageBattlePetCatch2)
			{
				pageBattlePetCatch2.onQuickItemBarUseLuckyMealItem();
			}
		}
		else
		{
			AzurWorld.BagMgr.UseBagItem_QuickItemBar(itemId, 0uL, () =>
			{
				ShowUseTipAndEffect(itemId);
			});
		}
	}

	private void ShowUseTipAndEffect(int itemId)
	{
		ShowUseEffect(itemId);
		ShowUseTip(itemId);
		PlayEffectAudio(itemId);
	}

	private void ShowUseEffect(int itemId)
	{
		int effectType = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(itemId).effectType;
		if (effectType <= 0)
		{
			return;
		}
		TDMediaPack mediaPack = TDMediaPackTable.GetMediaPack($"pre_hero_quickbar_use{effectType}");
		if (mediaPack == null)
		{
			MJLog.LogError("[快捷道具栏] media_pack 表查找失败", ELogModule.Home);
			return;
		}
		string text = mediaPack.vfxPrefab.SafeGetDataSlient(0, "");
		AliveEntity entity = EntityManager.ControllingEntity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			MJLog.LogError("[快捷道具栏] aliveEntity获取失败", ELogModule.Home);
			return;
		}
		using EffectTransmitArgs effectTransmitArgs = ClassManager.Get<EffectTransmitArgs>();
		effectTransmitArgs.id = EffectManager.GetEffectId();
		effectTransmitArgs.effectSourceInfo = EffectSourceInfo.Create(EffectSourceType.Normal);
		effectTransmitArgs.bindPoint = "Global";
		effectTransmitArgs.bindType = EEffectBindType.Local;
		effectTransmitArgs.duration = 2000;
		effectTransmitArgs.path = text;
		effectTransmitArgs.resourceId = text.GetHashCode();
		effectTransmitArgs.freezeRotX = true;
		effectTransmitArgs.freezeRotY = true;
		effectTransmitArgs.freezeRotZ = true;
		effectTransmitArgs.effectType = EffectType.Normal;
		effectTransmitArgs.startFrame = 0;
		effectTransmitArgs.bindTarget = EEffectBindTarget.Self;
		effectTransmitArgs.rotateType = EEffectRotateType.BindPoint;
		effectTransmitArgs.scale = Vector3.one;
		effectTransmitArgs.manualUpdate = false;
		entity.Transmit(ETransmitType.CreateEffect, effectTransmitArgs);
	}

	private void ShowUseTip(int itemId)
	{
		isWaitShowUseTip = true;
		float dataByDefaultFloat = TDGameTable.GetDataByDefaultFloat("EFFECT_TO_TIP_INTERVAL_SEC", 0.75f);
		TimerMgr.instance.Once((float deltaTime) =>
		{
			string value = TDBaseTable<TDQuickbarItemTable, TDQuickbarItem, int>.GetData(itemId).quickBarTipsText.value;
			if (!string.IsNullOrEmpty(value))
			{
				WorldAdapter.ShowFlyMsg(value);
				isWaitShowUseTip = false;
			}
		}, dataByDefaultFloat);
	}

	private void PlayEffectAudio(int itemId)
	{
		int effectType = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(itemId).effectType;
		if (effectType > 0)
		{
			PlayAudio(effectType switch
			{
				1 => "Play_SFX_System_HotBar_Red", 
				2 => "Play_SFX_System_HotBar_Blue", 
				3 => "Play_SFX_System_HotBar_White", 
				_ => null, 
			});
		}
	}

	public void PlayAudio(string audioKey)
	{
		OnPlayAudio(audioKey);
	}

	private void OnPlayAudio(string audioKey)
	{
		if (!string.IsNullOrEmpty(audioKey))
		{
			AudioManager.Play(audioKey);
		}
	}
}
