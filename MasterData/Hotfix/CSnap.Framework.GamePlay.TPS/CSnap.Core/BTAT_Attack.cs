using CSnap.Math;
using CustomGamePlay;
using Entitas;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using cfg.GamePlay;
using cfg.common;

namespace CSnap.Core;

[Name("Bot Attack", 0)]
[Category("行为树/Bot")]
public class BTAT_Attack : BT_ActionTask
{
	private enum EFireState
	{
		Wait,
		Fire,
		Charge,
		End
	}

	public BBParameter<int> targetEntity;

	private float m_fireWeaponTimestamp;

	private float m_attackDelay;

	private float m_chargeDelay;

	private float m_chargeTimer;

	private bool m_isChargeWeapon;

	private BotPerceptionComponent _perceptionComp;

	private EFireState m_fireState;

	protected override void OnExecute()
	{
		_perceptionComp = Context.OwnerEntity.GetComponent<BotPerceptionComponent, Game>();
		if (_perceptionComp == null)
		{
			EndAction(success: false);
			return;
		}
		m_attackDelay = _perceptionComp.BotProfiler.AttackDelay;
		World attachedEntityWorld = Context.AttachedEntityWorld;
		Entity currentWeaponEntity = PawnUtil.GetCurrentWeaponEntity(Context.OwnerEntity, attachedEntityWorld);
		m_isChargeWeapon = WeaponFireTypeUtil.IsChargingWeapon(attachedEntityWorld, currentWeaponEntity);
		if (m_isChargeWeapon)
		{
			FireMode currentFireMode = currentWeaponEntity.GetComponent<WeaponFireStateComponent, Game>().m_CurrentFireMode;
			WeaponFireLogicInstantConfigData weaponFireLogicInstantConfigData = WeaponConfigManager.Manager.GetWeaponFireLogicData(attachedEntityWorld, currentWeaponEntity.GetComponent<WeaponTagComponent, Game>().WeaponId, currentFireMode).FireLogicData as WeaponFireLogicInstantConfigData;
			if ((currentWeaponEntity.GetComponent<BaseCombatActorComponent>()?.BaseCombatActor as CombatActorWeapon)?.GetWeaponAdditionChargeComponent() != null)
			{
				float maxChargeDamageMultiplier = weaponFireLogicInstantConfigData.MaxChargeDamageMultiplier;
				float finalPropertyValue = GamePlayStaticUtils.GetFinalPropertyValue(attachedEntityWorld, Context.OwnerEntity.ID, EPropertyEnum.ChargeDamageMultiplierGrowthRate);
				float num = (1f + finalPropertyValue) * weaponFireLogicInstantConfigData.ChargeDamageMultiplierGrowthRate;
				m_chargeDelay = RandomUtil.worldRandomFloat(0.1f, math.min(10f, (num > 0f) ? (maxChargeDamageMultiplier / num) : 1f));
			}
			else
			{
				m_chargeDelay = 0f;
			}
		}
		else
		{
			m_chargeDelay = 0f;
		}
		m_fireState = EFireState.Wait;
	}

	protected override void OnUpdate()
	{
		if (Context.AttachedEntityWorld?.GetEntity((uint)targetEntity.value) == null || _perceptionComp == null)
		{
			EndAction(success: false);
		}
		else
		{
			DoAttack();
		}
	}

	protected void DoAttack()
	{
		switch (m_fireState)
		{
		case EFireState.Wait:
			AddFireInput(isFiring: false, isStartFire: false);
			if (elapsedTime >= m_fireWeaponTimestamp && elapsedTime >= m_attackDelay)
			{
				m_fireState = EFireState.Fire;
			}
			break;
		case EFireState.Fire:
			AddFireInput(isFiring: true, isStartFire: true);
			m_fireWeaponTimestamp = _perceptionComp.BotProfiler.FiringInterval;
			if (!m_isChargeWeapon)
			{
				m_fireState = EFireState.End;
				break;
			}
			m_chargeTimer = elapsedTime + m_chargeDelay;
			m_fireState = EFireState.Charge;
			break;
		case EFireState.Charge:
			if (elapsedTime < m_chargeTimer)
			{
				AddFireInput(isFiring: true, isStartFire: false);
			}
			else
			{
				m_fireState = EFireState.End;
			}
			break;
		default:
			EndAction(success: true);
			return;
		}
		if (m_fireState == EFireState.End)
		{
			EndAction(success: true);
		}
	}

	protected override void OnPause()
	{
		OnStop();
	}

	protected override void OnStop(bool interrupt)
	{
		m_chargeTimer = 0f;
		m_chargeDelay = 0f;
		if (m_isChargeWeapon | interrupt)
		{
			AddFireInput(isFiring: false, isStartFire: false);
		}
	}

	private void AddFireInput(bool isFiring, bool isStartFire)
	{
		Entity entity = Context.AttachedEntityWorld?.GetEntity((Context.OwnerEntity?.GetComponent<RoleAvatarInfoComponent, Game>()?.PlayerEntityId).GetValueOrDefault());
		if (entity != null)
		{
			PlayerInputComponent component = entity.GetComponent<PlayerInputComponent, Game>();
			component.IsReAmmo = false;
			if (isFiring)
			{
				component.IsFiringList.Add(item: true);
			}
			else
			{
				component.IsFiringList.Clear();
			}
			component.IsStartFireList.Add(isStartFire);
		}
	}
}
