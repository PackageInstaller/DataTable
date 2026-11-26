using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Framework.Core;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Lens.Gameplay.Modules.BigWorld;

public class WorldBuffManager : Singleton<WorldBuffManager>
{
	public class WorldBuff : IClass
	{
		public uint guid;

		public int elementConfigID;

		public uint objIndex { get; set; }

		public int version { get; set; }

		public void OnReset()
		{
			guid = 0u;
			elementConfigID = 0;
		}

		public static WorldBuff Get(uint guid, int elementConfigID)
		{
			WorldBuff worldBuff = ClassManager.Get<WorldBuff>();
			worldBuff.guid = guid;
			worldBuff.elementConfigID = elementConfigID;
			return worldBuff;
		}
	}

	public class PersonalBuff : IClass
	{
		public uint guid;

		public ulong targetId;

		public int elementConfigID;

		public uint objIndex { get; set; }

		public int version { get; set; }

		public void OnReset()
		{
			guid = 0u;
			targetId = 0uL;
			elementConfigID = 0;
		}

		public static PersonalBuff Get(uint guid, ulong targetId, int elementConfigID)
		{
			PersonalBuff personalBuff = ClassManager.Get<PersonalBuff>();
			personalBuff.guid = guid;
			personalBuff.targetId = targetId;
			personalBuff.elementConfigID = elementConfigID;
			return personalBuff;
		}
	}

	public struct PlayerElementData
	{
		public int elementID;

		public int layer;
	}

	public static readonly List<WorldBuff> WorldBuffs = new List<WorldBuff>();

	public static readonly List<PersonalBuff> PersonalBuffs = new List<PersonalBuff>();

	private static readonly Dictionary<int, PlayerElementData> m_PlayerElementDataDic = new Dictionary<int, PlayerElementData>();

	private static readonly List<int> m_MapMonsterElements = new List<int>();

	private static readonly List<int> m_MapHeroElements = new List<int>();

	private static readonly List<int> m_MapPetElements = new List<int>();

	public static IReadOnlyList<int> MapMonsterElements => m_MapMonsterElements;

	public static IReadOnlyList<int> MapHeroElements => m_MapHeroElements;

	public static IReadOnlyList<int> MapPetElements => m_MapPetElements;

	public override void EnterGame()
	{
		base.EnterGame();
		NetManager.AddListener(CSProtoIDType.CSProtoWorldBuffSync, OnWorldBuffSync);
	}

	public override void ExitGame()
	{
		base.ExitGame();
		ClearWorldBuff();
		NetManager.RemoveListener(CSProtoIDType.CSProtoWorldBuffSync, OnWorldBuffSync);
	}

	public override void Reset()
	{
		base.Reset();
		ClearWorldBuff();
		NetManager.RemoveListener(CSProtoIDType.CSProtoWorldBuffSync, OnWorldBuffSync);
	}

