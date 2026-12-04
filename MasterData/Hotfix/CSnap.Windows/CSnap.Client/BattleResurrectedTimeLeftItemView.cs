using CSnap.Core;
using CSnap.UIFramework;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using Entitas;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class BattleResurrectedTimeLeftItemView : AUIItemView
{
	private MonoBattleResurrectedTimeLeftItemView monoData;

	private bool isOpen;

	private bool canBuyback;

	private int currencyId;

	private int resurrectCost;

	protected override void OnInit()
	{
		base.OnInit();
		if (monoData == null)
		{
			monoData = GetComponent<MonoBattleResurrectedTimeLeftItemView>();
		}
	}

	protected override void OnOpen()
	{
		if (!isOpen)
		{
			isOpen = true;
			monoData.btnResurrect.onClick.AddListener(OnClickBtnResurrect);
		}
	}

	protected override void OnClose()
	{
		isOpen = false;
		monoData.btnResurrect.onClick.RemoveListener(OnClickBtnResurrect);
	}

	public void Show()
	{
		UIUtils.SetActive(gameObject, flag: true);
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (LevelUtils.ChecKWorldValid(world))
		{
			BaseGameModeConfigData curModeConfigData = GameConfigManager.GetCurModeConfigData(world);
			canBuyback = curModeConfigData.RespawnMode != eRespawnMode.None;
			UIUtils.SetActive(monoData.grpBtn.gameObject, canBuyback);
			if (canBuyback)
			{
				ShowResurrectBtn();
				world.GetService<IMessageSystem>("MessageService")?.AddListenerCB<FEnterBackPackInfo>(9006u, OnItemEnterBackPack);
			}
		}
	}

	protected override void OnHide()
	{
		UIUtils.SetActive(gameObject, flag: false);
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (LevelUtils.ChecKWorldValid(world) && canBuyback)
		{
			world.GetService<IMessageSystem>("MessageService")?.RemoveListenerCB<FEnterBackPackInfo>(9006u, OnItemEnterBackPack);
		}
	}

	public void CheckEntityDeath()
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		Entity entity = PawnUtil.LocalRoleEntity(world);
		if (entity != null)
		{
			PendingRespawnComponent component = entity.GetComponent<PendingRespawnComponent, Game>();
			if (component != null && component.RespawnAtFrame > world.CommandFrame)
			{
				float num = (float)(component.RespawnAtFrame - world.CommandFrame) * world.ConstantCommandFrameInterval;
				string language = LocalizationManager.Instance.GetLanguage(18065uL);
				language = ((!(num >= 1f)) ? string.Format(language, num.ToString("F1")) : string.Format(language, Mathf.CeilToInt(num)));
				monoData.txtResurrected.text = language;
			}
		}
	}

	private void ShowResurrectBtn(uint entityId, uint cost)
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		Entity entity = PawnUtil.LocalPlayerEntity(world);
		if (entity != null && entity.ID == entityId)
		{
			resurrectCost = (int)cost;
			monoData.txtCurrency.text = resurrectCost.ToString();
			RefreshResurrectBtn(BackPackUtils.GetItemNum(world, GamePlayStaticUtils.GetPlayerControlRole(world, entity), currencyId));
		}
	}

	public void ShowResurrectBtn()
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		Entity entity = PawnUtil.LocalPlayerEntity(world);
		if (entity != null && entity.GetComponent<PlayerStoreComponent, Game>() != null)
		{
			GameStateComponent singletonComponent = world.GetSingletonComponent<GameStateComponent>();
			ModeSceneConfig modeSceneConfig = PbConfigManager.GetTables().TbModeSceneConfig.Get((int)singletonComponent.GameMode);
			currencyId = modeSceneConfig.RespawnCoinId;
			PlayerRescueComponent component = entity.GetComponent<PlayerRescueComponent>();
			resurrectCost = (int)component.NextRescuedNeedIconNum;
			monoData.txtCurrency.text = resurrectCost.ToString();
			RefreshResurrectBtn(BackPackUtils.GetItemNum(world, GamePlayStaticUtils.GetPlayerControlRole(world, entity), currencyId));
		}
	}

	private void RefreshResurrectBtn(int currencyNum)
	{
		if (currencyNum < resurrectCost)
		{
			UIUtils.SetActive(monoData.bgNormal.gameObject, flag: false);
			UIUtils.SetActive(monoData.bgGrey.gameObject, flag: true);
			monoData.imgCurrency.color = UIUtils.Color_7f7f7f;
			monoData.txtCurrency.color = UIUtils.Color_fd643b;
			monoData.txtEnterName.color = UIUtils.Color_7f7f7f;
		}
		else
		{
			UIUtils.SetActive(monoData.bgNormal.gameObject, flag: true);
			UIUtils.SetActive(monoData.bgGrey.gameObject, flag: false);
			monoData.imgCurrency.color = Color.white;
			monoData.txtCurrency.color = Color.white;
			monoData.txtEnterName.color = Color.white;
		}
	}

	private void OnItemEnterBackPack(FEnterBackPackInfo info)
	{
		if (info.itemID != currencyId)
		{
			return;
		}
		Entity entity = PawnUtil.LocalPlayerEntity(MonoSingleton<UIViewManager>.Instance.GetWorld());
		if (entity != null)
		{
			uint iD = entity.ID;
			if (info.targetEntityId == iD && info.newNum > 0)
			{
				RefreshResurrectBtn(info.newNum);
			}
		}
	}

	private void OnClickBtnResurrect()
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		Entity entity = PawnUtil.LocalRoleEntity(world);
		if (entity != null)
		{
			PawnUtil.RespawnOtherEntity(world, entity.ID, entity.ID, FreeRespawn: false);
		}
	}
}
