using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.GameEvent;
using Gameplay.Utility;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;

public class BattleService : BaseService, IServiceUpdate, IService
{
	private const int s_MaxCacheCount = 50;

	private const int s_InitialGuidCapacity = 128;

	private static readonly List<BattleInfoData> s_BattleInfoDatas = new List<BattleInfoData>(51);

	private static readonly List<ulong> s_GUIDs = new List<ulong>(128);

	private static readonly Dictionary<ulong, int> s_GUIDIndexMap = new Dictionary<ulong, int>(128);

	private static ulong[] s_TempGUIDs;

	private static List<ulong> s_TempElementUniqueIds = new List<ulong>();

	public float updateFrequency => 10f;

	public override void InitService()
	{
		base.InitService();
		AddNetListener(CSProtoIDType.SCProtoBattleInfoReduceNtf, OnSCProtoBattleInfoReduceNtf);
		EventAdapter<EBattleEvents>.instance.Listen(EBattleEvents.BattleStateChange, OnBattleStateChange);
	}

	public override void Dispose()
	{
		base.Dispose();
		foreach (BattleInfoData s_BattleInfoData in s_BattleInfoDatas)
		{
			s_BattleInfoData.Release();
		}
		s_BattleInfoDatas.Clear();
	}

	public void OnUpdate(float deltaTime)
	{
		SendBattleInfoDatas();
	}

	public void ClearPauseData()
	{
	}

	private void OnBattleStateChange(EBattleEvents id, VarList args)
	{
		EBattleFieldState eBattleFieldState = (EBattleFieldState)args.GetInt(1);
		if (id == EBattleEvents.BattleStateChange)
		{
			switch (eBattleFieldState)
			{
			case EBattleFieldState.FinishState:
				SendBattleInfoDatas();
				break;
			case EBattleFieldState.ForceOutState:
				SendBattleInfoDatas();
				break;
			}
		}
	}

