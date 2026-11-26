using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class WildBuffBuildStore : BaseStore
{
	private Dictionary<int, WildBuffBuildData> m_Builds = new Dictionary<int, WildBuffBuildData>();

	public WildBuffBuildData this[int buildGuid]
	{
		get
		{
			if (m_Builds.TryGetValue(buildGuid, out var value))
			{
				return value;
			}
			return null;
		}
	}

	public void SyncData(SCHomeSync homeData)
	{
		if (homeData.buffBuilds == null)
		{
			return;
		}
		foreach (WorldBuffBuild buffBuild in homeData.buffBuilds)
		{
			int guid = (int)buffBuild.guid;
			m_Builds.set_Item(guid, new WildBuffBuildData());
			m_Builds.get_Item(guid).Populate(buffBuild);
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnWildBuffBuildSync, VarList.Get() < guid);
		}
	}

	public override void Initialize()
	{
	}

	public override void Clear()
	{
		m_Builds.Clear();
	}

	public WildBuffBuildData GetBuildDataByGuid(int guid)
	{
		if (m_Builds != null && m_Builds.TryGetValue(guid, out var value))
		{
			return value;
		}
		return null;
	}

	public bool OnIsHadBuildByWorldMapId(int worldMapId)
	{
		TDWorldmap data = TDWorldmapTable.GetData(worldMapId, AzurWorld.Instance.CurWorldId);
		if (data == null)
		{
			return false;
		}
		int expandId = data.expandId;
		return OnIsHadBuildByCollectId(expandId);
	}

	public bool OnIsHadBuildByCollectId(int collectId)
	{
		return m_Builds.ContainsKey(collectId);
	}

	public int OnGetInitBuffBuildIdByCollectId(int collectId)
	{
		return TDHomeBuildingBuffWorldTable.GetDataBuildIdByCollectId(collectId);
	}

	public int OnGetBuffBuildIdByCollectId(int collectId)
	{
		int result = 0;
		if (m_Builds.TryGetValue(collectId, out var value))
		{
			result = value.BuildId;
		}
		return result;
	}

	public int OnGetBuffBuildIdByWorldMapId(int worldMapId)
	{
		TDWorldmap data = TDWorldmapTable.GetData(worldMapId, AzurWorld.Instance.CurWorldId);
		if (data == null)
		{
			return 0;
		}
		int result = 0;
		if (m_Builds.TryGetValue(data.expandId, out var value))
		{
			result = value.BuildId;
		}
		return result;
	}

	public List<int> OnGetHadBuildBuffBuildIdList()
	{
		List<int> list = new List<int>(m_Builds.Count);
		foreach (KeyValuePair<int, WildBuffBuildData> build in m_Builds)
		{
			list.Add(build.Value.BuildId);
		}
		return list;
	}
}
