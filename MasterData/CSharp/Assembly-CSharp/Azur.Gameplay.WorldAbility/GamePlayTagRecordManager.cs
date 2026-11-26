using System.Collections.Generic;
using System.IO;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.WorldAbility;

public class GamePlayTagRecordManager
{
	public enum EntityMode
	{
		MainPlayer,
		EntityUnitID,
		WorldMapID,
		Name,
		EditorSelect
	}

	public class EntityFindDate
	{
		public EntityMode Mode;

		public string Text = string.Empty;

		public void LoadDate(byte[] bytes)
		{
			MemoryStream memoryStream = new MemoryStream(bytes);
			BinaryReader binaryReader = new BinaryReader(memoryStream);
			Mode = (EntityMode)binaryReader.ReadByte();
			Text = binaryReader.ReadString();
			binaryReader.Close();
			memoryStream.Close();
		}

		public byte[] SaveToDate()
		{
			MemoryStream memoryStream = new MemoryStream();
			BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
			binaryWriter.Write((byte)Mode);
			binaryWriter.Write(Text);
			byte[] result = memoryStream.ToArray();
			binaryWriter.Close();
			memoryStream.Close();
			return result;
		}
	}

	public enum EntityType
	{
		Entity,
		WorldUnit
	}

	public class EntityDate
	{
		public long ID;

		public string Name = string.Empty;

		public EntityType Type;
	}

	public class EntityFindResultDate
	{
		public EntityDate[] Date;

		public void LoadDate(byte[] bytes)
		{
			MemoryStream memoryStream = new MemoryStream(bytes);
			BinaryReader binaryReader = new BinaryReader(memoryStream);
			int num = binaryReader.ReadInt32();
			if (num > 0)
			{
				Date = new EntityDate[num];
				for (int i = 0; i < num; i++)
				{
					EntityDate entityDate = new EntityDate();
					entityDate.ID = binaryReader.ReadInt64();
					entityDate.Name = binaryReader.ReadString();
					entityDate.Type = (EntityType)binaryReader.ReadByte();
					Date[i] = entityDate;
				}
			}
			binaryReader.Close();
			memoryStream.Close();
		}

		public byte[] SaveToDate()
		{
			MemoryStream memoryStream = new MemoryStream();
			BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
			if (Date != null)
			{
				binaryWriter.Write(Date.Length);
				for (int i = 0; i < Date.Length; i++)
				{
					binaryWriter.Write(Date[i].ID);
					binaryWriter.Write((!string.IsNullOrEmpty(Date[i].Name)) ? Date[i].Name : string.Empty);
					binaryWriter.Write((byte)Date[i].Type);
				}
			}
			else
			{
				binaryWriter.Write(0);
			}
			byte[] result = memoryStream.ToArray();
			binaryWriter.Close();
			memoryStream.Close();
			return result;
		}
	}

	private static GamePlayTagRecordManager m_instance;

	private bool m_IsRecord;

	private Dictionary<long, GamePlayTagRecordDate> m_GamePlayTagRecordDateDic = new Dictionary<long, GamePlayTagRecordDate>();

	private const string IS_RECORD_KEY = "GamePlayTagRecord";

	public static GamePlayTagRecordManager Instance => m_instance;

	public static GamePlayTagRecordManager CreateInstance()
	{
		m_instance = new GamePlayTagRecordManager();
		return m_instance;
	}

	public void Init()
	{
		m_IsRecord = PlayerPrefs.HasKey("GamePlayTagRecord") && PlayerPrefs.GetInt("GamePlayTagRecord") == 1;
	}

	public bool GetIsRecord()
	{
		return m_IsRecord;
	}

	public void SetIsRecord(bool b)
	{
		m_IsRecord = b;
		PlayerPrefs.SetInt("GamePlayTagRecord", m_IsRecord ? 1 : 0);
	}

	public GamePlayTagRecordDate GetRecordDate(long entity)
	{
		if (m_GamePlayTagRecordDateDic.ContainsKey(entity))
		{
			return m_GamePlayTagRecordDateDic.get_Item(entity);
		}
		return null;
	}

	public void Dispose()
	{
		foreach (KeyValuePair<long, GamePlayTagRecordDate> item in m_GamePlayTagRecordDateDic)
		{
			item.Value.Destroy();
		}
		m_GamePlayTagRecordDateDic.Clear();
	}

	public void SetEntityTag(ulong id, string tag, bool add, bool old)
	{
		SetTag((long)id, tag, add, old);
	}

	public void SetWorldUnitTag(ulong id, string tag, bool add, bool old)
	{
		SetTag((long)(0L - id), tag, add, old);
	}