	private void OnWorldBuffSync(int arg1, object arg2)
	{
		if (!(arg2 is CSWordBuffSync cSWordBuffSync))
		{
			return;
		}
		if (cSWordBuffSync.foreceRefresh)
		{
			for (int num = WorldBuffs.Count - 1; num >= 0; num--)
			{
				WorldBuff worldBuff = WorldBuffs.get_Item(num);
				List<EntityHandle> allLocalHeroesPooled = EntityManager.GetAllLocalHeroesPooled();
				foreach (EntityHandle item3 in allLocalHeroesPooled)
				{
					RemoveElement(worldBuff.elementConfigID, item3);
				}
				AzurCollectionPool<List<EntityHandle>, EntityHandle>.Release(allLocalHeroesPooled);
				List<EntityHandle> allLocalPetsPooled = EntityManager.GetAllLocalPetsPooled();
				foreach (EntityHandle item4 in allLocalPetsPooled)
				{
					RemoveElement(worldBuff.elementConfigID, item4);
				}
				AzurCollectionPool<List<EntityHandle>, EntityHandle>.Release(allLocalPetsPooled);
				if (EntityManager.MainPlayer != null && EntityManager.MainPlayer.IsValid())
				{
					RemoveElement(worldBuff.elementConfigID, EntityManager.MainPlayer);
				}
				WorldBuffs.Remove(worldBuff);
				ClassManager.Free(worldBuff);
			}
			for (int num2 = PersonalBuffs.Count - 1; num2 >= 0; num2--)
			{
				PersonalBuff personalBuff = PersonalBuffs.get_Item(num2);
				EntityHandle aliveEntityByUUID = EntityManager.GetAliveEntityByUUID(personalBuff.targetId);
				if (aliveEntityByUUID != null)
				{
					RemoveElement(personalBuff.elementConfigID, aliveEntityByUUID);
				}
				PersonalBuffs.Remove(personalBuff);
				ClassManager.Free(personalBuff);
			}
		}
		if (cSWordBuffSync.delBuffs != null)
		{
			uint[] delBuffs = cSWordBuffSync.delBuffs;
			foreach (uint guid in delBuffs)
			{
				WorldBuff worldBuff2 = WorldBuffs.Find((WorldBuff worldBuff3) => worldBuff3.guid == guid);
				if (worldBuff2 != null)
				{
					List<EntityHandle> allLocalHeroesPooled2 = EntityManager.GetAllLocalHeroesPooled();
					foreach (EntityHandle item5 in allLocalHeroesPooled2)
					{
						RemoveElement(worldBuff2.elementConfigID, item5);
					}
					AzurCollectionPool<List<EntityHandle>, EntityHandle>.Release(allLocalHeroesPooled2);
					List<EntityHandle> allLocalPetsPooled2 = EntityManager.GetAllLocalPetsPooled();
					foreach (EntityHandle item6 in allLocalPetsPooled2)
					{
						RemoveElement(worldBuff2.elementConfigID, item6);
					}
					AzurCollectionPool<List<EntityHandle>, EntityHandle>.Release(allLocalPetsPooled2);
					if (EntityManager.MainPlayer != null && EntityManager.MainPlayer.IsValid())
					{
						RemoveElement(worldBuff2.elementConfigID, EntityManager.MainPlayer);
					}
					WorldBuffs.Remove(worldBuff2);
					ClassManager.Free(worldBuff2);
				}
				PersonalBuff personalBuff2 = PersonalBuffs.Find((PersonalBuff personalBuff3) => personalBuff3.guid == guid);
				if (personalBuff2 != null)
				{
					EntityHandle aliveEntityByUUID2 = EntityManager.GetAliveEntityByUUID(personalBuff2.targetId);
					if (aliveEntityByUUID2 != null)
					{
						RemoveElement(personalBuff2.elementConfigID, aliveEntityByUUID2);
					}
					PersonalBuffs.Remove(personalBuff2);
					ClassManager.Free(personalBuff2);
				}
			}
		}
		foreach (WordBuffInfo updateBuff in cSWordBuffSync.updateBuffs)
		{
			if (updateBuff.targetId == 0L)
			{
				if (WorldBuffs.Find((WorldBuff worldBuff3) => worldBuff3.guid == updateBuff.guid) == null)
				{
					TDWorldBuff data = TDBaseTable<TDWorldBuffTable, TDWorldBuff, int>.GetData((int)updateBuff.buffId);
					if (!(null == data))
					{
						int buffElementId = data.buffElementId;
						WorldBuff item = WorldBuff.Get(updateBuff.guid, buffElementId);
						WorldBuffs.Add(item);
					}
				}
			}
			else
			{
				if (PersonalBuffs.Find((PersonalBuff personalBuff3) => personalBuff3.guid == updateBuff.guid) != null)
				{
					continue;
				}
				TDWorldBuff data2 = TDBaseTable<TDWorldBuffTable, TDWorldBuff, int>.GetData((int)updateBuff.buffId);
				if (!(null == data2))
				{
					int buffElementId2 = data2.buffElementId;
					EntityHandle aliveEntityByUUID3 = EntityManager.GetAliveEntityByUUID(updateBuff.targetId);
					if (aliveEntityByUUID3 != null)
					{
						AliveElementSystem.InjectElement(buffElementId2, 0, aliveEntityByUUID3.entity.data.entityId, aliveEntityByUUID3.entity.data.entityId, AddElementStruct.DEFAULT, new CustomBattleVerifyInfo
						{
							skillVerifyType = SkillVerifyType.SkillVerifyTypeSystem,
							source_id = 6L,
							opTime = (ulong)TimeUtility.NowMillisecond
						}, null, 0, null, 0, 0uL);
					}
					PersonalBuff item2 = PersonalBuff.Get(updateBuff.guid, updateBuff.targetId, buffElementId2);
					PersonalBuffs.Add(item2);
				}
			}
		}
		EntityManager.MainPlayer?.entity?.Transmit(ETransmitType.SyncWorldBuffElement, null);
	}

	private static void RemoveElement(int elementConfigID, EntityHandle handle)
	{
		using FilterElementTransmitArgs filterElementTransmitArgs = ClassManager.Get<FilterElementTransmitArgs>();
		filterElementTransmitArgs.configId = elementConfigID;
		handle.entity.Transmit(ETransmitType.FreeElementByConfigId, filterElementTransmitArgs);
	}

	public static void ClearWorldBuff()
	{
		foreach (WorldBuff worldBuff in WorldBuffs)
		{
			ClassManager.Free(worldBuff);
		}
		WorldBuffs.Clear();
		ClearMapElements();
	}

	public static void AddPlayerElementData(int elementID, int layer)
	{
		m_PlayerElementDataDic.set_Item(elementID, new PlayerElementData
		{
			elementID = elementID,
			layer = layer
		});
	}

	public static void RemovePlayerElementData(int elementID)
	{
		m_PlayerElementDataDic.Remove(elementID);
	}

	public static Dictionary<int, PlayerElementData> GetPlayerElementDataDic()
	{
		return m_PlayerElementDataDic;
	}

	public static void ClearPlayerElementData()
	{
		m_PlayerElementDataDic.Clear();
	}

	public static void UpdateMapElements(WolrdMapElement.ElementInfo monsterEle, WolrdMapElement.ElementInfo heroEle, WolrdMapElement.ElementInfo petEle)
	{
		UpdateElementList(m_MapMonsterElements, monsterEle);
		UpdateElementList(m_MapHeroElements, heroEle);
		UpdateElementList(m_MapPetElements, petEle);
	}

	public static void ClearMapElements()
	{
		m_MapMonsterElements.Clear();
		m_MapHeroElements.Clear();
		m_MapPetElements.Clear();
	}

	private static void UpdateElementList(List<int> list, WolrdMapElement.ElementInfo elementInfo)
	{
		if (elementInfo == null)
		{
			return;
		}
		uint[] alls;
		if (elementInfo.alls != null)
		{
			list.Clear();
			alls = elementInfo.alls;
			foreach (uint item in alls)
			{
				list.Add((int)item);
			}
			return;
		}
		if (elementInfo.dels != null)
		{
			alls = elementInfo.dels;
			foreach (uint item2 in alls)
			{
				list.Remove((int)item2);
			}
		}
		if (elementInfo.adds == null)
		{
			return;
		}
		alls = elementInfo.adds;
		foreach (uint item3 in alls)
		{
			if (!list.Contains((int)item3))
			{
				list.Add((int)item3);
			}
		}
	}
}