	private void OnSCProtoBattleInfoReduceNtf(int errorcode, object msgdata)
	{
		if (!(msgdata is BattleInfoReduce battleInfoReduce))
		{
			return;
		}
		using (new ProfilerScopeName("BattleService.OnSCProtoBattleInfoReduceNtf"))
		{
			s_TempGUIDs = battleInfoReduce.uint64Dics;
			s_TempElementUniqueIds.Clear();
			foreach (BattleInfoData battleInfo in battleInfoReduce.battleInfoes)
			{
				HurtInfo hurtInfo = battleInfo.hurtInfo;
				if (hurtInfo != null)
				{
					hurtInfo.fromId = IndexToGUID(hurtInfo.fromId);
					hurtInfo.tarId = IndexToGUID(hurtInfo.tarId);
					if (hurtInfo.ShouldSerializeSkillId())
					{
						hurtInfo.skillId = IndexToGUID(hurtInfo.skillId);
					}
					if (hurtInfo.ShouldSerializeElementuniqueId())
					{
						hurtInfo.elementuniqueId = IndexToGUID(hurtInfo.elementuniqueId);
					}
					ServiceProxy.Instance.Get<DamageService>().HurtInfoNtf(hurtInfo);
					continue;
				}
				BufChgInfo elementInfo = battleInfo.elementInfo;
				if (elementInfo != null)
				{
					if (elementInfo.op == BuffOperator.BuffOpeAdd || elementInfo.op == BuffOperator.BuffOpeCombine)
					{
						elementInfo.buff.beginTime = battleInfoReduce.baseTime + elementInfo.buff.beginTime;
					}
					BattleVerifyInfo verifyInfo = elementInfo.verifyInfo;
					if (verifyInfo != null && verifyInfo.opTime != 0)
					{
						verifyInfo.opTime = ((verifyInfo.opTime < battleInfoReduce.baseTime) ? (battleInfoReduce.baseTime - verifyInfo.opTime) : 0);
					}
					if (elementInfo.op == BuffOperator.BuffOpeRemoteAdd)
					{
						elementInfo.tarId = IndexToGUID(elementInfo.tarId);
						EntityHandle aliveEntityByUUIDFast = EntityManager.GetAliveEntityByUUIDFast(elementInfo.tarId);
						if (aliveEntityByUUIDFast != null)
						{
							AliveEntity entity = aliveEntityByUUIDFast.GetEntity<AliveEntity>();
							if (entity != null && !entity.data.isMainControl)
							{
								continue;
							}
						}
					}
					elementInfo.uniqueId = IndexToGUID(elementInfo.uniqueId);
					if (elementInfo.ShouldSerializeParentUniqueId())
					{
						elementInfo.parentUniqueId = IndexToGUID(elementInfo.parentUniqueId);
					}
					elementInfo.buff.attackerId = IndexToGUID(elementInfo.buff.attackerId);
					elementInfo.buff.executorId = IndexToGUID(elementInfo.buff.executorId);
					if (elementInfo.buff.ShouldSerializeSourceId())
					{
						elementInfo.buff.sourceId = IndexToGUID(elementInfo.buff.sourceId);
					}
					if (elementInfo.buff.ShouldSerializeCreatorId())
					{
						elementInfo.buff.creatorId = IndexToGUID(elementInfo.buff.creatorId);
					}
					if (elementInfo.op == BuffOperator.BuffOpeAdd || elementInfo.op == BuffOperator.BuffOpeRemoteAdd)
					{
						elementInfo.buff.cfgId = IndexToGUID(elementInfo.buff.cfgId);
					}
					if (elementInfo.buff.entrys.Count > 0)
					{
						foreach (AttributeEntry entry in elementInfo.buff.entrys)
						{
							if ((entry.key == 3 || entry.key == 4) && entry.ui64DicValues != null)
							{
								for (int i = 0; i < entry.ui64DicValues.Length; i++)
								{
									entry.ui64DicValues[i] = IndexToGUID(entry.ui64DicValues[i]);
								}
							}
						}
					}
					s_TempElementUniqueIds.Add(elementInfo.uniqueId);
					if (elementInfo.op == BuffOperator.BuffOpeRemoteAdd)
					{
						ServiceProxy.Instance.Get<BuffService>().OnAddBuffInfoSync(elementInfo);
					}
					else
					{
						ServiceProxy.Instance.Get<BuffService>().MultipleSyncElementNtf(elementInfo);
					}
				}
				else
				{
					CSBattleAttrbuteChange attrChange = battleInfo.attrChange;
					if (attrChange != null)
					{
						AzurWorld.service.entity.SetPropertyValue(attrChange);
					}
				}
			}
			foreach (ulong s_TempElementUniqueId in s_TempElementUniqueIds)
			{
				if (BuffService.ElementMap.TryGetValue(s_TempElementUniqueId, out var value) && value.isLasting && value.parentUniqueId != 0L && BuffService.ElementMap.TryGetValue(value.parentUniqueId, out var value2))
				{
					value2.SetChildElement(value);
				}
			}
		}
	}

