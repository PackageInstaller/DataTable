using System;
using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Dungeon.MultipleComponent;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.Proxy;
using Lens.Framework;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Args;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;

namespace Azur.Gameplay.World.WorldInteract;

public class DungeonChestAction : WorldInteractActionBase
{
	private SCStaminaReward m_Reward;

	private bool m_WaitEvent;

	private int m_ExpPopupBlockToken;

	private int m_RewardTimes;

	private int m_StaminaChestId;

	private int m_InteractSid;

	private bool m_HasOpenedRewardPage;

	private bool m_IsFirstClaimThisRound;

	private const string PARTICLE_CLOSE_CHILD_NAME = "particle/close";

	private const string PARTICLE_OPEN_CHILD_NAME = "particle/open";

	public override void InitAction(WorldInteractObject interact)
	{
		base.InitAction(interact);
		m_WaitEvent = false;
		m_InteractSid = interact.GetSID();
		m_HasOpenedRewardPage = false;
		if (AzurWorld.proxyCenter.curProxy.proxyType == EWorldType.MultiDungeon && AzurWorld.MultipleDungeonMgr.CheckIsCrisisCrusade() && AzurWorld.MultipleDungeonMgr.IsChestOpened)
		{
			AliveEntity worldEntity = Host.GetWorldEntity();
			if (worldEntity != null)
			{
				MultipleCampaignChestVisual.ApplyOpenStatic(worldEntity);
				return;
			}
			SetChildActive("particle/close", isActive: false);
			SetChildActive("particle/open", isActive: true);
		}
		else
		{
			SetChildActive("particle/close", isActive: true);
			SetChildActive("particle/open", isActive: false);
		}
	}

