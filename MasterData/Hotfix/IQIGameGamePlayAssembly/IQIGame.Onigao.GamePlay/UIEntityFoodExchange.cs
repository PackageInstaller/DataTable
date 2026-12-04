using System;
using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIEntityFoodExchange : UIInteractTaskWindow<int>
{
	protected class UIB_UIEntityFoodExchange
	{
		public GameObject topLeftBack { get; protected set; }

		public GameObject assetBar { get; protected set; }

		public ExText textTitle { get; protected set; }

		public ExText textDesc { get; protected set; }

		public RectTransform effectRoot { get; protected set; }

		public ExButton btnConfirm { get; protected set; }

		public GameObject costMoney { get; protected set; }

		public ExImage foodIcon { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("topLeftBack", out var value);
			topLeftBack = value;
			__binding.TryGetVariableValue<GameObject>("assetBar", out var value2);
			assetBar = value2;
			__binding.TryGetVariableValue<ExText>("textTitle", out var value3);
			textTitle = value3;
			__binding.TryGetVariableValue<ExText>("textDesc", out var value4);
			textDesc = value4;
			__binding.TryGetVariableValue<RectTransform>("effectRoot", out var value5);
			effectRoot = value5;
			__binding.TryGetVariableValue<ExButton>("btnConfirm", out var value6);
			btnConfirm = value6;
			__binding.TryGetVariableValue<GameObject>("costMoney", out var value7);
			costMoney = value7;
			__binding.TryGetVariableValue<ExImage>("foodIcon", out var value8);
			foodIcon = value8;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIEntityFoodExchange",
		layer = EUILayer.Normal
	};

	private UIEffectEntityView _effectEntity;

	private ParticleSystem _particalSystem;

	private uint _animTimer;

	private int _cid;

	private List<string> _tempNoticeParam;

	private UIN_CostMoney _costMoney;

	private bool _playingFoodAnimation;

	private AudioPlayback _soundEfxPlayback;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIEntityFoodExchange ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIEntityFoodExchange();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		InitChildNode<UIN_TopLeftBack>(ui.topLeftBack, showFollowParent: true);
		InitChildNode<UIN_AssetBar>(ui.assetBar, showFollowParent: true).Show(APIUIEntityFoodExchange.assetBarItems);
		_costMoney = InitChildNode<UIN_CostMoney>(ui.costMoney, showFollowParent: true);
	}

	protected override void OnShow(UIBaseData data)
	{
		ui.btnConfirm.interactable = true;
		UD_EntityFoodExchange uD_EntityFoodExchange = data as UD_EntityFoodExchange;
		Refresh(uD_EntityFoodExchange.cid);
	}

	protected override void BreakCancel()
	{
		if (_playingFoodAnimation)
		{
			CallTaskComplete(isOK: true, 0);
		}
		else
		{
			base.BreakCancel();
		}
	}

	protected override void OnHide()
	{
		HideEffect();
		CancelAnimTimer();
		ReleaseTempNoticeParam();
		_playingFoodAnimation = false;
	}

	protected override UIBaseData OnGetLeaveData()
	{
		return null;
	}

	protected override void AddUGUIListener()
	{
		ui.btnConfirm.onClick.AddListener(OnClickBtnConfirm);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	private void Refresh(int cid)
	{
		_cid = cid;
		CfgMainCityFoodBuff cfgMainCityFoodBuff = TableCenter.mainCityFoodBuff.Get(cid);
		CfgMallItem cfgMallItem = TableCenter.mallItem.Get(cfgMainCityFoodBuff.MallId);
		CfgItem cfgItem = TableCenter.item.Get(cfgMallItem.Item.get_Item(0));
		ui.textTitle.text = cfgItem.Name;
		ui.textDesc.text = cfgItem.Describe;
		int itemCid = cfgMallItem.Price.get_Item(0);
		int numCost = cfgMallItem.Price.get_Item(1);
		_costMoney.Show(itemCid, numCost);
		RefreshFoodIcon(cfgItem.IconBig_fullPath).Forget();
		RefresnEffect(cfgMainCityFoodBuff.AnimRes_fullPath).Forget();
	}

	private async UniTaskVoid RefreshFoodIcon(string path)
	{
		ui.foodIcon.gameObject.SetActive(value: true);
		await SetImageSpriteAsync(ui.foodIcon, path);
		ui.foodIcon.SetNativeSize();
	}

	private async UniTaskVoid RefresnEffect(string path)
	{
		_effectEntity = Singleton<UIEffectManager>.Instance.CreateEntity(path);
		if (await Singleton<UIEffectManager>.Instance.LoadEntity(_effectEntity, ui.effectRoot) != EntityLoadState.Error)
		{
			_particalSystem = _effectEntity.gameObject.GetComponentInChildren<ParticleSystem>();
			if (_particalSystem != null)
			{
				_particalSystem.Stop();
			}
			else
			{
				LogGame.LogError(path + " 不是粒子特效，食物BUFF界面不支持动画播放");
			}
		}
	}

	private void HideEffect()
	{
		if (_effectEntity != null)
		{
			Singleton<UIEffectManager>.Instance.HideEntity(_effectEntity);
			_effectEntity = null;
			_particalSystem = null;
			StopSoundEfx();
		}
		ui.foodIcon.gameObject.SetActive(value: true);
	}

	private void OnClickBtnConfirm()
	{
		OnConfirm().Forget();
	}

	private async UniTask OnConfirm()
	{
		if (!_costMoney.CheckIsEnough())
		{
			return;
		}
		ItemData itemData = null;
		foreach (ItemData value in GameDataCenter.PlayerData.item.items.Values)
		{
			if (value.cfgData.Type == ItemType.Food)
			{
				itemData = value;
				break;
			}
		}
		ui.btnConfirm.interactable = false;
		_tempNoticeParam = ((itemData != null) ? ListPool<string>.Get() : null);
		_tempNoticeParam?.Add(itemData.cfgData.Name);
		NoticeResultType noticeResultType = await NoticeModule.ShowNotice((itemData != null) ? 20131 : 20130, _tempNoticeParam);
		ReleaseTempNoticeParam();
		if (noticeResultType == NoticeResultType.Confirm)
		{
			CfgMainCityFoodBuff cfgFood = TableCenter.mainCityFoodBuff.Get(_cid);
			if ((await MallModule.NetCore.CS_buy(cfgFood.MallId, 1)).IsSuccess)
			{
				_playingFoodAnimation = true;
				CancelAnimTimer();
				ui.foodIcon.gameObject.SetActive(value: false);
				_particalSystem?.Play();
				PlaySoundEfx(cfgFood.Sound).Forget();
				_animTimer = ManagerCenter.Timer.StartOneTimer(4.7f);
				try
				{
					await _animTimer.AwaitTimer();
					_animTimer = 0u;
					_playingFoodAnimation = false;
					CallTaskComplete(isOK: true, 0);
				}
				catch (OperationCanceledException)
				{
				}
				catch (Exception e)
				{
					LogGame.LogException(e);
				}
			}
		}
		if (isActive)
		{
			ui.btnConfirm.interactable = true;
		}
	}

	private async UniTask PlaySoundEfx(int audioId)
	{
		StopSoundEfx();
		if (audioId == 0)
		{
			return;
		}
		AudioPlayback playback = (_soundEfxPlayback = ManagerCenter.Audio.PlayAudioById(audioId));
		if (playback == null)
		{
			return;
		}
		try
		{
			await playback.ToUniTask();
		}
		catch (OperationCanceledException)
		{
		}
		finally
		{
			if (_soundEfxPlayback == playback)
			{
				_soundEfxPlayback = null;
			}
		}
	}

	private void StopSoundEfx()
	{
		AudioPlayback soundEfxPlayback = _soundEfxPlayback;
		_soundEfxPlayback = null;
		if (soundEfxPlayback != null)
		{
			ManagerCenter.Audio.StopAudioByBack(soundEfxPlayback);
		}
	}

	private void ReleaseTempNoticeParam()
	{
		if (_tempNoticeParam != null)
		{
			ListPool<string>.Put(_tempNoticeParam);
			_tempNoticeParam = null;
		}
	}

	private void CancelAnimTimer()
	{
		if (_animTimer != 0)
		{
			_animTimer.StopTimer();
			_animTimer = 0u;
		}
	}
}
