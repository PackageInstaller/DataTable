using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;

namespace Lens.Gameplay.Modules.Azur;

public class GroupPerformBase
{
	protected Dictionary<int, WorldNpc> m_Npcs = new Dictionary<int, WorldNpc>();

	public TDNpcGroupAciton config { get; private set; }

	public bool IsStopped { get; protected set; }

	public bool Init(int configId)
	{
		config = TDBaseTable<TDNpcGroupAcitonTable, TDNpcGroupAciton, int>.GetData(configId);
		if (config == null)
		{
			return false;
		}
		foreach (float npc in config.npcList)
		{
			int num = (int)npc;
			WorldNpc worldMapUnit = AzurWorld.WorldMapMgr.GetWorldMapUnit<WorldNpc>(num);
			if (!CheckNpcCanHandle(worldMapUnit))
			{
				return false;
			}
			m_Npcs.set_Item(num, worldMapUnit);
		}
		OnInit();
		return true;
	}

	public void Update(float dtime)
	{
		OnUpdate(dtime);
	}

	public void Stop()
	{
		OnStop();
	}

	protected bool CheckNpcCanHandle(WorldNpc npc)
	{
		if (!OnCheckNpcCanHandle(npc))
		{
			return false;
		}
		return true;
	}

	protected virtual void OnInit()
	{
	}

	protected virtual void OnUpdate(float dtime)
	{
	}

	protected virtual void OnStop()
	{
	}

	protected virtual bool OnCheckNpcCanHandle(WorldNpc npc)
	{
		return true;
	}
}
