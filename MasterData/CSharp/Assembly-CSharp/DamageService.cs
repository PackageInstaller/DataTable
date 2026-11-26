using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.World.Service;
using Gameplay.Utility;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using Protocal.ProtoID;

public class DamageService : BaseService, IServiceUpdate, IService
{
	private List<HurtInfo> m_Damages;

	private float m_PreSendTime;

	private float m_CurTime;

	private HurtInfo m_Record;

	private Queue<EntityStatusChange> m_ChangeData;

	private float m_CurInterval;

	private ulong m_PuzzleUUID;

	private static int s_DamageIndex;

	private static readonly Dictionary<int, DamageIndexSnapshot> s_Snapshots = new Dictionary<int, DamageIndexSnapshot>();

	private static readonly Dictionary<ulong, string> s_ServerCalcEcho = new Dictionary<ulong, string>();

	public float updateFrequency => 10f;

	private static bool DpsLogEnabled
	{
		get
		{
			if (Singleton<DPSRecordManager>.isInstanced)
			{
				if (!DPSRecordManager.GetIsRecording())
				{
					return DPSRecordManager.outputConsole;
				}
				return true;
			}
			return false;
		}
	}

	public bool isServerDamage { get; private set; }

	public override void InitService()
	{
		m_Damages = new List<HurtInfo>();
		m_ChangeData = new Queue<EntityStatusChange>();
		AddNetListener(CSProtoIDType.CSProtoShieldInfoNtf, ShieldInfoNtf);
		AddNetListener(CSProtoIDType.SCProtoShieldInfoDelNtf, ShieldInfoNtf);
		AddNetListener(CSProtoIDType.CSProtoFightBreakNtf, BreakNtf);
		AddNetListener(CSProtoIDType.SCProtoServerDamageModeSync, OnServerDamageModeSync);
		AddNetListener(CSProtoIDType.SCProtoServerDebugInfoNtf, OnServerCalcEcho);
	}

	private void OnServerDamageModeSync(int errorcode, object msgdata)
	{
		if (msgdata is SCServerDamageModeSync sCServerDamageModeSync)
		{
			isServerDamage = sCServerDamageModeSync.isServerDamage;
		}
	}

	private void OnServerCalcEcho(int errorcode, object msgdata)
	{
		if (!DpsLogEnabled || !(msgdata is ServerDebugInfo serverDebugInfo) || string.IsNullOrEmpty(serverDebugInfo.info))
		{
			return;
		}
		string info = serverDebugInfo.info;
		int num = info.IndexOf("element_uid : ");
		if (num < 0)
		{
			return;
		}
		int num2 = num + "element_uid : ".Length;
		int i;
		for (i = num2; i < info.Length && char.IsDigit(info.get_Chars(i)); i++)
		{
		}
		if (i != num2 && ulong.TryParse(info.Substring(num2, i - num2), out var result))
		{
			s_ServerCalcEcho.set_Item(result, info);
			if (s_ServerCalcEcho.Count > 128)
			{
				s_ServerCalcEcho.Clear();
			}
		}
	}

	public override void Dispose()
	{
		base.Dispose();
		ClearData();
		isServerDamage = false;
	}

	private void ClearData()
	{
		m_ChangeData.Clear();
		m_Damages.Clear();
		s_Snapshots.Clear();
	}

	public void OnUpdate(float deltaTime)
	{
		if (!Macro.IsBattleSimulator && NetManager.IsReconnecting)
		{
			ClearData();
		}
	}

	public void ClearPauseData()
	{
	}