	protected override void OnDestroy()
	{
		EndExpPopupBlock("destroy");
		m_Reward = null;
		if (m_WaitEvent)
		{
			m_WaitEvent = false;
			EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnOpenChestStart, OnOpenChestStart);
			EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnOpenChest, OnOpenChest);
			EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnExperienceBar, OnExperienceBar);
		}
		base.OnDestroy();
	}

	public override bool CanTrigger(bool inRange, WorldInteractData data)
	{
		if (!CheckTriggerCond())
		{
			return false;
		}
		return base.CanTrigger(inRange, data);
	}

	private bool CheckTriggerCond()
	{
		if (AzurWorld.proxyCenter.curProxy.proxyType == EWorldType.MultiDungeon && AzurWorld.MultipleDungeonMgr.CheckIsCrisisCrusade() && AzurWorld.MultipleDungeonMgr.HasLocalStaminaRewardGivenUp)
		{
			return false;
		}
		return true;
	}

	protected override void OnTriggerInteract(WorldInteractActionInvoker.InteractReason reason)
	{
		_ = Data;
		if (((uint)(reason - 1) > 1u && reason != WorldInteractActionInvoker.InteractReason.AutoFight) || !CheckTriggerCond())
		{
			return;
		}
		m_StaminaChestId = 0;
		int num = 0;
		Action action = null;
		EWorldType proxyType = AzurWorld.proxyCenter.curProxy.proxyType;
		switch (proxyType)
		{
		case EWorldType.Dungeon:
			num = AzurWorld.DungeonMgr.GetServerDungeonInfo().dungeonId;
			m_StaminaChestId = TDStaminaChestDropTable.GetIdToType(1, num);
			break;
		case EWorldType.MultiDungeon:
			num = AzurWorld.MultipleDungeonMgr.GetDungeonID();
			m_StaminaChestId = TDStaminaChestDropTable.GetIdToType(4, num);
			action = ObtainCallback;
			break;
		}
		int num2 = 0;
		TDDungeon data = TDBaseTable<TDDungeonTable, TDDungeon, int>.GetData(num);
		if (data != null)
		{
			num2 = data.dungeonType;
		}
		if (!m_WaitEvent)
		{
			m_WaitEvent = true;
			EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnOpenChestStart, OnOpenChestStart);
			EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnOpenChest, OnOpenChest);
			EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnExperienceBar, OnExperienceBar);
		}
		if (ModuleChallengeAutoBattle.TryAutoGetReward(m_StaminaChestId, reason))
		{
			return;
		}
		if (num2 == 10)
		{
			m_HasOpenedRewardPage = true;
			PageGameActRedungeonRewardParams pageGameActRedungeonRewardParams = ClassManager.Get<PageGameActRedungeonRewardParams>();
			pageGameActRedungeonRewardParams.dungeonId = num;
			pageGameActRedungeonRewardParams.staminaChestId = m_StaminaChestId;
			pageGameActRedungeonRewardParams.openFromType = 1;
			pageGameActRedungeonRewardParams.callback = action;
			UIManager.Open<PageGameActRedungeonReward>(pageGameActRedungeonRewardParams);
		}
		else
		{
			if (proxyType == EWorldType.MultiDungeon && AzurWorld.MultipleDungeonMgr.CheckIsCrisisCrusade() && AzurWorld.MultipleDungeonMgr.HasLocalStaminaRewardGivenUp)
			{
				return;
			}
			m_HasOpenedRewardPage = true;
			LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
			EDungeonEntrustChallengeType curChallengeType = AzurWorld.DungeonEntrustManager.store.GetCurChallengeType();
			int value;
			if (proxyType == EWorldType.MultiDungeon && AzurWorld.MultipleDungeonMgr.CheckIsCrisisCrusade())
			{
				value = 5;
			}
			else
			{
				int num3;
				switch (curChallengeType)
				{
				case EDungeonEntrustChallengeType.MainEntrust:
					num3 = 1;
					break;
				case EDungeonEntrustChallengeType.SingleMaterial:
				case EDungeonEntrustChallengeType.MultiMaterial:
					num3 = 3;
					break;
				case EDungeonEntrustChallengeType.SingleWeeklyBoss:
				case EDungeonEntrustChallengeType.MultiWeeklyBoss:
					num3 = 4;
					break;
				default:
					num3 = 0;
					break;
				}
				value = num3;
			}
			luaOptions.table.Set("staminaChestId", m_StaminaChestId);
			luaOptions.table.Set("openFromType", value);
			luaOptions.table.Set("callback", action);
			UIManager.Open("pageDungeonReward", luaOptions);
		}
	}

	private void OnOpenChestStart(EWorldEvent id, VarList args)
	{
		AzurWorld.InteractMgr.SetWorldInteractEnabled(m_InteractSid, enabled: false);
		BeginExpPopupBlock();
		m_RewardTimes = args.GetInt(0);
		m_IsFirstClaimThisRound = AzurWorld.proxyCenter.curProxy.proxyType == EWorldType.MultiDungeon && AzurWorld.MultipleDungeonMgr.IsFirstRewardClaimPending;
		CSStaminaBoxGet cSStaminaBoxGet = ProtoFactory.Get<CSStaminaBoxGet>();
		cSStaminaBoxGet.boxId = (uint)m_StaminaChestId;
		cSStaminaBoxGet.times = (uint)m_RewardTimes;
		int lifecycleVersion = CaptureLifecycleVersion();
		NetManager.SendMessage(CSProtoIDType.CSProtoStaminaBoxGet, cSStaminaBoxGet, (int errorCode, object msgData) =>
		{
			if (IsLifecycleCurrent(lifecycleVersion))
			{
				OnReceiveStaminaChestReward(errorCode, msgData);
			}
		});
	}

	private void OnOpenChest(EWorldEvent id, VarList args)
	{
		WorldEntity worldEntity = Host.GetWorldEntity();
		if (worldEntity == null)
		{
			return;
		}
		Rewards rewards = new Rewards();
		rewards.rewards.AddRange(m_Reward.reward.rewards);
		if (m_Reward.extraReward != null)
		{
			rewards.rewards.AddRange(m_Reward.extraReward.rewards);
		}
		AzurWorld.DropItemMgr.DropReward(Host.GetWorldPosition() + Vector3.up * 0.5f, rewards, 0, 0, 0f, (int)m_Reward.reward.src);
		if (AzurWorld.proxyCenter.curProxy.proxyType == EWorldType.MultiDungeon)
		{
			MultipleCampaignRewardComponent.TryPlayClaimBubble(AzurWorld.playerMgr.myPlayerId);
			if (AzurWorld.MultipleDungeonMgr.CheckIsCrisisCrusade())
			{
				if (m_IsFirstClaimThisRound)
				{
					MultipleCampaignRewardComponent.TryPlayFirstOpenAnimation();
				}
			}
			else
			{
				PlayLocalOpenAnimation(worldEntity);
			}
		}
		else
		{
			PlayLocalOpenAnimation(worldEntity);
		}
	}

	private void OnExperienceBar(EWorldEvent id, VarList args)
	{
		EndExpPopupBlock("experience_event");
		m_WaitEvent = false;
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnOpenChestStart, OnOpenChestStart);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnOpenChest, OnOpenChest);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnExperienceBar, OnExperienceBar);
		if (AzurWorld.proxyCenter.curProxy.proxyType == EWorldType.MultiDungeon && AzurWorld.MultipleDungeonMgr.CheckIsCrisisCrusade())
		{
			return;
		}
		WorldEntity entity = Host.GetWorldEntity();
		if (entity != null)
		{
			WorldHelper.DissolveEntity(entity.BindHandle, destroy: false, 2f, isShow: false, EEntityHideSource.Common, () =>
			{
				AzurWorld.service.map.MarkObjectActiveState(entity.GetWorldGuid(), isActive: false, immediately: true);
			});
		}
	}

	private void OnOpenChestEnd(EWorldEvent id, VarList args)
	{
		VarList varList = VarList.Get();
		varList.AddObject(m_Reward.reward.rewards);
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnDungeonEntrustChestAcquire, varList);
		if (m_Reward.extraReward != null)
		{
			varList.Clear();
			varList.AddObject(m_Reward.extraReward.rewards);
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnDungeonEntrustExtraChestAcquire, varList);
		}
		if (AzurWorld.proxyCenter.curProxy.proxyType == EWorldType.MultiDungeon)
		{
			ObtainCallback();
		}
	}

	private void BeginExpPopupBlock()
	{
		if (m_ExpPopupBlockToken == 0)
		{
			m_ExpPopupBlockToken = LuaShitManager.GetTable("L_PlayerStore").DoFunc<int>("beginExpPopupBlock");
		}
	}

	private void EndExpPopupBlock(string reason)
	{
		if (m_ExpPopupBlockToken != 0)
		{
			int expPopupBlockToken = m_ExpPopupBlockToken;
			m_ExpPopupBlockToken = 0;
			LuaShitManager.GetTable("L_PlayerStore").DoAction("endExpPopupBlock", expPopupBlockToken);
		}
	}

	private void OnReceiveStaminaChestReward(int errorCode, object msgData)
	{
		if (errorCode == 0)
		{
			m_Reward = (SCStaminaReward)msgData;
			WorldEntity worldEntity = Host.GetWorldEntity();
			if (worldEntity == null)
			{
				EndExpPopupBlock("missing_chest");
			}
			else if (EntityManager.ControllingEntity?.entity is HeroEntity heroEntity)
			{
				OpenChestArgs openChestArgs = ClassManager.Get<OpenChestArgs>();
				openChestArgs.targetTrans = worldEntity.data.transform.GetRawTransform();
				TDStaminaChestDrop data = TDBaseTable<TDStaminaChestDropTable, TDStaminaChestDrop, int>.GetData(m_StaminaChestId);
				DataUtil.ParseRewardConfig(m_Reward.reward.rewards, needSort: true, DataUtil.ParseDropRewardConfig(data.drop));
				openChestArgs.reward.AddRange(m_Reward.reward.rewards);
				if (m_Reward.extraReward != null)
				{
					DataUtil.ParseRewardConfig(m_Reward.extraReward.rewards, needSort: true, DataUtil.ParseDropRewardConfig(data.dropUp));
					openChestArgs.extraReward.AddRange(m_Reward.extraReward.rewards);
				}
				if (MultipleCampaignRewardComponent.ShouldDeferSettleUntilTimer())
				{
					MultipleCampaignRewardComponent.CacheChestReward(m_Reward);
					openChestArgs.isSkipDispatchSettleEvents = true;
				}
				int token = m_ExpPopupBlockToken;
				int lifecycleVersion = CaptureLifecycleVersion();
				openChestArgs.onExperienceBarCancelled = () =>
				{
					if (IsLifecycleCurrent(lifecycleVersion) && m_ExpPopupBlockToken == token)
					{
						EndExpPopupBlock("state_cancelled");
					}
				};
				bool flag = heroEntity.state.ChangeState(EFsmStateType.OpenChest, openChestArgs);
				ClassManager.Free(openChestArgs);
				if (!flag)
				{
					EndExpPopupBlock("state_rejected");
				}
			}
			else
			{
				EndExpPopupBlock("missing_hero");
			}
		}
		else
		{
			EndExpPopupBlock("request_failed");
		}
	}

	private void ObtainCallback()
	{
		AudioManager.Play("Play_SFX_System_HUD_General_Item_Obtain");
	}

	private void PlayLocalOpenAnimation(AliveEntity entity)
	{
		MediaPackUtility.MediaPackPlay("pre_world_active_chest_silver", entity.BindHandle, 1f, EEffectBindType.Local);
		Animator componentInChildren = entity.data.transform.gameObject.GetComponentInChildren<Animator>();
		if (componentInChildren != null)
		{
			componentInChildren.Play("open");
			SetChildActive("particle/close", isActive: false);
			SetChildActive("particle/open", isActive: true);
		}
	}

	private void SetChildActive(string childName, bool isActive)
	{
		if (string.IsNullOrEmpty(childName) || string.IsNullOrWhiteSpace(childName))
		{
			return;
		}
		AliveEntity worldEntity = Host.GetWorldEntity();
		if (worldEntity == null)
		{
			return;
		}
		IModel model = worldEntity.model;
		if (model != null)
		{
			Transform transform = model.Get(childName);
			if (!(transform == null))
			{
				transform.gameObject.SetActive(isActive);
			}
		}
	}
}
