using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Lens.Gameplay.Modules.BigWorld;

public class BattleRelationGraph
{
	public const int TaskStoryResetReason = 1;

	private Dictionary<FightSetInfo, BattleRelationNode> m_Nodes = new Dictionary<FightSetInfo, BattleRelationNode>();

	private Dictionary<FightSetInfo, HashSet<BattleRelationConst.BattleEnterRequestCd>> m_RequestCD = new Dictionary<FightSetInfo, HashSet<BattleRelationConst.BattleEnterRequestCd>>();

	private Dictionary<int, bool> m_IsInBattleRelation = new Dictionary<int, bool>();

	private CommonArgs m_TempleEventArgs = new CommonArgs();

	private List<FightSetInfo> m_TempleFightSetInfo = new List<FightSetInfo>();

	private List<FightSetInfo> m_ClearFightSetInfo = new List<FightSetInfo>();

	private List<EntityHandle> refList = new List<EntityHandle>();

	public static string LogTittle => "敌对关系网";

	private FightSetInfo MyFightSet => AzurWorld.playerMgr.myPlayerData.FightSetInfo;

	public void Dispose()
	{
		MarkDirtyIsInBattleRelation();
		ClearRelationGraph();
		m_TempleEventArgs.Clear();
	}

	public void Init()
	{
	}

	public List<FightSetInfo> GetEnemyList(FightSetInfo info)
	{
		if (m_Nodes.TryGetValue(info, out var value))
		{
			return value.EnemyCache;
		}
		return null;
	}

	public void GetEnemyEntityList(FightSetInfo info, ref List<EntityHandle> refList)
	{
		if (m_Nodes.TryGetValue(info, out var value))
		{
			value.GetEnemyEntity(ref refList);
		}
	}

	public List<FightSetInfo> GetMyPlayerEnemyList()
	{
		FightSetInfo info = new FightSetInfo
		{
			BattleRelationSetType = EBattleRelationSetType.Player,
			UUID = AzurWorld.playerMgr.myPlayerId
		};
		return GetEnemyList(info);
	}

	public void GetMyPlayerEnemyEntityList(ref List<EntityHandle> refList)
	{
		FightSetInfo info = new FightSetInfo
		{
			BattleRelationSetType = EBattleRelationSetType.Player,
			UUID = AzurWorld.playerMgr.myPlayerId
		};
		GetEnemyEntityList(info, ref refList);
	}

	public bool IsInBattle(FightSetInfo info1, FightSetInfo info2)
	{
		bool flag = m_Nodes.TryGetValue(info1, out var value);
		bool flag2 = m_Nodes.TryGetValue(info2, out var value2);
		if (flag & flag2)
		{
			if (value.HasConnection(value2))
			{
				return value2.HasConnection(value);
			}
			return false;
		}
		return false;
	}

	public bool IsInBattle(EntityHandle entity1, EntityHandle entity2)
	{
		FightSetInfo fightSetInfoByEntity = BattleRelationUtil.GetFightSetInfoByEntity(entity1);
		FightSetInfo fightSetInfoByEntity2 = BattleRelationUtil.GetFightSetInfoByEntity(entity2);
		return IsInBattle(fightSetInfoByEntity, fightSetInfoByEntity2);
	}

	public bool IsInBattle(FightSetInfo set)
	{
		if (m_Nodes.TryGetValue(set, out var value))
		{
			return value.ConnectionCount > 0;
		}
		return false;
	}

	public void MarkDirtyIsInBattleRelation()
	{
		m_IsInBattleRelation.Clear();
	}

	public bool IsInBattle(EntityHandle handle)
	{
		Entity entity = handle?.GetEntity<Entity>();
		if (entity == null || !entity.IsValid())
		{
			return false;
		}
		if (m_IsInBattleRelation.TryGetValue(entity.data.entityId, out var value))
		{
			return value;
		}
		FightSetInfo fightSetInfoByEntity = BattleRelationUtil.GetFightSetInfoByEntity(handle);
		bool flag = false;
		refList.Clear();
		GetEnemyEntityList(fightSetInfoByEntity, ref refList);
		if (refList != null && refList.Count > 0)
		{
			flag = true;
		}
		m_IsInBattleRelation.Add(entity.data.entityId, flag);
		return flag;
	}