	public void HurtInfoNtf(HurtInfo _info)
	{
		using (new ProfilerScopeName("DamageService.HurtInfoNtf"))
		{
			m_DataService.SyncHurtInfo(_info);
			AliveEntity aliveEntityByUUID = BaseService.GetAliveEntityByUUID(_info.tarId);
			if (aliveEntityByUUID != null)
			{
				aliveEntityByUUID.damageNetwork?.HurtInfoNtf(_info);
				aliveEntityByUUID.data.aliveProperty.RemoveDamageIndex(_info, out var _);
			}
			EventAdapter<EServiceEvent>.instance.Dispatch(EServiceEvent.OnEntityHrtSync, VarList.Get() < _info.tarId < _info.fromId < _info.hpChange);
		}
	}

	private void ShieldInfoNtf(int _code, object _obj)
	{
		using (new ProfilerScopeName("DamageService.ShieldInfoNtf"))
		{
			if (_obj is SCShieldInfo sCShieldInfo)
			{
				BaseService.GetAliveEntityByUUID(sCShieldInfo.uuid)?.damageNetwork?.ShieldInfoNtf(sCShieldInfo);
			}
		}
	}

	private void BreakNtf(int _code, object _obj)
	{
		if (WeakBreakSystem.UseLocalBreakLogic || !(_obj is SCFightBreak sCFightBreak))
		{
			return;
		}
		using (new ProfilerScopeName("DamageService.BreakNtf"))
		{
			foreach (BreakInfo info in sCFightBreak.infos)
			{
				if (info?.val != null)
				{
					AzurWorld.service.entity.SetBreakData(info.tarId, info.val);
					BaseService.GetAliveEntityByUUID(info.tarId)?.damageNetwork.BreakNtf(info);
				}
			}
		}
	}

	public static void SyncHurt(DamageRecord _record, EntityHandle _entity, bool _isForce = false)
	{
		if ((!Macro.useDebugCMD || _entity.entity == null || !DebugCmdManager.IsDaddy(_entity.entity.data.entityId)) && (_entity.entity == null || _entity.entity.data.entityType != EEntityType.Hero || !EntityManager.IsHeroIgnoreHurt))
		{
			ServiceProxy.Instance.Get<DamageService>().AddDamageData(_record, _entity, _isForce);
		}
	}

	private void AddDamageData(DamageRecord _record, EntityHandle _entity, bool _isForce = false)
	{
		using (new ProfilerScopeName("DamageService.AddDamageData"))
		{
			float realDamage = _record.RealDamage;
			AliveEntity entity = _entity.GetEntity<AliveEntity>();
			if (Macro.IsBattleSimulator && realDamage != 0f && !entity.data.IsBeKill && entity.data.aliveProperty.LocalHp <= 0f)
			{
				entity.data.IsBeKill = true;
				entity.data.damageRecordProperty.latestAttacker = _record.attacker;
				TriggerKillEvent(_entity);
			}
			_record.TargetEntity = _entity;
			if (!Macro.IsBattleSimulator)
			{
				if (s_DamageIndex == int.MaxValue)
				{
					s_DamageIndex = 0;
				}
				DamageIndex damageIndex = new DamageIndex
				{
					changedHp = (int)(0f - realDamage),
					expectedHpChange = _record.ExpectedHpChange,
					index = ++s_DamageIndex,
					elementConfigId = _record.elementId
				};
				entity.data.aliveProperty.AddDamageIndex(damageIndex);
				if (DpsLogEnabled)
				{
					s_Snapshots.set_Item(damageIndex.index, new DamageIndexSnapshot
					{
						index = damageIndex.index,
						uniqueId = _record.uniqueId,
						skillId = _record.dmgSkillId,
						preShieldDamage = _record.preShieldDamage,
						shieldedValue = _record.shieldedValue,
						isLockBlood = _record.IsLockBlood,
						hpLockDesc = _record.hpLockDesc,
						formula = _record.formula
					});
				}
				HurtInfo hurtInfo = ParseInfo(_record, realDamage);
				hurtInfo.dmgIncId = (uint)damageIndex.index;
				BattleService.AddHurtInfo(hurtInfo);
			}
		}
	}

