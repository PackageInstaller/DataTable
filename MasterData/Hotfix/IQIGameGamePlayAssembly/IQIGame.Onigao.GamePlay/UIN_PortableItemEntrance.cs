using System;
using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.POD;
using UnityEngine;
using UnityEngine.EventSystems;

namespace IQIGame.Onigao.GamePlay;

public class UIN_PortableItemEntrance : UIBaseNode
{
	protected class UIB_UIN_PortableItemEntrance
	{
		public ExText num { get; protected set; }

		public ExImage icon { get; protected set; }

		public GameObject item { get; protected set; }

		public EventTriggerListener listener { get; protected set; }

		public GameObject numBg { get; protected set; }

		public GameObject redDot { get; protected set; }

		public ExImage imgCD { get; protected set; }

		public ExImage clickFlashInCD { get; protected set; }

		public GameObject cdEndEffectRoot { get; protected set; }

		public ExText textCD { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("num", out var value);
			num = value;
			__binding.TryGetVariableValue<ExImage>("icon", out var value2);
			icon = value2;
			__binding.TryGetVariableValue<GameObject>("item", out var value3);
			item = value3;
			__binding.TryGetVariableValue<EventTriggerListener>("listener", out var value4);
			listener = value4;
			__binding.TryGetVariableValue<GameObject>("numBg", out var value5);
			numBg = value5;
			__binding.TryGetVariableValue<GameObject>("redDot", out var value6);
			redDot = value6;
			__binding.TryGetVariableValue<ExImage>("imgCD", out var value7);
			imgCD = value7;
			__binding.TryGetVariableValue<ExImage>("clickFlashInCD", out var value8);
			clickFlashInCD = value8;
			__binding.TryGetVariableValue<GameObject>("cdEndEffectRoot", out var value9);
			cdEndEffectRoot = value9;
			__binding.TryGetVariableValue<ExText>("textCD", out var value10);
			textCD = value10;
		}
	}

	private ItemData _curPortableItemData;

	private const float PressTimeThreshold = 0.5f;

	private bool _pressStart;

	private float _pressedTimeLeft;

	private float _cdLeftTime;

	private Color _originFlashInCDColor;

	private uint _CDEndEffectTimer;

	protected UIB_UIN_PortableItemEntrance ui { get; set; }

