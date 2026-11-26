using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.KiboDuelArena;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Cysharp.Text;
using Cysharp.Threading.Tasks;
using Gameplay.Modules.BigWorld.Core.Enum;
using Lens.Framework;
using Lens.Gameplay.KiboArenaSystem;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.KiboDuelSimulator;
using Lens.Gameplay.UI;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class KiBoArenaSummonSystem : BaseManualUpdateSystem, ITransmit
{
	public struct ConfirmData
	{
		public bool suc;

		public Vector3 pos;

		public Quaternion rot;

		public ulong summonEntityGuid;
	}

	private KiBoSummonCtrl m_summonCtrl = new KiBoSummonCtrl();

	private Dictionary<ulong, int> m_SelfInFightGuid2EntityIdDict = new Dictionary<ulong, int>();

	private Dictionary<ulong, int> m_EnemyInFightGuid2EntityIdDict = new Dictionary<ulong, int>();

	public static Dictionary<ulong, ulong> m_srcGuid2EntityGuidDict = new Dictionary<ulong, ulong>();

	public static Dictionary<ulong, int> m_srcGuid2EntityIdDict = new Dictionary<ulong, int>();

	public static Dictionary<ulong, KiBoVersusBaseEntity.KiBoToBattleInfo> m_srcGuid2BattleInfoDict = new Dictionary<ulong, KiBoVersusBaseEntity.KiBoToBattleInfo>();

	private Dictionary<ulong, int> m_ReplaceGuid2EntityIdDict = new Dictionary<ulong, int>();

	private Dictionary<int, KiBoEntityFadeInCtrl> m_FadeInCtrlDict = new Dictionary<int, KiBoEntityFadeInCtrl>();

	private HashSet<ulong> m_FirstPickReturnedToCardGuids = new HashSet<ulong>();

	private EntityHandle m_entity;

	private Queue<KiBoSummonModel> m_FreeSummonList = new Queue<KiBoSummonModel>();

	private List<EffectPool.EffectHandleRef> m_SummonEffectList = new List<EffectPool.EffectHandleRef>();

	private List<float> m_SummonEffectEndTimeList = new List<float>();

	private EffectPool.EffectHandleRef m_CurrentSummonTargetEffect;

	private Animator m_CurrentTargetEffectAnimator;

	private int m_curTargetEntityId;

	private float m_kiboRingSimulateSummonTime;

	private Dictionary<ulong, CancellationTokenSource> m_OnceSummonSignals = new Dictionary<ulong, CancellationTokenSource>();

	private Dictionary<ulong, UniTaskCompletionSource<ConfirmData>> m_PlayerConfirmSignals = new Dictionary<ulong, UniTaskCompletionSource<ConfirmData>>();

	private Dictionary<ulong, UniTaskCompletionSource<bool>> m_ServerAckSignals = new Dictionary<ulong, UniTaskCompletionSource<bool>>();

	private Dictionary<ulong, UniTaskCompletionSource<ulong>> m_SwitchConfirmSignals = new Dictionary<ulong, UniTaskCompletionSource<ulong>>();

	private ulong m_CurKiboGuid;

	private const string ANIM_SWITCH_PARAM = "asTarget";

	public override string className { get; set; } = "KiBoArenaSummonSystem";

	public override bool isUpdateFrameAble { get; }

	public override bool IsUpdateOnce => false;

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
		ClearData();
		m_FreeSummonList.Clear();
		m_kiboRingSimulateSummonTime = 0f;
		base.OnReset();
	}

	public override async UniTask Initialize(EntityHandle entity)
	{
		m_entity = entity;
		EntityManager.AddOnEntityDeadHandler(OnEntityDead);
	}

	private void OnEntityDead(EntityHandle obj)
	{
		if (obj.entity is KiBoVersusBaseEntity)
		{
			ulong? num = obj.GetEntity<AliveEntity>()?.data?.source_pet_guid;
			_ = obj.GetEntity<AliveEntity>()?.data?.entityId;
			if (num > 0)
			{
				OnKiboOut(num.GetValueOrDefault());
			}
		}
	}

	private void OnKiboOut(ulong guid)
	{
		bool isSelf = m_SelfInFightGuid2EntityIdDict.Remove(guid, out var _);
		m_EnemyInFightGuid2EntityIdDict.Remove(guid, out var _);
		m_srcGuid2EntityGuidDict.Remove(guid, out var _);
		m_srcGuid2EntityIdDict.Remove(guid);
		AzurWorld.KiboDuelSystemMgr.UpdatePetHealingIcon();
		AzurWorld.KiboDuelArenaMgr.OnKiboDead(isSelf, guid);
	}

	public override void OnBeforeUpdate()
	{
	}

	public override void OnUpdateDeltaTime(float deltaTime)
	{
		m_summonCtrl.Update();
		UpdateSummonTargetEffect();
		foreach (KeyValuePair<int, KiBoEntityFadeInCtrl> item in m_FadeInCtrlDict)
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
			return HasRuntimeActiveState();
		}
		return false;
	}

	public override void OnManualUpdate(float deltaTime)
	{
		OnUpdateDeltaTime(deltaTime);
		IsNeedUpdate = CheckDirty();
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		switch (type)
		{
		case ETransmitType.KiboArenaStart:
			m_summonCtrl.Init();
			break;
		case ETransmitType.KiboArenaEnd:
			m_summonCtrl.Destroy();
			ClearData();
			AzurWorld.KiboDuelArenaMgr?.HideSummonRangeEffect();
			break;
		case ETransmitType.KiBoArenaSummonStart:
			if (args is KiBoSummonData data && (Macro.IsKiboRingSimulator || AzurWorld.KiboDuelArenaMgr?.GetRuntimeData()?.currentStage == EKiboDuelStageType.Battle))
			{
				InteruptCurrent();
				RunWholeSummonFlowAsync(data).Forget();
			}
			break;
		case ETransmitType.KiBoArenaChangeSummonPos:
			if (args is KiBoSummonChangePosData kiBoSummonChangePosData)
			{
				m_summonCtrl?.SetLockPositionData(kiBoSummonChangePosData.pos);
			}
			break;
		case ETransmitType.KiBoArenaSummonCancel:
			InteruptCurrent();
			ResetTarget();
			m_summonCtrl.KiBoSummonCancel();
			break;
		case ETransmitType.KiBoArenaGetInFightKibo:
			if (!(args is KiBoSummonGetInFightKiboData kiBoSummonGetInFightKiboData))
			{
				break;
			}
			foreach (KeyValuePair<ulong, int> item in m_SelfInFightGuid2EntityIdDict)
			{
				kiBoSummonGetInFightKiboData.selfInFightDict.set_Item(item.Key, item.Value);
			}
			{
				foreach (KeyValuePair<ulong, int> item2 in m_EnemyInFightGuid2EntityIdDict)
				{
					kiBoSummonGetInFightKiboData.enemyInFightDict.set_Item(item2.Key, item2.Value);
				}
				break;
			}
		case ETransmitType.KiBoArenaSummonSync:
		{
			KiBoSummonData kiBoSummonData2 = args as KiBoSummonData;
			ulong num = 0uL;
			ulong kiboEntityGuid = kiBoSummonData2.kiboEntityGuid;
			foreach (KeyValuePair<ulong, ulong> item3 in m_srcGuid2EntityGuidDict)
			{
				if (item3.Value == kiboEntityGuid)
				{
					num = item3.Key;
					break;
				}
			}
			if (m_ServerAckSignals.TryGetValue(num, out var value))
			{
				value.TrySetResult(result: true);
			}
			if (!m_srcGuid2EntityIdDict.TryGetValue(num, out var value2))
			{
				break;
			}
			EntityHandle kiboEntity = EntityManager.GetKiboEntity(value2);
			if (kiboEntity == null || !kiboEntity.IsValid())
			{
				m_SelfInFightGuid2EntityIdDict.Remove(num);
				m_EnemyInFightGuid2EntityIdDict.Remove(num);
			}
			else if (kiBoSummonData2.state == 2)
			{
				if (!m_srcGuid2BattleInfoDict.Remove(num, out var value3))
				{
					value3 = new KiBoVersusBaseEntity.KiBoToBattleInfo
					{
						position = kiBoSummonData2.pos,
						rotation = Quaternion.Euler(new Vector3(0f, kiBoSummonData2.rot, 0f))
					};
				}
				kiboEntity.GetEntity<KiBoEntity>().KiBoCardToBattle(value3);
				if (!kiBoSummonData2.isFirst)
				{
					KiBoEntity entity2 = kiboEntity.GetEntity<KiBoEntity>();
					HeroPlaySummonKiboAction(entity2);
				}
				KiBoEntityFadeInCtrl kiBoEntityFadeInCtrl2 = ClassManager.Get<KiBoEntityFadeInCtrl>();
				m_FadeInCtrlDict.set_Item(value2, kiBoEntityFadeInCtrl2);
				MarkDirty();
				if (StoreManager.GetStore<KiboArenaStore>().firstPickInfo.Values.Contains(num) && !m_FirstPickReturnedToCardGuids.Contains(num))
				{
					kiBoEntityFadeInCtrl2.Start(kiboEntity, 0f, EKiboSummonSrcType.SelfSummon, OnEnd, OnEffectCreate);
				}
				else
				{
					StartFadeIn(kiboEntity, kiBoEntityFadeInCtrl2, EKiboSummonSrcType.SelfSummon);
				}
				RaiseUIConfirmEvt(suc: true, inFight: true, num, kiboEntityGuid);
				if (StoreManager.GetStore<KiboArenaStore>().AllFormationPetGuid.Contains(num))
				{
					m_SelfInFightGuid2EntityIdDict.set_Item(num, value2);
				}
				else
				{
					m_EnemyInFightGuid2EntityIdDict.set_Item(num, value2);
				}
			}
			else if (kiBoSummonData2.state == 1)
			{
				bool flag = kiboEntity.GetEntity<KiBoEntity>().BackToKiBoCard();
				m_SelfInFightGuid2EntityIdDict.Remove(num);
				m_EnemyInFightGuid2EntityIdDict.Remove(num);
				if (flag && StoreManager.GetStore<KiboArenaStore>().firstPickInfo.Values.Contains(num))
				{
					m_FirstPickReturnedToCardGuids.Add(num);
				}
				RaiseUIConfirmEvt(suc: true, inFight: false, num, kiboEntityGuid);
			}
			break;
		}
		case ETransmitType.KiBoArenaSummonTimelinePlaySync:
			if (args is KiBoSummonTimelinePlayData kiBoSummonTimelinePlayData)
			{
				KiBoArenaPerformUtil.StartKiboSummonPerform(kiBoSummonTimelinePlayData.isKeySummon);
			}
			break;
		case ETransmitType.KiBoArenaSummonConfirm:
		{
			if (m_summonCtrl.TryGetSummonPos(out var pos2, out var rot2))
			{
				if (m_PlayerConfirmSignals.TryGetValue(m_CurKiboGuid, out var value7))
				{
					ulong summonEntityGuid = 0uL;
					foreach (KeyValuePair<ulong, ulong> item4 in m_srcGuid2EntityGuidDict)
					{
						if (item4.Key == m_CurKiboGuid)
						{
							summonEntityGuid = item4.Value;
							break;
						}
					}
					ConfirmData result = new ConfirmData
					{
						pos = pos2,
						rot = rot2,
						summonEntityGuid = summonEntityGuid
					};
					value7.TrySetResult(result);
				}
			}
			else
			{
				InteruptCurrent();
			}
			ResetTarget();
			m_summonCtrl.KiBoSummonCancel();
			break;
		}
		case ETransmitType.KiBoArenaReplaceConfirm:
		{
			ulong kiBoGuid2 = (args as KiBoSummonData).kiBoGuid;
			ulong curKiboGuid = m_CurKiboGuid;
			ulong value4 = 0uL;
			if (!IsKiboDeadBySync(kiBoGuid2))
			{
				m_srcGuid2EntityGuidDict.TryGetValue(kiBoGuid2, out value4);
			}
			if (m_SwitchConfirmSignals.TryGetValue(curKiboGuid, out var value5))
			{
				value5.TrySetResult(value4);
			}
			else
			{
				InteruptCurrent();
			}
			break;
		}
		case ETransmitType.KiBoArenaGetSummonPosData:
			if (args is KiBoDuelPosData kiBoDuelPosData)
			{
				kiBoDuelPosData.isPosValid = m_summonCtrl.TryGetSummonPos(out var _, out var _);
			}
			break;
		case ETransmitType.KiBoArenaClearSummonData:
			ClearData();
			break;
		case ETransmitType.RingSimulatorBack:
		{
			if (!(args is KiBoSummonData kiBoSummonData4))
			{
				break;
			}
			if (kiBoSummonData4.kiBoGuid == 0L)
			{
				InteruptCurrent();
				break;
			}
			ulong curKiboGuid2 = m_CurKiboGuid;
			ulong kiBoGuid3 = kiBoSummonData4.kiBoGuid;
			if (BackRingSimulatorKiBo(kiBoGuid3))
			{
				if (m_SwitchConfirmSignals.TryGetValue(curKiboGuid2, out var value6))
				{
					value6.TrySetResult(curKiboGuid2);
				}
				ReportKiboRingSimulatorSummon(suc: true, curKiboGuid2);
			}
			else
			{
				ReportKiboRingSimulatorSummon(suc: false, curKiboGuid2);
			}
			m_summonCtrl.KiBoSummonCancel();
			break;
		}
		case ETransmitType.KiboArenaSummonAllKibo:
		{
			if (!(args is KiBoSummonData { kiBoGuid: var kiBoGuid } kiBoSummonData3))
			{
				break;
			}
			int num2 = SummonArenaNetKibo(kiBoSummonData3);
			m_srcGuid2EntityGuidDict.set_Item(kiBoGuid, kiBoSummonData3.kiboEntityGuid);
			kiBoSummonData3.entityId = num2;
			m_srcGuid2EntityIdDict.set_Item(kiBoGuid, num2);
			bool flag2 = StoreManager.GetStore<KiboArenaStore>().AllFormationPetGuid.Contains(kiBoGuid);
			if (kiBoSummonData3.state == 2)
			{
				if (flag2)
				{
					m_SelfInFightGuid2EntityIdDict.set_Item(kiBoGuid, num2);
				}
				else
				{
					m_EnemyInFightGuid2EntityIdDict.set_Item(kiBoGuid, num2);
				}
			}
			break;
		}
		case ETransmitType.KiboRingSimulatorFadeIn:
			if (args is CommonValueTransmitArgs commonValueTransmitArgs)
			{
				KiBoEntityFadeInCtrl kiBoEntityFadeInCtrl = ClassManager.Get<KiBoEntityFadeInCtrl>();
				EntityHandle entity = EntityManager.GetEntity(commonValueTransmitArgs.GetInt());
				m_FadeInCtrlDict.set_Item(commonValueTransmitArgs.GetInt(), kiBoEntityFadeInCtrl);
				StartFadeIn(entity, kiBoEntityFadeInCtrl, EKiboSummonSrcType.SelfSummon);
			}
			break;
		case ETransmitType.KiBoArenaKiboDisappear:
		{
			KiBoSummonData kiBoSummonData = args as KiBoSummonData;
			OnKiboOut(kiBoSummonData.kiBoGuid);
			break;
		}
		}
	}

	private void InteruptCurrent(bool needWarning = true)
	{
		if (m_OnceSummonSignals.TryGetValue(m_CurKiboGuid, out var value))
		{
			m_CurKiboGuid = 0uL;
			value.Cancel();
		}
	}

	private void ClearData()
	{
		m_SelfInFightGuid2EntityIdDict.Clear();
		m_EnemyInFightGuid2EntityIdDict.Clear();
		m_srcGuid2EntityGuidDict.Clear();
		m_srcGuid2EntityIdDict.Clear();
		m_srcGuid2BattleInfoDict.Clear();
		m_ReplaceGuid2EntityIdDict.Clear();
		m_FirstPickReturnedToCardGuids.Clear();
		foreach (KeyValuePair<ulong, CancellationTokenSource> onceSummonSignal in m_OnceSummonSignals)
		{
			onceSummonSignal.Value.Cancel();
			onceSummonSignal.Value.Dispose();
		}
		m_OnceSummonSignals.Clear();
		m_PlayerConfirmSignals.Clear();
		m_ServerAckSignals.Clear();
		m_SwitchConfirmSignals.Clear();
		m_CurKiboGuid = 0uL;
	}

	private async UniTaskVoid RunWholeSummonFlowAsync(KiBoSummonData data)
	{
		ulong guid = data.kiBoGuid;
		KiBoDuelStore store = StoreManager.GetStore<KiBoDuelStore>();
		Lens.Gameplay.UI.PetData petData = store.GetClonePet(data.kiBoGuid);
		if (petData == null)
		{
			MJLog.LogError("[KIBO_DUEL][SUMMON_FLOW][{0}]:KiBoSummonStart PetData Not exist", data.kiBoGuid, ELogModule.KiboArena);
			return;
		}
		if (m_OnceSummonSignals.ContainsKey(guid))
		{
			RaiseUIConfirmEvt(suc: false, inFight: false, guid, 0uL);
			return;
		}
		if (data.isDragging)
		{
			m_summonCtrl.StartDrag(data.pointerId);
		}
		KiboSummonInitData data2 = default;
		if (data.lockPos)
		{
			data2.lockPos = true;
			data2.curSelectPos = data.pos;
			data2.curSelectRot = Quaternion.Euler(0f, data.rot, 0f);
			data2.isPosValid = true;
		}
		m_summonCtrl.KiBoSummonStart(petData, data2);
		AzurWorld.KiboDuelArenaMgr.ShowSummonRangeEffect(m_summonCtrl.IsGlobalSummon);
		m_CurKiboGuid = data.kiBoGuid;
		MarkDirty();
		CancellationToken token = GetAndRegisteToken(guid);
		KiBoSummonModel summonKibo = GetSummonModel();
		try
		{
			summonKibo.kiboSummonState = KiBoSummonSystem.KiboSummonState.Start;
			summonKibo.CreateModel(petData.configId, (int)petData.color, (int)petData.colorMatId, (KiBoSummonModel obj, IModel model, int opId) =>
			{
				if (obj.kiboSummonState != KiBoSummonSystem.KiboSummonState.Confirm && obj.kiboSummonState != KiBoSummonSystem.KiboSummonState.Storyinterrupt)
				{
					m_summonCtrl.SetKiboTrans(model);
				}
			});
			UniTaskCompletionSource<ConfirmData> uniTaskCompletionSource = new UniTaskCompletionSource<ConfirmData>();
			m_PlayerConfirmSignals.set_Item(guid, uniTaskCompletionSource);
			ConfirmData confirmData = await uniTaskCompletionSource.Task.AttachExternalCancellation(token);
			summonKibo.kiboSummonState = KiBoSummonSystem.KiboSummonState.Confirm;
			summonKibo.summonPos = confirmData.pos;
			summonKibo.summonRot = confirmData.rot;
			summonKibo.kiboSummonData.kiBoGuid = guid;
			summonKibo.kiboSummonData.kiboEntityGuid = confirmData.summonEntityGuid;
			ulong replaceKiboEntityGuid = 0uL;
			if (TrySwitch(guid))
			{
				UniTaskCompletionSource<ulong> uniTaskCompletionSource2 = new UniTaskCompletionSource<ulong>();
				m_SwitchConfirmSignals.set_Item(guid, uniTaskCompletionSource2);
				replaceKiboEntityGuid = await uniTaskCompletionSource2.Task.AttachExternalCancellation(token);
			}
			UniTaskCompletionSource<bool> uniTaskCompletionSource3 = new UniTaskCompletionSource<bool>();
			m_ServerAckSignals.set_Item(guid, uniTaskCompletionSource3);
			if (Macro.IsKiboRingSimulator)
			{
				bool suc = SummonRingSimulatorKiBo(summonKibo);
				ReportKiboRingSimulatorSummon(suc, guid);
			}
			else
			{
				ReqCreateKiboEntity(summonKibo, petData, replaceKiboEntityGuid);
				using IntTriggerParam intTriggerParam = ClassManager.Get<IntTriggerParam>();
				intTriggerParam.IntParam = petData.configId;
				SmartTriggerManager.Trigger(ETriggerType.OnSummonStart, intTriggerParam);
			}
			await uniTaskCompletionSource3.Task.AttachExternalCancellation(token);
		}
		catch (OperationCanceledException)
		{
			CancelOrFreeModel(summonKibo);
		}
		finally
		{
			m_CurKiboGuid = 0uL;
			CancelOrFreeModel(summonKibo);
			m_OnceSummonSignals.Remove(guid);
			m_PlayerConfirmSignals.Remove(guid);
			m_ServerAckSignals.Remove(guid);
			m_SwitchConfirmSignals.Remove(guid);
			AzurWorld.KiboDuelArenaMgr.HideSummonRangeEffect();
		}
	}

	private bool IsKiboDeadBySync(ulong guid)
	{
		EntityHandle kiBoBySourcePetUid = EntityManager.GetKiBoBySourcePetUid(guid);
		if (kiBoBySourcePetUid == null || !kiBoBySourcePetUid.IsValid())
		{
			return true;
		}
		EEntityAliveState aliveState = kiBoBySourcePetUid.GetEntity<AliveEntity>().data.aliveState;
		if (aliveState != EEntityAliveState.Dead)
		{
			return aliveState == EEntityAliveState.Dying;
		}
		return true;
	}

	private bool TrySwitch(ulong kiboGuid)
	{
		if (!m_SelfInFightGuid2EntityIdDict.ContainsKey(kiboGuid))
		{
			m_ReplaceGuid2EntityIdDict.Clear();
			foreach (KeyValuePair<ulong, int> item in m_SelfInFightGuid2EntityIdDict)
			{
				if (((float?)EntityManager.GetEntity(item.Value)?.GetEntity<AliveEntity>()?.data?.aliveProperty?.hp.ToFloat()).GetValueOrDefault() > 0f && !IsKiboDeadBySync(item.Key))
				{
					m_ReplaceGuid2EntityIdDict.set_Item(item.Key, item.Value);
				}
			}
			if (m_ReplaceGuid2EntityIdDict.Count >= KiboDuelAPI.GetMaxSummonCount())
			{
				GetCurEntityList(m_ReplaceGuid2EntityIdDict);
				AzurWorld.KiboArenaSystemMgr.StartSwapSummon(m_ReplaceGuid2EntityIdDict);
				return true;
			}
		}
		return false;
	}

	private string GetCurEntityList(Dictionary<ulong, int> dict)
	{
		Utf16ValueStringBuilder utf16ValueStringBuilder = ZString.CreateStringBuilder();
		utf16ValueStringBuilder.Clear();
		foreach (KeyValuePair<ulong, int> item in dict)
		{
			EntityHandle entity = EntityManager.GetEntity(item.Value);
			float? arg = -1f;
			if (entity != null && entity.IsValid())
			{
				arg = entity.GetEntity<AliveEntity>()?.data?.aliveProperty?.hp.ToFloat();
			}
			utf16ValueStringBuilder.AppendFormat("({0},{1},hp:{2})", item.Key, item.Value, arg);
		}
		return utf16ValueStringBuilder.ToString();
	}

	private CancellationToken GetAndRegisteToken(ulong guid)
	{
		CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
		m_OnceSummonSignals.set_Item(guid, cancellationTokenSource);
		return cancellationTokenSource.Token;
	}

	private string GetSummonModelState(KiBoSummonModel summonModel)
	{
		return $"[{summonModel?.GetHashCode()}][{summonModel?.GetCurOpId()}]";
	}

	private void ReportKiboRingSimulatorSummon(bool suc, ulong kiboGuid)
	{
		if (Macro.IsKiboRingSimulator)
		{
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.KiboRingSimulatorSummon, VarList.Get() < suc < kiboGuid);
		}
	}

	private void RaiseUIConfirmEvt(bool suc, bool inFight, ulong kiboGuid, ulong kiboEntityGuid, int entityId = 0)
	{
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.KiboArenaSummon, VarList.Get() < suc < kiboGuid < kiboEntityGuid < entityId < inFight);
	}

	private void FreeSummonModel(KiBoSummonModel summonModel)
	{
		if (summonModel != null)
		{
			_ = summonModel.kiboSummonData.kiBoGuid;
			GetSummonModelState(summonModel);
			summonModel.OnReset();
			if (!m_FreeSummonList.Contains(summonModel))
			{
				m_FreeSummonList.Enqueue(summonModel);
			}
		}
	}

	private void CancelOrFreeModel(KiBoSummonModel summonKibo)
	{
		if (summonKibo != null && summonKibo.FreeModel())
		{
			FreeSummonModel(summonKibo);
		}
		m_summonCtrl.KiBoSummonCancel();
	}

	private KiBoSummonModel GetSummonModel()
	{
		if (m_FreeSummonList.Count > 0)
		{
			return m_FreeSummonList.Dequeue();
		}
		return new KiBoSummonModel();
	}

	private bool ReqCreateKiboEntity(KiBoSummonModel summonModel, Lens.Gameplay.UI.PetData petData, ulong replaceKiboEntityGuid)
	{
		ulong kiBoGuid = summonModel.kiboSummonData.kiBoGuid;
		ulong kiboEntityGuid = summonModel.kiboSummonData.kiboEntityGuid;
		CSKiboDuelArenaSummonReq cSKiboDuelArenaSummonReq = ProtoFactory.Get<CSKiboDuelArenaSummonReq>();
		cSKiboDuelArenaSummonReq.pos = summonModel.summonPos.ToServerPos();
		cSKiboDuelArenaSummonReq.angle = (int)summonModel.summonRot.eulerAngles.y;
		cSKiboDuelArenaSummonReq.SetPetGuid(kiboEntityGuid);
		cSKiboDuelArenaSummonReq.SetSourcePetGuid(kiBoGuid);
		if (replaceKiboEntityGuid != 0)
		{
			cSKiboDuelArenaSummonReq.SetReplaceKiboGuid(replaceKiboEntityGuid);
		}
		m_SelfInFightGuid2EntityIdDict.set_Item(kiBoGuid, 0);
		KiBoVersusBaseEntity.KiBoToBattleInfo value = new KiBoVersusBaseEntity.KiBoToBattleInfo
		{
			position = summonModel.summonPos,
			rotation = summonModel.summonRot
		};
		m_srcGuid2BattleInfoDict.set_Item(kiBoGuid, value);
		NetManager.SendMessage(CSProtoIDType.CSProtoKiboDuelArenaSummonReq, cSKiboDuelArenaSummonReq, (int code, object msgData) =>
		{
			OnSummonFail(code, msgData, summonModel);
		});
		AzurWorld.KiboArenaSystemMgr.Dispatch(EKiboArenaSystemEvent.SummonCommit, VarList.Get() < kiBoGuid);
		return true;
	}

	private void OnSummonFail(int code, object msgData, KiBoSummonModel summonModel)
	{
		if (code != 0)
		{
			ulong? num = summonModel?.kiboSummonData.kiBoGuid;
			ulong? num2 = summonModel?.kiboSummonData.kiboEntityGuid;
			RaiseUIConfirmEvt(suc: false, inFight: false, num.GetValueOrDefault(), num2.GetValueOrDefault());
			m_SelfInFightGuid2EntityIdDict.Remove(num.GetValueOrDefault());
			FreeSummonModel(summonModel);
		}
	}

	private int SummonArenaNetKibo(KiBoSummonData summonData)
	{
		KiBoDuelStore store = StoreManager.GetStore<KiBoDuelStore>();
		Lens.Gameplay.UI.PetData clonePet = store.GetClonePet(summonData.kiBoGuid);
		if (clonePet == null)
		{
			MJLog.LogError("[KIBO_DUEL_ARENA][SUMMON_FLOW] petdata is null! src_pet_guid:{0} uid:{1}", summonData.kiBoGuid, summonData.kiboEntityGuid);
			return 0;
		}
		EntityManager.CreateKiBoEntityData data = default;
		data.uid = summonData.kiboEntityGuid;
		data.source_pet_guid = summonData.kiBoGuid;
		data.configID = clonePet.configId;
		data.position = summonData.pos;
		data.rotation = Quaternion.Euler(new Vector3(0f, summonData.rot, 0f));
		data.state = (KiBoCardProperty.State)summonData.state;
		data.petData = new InjectData.PetData();
		data.petData.petId = clonePet.configId;
		data.petData.level = clonePet.lv;
		data.petData.flashParam = clonePet.HasFlashGene();
		data.petData.specialParam = (int)clonePet.color;
		data.petData.starColorId = (int)clonePet.colorMatId;
		data.petData.wearSkinId = summonData.skinId;
		data.kiboSimulatorSolt = clonePet.cardIndex;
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
			AzurPlayerData playerData = AzurWorld.playerMgr.GetPlayerData(playerGuid);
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
			data.master = playerData?.playerEntity;
		}
		return EntityManager.CreateKiBoEntity(data, (EntityHandle e) =>
		{
			OnKiBoCreate(e, data.configID, summonSrcType);
			EventAdapter<EBattleEvents>.instance.Dispatch(EBattleEvents.KiBoSummon, VarList.Get() < (int)data.campType < data.configID);
			KiBoService.AddSummonData(e.GetEntity<KiBoEntity>().data);
		});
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
		AzurWorld.KiboDuelArenaMgr.SimulatorOnKiboChange(isSelf: true, add: false, guid, entity.data.entityId);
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
		bool flag = AzurWorld.KiboArenaSystemMgr.simulatorFirstGuid != 0L && AzurWorld.KiboArenaSystemMgr.simulatorFirstGuid == kiBoGuid;
		entity.KiBoCardToBattle(new KiBoVersusBaseEntity.KiBoToBattleInfo
		{
			position = summonModel.summonPos + summonModel.summonRot * Vector3.forward,
			rotation = summonModel.summonRot
		});
		if (!flag)
		{
			HeroPlaySummonKiboAction(entity);
		}
		AzurWorld.KiboDuelArenaMgr.SimulatorOnKiboChange(isSelf: true, add: true, kiBoGuid, entity.data.entityId);
		EntityHandle kiBoFieldEntity = BattleManager.kiBoFieldEntity;
		if (kiBoFieldEntity == null || !kiBoFieldEntity.IsValid())
		{
			MJLog.LogError("[KIBO_DUEL][SUMMON_MODEL] kiBoPVEFieldEntity is invalid", ELogModule.KiboArena);
			return false;
		}
		kiBoFieldEntity.GetEntity<KiBoFieldEntity>().data.bluePlayer.GetEntity<PlayerEntity>().data.aliveProperty.ChangeCost(-1f);
		m_SelfInFightGuid2EntityIdDict.set_Item(summonModel.kiboSummonData.kiBoGuid, entity.data.entityId);
		m_kiboRingSimulateSummonTime = 1f;
		KiBoEntityFadeInCtrl kiBoEntityFadeInCtrl = ClassManager.Get<KiBoEntityFadeInCtrl>();
		m_FadeInCtrlDict.set_Item(entity.data.entityId, kiBoEntityFadeInCtrl);
		if (flag)
		{
			kiBoEntityFadeInCtrl.Start(cardKiBo, 0f, EKiboSummonSrcType.SelfSummon, OnEnd, OnEffectCreate);
		}
		else
		{
			StartFadeIn(cardKiBo, kiBoEntityFadeInCtrl, EKiboSummonSrcType.SelfSummon);
		}
		MarkDirty();
		FreeSummonModel(summonModel);
		return true;
	}

	private void OnKiBoCreate(EntityHandle entity, int petId, EKiboSummonSrcType summonSrc)
	{
		if (entity != null)
		{
			SkillUtility.InvokeTriggerElementHandle(entity, entity, null, EElementTriggerEventType.KiBoEnterBattle);
		}
	}

	private void StartFadeIn(EntityHandle entity, KiBoEntityFadeInCtrl ctrl, EKiboSummonSrcType summonSrcType)
	{
		TDPet config = entity.GetEntity<KiBoEntity>().config;
		float fadeInTime = 0.6f;
		if (null != config)
		{
			fadeInTime = (float)config.kiboSetTime / 1000f;
		}
		ctrl.Start(entity, fadeInTime, summonSrcType, OnEnd, OnEffectCreate);
		MarkDirty();
	}

	private void OnEffectCreate(IEffect obj, EffectPool.EffectHandleRef effectHandleRef, float endTime)
	{
		m_SummonEffectEndTimeList.Add(endTime);
		m_SummonEffectList.Add(effectHandleRef);
		MarkDirty();
	}

	private bool HasRuntimeActiveState()
	{
		if (m_CurKiboGuid == 0L && m_OnceSummonSignals.Count <= 0 && m_PlayerConfirmSignals.Count <= 0 && m_ServerAckSignals.Count <= 0 && m_SwitchConfirmSignals.Count <= 0 && m_FadeInCtrlDict.Count <= 0 && m_SummonEffectEndTimeList.Count <= 0)
		{
			return m_kiboRingSimulateSummonTime > 0f;
		}
		return true;
	}

	private void MarkDirty()
	{
		IsNeedUpdate = true;
	}

	private void OnEnd(int entityId)
	{
		_ = EntityManager.GetEntity(entityId)?.entity;
		if (m_FadeInCtrlDict.TryGetValue(entityId, out var value) && value != null)
		{
			ClassManager.Free(value);
			m_FadeInCtrlDict.Remove(entityId);
		}
		using TransmitTriggerParams transmitTriggerParams = ClassManager.Get<TransmitTriggerParams>();
		transmitTriggerParams.entity = EntityManager.GetEntity(entityId);
		SmartTriggerManager.Trigger(ETriggerType.OnSummonEnd, transmitTriggerParams);
	}

	private void HeroPlaySummonKiboAction(KiBoEntity kibo)
	{
		AliveEntity entity = EntityManager.ControllingEntity.GetEntity<AliveEntity>();
		if (entity.data.campType != kibo.data.campType)
		{
			return;
		}
		SkillProperty.Skill skillBySlot = entity.data.skillProperty.GetSkillBySlot(5);
		if (skillBySlot != null)
		{
			if (skillBySlot.id == entity.data.skillSyncInfo.curSkillId)
			{
				SkillStopTransmitArgs skillStopTransmitArgs = ClassManager.Get<SkillStopTransmitArgs>();
				entity.Transmit(ETransmitType.SkillStop, skillStopTransmitArgs);
				skillStopTransmitArgs.Free();
			}
			using SkillTransmitArgs skillTransmitArgs = ClassManager.Get<SkillTransmitArgs>();
			skillTransmitArgs.slot = 5;
			skillTransmitArgs.skillId = skillBySlot.id;
			skillTransmitArgs.ignoreCantSkill = true;
			skillTransmitArgs.ignoreSkillCd = true;
			skillTransmitArgs.ignoreCheckSkillCondition = true;
			entity.Transmit(ETransmitType.SkillStart, skillTransmitArgs);
		}
	}

	private void UpdateSummonTargetEffect()
	{
		EntityHandle currentSummonTarget = m_summonCtrl.CurrentSummonTarget;
		int num = ((currentSummonTarget != null && currentSummonTarget.IsValid()) ? currentSummonTarget.entity.data.entityId : 0);
		if (num != m_curTargetEntityId)
		{
			ResetTarget();
			m_curTargetEntityId = num;
			if (num != 0)
			{
				m_CurrentSummonTargetEffect = GetTargetEffect(currentSummonTarget);
				m_CurrentTargetEffectAnimator = m_CurrentSummonTargetEffect.effect?.gameObject.GetComponent<Animator>();
				SwitchEffectAnimatorState(asTarget: true);
			}
		}
	}

	private EffectPool.EffectHandleRef GetTargetEffect(EntityHandle target)
	{
		if (target == null || !target.IsValid())
		{
			return default;
		}
		Entity entity = target.entity;
		if (!(entity is KiBoEntity kiBoEntity))
		{
			if (entity is KiBoBossEntity kiBoBossEntity)
			{
				return kiBoBossEntity.m_outLineEffect;
			}
			return default;
		}
		return kiBoEntity.m_outLineEffect;
	}

	private void ResetTarget()
	{
		if (m_curTargetEntityId != 0)
		{
			SwitchEffectAnimatorState(asTarget: false);
			m_CurrentSummonTargetEffect = default;
			m_CurrentTargetEffectAnimator = null;
			m_curTargetEntityId = 0;
		}
	}

	private void SwitchEffectAnimatorState(bool asTarget)
	{
		if (m_CurrentTargetEffectAnimator != null)
		{
			m_CurrentTargetEffectAnimator.SetBool("asTarget", asTarget);
		}
	}
}