	private void SetTag(long id, string tag, bool add, bool old)
	{
		GamePlayTagRecordDate gamePlayTagRecordDate = null;
		if (!m_GamePlayTagRecordDateDic.ContainsKey(id))
		{
			gamePlayTagRecordDate = new GamePlayTagRecordDate();
			m_GamePlayTagRecordDateDic.set_Item(id, gamePlayTagRecordDate);
		}
		else
		{
			gamePlayTagRecordDate = m_GamePlayTagRecordDateDic.get_Item(id);
		}
		if (m_IsRecord)
		{
			gamePlayTagRecordDate.AddValueDate(tag, add, old);
		}
		else
		{
			gamePlayTagRecordDate.AddValueDateNoRecord(tag, add);
		}
	}

	public EntityFindResultDate FindEntity(EntityFindDate find_date)
	{
		if (find_date != null)
		{
			List<EntityDate> list = new List<EntityDate>();
			if (find_date.Mode == EntityMode.MainPlayer)
			{
				EntityHandle mainPlayer = EntityManager.MainPlayer;
				if (mainPlayer != null && mainPlayer.entity != null)
				{
					AddEntityFindDate(mainPlayer.entity, ref list);
				}
			}
			else if (find_date.Mode == EntityMode.EntityUnitID)
			{
				ulong num = ulong.Parse(find_date.Text);
				EntityHandle entity = EntityManager.GetEntity((int)num);
				if (entity != null && entity.entity != null)
				{
					AddEntityFindDate(entity.entity, ref list);
				}
				WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(num);
				if (worldUnit != null)
				{
					AddWorldUnitFindDate(worldUnit, ref list);
				}
			}
			else if (find_date.Mode == EntityMode.WorldMapID)
			{
				int num2 = int.Parse(find_date.Text);
				List<EntityHandle> allEntities = EntityManager.GetAllEntities();
				for (int i = 0; i < allEntities.Count; i++)
				{
					if (allEntities.get_Item(i) != null && allEntities.get_Item(i).entity is WorldEntity worldEntity && worldEntity.worldData.worldMapId == num2)
					{
						AddEntityFindDate(allEntities.get_Item(i).entity, ref list);
					}
				}
				List<AzurUnit> allUnits = AzurWorld.worldUnitMgr.GetAllUnits();
				for (int j = 0; j < allUnits.Count; j++)
				{
					if (allUnits.get_Item(j) is WorldUnit worldUnit2 && worldUnit2.WorldMapId == num2)
					{
						AddWorldUnitFindDate(worldUnit2, ref list);
					}
				}
			}
			else if (find_date.Mode == EntityMode.Name)
			{
				List<EntityHandle> allEntities2 = EntityManager.GetAllEntities();
				for (int k = 0; k < allEntities2.Count; k++)
				{
					if (allEntities2.get_Item(k) != null)
					{
						_ = allEntities2.get_Item(k).entity;
						if (allEntities2.get_Item(k).entity != null && allEntities2.get_Item(k).entity.data.configName == find_date.Text)
						{
							AddEntityFindDate(allEntities2.get_Item(k).entity, ref list);
						}
					}
				}
				List<AzurUnit> allUnits2 = AzurWorld.worldUnitMgr.GetAllUnits();
				for (int l = 0; l < allUnits2.Count; l++)
				{
					if (allUnits2.get_Item(l) is WorldUnit worldUnit3)
					{
						TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(worldUnit3.SpawnerId);
						if (((data != null) ? data.name.ToString() : string.Empty) == find_date.Text)
						{
							AddWorldUnitFindDate(worldUnit3, ref list);
						}
					}
				}
			}
			else
			{
				_ = find_date.Mode;
				_ = 4;
			}
			if (list.Count > 0)
			{
				return new EntityFindResultDate
				{
					Date = list.ToArray()
				};
			}
		}
		return null;
	}

	private void AddEntityFindDate(Entity entity, ref List<EntityDate> list)
	{
		EntityDate entityDate = new EntityDate();
		entityDate.ID = entity.data.entityId;
		entityDate.Name = entity.data.configName;
		entityDate.Type = EntityType.Entity;
		list.Add(entityDate);
	}

	private void AddWorldUnitFindDate(WorldUnit unit, ref List<EntityDate> list)
	{
		EntityDate entityDate = new EntityDate();
		entityDate.ID = (long)(0L - unit.id);
		TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(unit.SpawnerId);
		entityDate.Name = ((data != null) ? data.name.ToString() : string.Empty);
		entityDate.Type = EntityType.WorldUnit;
		list.Add(entityDate);
	}
}