	public static void SendBattleInfoDatas(bool isForce = false)
	{
		if (!AzurWorld.Instance.inGame || (TimeManager.serverPause && !isForce) || s_BattleInfoDatas.Count == 0)
		{
			return;
		}
		using (new ProfilerScopeName("BattleService.SendBattleInfoDatas"))
		{
			BattleInfoReduce battleInfoReduce = ProtoFactory.Get<BattleInfoReduce>();
			battleInfoReduce.baseTime = (ulong)TimeUtility.NowMillisecond;
			battleInfoReduce.uint64Dics = s_GUIDs.ToArray();
			battleInfoReduce.battleInfoes.AddRange(s_BattleInfoDatas);
			foreach (BattleInfoData battleInfo in battleInfoReduce.battleInfoes)
			{
				BufChgInfo elementInfo = battleInfo.elementInfo;
				if (elementInfo != null)
				{
					if (elementInfo.op == BuffOperator.BuffOpeRemoteAdd)
					{
						EntityHandle aliveEntityByUUIDFast = EntityManager.GetAliveEntityByUUIDFast(IndexToGUIDBySend(elementInfo.tarId));
						if (aliveEntityByUUIDFast != null)
						{
							AliveEntity entity = aliveEntityByUUIDFast.GetEntity<AliveEntity>();
							if (entity != null && entity.data.isMainControl)
							{
								Debug.LogError("丢弃发送远端");
								continue;
							}
						}
					}
					if (elementInfo.op == BuffOperator.BuffOpeAdd || elementInfo.op == BuffOperator.BuffOpeCombine)
					{
						ulong num = ((battleInfoReduce.baseTime > elementInfo.buff.beginTime) ? (battleInfoReduce.baseTime - elementInfo.buff.beginTime) : 0);
						if (num == 0L)
						{
							elementInfo.buff.ResetBeginTime();
						}
						else
						{
							elementInfo.buff.beginTime = num;
						}
					}
					BattleVerifyInfo verifyInfo = elementInfo.verifyInfo;
					if (verifyInfo != null)
					{
						if (verifyInfo.opTime > battleInfoReduce.baseTime)
						{
							verifyInfo.opTime = 0uL;
						}
						else
						{
							ulong num2 = battleInfoReduce.baseTime - verifyInfo.opTime;
							if (num2 == 0L)
							{
								verifyInfo.ResetOpTime();
							}
							else
							{
								verifyInfo.opTime = num2;
							}
						}
					}
				}
				HurtInfo hurtInfo = battleInfo.hurtInfo;
				if (hurtInfo == null)
				{
					continue;
				}
				BattleVerifyInfo verifyInfo2 = hurtInfo.verifyInfo;
				if (verifyInfo2 != null)
				{
					ulong num3 = battleInfoReduce.baseTime - verifyInfo2.opTime;
					if (num3 == 0L)
					{
						verifyInfo2.ResetOpTime();
					}
					else
					{
						verifyInfo2.opTime = num3;
					}
				}
			}
			s_BattleInfoDatas.Clear();
			s_GUIDs.Clear();
			s_GUIDIndexMap.Clear();
			NetManager.SendMessage(CSProtoIDType.CSProtoBattleInfoReduce, battleInfoReduce);
		}
	}

	public static void AddBuffInfo(BufChgInfo buffInfo)
	{
		using (new ProfilerScopeName("BattleService.AddBuffInfo"))
		{
			BattleInfoData battleInfoData = ProtoFactory.Get<BattleInfoData>();
			battleInfoData.elementInfo = buffInfo;
			buffInfo.tarId = GUIDToIndex(buffInfo.tarId);
			buffInfo.uniqueId = GUIDToIndex(buffInfo.uniqueId);
			if (buffInfo.ShouldSerializeParentUniqueId())
			{
				buffInfo.parentUniqueId = GUIDToIndex(buffInfo.parentUniqueId);
			}
			buffInfo.buff.attackerId = GUIDToIndex(buffInfo.buff.attackerId);
			buffInfo.buff.executorId = GUIDToIndex(buffInfo.buff.executorId);
			if (buffInfo.buff.ShouldSerializeSourceId())
			{
				buffInfo.buff.sourceId = GUIDToIndex(buffInfo.buff.sourceId);
			}
			if (buffInfo.buff.ShouldSerializeCreatorId())
			{
				buffInfo.buff.creatorId = GUIDToIndex(buffInfo.buff.creatorId);
			}
			if (buffInfo.op == BuffOperator.BuffOpeAdd || buffInfo.op == BuffOperator.BuffOpeCombine || buffInfo.op == BuffOperator.BuffOpeRemoteAdd)
			{
				buffInfo.buff.cfgId = GUIDToIndex(buffInfo.buff.cfgId);
			}
			BattleVerifyInfo verifyInfo = buffInfo.verifyInfo;
			if (verifyInfo != null && verifyInfo.ShouldSerializeRelatedIndex())
			{
				verifyInfo.relatedIndex = GUIDToIndex(verifyInfo.relatedIndex);
			}
			if (buffInfo.buff.entrys.Count > 0)
			{
				foreach (AttributeEntry entry in buffInfo.buff.entrys)
				{
					if ((entry.key == 3 || entry.key == 4) && entry.ui64DicValues != null)
					{
						for (int i = 0; i < entry.ui64DicValues.Length; i++)
						{
							entry.ui64DicValues[i] = GUIDToIndex(entry.ui64DicValues[i]);
						}
					}
				}
			}
			s_BattleInfoDatas.Add(battleInfoData);
			if (s_BattleInfoDatas.Count > 50)
			{
				SendBattleInfoDatas();
			}
		}
	}

