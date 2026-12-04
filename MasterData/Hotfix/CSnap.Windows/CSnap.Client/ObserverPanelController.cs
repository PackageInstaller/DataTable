#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using Entitas;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using cfg.common;

namespace CSnap.Client;

public class ObserverPanelController : ABattlePanelController
{
	private MonoObserverPanelController _monoData;

	private List<uint> playerList;

	private List<string> playerNameList;

	private bool init;

	private int currentObserverIndex;

	private BattleResurrectedTimeLeftItemView _resurrectedTimeLeftItemView;

	private InGameBtnStoreItemView _inGameBtnStoreItemView;

	[Header("观战面板打开倒计时在gameConst表中的key")]
	public int ObserverDelayTimeKey = 60007;

	private uint observerTimerHandle;

	private bool needUpdateResurrectedItemView;

	[Header("切换观战对象CD")]
	public float defaultChangeObserverCdTime = 0.3f;

	private float _changeObserverCdTime;

	protected override void OnOpen()
	{
		base.OnOpen();
		HideAllBtn();
		init = false;
		_changeObserverCdTime = 0f;
		playerList = CollectionPool<List<uint>, uint>.Get();
		playerNameList = CollectionPool<List<string>, string>.Get();
		MonoSingleton<UIViewManager>.Instance.SetHudState(HudState.Observing, value: true);
		AddUpdate();
		InitPlayerList();
		if (playerList.Count <= 0)
		{
			OpenStoreAndResurrected();
			CloseObserver();
		}
		else
		{
			CheckObserverDelay();
		}
	}

	public override void OnBattleUIShutDown()
	{
		base.OnBattleUIShutDown();
		PostProcessUtils.RestoreVolumeColorSaturation();
		PostProcessUtils.RestoreVolumeVignette();
	}

	protected override void OnClose()
	{
		if (observerTimerHandle != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(observerTimerHandle);
			observerTimerHandle = 0u;
		}
		RemoveUpdate();
		MonoSingleton<UIViewManager>.Instance.SetHudState(HudState.Observing, value: false);
		if (playerList != null)
		{
			CollectionPool<List<uint>, uint>.Release(playerList);
			playerList = null;
		}
		else
		{
			Log.Error("[UI]ObserverPanel OnClose PlayerList is null");
		}
		if (playerNameList != null)
		{
			CollectionPool<List<string>, string>.Release(playerNameList);
			playerNameList = null;
		}
		else
		{
			Log.Error("[UI]ObserverPanel OnClose PlayerNameList is null");
		}
		base.OnClose();
	}

	protected override void OnShow()
	{
		(m_UIBattleWorld ?? MonoSingleton<UIViewManager>.Instance.GetWorld())?.GetService<IMessageSystem>("MessageService")?.AddListenerCB<uint, uint>(40020u, OpenResurrected);
	}

	protected override void OnHide()
	{
		(m_UIBattleWorld ?? MonoSingleton<UIViewManager>.Instance.GetWorld())?.GetService<IMessageSystem>("MessageService")?.RemoveListenerCB<uint, uint>(40020u, OpenResurrected);
	}

	protected override void OnBattleUpdate()
	{
		if (_changeObserverCdTime > 0f)
		{
			_changeObserverCdTime -= Time.deltaTime;
		}
		if (needUpdateResurrectedItemView && _resurrectedTimeLeftItemView != null)
		{
			_resurrectedTimeLeftItemView.CheckEntityDeath();
		}
	}

	private void OnBtnExitObserverClick()
	{
	}

	private void OnChangeToNextPlayer()
	{
		if (init && playerList.Count != 0 && !(_changeObserverCdTime > 0f))
		{
			int num = currentObserverIndex;
			num = ((num < playerList.Count - 1) ? (num + 1) : 0);
			OnObserverTargetChanged(num);
		}
	}

	private void OnChangeToPreviousPlayer()
	{
		if (init && playerList.Count != 0 && !(_changeObserverCdTime > 0f))
		{
			int num = currentObserverIndex;
			num = ((num <= 0) ? (playerList.Count - 1) : (num - 1));
			OnObserverTargetChanged(num);
		}
	}

