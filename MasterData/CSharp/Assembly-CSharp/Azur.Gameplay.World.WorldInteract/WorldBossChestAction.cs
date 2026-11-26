using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.UI;
using Azur.Gameplay.Units.World;
using Lens.Framework;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Args;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;

namespace Azur.Gameplay.World.WorldInteract;

public class WorldBossChestAction : WorldInteractActionBase
{
	private SCStaminaReward m_Reward;

	private bool m_WaitEvent;

	private int m_ExpPopupBlockToken;

	private int m_RewardTimes;

	private uint m_BoxId;

	private int m_InteractSid;

	private const string PARTICLE_CLOSE_CHILD_NAME = "particle/close";

	private const string PARTICLE_OPEN_CHILD_NAME = "particle/open";

	public override void InitAction(WorldInteractObject interact)
	{
		base.InitAction(interact);
		m_WaitEvent = false;
		m_InteractSid = interact.GetSID();
		SetChildActive("particle/close", isActive: true);
		SetChildActive("particle/open", isActive: false);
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
		return base.CanTrigger(inRange, data);
	}

	protected override void OnTriggerInteract(WorldInteractActionInvoker.InteractReason reason)
	{
		_ = Data;
		if ((uint)(reason - 1) > 1u)
		{
			return;
		}
		WorldEntity worldEntity = Host.GetWorldEntity();
		if (worldEntity != null)
		{
			LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
			m_BoxId = AzurWorld.StaminaChestMgr.FindBoxIdByBoxEntityId(worldEntity.data.entityId);
			luaOptions.table.Set("staminaChestId", m_BoxId);
			luaOptions.table.Set("openFromType", 2);
			UIManager.Open("pageDungeonReward", luaOptions);
			if (!m_WaitEvent)
			{
				m_WaitEvent = true;
				EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnOpenChestStart, OnOpenChestStart);
				EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnOpenChest, OnOpenChest);
				EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnExperienceBar, OnExperienceBar);
			}
		}
	}

	private void OnOpenChestStart(EWorldEvent id, VarList args)
	{
		AzurWorld.InteractMgr.SetWorldInteractEnabled(m_InteractSid, enabled: false);
		BeginExpPopupBlock();
		m_RewardTimes = args.GetInt(0);
		CSStaminaBoxGet cSStaminaBoxGet = ProtoFactory.Get<CSStaminaBoxGet>();
		cSStaminaBoxGet.boxId = m_BoxId;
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
		if (worldEntity != null)
		{
			Rewards rewards = new Rewards();
			rewards.rewards.AddRange(m_Reward.reward.rewards);
			if (m_Reward.extraReward != null)
			{
				rewards.rewards.AddRange(m_Reward.extraReward.rewards);
			}
			AzurWorld.DropItemMgr.DropReward(Host.GetWorldPosition() + Vector3.up * 0.5f, rewards, 0, 0, 0f, (int)m_Reward.reward.src);
			MediaPackUtility.MediaPackPlay("pre_world_active_chest_silver", worldEntity.BindHandle, 1f, EEffectBindType.Local);
			Animator componentInChildren = worldEntity.data.transform.gameObject.GetComponentInChildren<Animator>();
			if (componentInChildren != null)
			{
				componentInChildren.Play("open");
				SetChildActive("particle/close", isActive: false);
				SetChildActive("particle/open", isActive: true);
			}
		}
	}

	private void OnExperienceBar(EWorldEvent id, VarList args)
	{
		EndExpPopupBlock("experience_event");
		m_WaitEvent = false;
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnOpenChestStart, OnOpenChestStart);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnOpenChest, OnOpenChest);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnExperienceBar, OnExperienceBar);
		WorldEntity entity = Host.GetWorldEntity();
		if (entity == null)
		{
			return;
		}
		WorldHelper.DissolveEntity(entity.BindHandle, destroy: false, 2f, isShow: false, EEntityHideSource.Common, () =>
		{
			if (m_Reward != null)
			{
				List<CommonItem> rewards = m_Reward.reward.rewards;
				if (rewards.Count != 0)
				{
					WorldAdapter.ShowFullPageReward(rewards, null, null);
				}
			}
			if (entity.worldData != null)
			{
				ulong worldUnitId = entity.worldData.worldUnitId;
				WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(worldUnitId);
				if (worldUnit != null)
				{
					AzurWorld.worldUnitMgr.DestroyWorldUnit(worldUnit, immediately: true);
				}
			}
		});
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
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.ChallengOpenGetRewarded);
			WorldEntity worldEntity = Host.GetWorldEntity();
			if (worldEntity == null)
			{
				EndExpPopupBlock("missing_chest");
			}
			else if (EntityManager.ControllingEntity?.entity is HeroEntity heroEntity)
			{
				OpenChestArgs openChestArgs = ClassManager.Get<OpenChestArgs>();
				openChestArgs.targetTrans = worldEntity.data.transform.GetRawTransform();
				DataUtil.ParseRewardConfig(m_Reward.reward.rewards, needSort: true);
				openChestArgs.reward.AddRange(m_Reward.reward.rewards);
				if (m_Reward.extraReward != null)
				{
					DataUtil.ParseRewardConfig(m_Reward.extraReward.rewards, needSort: true);
					openChestArgs.extraReward.AddRange(m_Reward.extraReward.rewards);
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