	public static void AddAttrChangeInfo(CSBattleAttrbuteChange csBattleAttrbuteChange)
	{
		using (new ProfilerScopeName("BattleService.AddBuffInfo"))
		{
			BattleInfoData battleInfoData = ProtoFactory.Get<BattleInfoData>();
			battleInfoData.attrChange = csBattleAttrbuteChange;
			s_BattleInfoDatas.Add(battleInfoData);
			if (s_BattleInfoDatas.Count > 50)
			{
				SendBattleInfoDatas();
			}
		}
	}

	public static void AddHurtInfo(HurtInfo hurtInfo)
	{
		using (new ProfilerScopeName("BattleService.AddHurtInfo"))
		{
			BattleInfoData battleInfoData = ProtoFactory.Get<BattleInfoData>();
			battleInfoData.hurtInfo = hurtInfo;
			hurtInfo.fromId = GUIDToIndex(battleInfoData.hurtInfo.fromId);
			hurtInfo.tarId = GUIDToIndex(battleInfoData.hurtInfo.tarId);
			if (hurtInfo.ShouldSerializeSkillId())
			{
				hurtInfo.skillId = GUIDToIndex(battleInfoData.hurtInfo.skillId);
			}
			if (hurtInfo.ShouldSerializeElementuniqueId())
			{
				hurtInfo.elementuniqueId = GUIDToIndex(battleInfoData.hurtInfo.elementuniqueId);
			}
			BattleVerifyInfo verifyInfo = hurtInfo.verifyInfo;
			if (verifyInfo != null && verifyInfo.ShouldSerializeRelatedIndex())
			{
				verifyInfo.relatedIndex = GUIDToIndex(verifyInfo.relatedIndex);
			}
			s_BattleInfoDatas.Add(battleInfoData);
			if (s_BattleInfoDatas.Count > 50)
			{
				SendBattleInfoDatas();
			}
		}
	}

	private static ulong GUIDToIndex(ulong guid)
	{
		if (s_GUIDIndexMap.TryGetValue(guid, out var value))
		{
			return (ulong)value;
		}
		s_GUIDs.Add(guid);
		value = s_GUIDs.Count;
		s_GUIDIndexMap.Add(guid, value);
		return (ulong)value;
	}

	private static uint GUIDToIndex(uint guid)
	{
		return (uint)GUIDToIndex((ulong)guid);
	}

	private static ulong IndexToGUID(ulong index)
	{
		if (index == 0L)
		{
			return 0uL;
		}
		return s_TempGUIDs[(int)index - 1];
	}

	private static uint IndexToGUID(uint index)
	{
		if (index == 0)
		{
			return 0u;
		}
		return (uint)s_TempGUIDs[index - 1];
	}

	private static ulong IndexToGUIDBySend(ulong index)
	{
		if (index == 0L)
		{
			return 0uL;
		}
		return s_GUIDs.get_Item((int)index - 1);
	}
}