	private HurtInfo ParseInfo(DamageRecord damageRecord, float syncDamage)
	{
		HurtInfo hurtInfo = ProtoFactory.Get<HurtInfo>();
		if (damageRecord.attacker.entity.data.entityType == EEntityType.PuzzleItem)
		{
			ulong uUID = damageRecord.attacker.GetEntity<AliveEntity>().data.UUID;
			hurtInfo.fromId = ((uUID != 0L) ? uUID : GetPuzzleUUID());
		}
		else
		{
			hurtInfo.fromId = damageRecord.attacker.GetEntity<AliveEntity>().data.UUID;
		}
		hurtInfo.skillId = (uint)damageRecord.dmgSkillId;
		hurtInfo.hpChange = -(int)syncDamage;
		hurtInfo.realDamage = damageRecord.ExpectedHpChange;
		hurtInfo.isBreak = damageRecord.isBreak;
		if (damageRecord.TargetEntity != null)
		{
			hurtInfo.tarId = damageRecord.TargetEntity.GetEntity<AliveEntity>().data.UUID;
		}
		if (syncDamage > 0f)
		{
			hurtInfo.hpLocked = damageRecord.IsLockBlood;
		}
		hurtInfo.fromSp = (int)((float)damageRecord.attacker.GetEntity<AliveEntity>().data.aliveProperty.luaSp * 100f);
		if (damageRecord.TargetEntity != null)
		{
			hurtInfo.tarSp = (int)(damageRecord.TargetEntity.GetEntity<AliveEntity>().data.aliveProperty.sp * 100f);
		}
		if (damageRecord.shieldID >= 0)
		{
			ShieldInfo shieldInfo = ProtoFactory.Get<ShieldInfo>();
			shieldInfo.id = (uint)damageRecord.shieldID;
			shieldInfo.val = damageRecord.shieldChg;
			hurtInfo.shieldChgs.Add(shieldInfo);
		}
		hurtInfo.elementuniqueId = damageRecord.uniqueId;
		return hurtInfo;
	}

	public void SendWitchTimeReq(ulong uid)
	{
		CSWitchTimeReq cSWitchTimeReq = ProtoFactory.Get<CSWitchTimeReq>();
		cSWitchTimeReq.uuid = uid;
		NetManager.SendMessage(CSProtoIDType.CSProtoWitchTime, cSWitchTimeReq);
	}

	private ulong GetPuzzleUUID()
	{
		if (m_PuzzleUUID == 0L)
		{
			m_PuzzleUUID = EntityManager.GetUUID(0, 0, 0, FightObjType.FOPuzzleObj);
		}
		return m_PuzzleUUID;
	}

