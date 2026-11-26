using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.Service;

namespace Lens.Gameplay.Modules.BigWorld;

public class BNetSyncSystem : ISystem, IClass, IUpdate, ITransmit
{
	private EntityHandle m_entityHandel;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public string className { get; set; } = "BNetSyncSystem";

	public bool isUpdateFrameAble { get; } = true;

	public bool staticBeforeUpdateCondition => false;

	public bool staticLateUpdateCondition => false;

	public void OnReset()
	{
		AliveEntity entity = m_entityHandel.GetEntity<AliveEntity>();
		if (entity.handler != null)
		{
			entity.handler?.onCommonDamageRecordHandler.Remove(OnCollectDamage);
			entity.handler?.onUncommonDamageRecordHandler.Remove(OnCollectDamage);
		}
	}

	public async UniTask Initialize(EntityHandle unit)
	{
		if (unit != null && unit.entity.data != null)
		{
			m_entityHandel = unit;
			AliveEntity entity = m_entityHandel.GetEntity<AliveEntity>();
			if (entity != null)
			{
				entity.handler?.onCommonDamageRecordHandler.Add(OnCollectDamage);
				entity.handler?.onUncommonDamageRecordHandler.Add(OnCollectDamage);
			}
		}
	}

	void ITransmit.OnTransmit(ETransmitType type, ITransmitArgs _args)
	{
		if (type == ETransmitType.RecvHurtInfo)
		{
			AliveEntity entity = m_entityHandel.GetEntity<AliveEntity>();
			TransmitArgRecvHurt transmitArgRecvHurt = _args as TransmitArgRecvHurt;
			if (transmitArgRecvHurt.isCurHp)
			{
				entity.data.aliveProperty.SetHp(transmitArgRecvHurt.curHp, fromServer: true);
			}
			if (transmitArgRecvHurt.isCurSp)
			{
				entity.data.aliveProperty.SetSp(transmitArgRecvHurt.curSp, fromServer: true);
			}
			if (transmitArgRecvHurt.isDeltaSp)
			{
				float value = entity.data.aliveProperty.sp + transmitArgRecvHurt.deltaSp;
				entity.data.aliveProperty.SetSp(value, fromServer: true);
			}
		}
	}

	private void OnCollectDamage(DamageRecord record)
	{
		DamageService.SyncHurt(record, m_entityHandel, record.forceSync);
	}

	private void OnReceiveDamage(uint hpValue)
	{
	}

	void IUpdate.OnBeforeUpdate()
	{
	}

	void IUpdate.OnUpdateDeltaTime(float deltaTime)
	{
	}

	void IUpdate.OnLateUpdate()
	{
	}
}