	private UIMsgDispatcher currMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_PortableItemEntrance();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		ui.listener.onClick += OnBtnPortableItemClick;
		ui.listener.onDown += OnBtnPortableItemDown;
		ui.listener.onUp += OnBtnPortableItemUp;
		ui.cdEndEffectRoot.SetActive(value: false);
		isUpdate = true;
	}

	protected override void OnShow()
	{
		_curPortableItemData = Singleton<ItemModule>.Instance.GetItemById(GameDataCenter.PlayerData.portableItemId);
		Refresh(refreshCD: true);
	}

	protected override void OnHide()
	{
		_pressStart = false;
		_pressedTimeLeft = 0f;
		ForceStopCDEndEffect();
		ui.clickFlashInCD.DOKill();
		if (_originFlashInCDColor != default(Color))
		{
			ui.clickFlashInCD.color = _originFlashInCDColor;
			_originFlashInCDColor = default;
		}
	}

	protected override void AddMsgListeners()
	{
		currMsgDispatcher.AddListener<ItemData, ItemChangeType>(MsgEventType.OneItemChanged, OnOneItemChanged);
		currMsgDispatcher.AddListener<long>(MsgEventType.ItemPortableSwitch, OnPortableItemSwitch);
	}

	private void OnOneItemChanged(ItemData itemData, ItemChangeType itemChangeType)
	{
		if (_curPortableItemData == null || itemData.cid == _curPortableItemData.cid)
		{
			Refresh(refreshCD: true);
		}
	}

	private void OnBtnPortableItemDown(GameObject go, PointerEventData eventdata)
	{
		_pressStart = true;
		_pressedTimeLeft = 0.5f;
	}

	protected override void OnUpdate(float dt, float unscaledDt)
	{
		if (_pressStart)
		{
			_pressedTimeLeft -= dt;
			if (_pressedTimeLeft < 0f)
			{
				_pressStart = false;
				ShowUIPortableItem();
			}
		}
		if (_cdLeftTime > 0f)
		{
			_cdLeftTime -= unscaledDt;
			ui.imgCD.fillAmount = _cdLeftTime / _curPortableItemData.cfgData.ColdDownTimer.MillisecToSec();
			ui.textCD.text = Math.Round(_cdLeftTime, 1).ToString();
			if (_cdLeftTime <= 0f)
			{
				_cdLeftTime = 0f;
				ui.imgCD.gameObject.SetActive(value: false);
				ShowCDEndEffect().Forget();
			}
		}
	}

	private async UniTaskVoid ShowCDEndEffect()
	{
		ui.cdEndEffectRoot.SetActive(value: true);
		_CDEndEffectTimer = ManagerCenter.Timer.StartOneTimer(APIUILevelMain.PortableItemCDEndEffectDuration);
		try
		{
			await _CDEndEffectTimer.AwaitTimer();
			_CDEndEffectTimer = 0u;
			ui.cdEndEffectRoot.SetActive(value: false);
		}
		catch (OperationCanceledException)
		{
			ui.cdEndEffectRoot.SetActive(value: false);
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
		}
	}

	private void ForceStopCDEndEffect()
	{
		if (_CDEndEffectTimer != 0)
		{
			_CDEndEffectTimer.StopTimer();
			_CDEndEffectTimer = 0u;
		}
	}

	private async UniTaskVoid ShowClickWarnFlashInCD()
	{
		ui.clickFlashInCD.DOKill(complete: true);
		ui.clickFlashInCD.SetActive(isActive: true);
		_originFlashInCDColor = ((_originFlashInCDColor == default(Color)) ? ui.clickFlashInCD.color : _originFlashInCDColor);
		Color originFlashInCDColor = _originFlashInCDColor;
		originFlashInCDColor.a = 0f;
		await DOTween.Sequence().SetLink(ui.clickFlashInCD.gameObject).SetTarget(ui.clickFlashInCD)
			.Append(ui.clickFlashInCD.DOColor(originFlashInCDColor, 0.3f))
			.AwaitForComplete();
		if (isActive)
		{
			ui.clickFlashInCD.color = _originFlashInCDColor;
			_originFlashInCDColor = default;
			ui.clickFlashInCD.SetActive(isActive: false);
		}
	}

	private void OnBtnPortableItemUp(GameObject go, PointerEventData eventdata)
	{
		_pressStart = false;
	}

	private void ShowUIPortableItem()
	{
		if (!GameScenePlayUtil.CheckSpeUIOperation())
		{
			return;
		}
		if (Singleton<GameplayAreaManager>.Instance.curArea.areaType == GameplayAreaType.Level && LevelPlayUtil.GetDynLevelPlayer().isQuickBarDisabled)
		{
			NoticeModule.ShowNoticeNoCall(500012);
			return;
		}
		UD_PortableItem uD_PortableItem = UD_PortableItem.Create();
		uD_PortableItem.UpdatePortableItems(_curPortableItemData?.id ?? 0);
		if (uD_PortableItem.portableItems.Count == 0)
		{
			ClassPool<UD_PortableItem>.Put(uD_PortableItem);
			NoticeModule.ShowNoticeNoCall(20011);
		}
		else
		{
			OpenUI<UIPortableItem>(uD_PortableItem);
		}
	}

	private void OnBtnPortableItemClick(GameObject go, PointerEventData eventData)
	{
		if (GameScenePlayUtil.CheckSpeUIOperation() && !(_pressedTimeLeft < 0f))
		{
			UsePortableItem().Forget();
		}
	}

	private async UniTaskVoid UsePortableItem()
	{
		if (_curPortableItemData == null || _curPortableItemData.num == 0)
		{
			return;
		}
		if (_cdLeftTime > 0f)
		{
			ShowClickWarnFlashInCD().Forget();
			return;
		}
		ItemUseResult itemUseResult = await Singleton<ItemModule>.Instance.UseItemAsync(new UseItemRequestPOD
		{
			itemId = _curPortableItemData.id,
			itemCid = _curPortableItemData.cid,
			num = 1
		});
		if (!itemUseResult.IsSuccess)
		{
			return;
		}
		Singleton<ItemModule>.Instance.UpItemCdInfo(itemUseResult.Response.result.itemCdInfo);
		if (TableCenter.quickBarItem.itemIdMap.TryGetValue(_curPortableItemData.cid, out var value))
		{
			CfgQuickBarItem cfgQuickBarItem = TableCenter.quickBarItem.Get(value);
			if (cfgQuickBarItem.UseAudioId > 0)
			{
				ManagerCenter.Audio.PlayAudioById(cfgQuickBarItem.UseAudioId);
			}
		}
		else
		{
			LogGame.LogError($"道具{_curPortableItemData.cid}在QuickBarItem表中找不到对应的数据，无法播放音效。");
		}
		ProcessCD(_curPortableItemData);
	}

	private void ProcessCD(ItemData itemData)
	{
		ForceStopCDEndEffect();
		_cdLeftTime = 0f;
		ui.imgCD.fillAmount = 0f;
		ui.textCD.text = string.Empty;
		if (itemData != null)
		{
			bool flag = GameDataCenter.PlayerData.item.itemCdInfo.TryGetValue(_curPortableItemData.cid, out var value);
			CfgItem cfgData = itemData.cfgData;
			if (flag && cfgData.ColdDownTimer > 0)
			{
				int coldDownTimer = cfgData.ColdDownTimer;
				int val = coldDownTimer - (int)(Singleton<GameServerModule>.Instance.ServerTimeMillis - value);
				val = Math.Max(0, val);
				ui.imgCD.fillAmount = (float)val / (float)coldDownTimer;
				_cdLeftTime = val.MillisecToSec();
				ui.textCD.text = Math.Round(_cdLeftTime, 1).ToString();
			}
		}
		ui.imgCD.gameObject.SetActive(_cdLeftTime > 0f);
	}

	private void OnPortableItemSwitch(long itemId)
	{
		_curPortableItemData = Singleton<ItemModule>.Instance.GetItemById(itemId);
		Refresh(refreshCD: true);
	}

	public void Refresh(bool refreshCD)
	{
		ui.item.SetActive(_curPortableItemData != null);
		ui.numBg.SetActive(_curPortableItemData != null && _curPortableItemData.num > 1);
		if (_curPortableItemData != null)
		{
			if (_curPortableItemData is ItemPortableData itemPortableData)
			{
				int num = -1;
				foreach (int part in itemPortableData.parts)
				{
					if (part > num)
					{
						num = part;
					}
				}
				SetImageSprite(spriteAssetPath: (num <= 0) ? TableCenter.item.Get(itemPortableData.cid).Icon_fullPath : TableCenter.portablePart.GetCfgByItemIdAndPartId(itemPortableData.cid, num).Icon_fullPath, img: ui.icon);
			}
			else
			{
				SetImageSprite(ui.icon, _curPortableItemData.cfgData.Icon_fullPath);
			}
			ui.num.text = _curPortableItemData.num.ToString();
		}
		if (refreshCD)
		{
			ProcessCD(_curPortableItemData);
		}
		bool active = false;
		IReadOnlyList<CfgQuickBarItem> dataList = TableCenter.quickBarItem.DataList;
		for (int i = 0; i < dataList.Count; i++)
		{
			ItemData itemOneByCid = Singleton<ItemModule>.Instance.GetItemOneByCid(dataList.get_Item(i).ItemId);
			if (itemOneByCid is ItemPortableData itemPortableData2 && itemOneByCid.num > 0 && !itemPortableData2.view)
			{
				active = true;
				break;
			}
		}
		ui.redDot.SetActive(active);
	}

	protected override void OnDispose()
	{
	}
}