	private void InitPlayerList()
	{
		World world = m_UIBattleWorld ?? MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world == null)
		{
			return;
		}
		List<Entity> allTeammatePlayersWithoutLocalPlayer = TeamUtils.GetAllTeammatePlayersWithoutLocalPlayer(world);
		if (allTeammatePlayersWithoutLocalPlayer != null && allTeammatePlayersWithoutLocalPlayer.Count > 0)
		{
			for (int i = 0; i < allTeammatePlayersWithoutLocalPlayer.Count; i++)
			{
				playerList.Add(allTeammatePlayersWithoutLocalPlayer.get_Item(i).ID);
				PlayerPropertyAvartarComponent component = allTeammatePlayersWithoutLocalPlayer.get_Item(i).GetComponent<PlayerPropertyAvartarComponent, Game>();
				if (component == null)
				{
					playerNameList.Add("");
					continue;
				}
				string playerName = component.PlayerName;
				playerNameList.Add(playerName);
			}
			init = true;
		}
		if (allTeammatePlayersWithoutLocalPlayer != null)
		{
			CollectionPool<List<Entity>, Entity>.Release(allTeammatePlayersWithoutLocalPlayer);
		}
	}

	private void OnObserverTargetChanged(int newIndex)
	{
		if (!init || playerList.Count == 0)
		{
			return;
		}
		if (newIndex >= playerList.Count || newIndex < 0)
		{
			Log.Error($"[UI][ObserverPanelController]newIndex {newIndex}越界,PlayerListCount:{playerList.Count}");
			return;
		}
		currentObserverIndex = newIndex;
		uint num = playerList.get_Item(newIndex);
		World world = m_UIBattleWorld ?? MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world == null)
		{
			return;
		}
		Entity entity = world.GetEntity(num);
		if (entity == null)
		{
			Log.Error($"[UI][ObserverPanelController]无法获取到{num}");
			return;
		}
		Entity currentRoleEntity = PawnUtil.GetCurrentRoleEntity(world, entity);
		if (currentRoleEntity == null)
		{
			Log.Error($"[UI][ObserverPanelController]无法获取到{num}的roleEntity");
		}
		else if (CameraUtil.SetCameraOwnerEntity(world, currentRoleEntity.ID))
		{
			if (_monoData != null && _monoData.txtCurrentObservedPlayerName != null)
			{
				_monoData.txtCurrentObservedPlayerName.text = playerNameList.get_Item(newIndex);
			}
			_changeObserverCdTime = defaultChangeObserverCdTime;
		}
	}

	private void CheckObserverDelay()
	{
		World world = m_UIBattleWorld ?? MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world == null)
		{
			return;
		}
		List<Entity> allTeammatePlayersWithoutLocalPlayer = TeamUtils.GetAllTeammatePlayersWithoutLocalPlayer(world);
		if (allTeammatePlayersWithoutLocalPlayer != null && allTeammatePlayersWithoutLocalPlayer.Count >= 1)
		{
			GameConst gameConst = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbGameConst.Get(ObserverDelayTimeKey);
			float num = 4f;
			if (gameConst != null)
			{
				num = gameConst.FloatData;
			}
			else
			{
				Log.Error($"GameConst表中未找到观战倒计时配置项{ObserverDelayTimeKey},使用默认配置{num}");
			}
			observerTimerHandle = MonoSingleton<TimerManager>.Instance.AddTimer(OpenObserver, num);
		}
		if (allTeammatePlayersWithoutLocalPlayer != null)
		{
			CollectionPool<List<Entity>, Entity>.Release(allTeammatePlayersWithoutLocalPlayer);
		}
	}

	private void OpenStoreAndResurrected()
	{
		OpenResurrected(0u, 0u);
	}

	private void OpenResurrected(uint entityId, uint cost)
	{
		needUpdateResurrectedItemView = true;
		if (!(_resurrectedTimeLeftItemView == null))
		{
			if (_resurrectedTimeLeftItemView.gameObject.activeSelf)
			{
				_resurrectedTimeLeftItemView.ShowResurrectBtn();
			}
			else
			{
				_resurrectedTimeLeftItemView.Show();
			}
			_resurrectedTimeLeftItemView.CheckEntityDeath();
		}
	}

	private void CloseObserver()
	{
		if (!(_monoData == null))
		{
			if (_monoData.transObserverGroup != null)
			{
				UIUtils.SetActive(_monoData.transObserverGroup.gameObject, flag: false);
			}
			if (_monoData.btnChangeL != null)
			{
				UIUtils.SetActive(_monoData.btnChangeL.gameObject, flag: false);
			}
			if (_monoData.btnChangeR != null)
			{
				UIUtils.SetActive(_monoData.btnChangeR.gameObject, flag: false);
			}
		}
	}

	private void OpenObserver()
	{
		OpenStoreAndResurrected();
		if (!(_monoData == null))
		{
			if (_monoData.transObserverGroup != null)
			{
				UIUtils.SetActive(_monoData.transObserverGroup.gameObject, flag: true);
			}
			bool flag = playerList.Count >= 2;
			if (_monoData.btnChangeL != null)
			{
				UIUtils.SetActive(_monoData.btnChangeL.gameObject, flag);
			}
			if (_monoData.btnChangeR != null)
			{
				UIUtils.SetActive(_monoData.btnChangeR.gameObject, flag);
			}
			observerTimerHandle = 0u;
			OnObserverTargetChanged(0);
		}
	}

	private void HideAllBtn()
	{
		needUpdateResurrectedItemView = false;
		if (_monoData != null)
		{
			if (_monoData.transBattleResurrectedTimeLeftItemView != null)
			{
				UIUtils.SetActive(_monoData.transBattleResurrectedTimeLeftItemView.gameObject, flag: false);
			}
			if (_monoData.transObserverGroup != null)
			{
				UIUtils.SetActive(_monoData.transObserverGroup.gameObject, flag: false);
			}
		}
	}

	protected override void AddMonoData()
	{
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoObserverPanelController>();
			if (_monoData != null && _monoData.transBattleResurrectedTimeLeftItemView != null)
			{
				_resurrectedTimeLeftItemView = _monoData.transBattleResurrectedTimeLeftItemView.GetComponent<BattleResurrectedTimeLeftItemView>();
			}
		}
	}

	protected override void AddListeners()
	{
		if (_monoData != null)
		{
			if (_monoData.btnChangeL != null)
			{
				_monoData.btnChangeL.onClick.AddListener(OnChangeToPreviousPlayer);
			}
			if (_monoData.btnChangeR != null)
			{
				_monoData.btnChangeR.onClick.AddListener(OnChangeToNextPlayer);
			}
		}
	}

	protected override void RemoveListeners()
	{
		if (_monoData != null)
		{
			if (_monoData.btnChangeL != null)
			{
				_monoData.btnChangeL.onClick.RemoveListener(OnChangeToPreviousPlayer);
			}
			if (_monoData.btnChangeR != null)
			{
				_monoData.btnChangeR.onClick.RemoveListener(OnChangeToNextPlayer);
			}
		}
	}
}
