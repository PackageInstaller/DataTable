using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Log;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class PopperPartyViewDisplay
{
	public enum EBombPlayerState
	{
		None,
		HaveBomb,
		PlayerReady,
		EffectReady
	}

	public static bool DEBUG_BOMB_FLAG;

	private int m_BombBallEffectId;

	private int m_BombLightEffectId;

	private Vector3 m_BombRotSpeed;

	private IEffect m_BombBallEffect;

	private int m_InvokeId;

	private uint m_HaveBombPlayerUID;

	private bool m_IsHaveBombPlayerValid;

	private EBombPlayerState m_HaveBombPlayerState;

	private Quaternion m_Quaternion = Quaternion.identity;

	private EntityHandle m_HaveBombHero;

	private int m_BombExplodeStage;

	private PopperPartyMgr m_Mgr;

	public void OnOtherPlayerCreate(EntityHandle handle, uint playerUID)
	{
		if (m_Mgr != null && m_Mgr.IsInPopperPary() && m_HaveBombPlayerUID == playerUID)
		{
			OnEntitySet(handle);
		}
	}

	public void OnMainControlSet(EntityHandle handle, uint playerUID)
	{
		if (m_Mgr != null && m_Mgr.IsInPopperPary() && m_HaveBombPlayerUID == playerUID)
		{
			OnEntitySet(handle);
		}
	}

	public void OnEntityRemove(EntityHandle obj)
	{
		if (m_HaveBombHero == obj)
		{
			OnHaveBombPlayerChangeClear();
		}
	}

	public void OnBombExplodeStageChange(int stage)
	{
		bool isStageChange = m_BombExplodeStage != stage;
		m_BombExplodeStage = stage;
		PlayLoopEffect(m_HaveBombHero, isStageChange);
	}

	public void OnPlayerDead(uint playerUID)
	{
		if (m_HaveBombPlayerUID == playerUID)
		{
			if (m_HaveBombHero != null && m_HaveBombHero.IsValid())
			{
				MediaPackUtility.MediaPackPlay("pre_popperparty_bomb_end_01", m_HaveBombHero, 3f, EEffectBindType.Local, string.Empty, m_Mgr.GetEffectHeight(m_HaveBombHero));
			}
			OnHaveBombPlayerChangeClear();
		}
	}

	public void OnUpdate(float dt)
	{
		long bombExplodeTime = m_Mgr.GetBombExplodeTime();
		if (bombExplodeTime <= 0)
		{
			return;
		}
		long num = m_Mgr.GetBombPaseEndTime();
		if (TimeUtility.NowMillisecond > (double)num)
		{
			num = (long)TimeUtility.NowMillisecond;
		}
		double num2 = (double)(bombExplodeTime - num) / 1000.0;
		if (m_HaveBombHero != null && m_HaveBombHero.IsValid())
		{
			if (DEBUG_BOMB_FLAG && null != Camera.main)
			{
				Vector3 position = m_HaveBombHero.GetEntity<AliveEntity>().transform.position + new Vector3(0f, 2.5f, 0f);
				Quaternion rotation = Quaternion.Euler(0f, Camera.main.transform.eulerAngles.y + 180f, 0f);
				VisualizeDebugManager.DrawString3D(position, rotation, num2.ToString("F1"), Color.yellow, 1.5f);
			}
			if (m_BombBallEffect != null && null != m_BombBallEffect.gameObject)
			{
				Quaternion quaternion = Quaternion.Euler(dt * m_BombRotSpeed);
				m_Quaternion = quaternion * m_Quaternion;
				m_BombBallEffect.transform.rotation = m_Quaternion;
			}
		}
	}

	private void PlayLoopEffect(EntityHandle entity, bool isStageChange)
	{
		if (entity == null || !entity.IsValid())
		{
			return;
		}
		if (m_BombLightEffectId > 0)
		{
			if (!isStageChange)
			{
				return;
			}
			MediaPackUtility.MediaPackRemove(entity, m_BombLightEffectId);
			m_BombLightEffectId = 0;
		}
		string packName = string.Empty;
		switch (m_BombExplodeStage)
		{
		case 1:
			packName = "pre_popperparty_bomb_loop_01";
			m_BombRotSpeed = m_Mgr.GetSpeed1();
			break;
		case 2:
			packName = "pre_popperparty_bomb_loop_02";
			m_BombRotSpeed = m_Mgr.GetSpeed2();
			break;
		case 3:
			packName = "pre_popperparty_bomb_loop_03";
			m_BombRotSpeed = m_Mgr.GetSpeed3();
			break;
		}
		MediaPackOption option = default;
		option.Reset();
		option.packName = packName;
		option.entity = entity;
		option.duration = 999999f;
		option.posOffset = m_Mgr.GetEffectHeight(m_HaveBombHero);
		option.bindType = EEffectBindType.Local;
		option.bindTarget = EEffectBindTarget.Self;
		m_BombLightEffectId = MediaPackUtility.MediaPackPlay(option);
	}

	public void OnHaveBombPlayerChangeSet(uint playerUID)
	{
		EntityHandle entityHandle = null;
		if (m_Mgr.IsSelfHaveBomb())
		{
			entityHandle = EntityManager.ControllingHeroEntity;
		}
		else
		{
			foreach (EntityHandle allHero in EntityManager.GetAllHeroes())
			{
				allHero.GetEntity<HeroEntity>();
				if (m_Mgr.GetPlayerUUID(allHero) == playerUID)
				{
					entityHandle = allHero;
				}
			}
		}
		_ = entityHandle?.GetEntity<AliveEntity>()?.data.entityId;
		int num;
		if (entityHandle != null)
		{
			num = (entityHandle.IsValid() ? 1 : 0);
			if (num != 0)
			{
				m_HaveBombPlayerState = EBombPlayerState.PlayerReady;
				goto IL_0096;
			}
		}
		else
		{
			num = 0;
		}
		m_HaveBombPlayerState = EBombPlayerState.HaveBomb;
		goto IL_0096;
		IL_0096:
		m_HaveBombHero = entityHandle;
		m_HaveBombPlayerUID = playerUID;
		if (num != 0)
		{
			OnEntitySet(entityHandle);
		}
	}

	private void OnEntitySet(EntityHandle handle)
	{
		m_HaveBombHero = handle;
		if (handle == null || !handle.IsValid())
		{
			MJLog.LogError("[PopperParty]OnEntitySet handle Invalid[{0}][{1}]", m_HaveBombPlayerUID, m_HaveBombPlayerState, ELogModule.PopperParty);
			return;
		}
		handle.GetEntity<AliveEntity>().state.ForceChangeState(EFsmStateType.PopperPartyGetBomb);
		MediaPackUtility.MediaPackPlay("pre_popperparty_bomb_start_01", handle, 3f, EEffectBindType.Local, string.Empty, m_Mgr.GetEffectHeight(handle));
		MediaPackUtility.MediaPackPlay("pre_popperparty_ribbon_loop_01", handle, 3f, EEffectBindType.Local, string.Empty, m_Mgr.GetEffectHeight(handle, m_Mgr.GetBombRobbinEffectOffset()));
		if (m_InvokeId > 0)
		{
			TimerMgr.instance.Stop(m_InvokeId, executeImmediately: true);
			m_InvokeId = 0;
		}
		float bombBallEffectDelay = m_Mgr.GetBombBallEffectDelay();
		m_InvokeId = TimerMgr.instance.Once((float t) =>
		{
			m_InvokeId = 0;
			OnPlayerEffect(handle);
		}, bombBallEffectDelay);
		_ = handle.GetEntity<AliveEntity>()?.data.entityId;
	}

	private void OnPlayerEffect(EntityHandle handle)
	{
		PlayBombEffect(handle);
		PlayLoopEffect(handle, isStageChange: true);
		m_HaveBombPlayerState = EBombPlayerState.EffectReady;
	}

	public void OnHaveBombPlayerChangeClear()
	{
		_ = m_HaveBombHero?.GetEntity<HeroEntity>()?.data?.entityId;
		if (m_InvokeId > 0)
		{
			TimerMgr.instance.Stop(m_InvokeId, executeImmediately: true);
			m_InvokeId = 0;
		}
		EntityHandle haveBombHero = m_HaveBombHero;
		m_HaveBombHero = null;
		m_BombExplodeStage = 0;
		m_HaveBombPlayerUID = 0u;
		if (m_BombBallEffect != null && null != m_BombBallEffect.gameObject)
		{
			m_BombBallEffect.gameObject.SetActive(value: false);
		}
		m_BombBallEffect = null;
		if (haveBombHero != null && haveBombHero.IsValid())
		{
			MediaPackUtility.MediaPackRemove(haveBombHero, m_BombLightEffectId);
			MediaPackUtility.MediaPackRemove(haveBombHero, m_BombBallEffectId);
		}
		m_BombLightEffectId = 0;
		m_BombBallEffectId = 0;
		m_HaveBombPlayerState = EBombPlayerState.None;
	}

	public void PlayBombEffect(EntityHandle entity)
	{
		if (m_BombBallEffectId > 0)
		{
			if (m_BombBallEffect != null && null != m_BombBallEffect.gameObject)
			{
				m_BombBallEffect.gameObject.SetActive(value: false);
			}
			m_BombBallEffect = null;
			MediaPackUtility.MediaPackRemove(entity, m_BombBallEffectId);
			m_BombBallEffectId = 0;
		}
		if (entity != null && entity.IsValid())
		{
			MediaPackOption option = default;
			option.Reset();
			option.packName = "pre_popperparty_ball";
			option.entity = entity;
			option.duration = 999999f;
			option.posOffset = m_Mgr.GetEffectHeight(entity);
			option.bindType = EEffectBindType.Local;
			option.bindTarget = EEffectBindTarget.Self;
			option.createCallback = OnEffectCreated;
			m_BombBallEffectId = MediaPackUtility.MediaPackPlay(option);
		}
	}

	private void OnEffectCreated(IEffect obj)
	{
		m_BombBallEffect = obj;
	}

	public void OnQuit()
	{
		OnHaveBombPlayerChangeClear();
	}

	public void OnStart()
	{
	}

	public void Dispose()
	{
		OnQuit();
		UIManager.UnregisterEvent(EUIStatus.Closed, OnPageClosed);
	}

	public void Init(PopperPartyMgr mgr)
	{
		m_Mgr = mgr;
		UIManager.RegisterEvent(EUIStatus.Closed, OnPageClosed);
	}

	private void OnPageClosed(EUIStatus id, VarList args)
	{
		if (m_Mgr != null && m_Mgr.IsInPopperPary() && string.Equals(args.GetString(0), "loading"))
		{
			InvokeManager.Call(PlayBornEffect, 0, 5);
		}
	}

	private void PlayBornEffect(int value)
	{
		if (EntityManager.ControllingEntity.IsValid())
		{
			MediaPackUtility.MediaPackPlay("22_0002", EntityManager.ControllingEntity, 3f, EEffectBindType.Local, "", Vector3.zero);
		}
	}
}