	public void RequestEnterBattle(FightSetInfo src, FightSetInfo target)
	{
		if (CheckRequestCd(src, target, enter: true))
		{
			HatredData hatredData = ProtoFactory.Get<HatredData>();
			hatredData.id = src.UUID;
			bool srcIsPlayer = src.BattleRelationSetType == EBattleRelationSetType.Player;
			if (target.BattleRelationSetType == EBattleRelationSetType.Player)
			{
				hatredData.playerObjIds = new uint[1] { (uint)target.UUID };
			}
			else
			{
				hatredData.targetObjIds = new ulong[1] { target.UUID };
			}
			SendHatredChangeMessage(hatredData, enter: true, srcIsPlayer);
		}
	}

	public void RequestExitBattle(FightSetInfo src, FightSetInfo target)
	{
		if (CheckRequestCd(src, target, enter: false))
		{
			HatredData hatredData = ProtoFactory.Get<HatredData>();
			hatredData.id = src.UUID;
			bool srcIsPlayer = src.BattleRelationSetType == EBattleRelationSetType.Player;
			if (target.BattleRelationSetType == EBattleRelationSetType.Player)
			{
				hatredData.playerObjIds = new uint[1] { (uint)target.UUID };
			}
			else
			{
				hatredData.targetObjIds = new ulong[1] { target.UUID };
			}
			SendHatredChangeMessage(hatredData, enter: false, srcIsPlayer);
		}
	}

	private void SendHatredChangeMessage(HatredData hatredData, bool enter, bool srcIsPlayer)
	{
		if (Macro.IsBattleSimulator)
		{
			OnResRelationNodeChanged(hatredData, enter, srcIsPlayer);
			return;
		}
		int protoId = (srcIsPlayer ? 10806 : 10805);
		CSObjHatredChange cSObjHatredChange = ProtoFactory.Get<CSObjHatredChange>();
		cSObjHatredChange.inc = enter;
		cSObjHatredChange.info = hatredData;
		NetManager.SendMessage((CSProtoIDType)protoId, cSObjHatredChange, null, isMask: false);
	}

	public void RequestExitBattleWithAll(FightSetInfo src)
	{
		RequestExitBattleWithAll(src, forceReset: false, null);
	}

	public void RequestExitBattleWithAll(FightSetInfo src, bool forceReset, OnNetMsgCallback callback)
	{
		if (Macro.IsBattleSimulator)
		{
			RemoveNode(src);
			callback?.Invoke(0, null);
			return;
		}
		CSHatredReset cSHatredReset = ProtoFactory.Get<CSHatredReset>();
		cSHatredReset.isPlayer = src.BattleRelationSetType == EBattleRelationSetType.Player;
		cSHatredReset.objId = src.UUID;
		if (forceReset)
		{
			cSHatredReset.forceReset = true;
		}
		NetManager.SendMessage(CSProtoIDType.CSProtoHatredResetSync, cSHatredReset, callback, isMask: false);
	}

	private bool CheckRequestCd(FightSetInfo src, FightSetInfo target, bool enter)
	{
		bool flag = false;
		if (!m_RequestCD.TryGetValue(src, out var value))
		{
			value = new HashSet<BattleRelationConst.BattleEnterRequestCd>();
			m_RequestCD.set_Item(src, value);
		}
		BattleRelationConst.BattleEnterRequestCd battleEnterRequestCd = new BattleRelationConst.BattleEnterRequestCd
		{
			toSet = target,
			lastTime = TimeManager.globalTime,
			enter = enter
		};
		if (!value.TryGetValue(battleEnterRequestCd, out var actualValue))
		{
			value.Add(battleEnterRequestCd);
			return true;
		}
		flag = actualValue.enter != enter || TimeManager.globalTime - actualValue.lastTime > 0.3f;
		value.Remove(actualValue);
		value.Add(battleEnterRequestCd);
		return flag;
	}

	public void ClearRelationGraph()
	{
		MarkDirtyIsInBattleRelation();
		m_ClearFightSetInfo.Clear();
		m_ClearFightSetInfo.AddRange(m_Nodes.Keys);
		foreach (FightSetInfo item in m_ClearFightSetInfo)
		{
			RemoveNode(item);
		}
		m_ClearFightSetInfo.Clear();
		m_RequestCD.Clear();
		MarkDirtyIsInBattleRelation();
	}

