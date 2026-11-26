using System;
using System.Collections.Generic;
using System.Threading;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Cysharp.Text;
using Cysharp.Threading.Tasks;
using Gameplay.Modules.BigWorld.Core.Enum;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.KiboDuelSimulator;
using Lens.Gameplay.Story;
using Lens.Gameplay.UI;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class KiBoSummonSystem : BaseManualUpdateSystem, ITransmit
{
	public enum KiboSummonState
	{
		Storyinterrupt = 0,
		None = Storyinterrupt,
		Start = 1,
		ModelReady = 2,
		Confirm = 3
	}

	private KiBoSummonCtrl m_summonCtrl = new KiBoSummonCtrl();

	private Dictionary<ulong, int> m_guid2EntityDict = new Dictionary<ulong, int>();

	private Dictionary<ulong, ulong> m_srcGuid2EntityGuidDict = new Dictionary<ulong, ulong>();

	private Dictionary<ulong, KiBoSummonModel> m_EntityGuid2ModelDict = new Dictionary<ulong, KiBoSummonModel>();

	private Dictionary<int, Action<EntityHandle>> m_entity2EndCbDict = new Dictionary<int, Action<EntityHandle>>();

	private Dictionary<int, KiBoEntityFadeInCtrl> m_fadeInCtrlDict = new Dictionary<int, KiBoEntityFadeInCtrl>();

	private EntityHandle m_entity;

	private KiBoSummonModel m_CurSummonKiBo = new KiBoSummonModel();

	private List<KiBoSummonModel> m_ConfirmSummonList = new List<KiBoSummonModel>();

	private Dictionary<ulong, KiBoSummonModel> m_NetReqSummonDict = new Dictionary<ulong, KiBoSummonModel>();

	private Queue<KiBoSummonModel> m_FreeSummonList = new Queue<KiBoSummonModel>();

	private List<EffectPool.EffectHandleRef> m_SummonEffectList = new List<EffectPool.EffectHandleRef>();

	private List<float> m_SummonEffectEndTimeList = new List<float>();

	private List<int> m_selfSummonList = new List<int>();

	private CancellationTokenSource m_CancelTokenSrc = new CancellationTokenSource();

	private float m_kiboRingSimulateSummonTime;

	private bool m_hasRuntimeActiveState;

	public override string className { get; set; } = "KiBoSummonSystem";

	public override bool isUpdateFrameAble { get; }

	public override bool staticBeforeUpdateCondition => false;

	public override bool staticLateUpdateCondition => false;

	public new uint objIndex { get; set; }

	public new int version { get; set; }

	public override void OnReset()
	{
		if (m_summonCtrl != null)
		{
			m_summonCtrl.Destroy();
		}
		if (AzurWorld.StoryMgr != null)
		{
			AzurWorld.StoryMgr.RemoveStoryStateChangedCb(OnStoryStateChange);
		}
		CancelOrFreeModel(m_CurSummonKiBo);
		m_CurSummonKiBo?.OnReset();
		m_CurSummonKiBo = null;
		ClearRuntimeActiveState();
		m_FreeSummonList.Clear();
		base.OnReset();
	}

	public override async UniTask Initialize(EntityHandle entity)
	{
		m_entity = entity;
		EntityManager.AddOnEntityDeadHandler(OnEntityDead);
	}

	private void OnStoryStateChange(EStoryState obj)
	{
		if (obj == EStoryState.PlaySectionStart)
		{
			KiBoSummonModel curSummonKiBo = m_CurSummonKiBo;
			if (curSummonKiBo == null || curSummonKiBo.kiboSummonState != KiboSummonState.Storyinterrupt)
			{
				CancelOrFreeModel(m_CurSummonKiBo);
				m_CurSummonKiBo = null;
				RefreshRuntimeActiveState();
			}
		}
	}

	private void OnEntityDead(EntityHandle obj)
	{
		if (!(obj.entity is KiBoVersusBaseEntity))
		{
			return;
		}
		int entityId = obj.entity.data.entityId;
		ulong num = 0uL;
		foreach (KeyValuePair<ulong, int> item in m_guid2EntityDict)
		{
			if (item.Value == entityId)
			{
				num = item.Key;
				break;
			}
		}
		if (num != 0)
		{
			OnKiboOut(num);
		}
	}

	private void OnKiboOut(ulong guid)
	{
		m_guid2EntityDict.Remove(guid);
		m_srcGuid2EntityGuidDict.Remove(guid, out var value);
		m_EntityGuid2ModelDict.Remove(value);
		AzurWorld.KiboDuelSystemMgr.UpdatePetHealingIcon();
	}

	public override void OnBeforeUpdate()
	{
	}

	public override void OnUpdateDeltaTime(float deltaTime)
	{
		m_summonCtrl.Update();
		foreach (KeyValuePair<int, KiBoEntityFadeInCtrl> item in m_fadeInCtrlDict)
		{
			item.Value.Update();
		}
		for (int num = m_SummonEffectEndTimeList.Count - 1; num >= 0; num--)
		{
			float num2 = m_SummonEffectEndTimeList.get_Item(num);
			if (Time.time >= num2)
			{
				EffectManager.FreeEffectHandleRef(m_SummonEffectList.get_Item(num));
				m_SummonEffectList.RemoveAt(num);
				m_SummonEffectEndTimeList.RemoveAt(num);
			}
		}
		if (m_kiboRingSimulateSummonTime > 0f)
		{
			m_kiboRingSimulateSummonTime -= deltaTime;
		}
	}

	public override void OnLateUpdate()
	{
	}

	public override bool CheckDirty()
	{
		if (m_entity != null && BattleManager.IsInKiBoBattle())
		{
			return m_hasRuntimeActiveState;
		}
		return false;
	}

	public override void OnManualUpdate(float deltaTime)
	{
		OnUpdateDeltaTime(deltaTime);
		RefreshRuntimeActiveState();
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		switch (type)
		{
		case ETransmitType.KiboDuelStart:
			AzurWorld.StoryMgr.AddStoryStateChangedCb(OnStoryStateChange);
			m_summonCtrl.Init();
			break;
		case ETransmitType.KiboDuelEnd:
			AzurWorld.StoryMgr.RemoveStoryStateChangedCb(OnStoryStateChange);
			ClearRuntimeActiveState();
			m_summonCtrl.Destroy();
			break;
		case ETransmitType.KiBoSummonStart:
		{
			if (!(args is KiBoSummonData kiBoSummonData))
			{
				break;
			}
			Lens.Gameplay.UI.PetData clonePet = StoreManager.GetStore<KiBoDuelStore>().GetClonePet(kiBoSummonData.kiBoGuid);
			if (clonePet != null)
			{
				CancelOrFreeModel(m_CurSummonKiBo);
				if (kiBoSummonData.isDragging)
				{
					m_summonCtrl.StartDrag(kiBoSummonData.pointerId);
				}
				(EntityManager.GetPetByUUID(kiBoSummonData.kiBoGuid)?.GetEntity<PetEntity>()?.GetPlayer()?.entity.data.entityId).GetValueOrDefault();
				m_CurSummonKiBo = GetSummonModel();
				m_CurSummonKiBo.kiboSummonData.kiBoGuid = kiBoSummonData.kiBoGuid;
				m_CurSummonKiBo.kiboSummonState = KiboSummonState.Start;
				m_CurSummonKiBo.allEndAction = OnModelLoaded;
				RefreshRuntimeActiveState();
				MarkDirty();
				m_summonCtrl.KiBoSummonStart(clonePet);
				m_CurSummonKiBo.CreateModel(clonePet.configId, (int)clonePet.color, (int)clonePet.colorMatId, (KiBoSummonModel summonKibo, IModel model, int opId) =>
				{
					m_summonCtrl.SetKiboTrans(model);
				});
			}
			break;
		}
		case ETransmitType.KiBoSummonCancel:
			CancelOrFreeModel(m_CurSummonKiBo);
			break;
		case ETransmitType.KiBoSummonConfirm:
		{
			ulong? num = m_CurSummonKiBo?.kiboSummonData.kiBoGuid;
			ulong? num2 = m_CurSummonKiBo?.kiboSummonData.kiboEntityGuid;
			GetSummonModelState(m_CurSummonKiBo);
			if (!IsConfirmSuc())
			{
				ReportKiboRingSimulatorSummon(suc: false, num.GetValueOrDefault());
				RaiseUIConfirmEvt(suc: false, num.GetValueOrDefault(), num2.GetValueOrDefault());
			}
			if (!Macro.IsKiboRingSimulator || m_CurSummonKiBo == null)
			{
				m_summonCtrl.KiBoSummonCancel();
			}
			break;
		}
		case ETransmitType.KiBoSummonShow:
			if (args is KiBoEnemySummonData summonData)
			{
				SummonEnemyKiBo(summonData);
			}
			break;
		case ETransmitType.KiBoGetSummonData:
			if (!(args is KiBoDuelData kiBoDuelData))
			{
				break;
			}
			kiBoDuelData.guid2EntityIdDict.Clear();
			{
				foreach (KeyValuePair<ulong, int> item in m_guid2EntityDict)
				{
					kiBoDuelData.guid2EntityIdDict.set_Item(item.Key, item.Value);
				}
				break;
			}
		case ETransmitType.KiBoGetSummonPosData:
			if (args is KiBoDuelPosData kiBoDuelPosData)
			{
				kiBoDuelPosData.isPosValid = m_summonCtrl.TryGetSummonPos(out var _, out var _);
			}
			break;
		case ETransmitType.KiBoClearSummonData:
			ClearRuntimeActiveState();
			m_guid2EntityDict.Clear();
			m_srcGuid2EntityGuidDict.Clear();
			break;
		case ETransmitType.NestCoopKiBoSummonConfirm:
			if (args is KiBoSummonData kiBoSummonData2)
			{
				m_NetReqSummonDict.Remove(kiBoSummonData2.kiBoGuid, out var value5);
				if (value5 != null)
				{
					value5.kiboSummonData.kiboEntityGuid = kiBoSummonData2.kiboEntityGuid;
				}
				m_srcGuid2EntityGuidDict.set_Item(kiBoSummonData2.kiBoGuid, kiBoSummonData2.kiboEntityGuid);
				m_EntityGuid2ModelDict.set_Item(kiBoSummonData2.kiboEntityGuid, value5);
				int entityId = (kiBoSummonData2.entityId = SummonNetKibo(kiBoSummonData2, value5));
				RefreshRuntimeActiveState();
				RaiseUIConfirmEvt(suc: true, kiBoSummonData2.kiBoGuid, kiBoSummonData2.kiboEntityGuid, entityId);
			}
			break;
		case ETransmitType.NestCoopKiBoSummonReplace:
			if (args is KiBoSummonReplace kiBoSummonReplace2 && m_CurSummonKiBo != null)
			{
				m_srcGuid2EntityGuidDict.TryGetValue(kiBoSummonReplace2.srcGuid, out var value4);
				m_CurSummonKiBo.kiboSummonData.replaceKiboEntityGuid = value4;
				ConfirmSummon(m_CurSummonKiBo);
				m_CurSummonKiBo = null;
				RefreshRuntimeActiveState();
			}
			break;
		case ETransmitType.NestCoopDestroyKibo:
			if (args is KiBoSummonReplace kiBoSummonReplace)
			{
				m_guid2EntityDict.Remove(kiBoSummonReplace.srcGuid, out var value);
				m_srcGuid2EntityGuidDict.Remove(kiBoSummonReplace.srcGuid, out var value2);
				if (m_EntityGuid2ModelDict.Remove(value2, out var value3))
				{
					FreeSummonModel(value3);
				}
				RefreshRuntimeActiveState();
				if (value > 0)
				{
					EntityManager.RemoveEntityWithEntityId(value);
				}
			}
			break;
		case ETransmitType.NestCoopOnKiboBorn:
		{
			KiBoSummonOtherData kiBoSummonOtherData = args as KiBoSummonOtherData;
			OnKiBoCreate(kiBoSummonOtherData.kiBoEntity, kiBoSummonOtherData.petCfgId, null, kiBoSummonOtherData.srcType);
			break;
		}
		}
	}

	private string GetSummonModelState(KiBoSummonModel summonModel)
	{
		return $"[{summonModel?.GetHashCode()}][{summonModel?.GetCurOpId()}]";
	}

	private bool IsConfirmSuc()
	{
		if (m_CurSummonKiBo == null)
		{
			MJLog.LogError("[KIBO_DUEL][SUMMON_FLOW] m_CurSummonKiBo is null", ELogModule.KiboDuel);
			return false;
		}
		if (!m_summonCtrl.TryGetSummonPos(out var pos, out var rot))
		{
			MJLog.LogError("[KIBO_DUEL][SUMMON_FLOW][{0}] TryGetSummonPos Fail[{1}]", m_CurSummonKiBo.kiboSummonData.kiBoGuid, m_CurSummonKiBo?.GetHashCode(), ELogModule.KiboDuel);
			return false;
		}
		if (m_CurSummonKiBo.kiboSummonData.kiBoGuid == 0L)
		{
			MJLog.LogError("[KIBO_DUEL][SUMMON_FLOW] Invalid kiboGuid zero[{0}]", m_CurSummonKiBo?.GetHashCode(), ELogModule.KiboDuel);
			return false;
		}
		m_CurSummonKiBo.summonPos = pos;
		m_CurSummonKiBo.summonRot = rot;
		if (IsPlayerConfirmSuc(m_CurSummonKiBo))
		{
			m_CurSummonKiBo = null;
			RefreshRuntimeActiveState();
		}
		return true;
	}

	private bool IsPlayerConfirmSuc(KiBoSummonModel summonModel)
	{
		ulong kiBoGuid = summonModel.kiboSummonData.kiBoGuid;
		ulong kiboEntityGuid = summonModel.kiboSummonData.kiboEntityGuid;
		if ((KiboDuelAPI.kiboDuelType == ClientKiboDuelType.NestCoop_PVE || KiboDuelAPI.kiboDuelType == ClientKiboDuelType.NestCoop_PVP || Macro.IsKiboRingSimulator) && m_guid2EntityDict.Count >= TDGameTable.QueryInt(ConstType.KIBO_SUMMON_MAX_COUNT, 3))
		{
			if (!m_guid2EntityDict.ContainsKey(kiBoGuid))
			{
				m_summonCtrl.SetLockPosition(flag: true);
				if (Macro.IsKiboRingSimulator)
				{
					AzurWorld.KiboArenaSystemMgr.StartSwapSummon(m_guid2EntityDict);
				}
				else
				{
					AzurWorld.KiboDuelSystemMgr.StartSwapSummon(m_guid2EntityDict);
				}
				return false;
			}
			if (m_guid2EntityDict.get_Item(kiBoGuid) == 0)
			{
				MJLog.LogError("[KIBO_DUEL][SUMMON_FLOW][{0}]:IsPlayerConfirmSuc [{1}]", kiBoGuid, m_guid2EntityDict.Count, ELogModule.KiboDuel);
				CancelOrFreeModel(summonModel);
				RaiseUIConfirmEvt(suc: false, kiBoGuid, kiboEntityGuid);
				return true;
			}
		}
		ConfirmSummon(summonModel);
		return true;
	}

	private void ReportKiboRingSimulatorSummon(bool suc, ulong kiboGuid)
	{
		if (Macro.IsKiboRingSimulator)
		{
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.KiboRingSimulatorSummon, VarList.Get() < suc < kiboGuid);
		}
	}

	private void RaiseUIConfirmEvt(bool suc, ulong kiboGuid, ulong kiboEntityGuid, int entityId = 0)
	{
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.NestCoopSummon, VarList.Get() < suc < kiboGuid < kiboEntityGuid < entityId);
	}

	private void OnModelLoaded(bool suc, KiBoSummonModel summonModel)
	{
	}

	private void FreeSummonModel(KiBoSummonModel summonModel)
	{
		if (summonModel != null)
		{
			_ = summonModel.kiboSummonData.kiBoGuid;
			m_ConfirmSummonList.Remove(summonModel);
			GetSummonModelState(summonModel);
			summonModel.OnReset();
			if (!m_FreeSummonList.Contains(summonModel))
			{
				m_FreeSummonList.Enqueue(summonModel);
			}
		}
		RefreshRuntimeActiveState();
	}

	private void CancelOrFreeModel(KiBoSummonModel summonKibo)
	{
		if (summonKibo != null && summonKibo.FreeModel())
		{
			FreeSummonModel(summonKibo);
		}
		m_summonCtrl.KiBoSummonCancel();
		RefreshRuntimeActiveState();
	}

	private KiBoSummonModel GetSummonModel()
	{
		if (m_FreeSummonList.Count > 0)
		{
			return m_FreeSummonList.Dequeue();
		}
		return new KiBoSummonModel();
	}

	private void ConfirmSummon(KiBoSummonModel kiBoSummonModel)
	{
		kiBoSummonModel.kiboSummonState = KiboSummonState.Storyinterrupt;
		ulong kiBoGuid = kiBoSummonModel.kiboSummonData.kiBoGuid;
		bool flag = false;
		if (AzurWorld.NestCoopKiboDuelMgr.IsInKiboDuel())
		{
			flag = ReqCreateKiboEntity(kiBoSummonModel);
			if (!flag)
			{
				RaiseUIConfirmEvt(suc: false, kiBoGuid, kiBoSummonModel.kiboSummonData.kiboEntityGuid);
			}
		}
		else
		{
			flag = (Macro.IsKiboRingSimulator ? SummonRingSimulatorKiBo(kiBoSummonModel) : SummonKiBo(kiBoSummonModel));
		}
		ReportKiboRingSimulatorSummon(flag, kiBoGuid);
		if (!flag)
		{
			StoreManager.GetStore<KiBoDuelStore>().GetClonePet(kiBoGuid);
			FreeSummonModel(kiBoSummonModel);
		}
		m_summonCtrl.KiBoSummonCancel();
	}

	private bool ReqCreateKiboEntity(KiBoSummonModel summonModel)
	{
		ulong kiBoGuid = summonModel.kiboSummonData.kiBoGuid;
		ulong replaceKiboEntityGuid = summonModel.kiboSummonData.replaceKiboEntityGuid;
		_ = summonModel.kiboSummonData.kiboEntityGuid;
		Lens.Gameplay.UI.PetData clonePet = StoreManager.GetStore<KiBoDuelStore>().GetClonePet(kiBoGuid);
		if (clonePet == null)
		{
			return false;
		}
		m_ConfirmSummonList.Add(summonModel);
		m_NetReqSummonDict.set_Item(kiBoGuid, summonModel);
		RefreshRuntimeActiveState();
		MarkDirty();
		NestCoopSummonReq nestCoopSummonReq = ProtoFactory.Get<NestCoopSummonReq>();
		nestCoopSummonReq.SetType(NestCoopSummonType.NcstPlayer);
		nestCoopSummonReq.pos = summonModel.summonPos.ToServerPos();
		nestCoopSummonReq.angle = (int)summonModel.summonRot.eulerAngles.y;
		nestCoopSummonReq.SetSourcePetGuid(kiBoGuid);
		if (!m_guid2EntityDict.ContainsKey(kiBoGuid))
		{
			nestCoopSummonReq.SetReplaceGuid(replaceKiboEntityGuid);
		}
		m_guid2EntityDict.set_Item(kiBoGuid, 0);
		return true;
	}

	private void OnSummonFail(int code, object msgData, KiBoSummonModel summonModel)
	{
		if (code != 0)
		{
			ulong? num = summonModel?.kiboSummonData.kiBoGuid;
			ulong? num2 = summonModel?.kiboSummonData.kiboEntityGuid;
			RaiseUIConfirmEvt(suc: false, num.GetValueOrDefault(), num2.GetValueOrDefault());
			m_guid2EntityDict.Remove(num.GetValueOrDefault());
			m_NetReqSummonDict.Remove(num.GetValueOrDefault());
			FreeSummonModel(summonModel);
			RefreshRuntimeActiveState();
		}
	}

	private int SummonNetKibo(KiBoSummonData summonData, KiBoSummonModel summonModel)
	{
		Lens.Gameplay.UI.PetData clonePet = StoreManager.GetStore<KiBoDuelStore>().GetClonePet(summonData.kiBoGuid);
		if (clonePet == null)
		{
			MJLog.LogError("[NESTCOOP][KIBO_DUEL][SUMMON_MODEL]: petData [{0}] is null", summonData.kiBoGuid, ELogModule.NestCoop);
			return 0;
		}
		EntityManager.CreateKiBoEntityData data = default;
		data.source_pet_guid = summonData.kiBoGuid;
		data.uid = summonData.kiboEntityGuid;
		data.configID = clonePet.configId;
		data.petData = new InjectData.PetData();
		data.petData.petId = clonePet.configId;
		data.petData.level = clonePet.lv;
		data.petData.flashParam = clonePet.HasFlashGene();
		data.petData.specialParam = (int)clonePet.color;
		data.petData.starColorId = (int)clonePet.colorMatId;
		data.petData.wearSkinId = summonData.skinId;
		data.position = summonData.pos;
		data.rotation = Quaternion.Euler(new Vector3(0f, summonData.rot, 0f));
		data.campType = KiboDuelDefine.SelfCamp;
		data.kiboSimulatorSolt = clonePet.cardIndex;
		data.master = m_entity;
		data.playerNetworkState = EPlayerNetworkState.LocalControlled;
		data.masterGuid = AzurWorld.playerMgr.myPlayerId;
		foreach (KeyValuePair<int, int> item in clonePet.skillDic)
		{
			data.petData.skillIdDict.set_Item(item.Key, item.Value);
		}
		foreach (KeyValuePair<int, AttrInfo> item2 in clonePet.attrDict)
		{
			data.petData.attrs.Add(item2.Value);
		}
		foreach (KeyValuePair<int, InjectData.SkillInfo> inherentSkill in clonePet.inherentSkills)
		{
			data.petData.inherentSkills.Add(inherentSkill.Value);
		}
		foreach (KeyValuePair<int, InjectData.SkillInfo> geneSkill in clonePet.geneSkills)
		{
			data.petData.geneSkills.Add(geneSkill.Value);
		}
		int num = EntityManager.CreateKiBoEntity(data, (EntityHandle e) =>
		{
			OnKiBoCreate(e, data.configID, summonModel, EKiboSummonSrcType.SelfSummon);
			EventAdapter<EBattleEvents>.instance.Dispatch(EBattleEvents.KiBoSummon, VarList.Get() < (int)KiboDuelDefine.SelfCamp < data.configID);
			KiBoService.AddSummonData(e.GetEntity<KiBoEntity>().data);
		});
		m_guid2EntityDict.set_Item(summonData.kiBoGuid, num);
		_ = m_guid2EntityDict.Count;
		_ = 3;
		return num;
	}

	private string GetCurEntityList()
	{
		Utf16ValueStringBuilder utf16ValueStringBuilder = ZString.CreateStringBuilder();
		utf16ValueStringBuilder.Clear();
		foreach (KeyValuePair<ulong, int> item in m_guid2EntityDict)
		{
			utf16ValueStringBuilder.AppendFormat("[{0}]", item.Value);
		}
		return utf16ValueStringBuilder.ToString();
	}

	private int SummonArenaNetKibo(KiBoSummonData summonData, KiBoSummonModel summonModel = null)
	{
		KiBoDuelStore store = StoreManager.GetStore<KiBoDuelStore>();
		Lens.Gameplay.UI.PetData arenaPet = store.GetArenaPet(summonData.kiBoGuid);
		if (arenaPet == null)
		{
			MJLog.LogError("[KIBO_DUEL_ARENA][SUMMON_FLOW] petdata is null! src_pet_guid:{0} uid:{1}", summonData.kiBoGuid, summonData.kiboEntityGuid);
			return 0;
		}
		EntityManager.CreateKiBoEntityData data = default;
		data.uid = summonData.kiboEntityGuid;
		data.source_pet_guid = summonData.kiBoGuid;
		data.configID = arenaPet.configId;
		data.position = summonData.pos;
		data.rotation = Quaternion.Euler(new Vector3(0f, summonData.rot, 0f));
		data.state = (KiBoCardProperty.State)summonData.state;
		data.petData = new InjectData.PetData();
		data.petData.petId = arenaPet.configId;
		data.petData.level = arenaPet.lv;
		data.petData.flashParam = arenaPet.HasFlashGene();
		data.petData.specialParam = (int)arenaPet.color;
		data.petData.starColorId = (int)arenaPet.colorMatId;
		data.petData.wearSkinId = (int)arenaPet.wearSkinId;
		data.kiboSimulatorSolt = arenaPet.cardIndex;
		foreach (KeyValuePair<int, int> item in arenaPet.skillDic)
		{
			data.petData.skillIdDict.set_Item(item.Key, item.Value);
		}
		foreach (KeyValuePair<int, AttrInfo> item2 in arenaPet.attrDict)
		{
			data.petData.attrs.Add(item2.Value);
		}
		foreach (KeyValuePair<int, InjectData.SkillInfo> inherentSkill in arenaPet.inherentSkills)
		{
			data.petData.inherentSkills.Add(inherentSkill.Value);
		}
		foreach (KeyValuePair<int, InjectData.SkillInfo> geneSkill in arenaPet.geneSkills)
		{
			data.petData.geneSkills.Add(geneSkill.Value);
		}
		EKiboSummonSrcType summonSrcType = EKiboSummonSrcType.SelfSummon;
		if (store.IsNpcSummon(summonData.kiBoGuid, out var npcGuid))
		{
			data.master = EntityManager.GetAliveEntityByUUID(npcGuid);
			data.masterGuid = npcGuid;
			data.playerNetworkState = EPlayerNetworkState.LocalControlled;
			data.campType = KiboDuelDefine.EnemyCamp;
			summonSrcType = EKiboSummonSrcType.NpcSummon;
		}
		else
		{
			if (!store.IsPlayerSummon(summonData.kiBoGuid, out var playerGuid))
			{
				return 0;
			}
			EntityHandle master = AzurWorld.playerMgr.GetPlayerData(playerGuid)?.playerEntity;
			if (playerGuid == AzurWorld.playerMgr.myPlayerId)
			{
				data.playerNetworkState = EPlayerNetworkState.LocalControlled;
				data.campType = KiboDuelDefine.SelfCamp;
				summonSrcType = EKiboSummonSrcType.SelfSummon;
			}
			else
			{
				data.playerNetworkState = EPlayerNetworkState.RemoteControlled;
				data.campType = KiboDuelDefine.EnemyCamp;
				summonSrcType = EKiboSummonSrcType.NetSummon;
			}
			data.masterGuid = playerGuid;
			data.master = master;
		}
		int num = EntityManager.CreateKiBoEntity(data, (EntityHandle e) =>
		{
			OnKiBoCreate(e, data.configID, summonModel, summonSrcType);
			EventAdapter<EBattleEvents>.instance.Dispatch(EBattleEvents.KiBoSummon, VarList.Get() < (int)data.campType < data.configID);
			KiBoService.AddSummonData(e.GetEntity<KiBoEntity>().data);
		});
		m_guid2EntityDict.set_Item(summonData.kiBoGuid, num);
		_ = m_guid2EntityDict.Count;
		_ = 3;
		return num;
	}

	private bool BackRingSimulatorKiBo(ulong guid)
	{
		EntityHandle cardKiBo = KiboDuelSimulatorManager.instance.GetCardKiBo(ECampType.Blue, guid);
		if (cardKiBo == null)
		{
			return false;
		}
		KiBoEntity entity = cardKiBo.GetEntity<KiBoEntity>();
		if (entity == null)
		{
			return false;
		}
		if (m_kiboRingSimulateSummonTime > 0f)
		{
			return false;
		}
		entity.BackToKiBoCard();
		OnKiboOut(guid);
		return true;
	}

	private bool SummonRingSimulatorKiBo(KiBoSummonModel summonModel)
	{
		ulong kiBoGuid = summonModel.kiboSummonData.kiBoGuid;
		EntityHandle cardKiBo = KiboDuelSimulatorManager.instance.GetCardKiBo(ECampType.Blue, kiBoGuid);
		if (cardKiBo == null)
		{
			return false;
		}
		KiBoEntity entity = cardKiBo.GetEntity<KiBoEntity>();
		if (entity == null)
		{
			return false;
		}
		if (m_kiboRingSimulateSummonTime > 0f)
		{
			return false;
		}
		entity.KiBoCardToBattle(new KiBoVersusBaseEntity.KiBoToBattleInfo
		{
			position = summonModel.summonPos + summonModel.summonRot * Vector3.forward,
			rotation = summonModel.summonRot
		});
		EntityHandle kiBoFieldEntity = BattleManager.kiBoFieldEntity;
		if (kiBoFieldEntity == null || !kiBoFieldEntity.IsValid())
		{
			MJLog.LogError("[KIBO_DUEL][SUMMON_MODEL] kiBoPVEFieldEntity is invalid", ELogModule.KiboDuel);
			return false;
		}
		kiBoFieldEntity.GetEntity<KiBoFieldEntity>().data.bluePlayer.GetEntity<PlayerEntity>().data.aliveProperty.ChangeCost(-1f);
		m_ConfirmSummonList.Add(summonModel);
		m_guid2EntityDict.set_Item(summonModel.kiboSummonData.kiBoGuid, entity.data.entityId);
		m_kiboRingSimulateSummonTime = TDGameTable.GetData("KIBO_DUEL_ARENA_MODE_GCD").floatVal;
		RefreshRuntimeActiveState();
		MarkDirty();
		FreeSummonModel(summonModel);
		OnKiBoCreate(cardKiBo, entity.data.configId, summonModel, EKiboSummonSrcType.SelfSummon);
		EventAdapter<EBattleEvents>.instance.Dispatch(EBattleEvents.KiBoSummon, VarList.Get() < (int)KiboDuelDefine.SelfCamp < entity.data.configId);
		KiBoService.AddSummonData(cardKiBo.GetEntity<KiBoEntity>().data);
		return true;
	}

	private bool SummonKiBo(KiBoSummonModel summonModel)
	{
		ulong kiBoGuid = summonModel.kiboSummonData.kiBoGuid;
		KiBoDuelStore store = StoreManager.GetStore<KiBoDuelStore>();
		Lens.Gameplay.UI.PetData petData = store.GetClonePet(kiBoGuid);
		if (petData == null)
		{
			MJLog.LogError("[KIBO_DUEL][SUMMON_MODEL]: petData [{0}] is null", kiBoGuid, ELogModule.KiboDuel);
			return false;
		}
		int num = GetSummonType().get_Item(0);
		ulong del_guid = 0uL;
		if (num == 0 && m_guid2EntityDict.TryGetValue(kiBoGuid, out var value))
		{
			if (m_fadeInCtrlDict.TryGetValue(value, out var value2) && value2 != null)
			{
				value2.Stop();
				ClassManager.Free(value2);
				m_fadeInCtrlDict.Remove(value);
				RefreshRuntimeActiveState();
			}
			AliveData aliveData = EntityManager.GetEntity(value).GetEntity<AliveEntity>()?.data;
			if (aliveData != null)
			{
				del_guid = aliveData.UUID;
			}
			EntityManager.RemoveEntityWithEntityId(value);
		}
		EntityHandle kiBoFieldEntity = BattleManager.kiBoFieldEntity;
		if (kiBoFieldEntity == null || !kiBoFieldEntity.IsValid())
		{
			MJLog.LogError("[KIBO_DUEL][SUMMON_MODEL] kiBoPVEFieldEntity is invalid", ELogModule.KiboDuel);
			return false;
		}
		EntityHandle bluePlayer = kiBoFieldEntity.GetEntity<KiBoFieldEntity>().data.bluePlayer;
		petData.attrDict.TryGetValue(304, out var value3);
		bluePlayer.GetEntity<PlayerEntity>().data.aliveProperty.ChangeCost(0f - value3.baseValue);
		EntityManager.CreateKiBoEntityData data = default;
		data.source_pet_guid = kiBoGuid;
		data.configID = petData.configId;
		data.petData = new InjectData.PetData();
		data.petData.petId = petData.configId;
		data.petData.level = petData.lv;
		data.petData.flashParam = petData.HasFlashGene();
		data.petData.specialParam = (int)petData.color;
		data.petData.starColorId = (int)petData.colorMatId;
		data.petData.wearSkinId = (int)petData.wearSkinId;
		data.position = summonModel.summonPos;
		data.rotation = summonModel.summonRot;
		data.campType = KiboDuelDefine.SelfCamp;
		data.kiboSimulatorSolt = petData.cardIndex;
		data.master = m_entity;
		foreach (KeyValuePair<int, int> item in petData.skillDic)
		{
			data.petData.skillIdDict.set_Item(item.Key, item.Value);
		}
		foreach (KeyValuePair<int, AttrInfo> item2 in petData.attrDict)
		{
			data.petData.attrs.Add(item2.Value);
		}
		foreach (KeyValuePair<int, InjectData.SkillInfo> inherentSkill in petData.inherentSkills)
		{
			data.petData.inherentSkills.Add(inherentSkill.Value);
		}
		foreach (KeyValuePair<int, InjectData.SkillInfo> geneSkill in petData.geneSkills)
		{
			data.petData.geneSkills.Add(geneSkill.Value);
		}
		data.del_guid = del_guid;
		m_ConfirmSummonList.Add(summonModel);
		RefreshRuntimeActiveState();
		MarkDirty();
		value = EntityManager.CreateKiBoEntity(data, (EntityHandle e) =>
		{
			OnKiBoCreate(e, petData.configId, summonModel, EKiboSummonSrcType.SelfSummon);
			EventAdapter<EBattleEvents>.instance.Dispatch(EBattleEvents.KiBoSummon, VarList.Get() < (int)KiboDuelDefine.SelfCamp < data.configID);
			KiBoService.AddSummonData(e.GetEntity<KiBoEntity>().data);
		});
		m_guid2EntityDict.set_Item(kiBoGuid, value);
		return true;
	}

	private void SummonEnemyKiBo(KiBoEnemySummonData summonData)
	{
		if (summonData != null && summonData.kiBoEntity != null)
		{
			summonData.kiBoEntity.GetEntity<KiBoEntity>().data.master = m_entity;
			int entityId = summonData.kiBoEntity.GetEntity<KiBoEntity>().data.entityId;
			m_fadeInCtrlDict.set_Item(entityId, ClassManager.Get<KiBoEntityFadeInCtrl>());
			m_entity2EndCbDict.set_Item(entityId, summonData.onKiBoShowEnd);
			StartFadeIn(summonData.kiBoEntity, summonData.petCfgId, m_fadeInCtrlDict.get_Item(entityId), EKiboSummonSrcType.EnemySummon);
		}
	}

	private List<int> GetSummonType()
	{
		return KiboDuelAPI.GetMapData().GetSummonType();
	}

	private void OnKiBoCreate(EntityHandle entity, int petId, KiBoSummonModel summonModel, EKiboSummonSrcType summonSrc)
	{
		_ = summonModel?.kiboSummonData.kiBoGuid;
		_ = summonModel?.kiboSummonData.cfgId;
		if (summonModel != null)
		{
			m_EntityGuid2ModelDict.Remove(summonModel.kiboSummonData.kiboEntityGuid);
		}
		FreeSummonModel(summonModel);
		if (entity != null)
		{
			SkillUtility.InvokeTriggerElementHandle(entity, entity, null, EElementTriggerEventType.KiBoEnterBattle);
			int entityId = entity.entity.data.entityId;
			_ = m_guid2EntityDict.Count;
			_ = 3;
			KiBoEntityFadeInCtrl kiBoEntityFadeInCtrl = ClassManager.Get<KiBoEntityFadeInCtrl>();
			if (summonSrc == EKiboSummonSrcType.SelfSummon)
			{
				m_selfSummonList.Add(entityId);
				m_fadeInCtrlDict.set_Item(entityId, kiBoEntityFadeInCtrl);
			}
			StartFadeIn(entity, petId, kiBoEntityFadeInCtrl, summonSrc);
		}
	}

	private void StartFadeIn(EntityHandle entity, int petId, KiBoEntityFadeInCtrl ctrl, EKiboSummonSrcType summonSrcType)
	{
		TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(petId);
		float fadeInTime = 0.6f;
		if (null != data)
		{
			fadeInTime = (float)data.kiboSetTime / 1000f;
		}
		ctrl.Start(entity, fadeInTime, summonSrcType, OnEnd, OnEffectCreate);
		RefreshRuntimeActiveState();
		MarkDirty();
	}

	private void OnEffectCreate(IEffect obj, EffectPool.EffectHandleRef effectHandleRef, float endTime)
	{
		m_SummonEffectEndTimeList.Add(endTime);
		m_SummonEffectList.Add(effectHandleRef);
		RefreshRuntimeActiveState();
		MarkDirty();
	}

	private bool HasRuntimeActiveState()
	{
		if ((m_CurSummonKiBo == null || m_CurSummonKiBo.kiboSummonState == KiboSummonState.Storyinterrupt) && m_ConfirmSummonList.Count <= 0 && m_NetReqSummonDict.Count <= 0 && m_fadeInCtrlDict.Count <= 0 && m_SummonEffectEndTimeList.Count <= 0)
		{
			return m_kiboRingSimulateSummonTime > 0f;
		}
		return true;
	}

	private void RefreshRuntimeActiveState()
	{
		m_hasRuntimeActiveState = HasRuntimeActiveState();
	}

	private void ClearRuntimeActiveState()
	{
		foreach (KiBoEntityFadeInCtrl value in m_fadeInCtrlDict.Values)
		{
			if (value != null)
			{
				ClassManager.Free(value);
			}
		}
		for (int i = 0; i < m_SummonEffectList.Count; i++)
		{
			EffectManager.FreeEffectHandleRef(m_SummonEffectList.get_Item(i));
		}
		foreach (KiBoSummonModel confirmSummon in m_ConfirmSummonList)
		{
			confirmSummon?.OnReset();
		}
		m_ConfirmSummonList.Clear();
		m_NetReqSummonDict.Clear();
		m_EntityGuid2ModelDict.Clear();
		m_fadeInCtrlDict.Clear();
		m_entity2EndCbDict.Clear();
		m_SummonEffectList.Clear();
		m_SummonEffectEndTimeList.Clear();
		m_selfSummonList.Clear();
		m_kiboRingSimulateSummonTime = 0f;
		RefreshRuntimeActiveState();
	}

	private void MarkDirty()
	{
		IsNeedUpdate = true;
	}

	private void OnEnd(int entityId)
	{
		KiBoEntity kiBoEntity = EntityManager.GetEntity(entityId)?.entity as KiBoEntity;
		if (m_selfSummonList.Contains(entityId))
		{
			foreach (int item in KiboDuelAPI.GetCurrentLevelBuff())
			{
				AliveElementSystem.InjectElement(item, 0, entityId, entityId, AddElementStruct.DEFAULT, new CustomBattleVerifyInfo
				{
					skillVerifyType = SkillVerifyType.SkillVerifyTypeSystem,
					source_id = 14L,
					opTime = (ulong)TimeUtility.NowMillisecond
				}, null, 0, null, 0, 0uL);
			}
			m_selfSummonList.Remove(entityId);
		}
		if (m_fadeInCtrlDict.TryGetValue(entityId, out var value) && value != null)
		{
			ClassManager.Free(value);
			m_fadeInCtrlDict.Remove(entityId);
		}
		if (m_entity2EndCbDict.TryGetValue(entityId, out var value2))
		{
			m_entity2EndCbDict.Remove(entityId);
			if (kiBoEntity != null)
			{
				value2?.Invoke(kiBoEntity.BindHandle);
			}
		}
		RefreshRuntimeActiveState();
		using TransmitTriggerParams transmitTriggerParams = ClassManager.Get<TransmitTriggerParams>();
		transmitTriggerParams.entity = EntityManager.GetEntity(entityId);
		SmartTriggerManager.Trigger(ETriggerType.OnSummonEnd, transmitTriggerParams);
	}

	public bool IsOutCountLimit()
	{
		return m_guid2EntityDict.Count >= TDGameTable.QueryInt(ConstType.KIBO_SUMMON_MAX_COUNT, 3);
	}
}
