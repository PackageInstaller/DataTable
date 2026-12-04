#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using CustomGamePlay;
using Entitas;
using UnityEngine;
using cfg.client;
using cfg.common;

namespace CSnap.Client;

public class OthersRequestResurrectionPanelController : APanelController
{
	private Queue<OthersRequestResurrectionPanelData> DataQueue = new Queue<OthersRequestResurrectionPanelData>();

	private MonoOthersRequestResurrectionPanelController monoData;

	private OthersRequestResurrectionPanelData requestResurrectionData;

	private string playerName;

	private float mStartTime;

	private float mTotalTime = 5f;

	private float mTotalTimeFix;

	private float _leftTime;

	private bool canUseRescuedIcon;

	private HudState _hudState = HudState.GameResultHideUI;

	protected override void OnOpen()
	{
		AddUpdate();
		requestResurrectionData = Data as OthersRequestResurrectionPanelData;
		DataQueue.Enqueue(requestResurrectionData);
		requestResurrectionData = DataQueue.Dequeue();
		ShowPanelData(requestResurrectionData);
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		mStartTime = world.CommandFrameTime;
		_leftTime = 0f;
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: true, _hudState);
	}

	protected override void OnClose()
	{
		RemoveUpdate();
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: false, _hudState);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void OnUpdate()
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world != null)
		{
			if (_leftTime >= 0f)
			{
				_leftTime = mTotalTime - (world.CommandFrameTime - mStartTime);
				monoData.sliderTimeLine.value = _leftTime / mTotalTime;
				LocalizationManager.Instance.TryGetLanguage(18037uL, out var value);
				monoData.txtDec.SetText(string.Format(value, playerName));
			}
			else
			{
				OnBtnCancelClick();
			}
		}
	}

	public void ShowPanelData(OthersRequestResurrectionPanelData requestResurrectionData)
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		int intData = PbConfigManager.GetTables().TbGameConst.Get(60001).IntData;
		Entity entity = PawnUtil.LocalRoleEntity(world);
		uint itemNum = (uint)BackPackUtils.GetItemNum(world, entity.ID, intData);
		Sprite sprite = null;
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(intData);
		if (itemsBase == null)
		{
			Log.Error($"[OthersRequestResurrectionPanelController][Item]Get Rescue Item Error!!! Item Id Not Exist In ItemBase!!! _rescueItemId : {intData}");
		}
		else
		{
			Icon icon = PbConfigManager.GetTables().TBIcon.Get(itemsBase.Icon);
			if (icon == null)
			{
				Log.Error($"[OthersRequestResurrectionPanelController][Item]Get Rescue Item Icon Error!!! Icon Id Not Exist In Icon Xls!!! _rescueItemId : {intData} IconId : {itemsBase.Icon}");
			}
			else
			{
				sprite = AssetFacade4Battle.LoadSprite(icon.SpritePath);
			}
		}
		monoData.imgConsumeIcon.sprite = sprite;
		if (itemNum >= requestResurrectionData.rescuedNeedIconNum)
		{
			canUseRescuedIcon = true;
			monoData.txtConsumeNumber.SetText("<color=#FFFFFF>" + requestResurrectionData.rescuedNeedIconNum + "</color>/" + itemNum);
		}
		else
		{
			canUseRescuedIcon = false;
			monoData.txtConsumeNumber.SetText("<color=#F85023>" + requestResurrectionData.rescuedNeedIconNum + "</color>/" + itemNum);
		}
		Entity entity2 = MonoSingleton<UIViewManager>.Instance.GetWorld().GetEntity(requestResurrectionData.roleId);
		Entity entity3 = MonoSingleton<UIViewManager>.Instance.GetWorld().GetEntity(entity2.GetComponent<RoleAvatarInfoComponent, Game>().PlayerEntityId);
		playerName = entity3.GetComponent<PlayerPropertyAvartarComponent>().PlayerName;
	}

	private void OnBtnCancelClick()
	{
		if (DataQueue.Count > 0)
		{
			requestResurrectionData = DataQueue.Dequeue();
			ShowPanelData(requestResurrectionData);
		}
		else if (MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("OthersRequestResurrectionPanelController"))
		{
			MonoSingleton<UIViewManager>.Instance.CloseScreen("OthersRequestResurrectionPanelController");
		}
	}

	private void OnBtnAgreeClick()
	{
		if (!canUseRescuedIcon)
		{
			MonoSingleton<UIViewManager>.Instance.ShowBroadCast(505);
		}
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		Entity entity = PawnUtil.LocalRoleEntity(world);
		PawnUtil.RespawnOtherEntity(world, entity.ID, requestResurrectionData.roleId, FreeRespawn: false);
		if (DataQueue.Count > 0)
		{
			requestResurrectionData = DataQueue.Dequeue();
			ShowPanelData(requestResurrectionData);
		}
		else if (MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("OthersRequestResurrectionPanelController"))
		{
			MonoSingleton<UIViewManager>.Instance.CloseScreen("OthersRequestResurrectionPanelController");
		}
	}

	public override void OnMonitoredHudStateChange()
	{
		if (!MonoSingleton<UIViewManager>.Instance.CheckCanShow(ScreenId))
		{
			Hide();
		}
		else
		{
			Show();
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoOthersRequestResurrectionPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnCancel.onClick.AddListener(OnBtnCancelClick);
		monoData.btnAgree.onClick.AddListener(OnBtnAgreeClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnCancel.onClick.RemoveListener(OnBtnCancelClick);
		monoData.btnAgree.onClick.RemoveListener(OnBtnAgreeClick);
	}
}