	public void OnResRelationNodeChanged(HatredData data, bool add, bool isPlayer)
	{
		if (data == null)
		{
			return;
		}
		MarkDirtyIsInBattleRelation();
		FightSetInfo fightSetInfo = new FightSetInfo
		{
			BattleRelationSetType = ((!isPlayer) ? EBattleRelationSetType.EnemyGroup : EBattleRelationSetType.Player),
			UUID = data.id
		};
		GetAddNode(fightSetInfo);
		if (data.targetObjIds != null)
		{
			ulong[] targetObjIds = data.targetObjIds;
			foreach (ulong uUID in targetObjIds)
			{
				FightSetInfo fightSetInfo2 = new FightSetInfo
				{
					BattleRelationSetType = EBattleRelationSetType.EnemyGroup,
					UUID = uUID
				};
				if (add)
				{
					GetAddNode(fightSetInfo2);
					AddConnection(fightSetInfo, fightSetInfo2);
				}
				else
				{
					RemoveConnection(fightSetInfo, fightSetInfo2, autoRemove: true);
				}
			}
		}
		if (data.playerObjIds == null)
		{
			return;
		}
		uint[] playerObjIds = data.playerObjIds;
		foreach (uint num in playerObjIds)
		{
			FightSetInfo fightSetInfo3 = new FightSetInfo
			{
				BattleRelationSetType = EBattleRelationSetType.Player,
				UUID = num
			};
			if (add)
			{
				GetAddNode(fightSetInfo3);
				AddConnection(fightSetInfo, fightSetInfo3);
			}
			else
			{
				RemoveConnection(fightSetInfo, fightSetInfo3, autoRemove: true);
			}
		}
	}

	public void OnResetHatred(SCHatredReset data)
	{
		if (data == null)
		{
			return;
		}
		MarkDirtyIsInBattleRelation();
		if (data.isPlayer)
		{
			FightSetInfo fightSetInfo = new FightSetInfo
			{
				BattleRelationSetType = EBattleRelationSetType.Player,
				UUID = data.objId
			};
			if (ShouldSuppressEnemyResetToHome(data))
			{
				WorldHelper.BeginTaskStoryEnemyResetToHomeSuppression(GetEnemyList(fightSetInfo));
				try
				{
					RemoveNode(fightSetInfo);
					return;
				}
				finally
				{
					WorldHelper.EndTaskStoryEnemyResetToHomeSuppression();
				}
			}
			RemoveNode(fightSetInfo);
		}
		else
		{
			FightSetInfo key = new FightSetInfo
			{
				BattleRelationSetType = EBattleRelationSetType.EnemyGroup,
				UUID = data.objId
			};
			RemoveNode(key);
		}
	}

	public static bool ShouldSuppressEnemyResetToHome(SCHatredReset data)
	{
		if (data != null && data.isPlayer)
		{
			return data.reason == 1;
		}
		return false;
	}

	private BattleRelationNode GetAddNode(FightSetInfo key)
	{
		if (m_Nodes.TryGetValue(key, out var value))
		{
			return value;
		}
		value = NodeCreate(key);
		if (value != null)
		{
			m_Nodes.set_Item(key, value);
		}
		return value;
	}

	private bool RemoveNode(FightSetInfo key)
	{
		MarkDirtyIsInBattleRelation();
		if (m_Nodes.TryGetValue(key, out var value))
		{
			m_TempleFightSetInfo.Clear();
			m_TempleFightSetInfo.AddRange(value.EnemyCache);
			value.ResetWhileRemove();
			for (int num = m_TempleFightSetInfo.Count - 1; num >= 0; num--)
			{
				RemoveConnection(key, m_TempleFightSetInfo.get_Item(num));
			}
			m_Nodes.Remove(key);
			ClassManager.Free(value);
			m_TempleFightSetInfo.Clear();
			return true;
		}
		return false;
	}

