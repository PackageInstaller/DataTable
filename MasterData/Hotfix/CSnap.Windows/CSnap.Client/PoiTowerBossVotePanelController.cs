#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Framework.PrefabPool;
using CSnap.Gameplay;
using CSnap.Math;
using CSnap.UIFramework;
using CustomGamePlay;
using Entitas;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class PoiTowerBossVotePanelController : APanelController
{
	private MonoPoiTowerBossVotePanelController monoData;

	private World mWorld;

	private float mEndTime;

	private float mLastSendTime;

	private List<GameObject> mRewardItemList;

	protected override void OnOpen()
	{
		base.OnOpen();
		Signals.Get<PoiTowerBossVoteChangeSignal>().AddListener(OnVoteChanged);
		AddUpdate();
		mWorld = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (mWorld == null)
		{
			Log.Error("[LevelState] PoiTowerBossVotePanelController Open Error!!! mWorld Is Null!!!");
			CloseSelf();
			return;
		}
		MatchPhaseBaseComponent singletonComponent = mWorld.GetSingletonComponent<MatchPhaseBaseComponent>(createNew: false);
		if (singletonComponent == null)
		{
			Log.Error("[LevelState] PoiTowerBossVotePanelController Open Error!!! mWorld Is Null!!!");
			CloseSelf();
			return;
		}
		mEndTime = (float)singletonComponent.LeaveMatchPhaseFrame * mWorld.ConstantCommandFrameInterval;
		mLastSendTime = 0f;
		InitRewardItems();
		UpdateTitle();
		UpdateConfirmBtn();
		UpdateCancelBtn();
		UpdateRewards();
		OnVoteChanged();
		monoData.btnConfirm.onClick.AddListener(OnBtnConfirmClick);
		monoData.btnCancel.onClick.AddListener(OnBtnCancelClick);
		Cursor.lockState = CursorLockMode.None;
		Cursor.visible = true;
	}

	protected override void OnClose()
	{
		RemoveUpdate();
		Signals.Get<PoiTowerBossVoteChangeSignal>().RemoveListener(OnVoteChanged);
		if (mWorld != null)
		{
			ClearRewardList();
			monoData.btnCancel.onClick.RemoveAllListeners();
			monoData.btnCancel.onClick.RemoveAllListeners();
			mLastSendTime = 0f;
			mEndTime = 0f;
			mWorld = null;
			base.OnClose();
		}
	}

	private void ClearRewardList()
	{
		if (mRewardItemList != null && mWorld?.GetService<IService>("NewPoolService") is PoolService poolService)
		{
			for (int i = 0; i < mRewardItemList.Count; i++)
			{
				poolService.GetDefault().Release(mRewardItemList.get_Item(i));
			}
			mRewardItemList.Clear();
			CollectionPool<List<GameObject>, GameObject>.Release(mRewardItemList);
			mRewardItemList = null;
		}
	}

	private void CloseSelf()
	{
		MonoSingleton<UIViewManager>.Instance.CloseScreen("PoiTowerBossVotePanelController");
	}

	protected override void OnUpdate()
	{
		if (mWorld != null)
		{
			if (!LevelUtils.CheckLevelState(mWorld, LevelState.POI_BossWaitVote))
			{
				CloseSelf();
			}
			else
			{
				UpdateConfirmBtn();
			}
		}
	}

	private void InitRewardItems()
	{
		ClearRewardList();
		mRewardItemList = CollectionPool<List<GameObject>, GameObject>.Get();
		Entity entity = PawnUtil.LocalRoleEntity(mWorld);
		if (entity == null)
		{
			return;
		}
		List<FBackPackItemInfo> backPackItemTypes = CollectionPool<List<FBackPackItemInfo>, FBackPackItemInfo>.Get();
		BackPackUtils.GetEntityBackPackInfo(mWorld, entity.ID, EBackPackItemType.Item, ref backPackItemTypes);
		TbItemsBase tbItemsBase = mWorld.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbItemsBase;
		foreach (FBackPackItemInfo item in backPackItemTypes)
		{
			if (BackPackUtils.CheckItemTakeOut(tbItemsBase.Get(item.Id)))
			{
				GameObject gameObject = CreateRewardItem();
				gameObject.GetComponent<BossVoteRewardItem>().InitItem(item.Id, item.Num);
				mRewardItemList.Add(gameObject);
			}
		}
		backPackItemTypes.Clear();
		CollectionPool<List<FBackPackItemInfo>, FBackPackItemInfo>.Release(backPackItemTypes);
	}

	private GameObject CreateRewardItem()
	{
		GameObject gameObject = mWorld.GetService<PoolService>("PoolService").GetDefault().Spawn("BossVoteRewardItem", monoData.contentRewardItems)
			.GetGameObject();
		gameObject.transform.localScale = Vector3.one;
		return gameObject;
	}

	private void UpdateTitle()
	{
		monoData.txtDec.SetText(913uL);
	}

	private void UpdateConfirmBtn()
	{
		float num = mEndTime - mWorld.CommandFrameTime;
		if (num < 0f)
		{
			num = 0f;
		}
		monoData.txtConfirm.SetText(915uL, math.ceil(num));
	}

	private void UpdateCancelBtn()
	{
		monoData.txtCancel.SetText(916uL);
	}

	private void UpdateRewards()
	{
		monoData.txtReward.SetText(914uL);
	}

	private void OnVoteChanged()
	{
		if (mWorld == null)
		{
			return;
		}
		PVEGameFaceDataComponent singletonComponent = mWorld.GetSingletonComponent<PVEGameFaceDataComponent>(createNew: false);
		if (singletonComponent == null)
		{
			return;
		}
		monoData.listConfirm.IdleAll();
		monoData.listCancel.IdleAll();
		bool flag = false;
		bool flag2 = false;
		foreach (long item in singletonComponent.VoteRecord)
		{
			if (item > 0)
			{
				CreateAvatarItem(monoData.listConfirm, (uint)item);
				flag = true;
			}
			else
			{
				CreateAvatarItem(monoData.listCancel, (uint)(-item));
				flag2 = true;
			}
		}
		UIUtils.SetActive(monoData.transNoPlayerLineConfirm.gameObject, !flag);
		UIUtils.SetActive(monoData.transNoPlayerLineCancel.gameObject, !flag2);
	}

	private void CreateAvatarItem(UIList _uiList, uint _playerId)
	{
		UIListPVPPlayerTemplateItemView component = _uiList.AddListItem().GetComponent<UIListPVPPlayerTemplateItemView>();
		Entity entity = mWorld.GetEntity(_playerId);
		if (entity != null)
		{
			Entity playerControlRole = GamePlayStaticUtils.GetPlayerControlRole(mWorld, _playerId);
			if (playerControlRole != null)
			{
				RoleAvatarInfoComponent component2 = playerControlRole.GetComponent<RoleAvatarInfoComponent, Game>();
				RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get((int)component2.m_PlayerRoleId);
				UIUtils.SetImageAsync(PbConfigManager.GetTables().TbRoleAvatar.Get(roleBaseConfig.AvatarId).SIcon, component.img_avatar);
				int num = (int)(entity.GetComponent<PlayerPropertyAvartarComponent>().PlayerIndex % 5);
				ColorUtility.TryParseHtmlString(UIUtils.s_ARY_UI_PLAYER_COLOR[num], out var color);
				component.img_number_bg.color = color;
				component.txt_number.SetText(IntToStringCache.ToStringCached(num + 1));
				component.img_death.gameObject.SetActive(value: false);
			}
		}
	}

	private bool CheckBtnCD()
	{
		if (mWorld.CommandFrameTime - mLastSendTime < 1f)
		{
			return false;
		}
		mLastSendTime = mWorld.CommandFrameTime;
		return true;
	}

	private void OnBtnConfirmClick()
	{
		if (mWorld != null && CheckBtnCD())
		{
			Entity entity = PawnUtil.LocalPlayerEntity(mWorld);
			if (entity != null)
			{
				PoiContinueC2SReliableMsg poiContinueC2SReliableMsg = ReliableMsgManager.Alloc(ReliableEventIndex<PoiContinueC2SReliableMsg>.Index) as PoiContinueC2SReliableMsg;
				poiContinueC2SReliableMsg.VoteType = EPoiContinueVoteType.BossSwitch;
				poiContinueC2SReliableMsg.playerId = entity.ID;
				poiContinueC2SReliableMsg.CurTowerStage = LevelUtils.GetTowerLayer(mWorld);
				poiContinueC2SReliableMsg.isAgree = true;
				ReliableEventUtil.ClientSendReliableEvent(mWorld, poiContinueC2SReliableMsg);
			}
		}
	}

	private void OnBtnCancelClick()
	{
		if (mWorld != null && CheckBtnCD())
		{
			Entity entity = PawnUtil.LocalPlayerEntity(mWorld);
			if (entity != null)
			{
				PoiContinueC2SReliableMsg poiContinueC2SReliableMsg = ReliableMsgManager.Alloc(ReliableEventIndex<PoiContinueC2SReliableMsg>.Index) as PoiContinueC2SReliableMsg;
				poiContinueC2SReliableMsg.VoteType = EPoiContinueVoteType.BossSwitch;
				poiContinueC2SReliableMsg.playerId = entity.ID;
				poiContinueC2SReliableMsg.CurTowerStage = LevelUtils.GetTowerLayer(mWorld);
				poiContinueC2SReliableMsg.isAgree = false;
				ReliableEventUtil.ClientSendReliableEvent(mWorld, poiContinueC2SReliableMsg);
			}
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoPoiTowerBossVotePanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnConfirm.onClick.AddListener(OnBtnConfirmClick);
		monoData.btnCancel.onClick.AddListener(OnBtnCancelClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnConfirm.onClick.RemoveListener(OnBtnConfirmClick);
		monoData.btnCancel.onClick.RemoveListener(OnBtnCancelClick);
	}
}
