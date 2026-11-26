using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld.UIEffect;

public class CombatShieldRefreshProcess : CombatEffectBaseProcess
{
	public class ShieldInfo : IClass
	{
		public int entityId;

		public ECampType campType;

		public EEntityType entityType;

		public float shieldPer;

		public uint objIndex { get; set; }

		public int version { get; set; }

		public void OnReset()
		{
			entityId = 0;
			shieldPer = 0f;
			campType = ECampType.None;
			entityType = EEntityType.None;
		}
	}

	private Dictionary<int, ShieldInfo> m_pendingShields = new Dictionary<int, ShieldInfo>(16);

	public override void Initialize()
	{
	}

	private void OnUIRefreshEvent(EBattleEvents id, VarList args)
	{
		if (args.GetObject(0) is ShieldInfo shieldInfo)
		{
			if (m_pendingShields.TryGetValue(shieldInfo.entityId, out var value))
			{
				ClassManager.Free(value);
			}
			m_pendingShields.set_Item(shieldInfo.entityId, shieldInfo);
		}
	}

	public override void Start()
	{
		EventAdapter<EBattleEvents>.instance.RegisterEvent(EBattleEvents.UIRefreshEvent, OnUIRefreshEvent);
	}

	public override void Update()
	{
	}

	public override void LateUpdate()
	{
		if (m_pendingShields.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<int, ShieldInfo> pendingShield in m_pendingShields)
		{
			ShieldInfo value = pendingShield.Value;
			CommonFloatEventArgs e = ClassManager.Get<CommonFloatEventArgs>();
			e.floatArg = value.shieldPer;
			e.entityId = value.entityId;
			ExternalManager.DispatchEvent(EExternalEventType.RefreshShield, e);
			ClassManager.Free(e);
			if (value.campType == ECampType.Monster && value.entityType == EEntityType.Monster)
			{
				EntityHandle entity = EntityManager.GetEntity(value.entityId);
				if (entity != null && entity.IsValid() && entity.GetData<MonsterData>().config.enemyType == 1)
				{
					MediaPackUtility.CustomMediaPackPlay(entity, EMediaPackBattleEvent.HitBossShield);
				}
			}
			ClassManager.Free(value);
		}
		m_pendingShields.Clear();
	}

	public override void Clear()
	{
		EventAdapter<EBattleEvents>.instance.Cancel(EBattleEvents.UIRefreshEvent, OnUIRefreshEvent);
		foreach (KeyValuePair<int, ShieldInfo> pendingShield in m_pendingShields)
		{
			ClassManager.Free(pendingShield.Value);
		}
		m_pendingShields.Clear();
	}

	public override void Dispose()
	{
	}
}