	private bool AddConnection(FightSetInfo node1Key, FightSetInfo node2Key)
	{
		MarkDirtyIsInBattleRelation();
		bool flag = m_Nodes.TryGetValue(node1Key, out var value);
		bool flag2 = m_Nodes.TryGetValue(node2Key, out var value2);
		if (flag & flag2)
		{
			if (!value.HasConnection(value2) || !value2.HasConnection(value))
			{
				value.Connect2Node(value2);
				value2.Connect2Node(value);
				MarkDirtyIsInBattleRelation();
				m_TempleEventArgs.SetValue("SrcFightSet", node1Key);
				m_TempleEventArgs.SetValue("TargetFightSet", node2Key);
				EventAdapter<EBattleEvents>.instance.Dispatch(EBattleEvents.BattleRelationChanged, VarList.Get() < value: true < m_TempleEventArgs);
				m_TempleEventArgs.Clear();
				if (node1Key == MyFightSet)
				{
					m_TempleEventArgs.SetValue("TargetFightSet", node2Key);
					EventAdapter<EBattleEvents>.instance.Dispatch(EBattleEvents.MyBattleRelationChanged, VarList.Get() < value: true < m_TempleEventArgs);
				}
				else if (node2Key == MyFightSet)
				{
					m_TempleEventArgs.SetValue("TargetFightSet", node1Key);
					EventAdapter<EBattleEvents>.instance.Dispatch(EBattleEvents.MyBattleRelationChanged, VarList.Get() < value: true < m_TempleEventArgs);
				}
				m_TempleEventArgs.Clear();
			}
			return true;
		}
		if (flag != flag2)
		{
			MJLog.LogError("BattleRelationGraph节点不匹配 Node1{0} Node2{1}", node1Key, node2Key, ELogModule.BattleRelationGraph);
		}
		return false;
	}

	private bool RemoveConnection(FightSetInfo node1Key, FightSetInfo node2Key, bool autoRemove = false)
	{
		MarkDirtyIsInBattleRelation();
		bool flag = m_Nodes.TryGetValue(node1Key, out var value);
		bool flag2 = m_Nodes.TryGetValue(node2Key, out var value2);
		if (flag & flag2)
		{
			bool num = value.HasConnection(value2) || value2.HasConnection(value);
			value.Disconnect2Node(value2);
			value2.Disconnect2Node(value);
			MarkDirtyIsInBattleRelation();
			if (num)
			{
				try
				{
					m_TempleEventArgs.SetValue("SrcFightSet", node1Key);
					m_TempleEventArgs.SetValue("TargetFightSet", node2Key);
					EventAdapter<EBattleEvents>.instance.Dispatch(EBattleEvents.BattleRelationChanged, VarList.Get() < value: false < m_TempleEventArgs);
					m_TempleEventArgs.Clear();
					if (node1Key == MyFightSet)
					{
						m_TempleEventArgs.SetValue("TargetFightSet", node2Key);
						EventAdapter<EBattleEvents>.instance.Dispatch(EBattleEvents.MyBattleRelationChanged, VarList.Get() < value: false < m_TempleEventArgs);
					}
					else if (node2Key == MyFightSet)
					{
						m_TempleEventArgs.SetValue("TargetFightSet", node1Key);
						EventAdapter<EBattleEvents>.instance.Dispatch(EBattleEvents.MyBattleRelationChanged, VarList.Get() < value: false < m_TempleEventArgs);
					}
					m_TempleEventArgs.Clear();
				}
				catch (Exception ex)
				{
					MJLog.LogError(ex.ToString());
				}
			}
			if (autoRemove)
			{
				if (value.ConnectionCount == 0)
				{
					RemoveNode(node1Key);
				}
				if (value2.ConnectionCount == 0)
				{
					RemoveNode(node2Key);
				}
			}
			return true;
		}
		if (autoRemove)
		{
			if (flag && value.ConnectionCount == 0)
			{
				RemoveNode(node1Key);
			}
			if (flag2 && value2.ConnectionCount == 0)
			{
				RemoveNode(node2Key);
			}
		}
		else if (flag != flag2)
		{
			MJLog.LogError("BattleRelationGraph节点不匹配 Node1{0} Node2{1}", node1Key, node2Key, ELogModule.BattleRelationGraph);
		}
		return false;
	}

	private BattleRelationNode NodeCreate(FightSetInfo key)
	{
		BattleRelationNode battleRelationNode = null;
		using CommonArgs commonArgs = ClassManager.Get<CommonArgs>();
		switch (key.BattleRelationSetType)
		{
		case EBattleRelationSetType.Player:
			battleRelationNode = ClassManager.Get<PlayerRelationNode>();
			commonArgs.SetValue("UUID", key.UUID);
			break;
		case EBattleRelationSetType.EnemyGroup:
			battleRelationNode = ClassManager.Get<EnemyGroupRelationNode>();
			commonArgs.SetValue("UUID", key.UUID);
			break;
		}
		battleRelationNode?.Init(key, commonArgs);
		return battleRelationNode;
	}
}
