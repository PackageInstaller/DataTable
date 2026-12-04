#define LOG_PUBLISH
using CSnap.Core;
using CSnap.UIFramework;
using CustomGamePlay;
using Entitas;
using UnityEngine;
using cfg.client;
using cfg.common;

namespace CSnap.Client;

public class CommonConfirmBoxPanelController : APanelController
{
	private enum LanguageID
	{
		Prompt = 711,
		Revive = 18038,
		Cost = 18039,
		PosIllegal = 30186
	}

	private CommonConfirmBoxEnumType type;

	private MonoCommonConfirmBoxPanelController monoData;

	protected override void OnOpen()
	{
		Signals.Get<RespawnDataInfoSignal>().AddListener(RefreshRespawn);
		Signals.Get<PosIllegalInfoSignal>().AddListener(RefreshPosIllegal);
	}

	protected override void OnClose()
	{
		Signals.Get<RespawnDataInfoSignal>().RemoveListener(RefreshRespawn);
		Signals.Get<PosIllegalInfoSignal>().RemoveListener(RefreshPosIllegal);
	}

	private void CloseSelf()
	{
		MonoSingleton<UIViewManager>.Instance.CloseScreen("CommonConfirmBoxPanelController");
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	private void RefreshRespawn(int _rescueItemId, int RescuedNeedIconNum)
	{
		type = CommonConfirmBoxEnumType.Respawn;
		if (!monoData.transConsumePanel.gameObject.activeSelf)
		{
			monoData.transConsumePanel.gameObject.SetActive(value: true);
		}
		if (monoData.transTodayTip.gameObject.activeSelf)
		{
			monoData.transTodayTip.gameObject.SetActive(value: false);
		}
		monoData.txtTitle.SetText(Util.EnumValue(LanguageID.Prompt));
		monoData.txtDes.SetText(Util.EnumValue(LanguageID.Revive));
		monoData.txtConsume.SetText(Util.EnumValue(LanguageID.Cost));
		monoData.txtNum.SetText("x" + RescuedNeedIconNum);
		Sprite sprite = null;
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(_rescueItemId);
		if (itemsBase != null)
		{
			Icon icon = PbConfigManager.GetTables().TBIcon.Get(itemsBase.Icon);
			if (icon != null)
			{
				sprite = AssetFacade4Battle.LoadSprite(icon.SpritePath);
			}
		}
		monoData.imgContentIcon.sprite = sprite;
	}

	private void RefreshPosIllegal()
	{
		type = CommonConfirmBoxEnumType.PosIllegal;
		UIUtils.SetActive(monoData.transConsumePanel.gameObject, flag: false);
		UIUtils.SetActive(monoData.transTodayTip.gameObject, flag: false);
		monoData.txtTitle.SetText(Util.EnumValue(LanguageID.Prompt));
		monoData.txtDes.SetText(Util.EnumValue(LanguageID.PosIllegal));
	}

	private void OnBtnCancelClick()
	{
		CloseSelf();
	}

	private void OnBtnConfirmClick()
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (!LevelUtils.ChecKWorldValid(world))
		{
			Log.Error("[LevelProcess][PosIllegal]CommonConfirmBoxPanelController Confirm, But World InValid!!!");
			return;
		}
		if (type == CommonConfirmBoxEnumType.Respawn)
		{
			Entity entity = PawnUtil.LocalRoleEntity(world);
			if (entity == null)
			{
				return;
			}
			PawnUtil.RespawnOtherEntity(world, entity.ID, entity.ID, FreeRespawn: false);
		}
		else if (type == CommonConfirmBoxEnumType.PosIllegal)
		{
			Entity entity2 = PawnUtil.LocalPlayerEntity(world);
			if (entity2 != null)
			{
				ForceBackToSpawnPointC2SReliableMsg forceBackToSpawnPointC2SReliableMsg = ReliableMsgManager.Alloc(ReliableEventIndex<ForceBackToSpawnPointC2SReliableMsg>.Index) as ForceBackToSpawnPointC2SReliableMsg;
				forceBackToSpawnPointC2SReliableMsg.RequestFrame = world.CommandFrame;
				forceBackToSpawnPointC2SReliableMsg.PlayerEntityId = entity2.ID;
				ReliableEventUtil.ClientSendReliableEvent(world, forceBackToSpawnPointC2SReliableMsg);
			}
			if (MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("SettingWindowController"))
			{
				MonoSingleton<UIViewManager>.Instance.CloseScreen("SettingWindowController");
			}
			PVEGameFaceDataComponent singletonComponent = world.GetSingletonComponent<PVEGameFaceDataComponent>(createNew: false);
			if (singletonComponent == null)
			{
				return;
			}
			singletonComponent.LastJammingTime = world.CommandFrameTime;
		}
		CloseSelf();
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoCommonConfirmBoxPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnBg.onClick.AddListener(OnBtnCancelClick);
		monoData.btnCancel.onClick.AddListener(OnBtnCancelClick);
		monoData.btnConfirm.onClick.AddListener(OnBtnConfirmClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnBg.onClick.RemoveListener(OnBtnCancelClick);
		monoData.btnCancel.onClick.RemoveListener(OnBtnCancelClick);
		monoData.btnConfirm.onClick.RemoveListener(OnBtnConfirmClick);
	}
}