	public void TriggerKillEvent(EntityHandle aliveEntityHandle)
	{
		AliveEntity aliveEntity = aliveEntityHandle?.GetEntity<AliveEntity>();
		if (aliveEntity == null)
		{
			return;
		}
		AliveEntity aliveEntity2 = aliveEntity.data.damageRecordProperty.latestAttacker?.GetEntity<AliveEntity>();
		if (aliveEntity2 != null && aliveEntity2.IsValid())
		{
			if (aliveEntity2 is BulletEntity bulletEntity)
			{
				aliveEntity2 = bulletEntity.data.owner?.entity as AliveEntity;
			}
			if (aliveEntity2 is IndependentEntity independentEntity)
			{
				aliveEntity2 = independentEntity.data.owner?.entity as AliveEntity;
			}
			if (aliveEntity2 is ItemEntity itemEntity)
			{
				aliveEntity2 = itemEntity.data.owner?.entity as AliveEntity;
			}
			if (aliveEntity2 != null && aliveEntity2.IsValid() && aliveEntity2.data.summonProperty.summonAgent != null)
			{
				aliveEntity2 = aliveEntity2.data.summonProperty.owner?.entity as AliveEntity;
			}
			if (aliveEntity2 != null && aliveEntity2.IsValid())
			{
				if (aliveEntity2.data.campType != aliveEntity.data.campType)
				{
					SkillUtility.InvokeTriggerElementHandle(aliveEntity2.BindHandle, aliveEntity2.BindHandle, aliveEntityHandle, EElementTriggerEventType.KillEvent);
				}
				RecordManager.KillRecord(aliveEntity2, aliveEntity);
			}
		}
		foreach (int item in DPSRecordManager.GetDamaged(aliveEntity.data.entityId))
		{
			AliveEntity aliveEntity3 = EntityManager.GetAliveEntity(item)?.entity as AliveEntity;
			if (aliveEntity3 != null && aliveEntity3.IsValid())
			{
				if (aliveEntity3 is BulletEntity bulletEntity2)
				{
					aliveEntity3 = bulletEntity2.data.owner?.entity as AliveEntity;
				}
				if (aliveEntity3 is IndependentEntity independentEntity2)
				{
					aliveEntity3 = independentEntity2.data.owner?.entity as AliveEntity;
				}
				if (aliveEntity3 is ItemEntity itemEntity2)
				{
					aliveEntity3 = itemEntity2.data.owner?.entity as AliveEntity;
				}
				if (aliveEntity2 != null && aliveEntity2.IsValid() && aliveEntity3.data.summonProperty.summonAgent != null)
				{
					aliveEntity3 = aliveEntity3.data.summonProperty.owner.entity as AliveEntity;
				}
				if (aliveEntity3 != null && aliveEntity3.IsValid())
				{
					SkillUtility.InvokeTriggerElementHandle(aliveEntity3.BindHandle, aliveEntity3.BindHandle, aliveEntityHandle, EElementTriggerEventType.ParticipateKillEvent);
				}
			}
		}
	}

	public void AddChangeData(EntityStatusChange _change, bool _isForce = false)
	{
		if (!Macro.IsBattleSimulator)
		{
			HurtInfo hurtInfo = ProtoFactory.Get<HurtInfo>();
			hurtInfo.fromId = _change.Target.data.UUID;
			hurtInfo.tarId = _change.Target.data.UUID;
			if (_change.ChangeHp != 0)
			{
				hurtInfo.hpChange = _change.ChangeHp;
			}
			if (_change.isTargetSP)
			{
				hurtInfo.tarSp = (int)(_change.TargetSp * 100f);
			}
			if (_change.isChangeSp)
			{
				hurtInfo.deltaSp = (int)(_change.ChangeSp * 100f);
			}
			BattleService.AddHurtInfo(hurtInfo);
		}
	}

	public static void SyncBreakData(EntityHandle _entity)
	{
	}

	public void AddShieldData(AliveEntity entity, ShieldData shieldData)
	{
		if (!Macro.IsBattleSimulator)
		{
			CSShieldInfo cSShieldInfo = ProtoFactory.Get<CSShieldInfo>();
			cSShieldInfo.uuid = entity.data.UUID;
			ShieldInfo shieldInfo = ProtoFactory.Get<ShieldInfo>();
			shieldInfo.id = (uint)shieldData.id;
			shieldInfo.val = shieldData.shieldHp;
			cSShieldInfo.shields.Add(shieldInfo);
			NetManager.SendMessage(CSProtoIDType.CSProtoShieldInfo, cSShieldInfo, null, isMask: false);
		}
	}

	public void RemoveShieldData(AliveEntity entity, int shieldId)
	{
		if (!Macro.IsBattleSimulator)
		{
			CSShieldInfoDel cSShieldInfoDel = ProtoFactory.Get<CSShieldInfoDel>();
			cSShieldInfoDel.uuid = entity.data.UUID;
			cSShieldInfoDel.shieldIds = new uint[1] { (uint)shieldId };
			NetManager.SendMessage(CSProtoIDType.CSProtoShieldInfoDel, cSShieldInfoDel, null, isMask: false);
		}
	}
}
