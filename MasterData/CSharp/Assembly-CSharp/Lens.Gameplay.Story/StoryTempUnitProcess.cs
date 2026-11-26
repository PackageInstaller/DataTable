using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Story;

public class StoryTempUnitProcess : StoryProcess
{
	private List<WorldUnit> m_TempUnits;

	protected override void OnStart(VarList args = null)
	{
		base.OnStart(args);
		LoadTempUnits();
	}

	private void LoadTempUnits()
	{
		List<int> allInActiveObj = AzurWorld.service.map.GetAllInActiveObj();
		if (allInActiveObj == null)
		{
			return;
		}
		foreach (int item2 in allInActiveObj)
		{
			if (m_TempUnits == null)
			{
				m_TempUnits = new List<WorldUnit>();
			}
			TDWorldmap data = TDWorldmapTable.GetData(item2, AzurWorld.Instance.CurWorldId);
			StorySection section = AzurWorld.StoryMgr.Section;
			if (!(section != null) || !section.IsInHideArea(data.Position))
			{
				WorldUnitCreateData worldUnitCreateData = WorldUnitCreateData.Get();
				worldUnitCreateData.worldmapId = 0;
				worldUnitCreateData.spawnerId = data.spawnerId;
				worldUnitCreateData.pos = data.Position;
				worldUnitCreateData.rot = data.Rotation;
				if (!WorldHelper.SingleEquals(data.scale, 0f))
				{
					worldUnitCreateData.scale = data.Scale;
				}
				worldUnitCreateData.aiId = data.aiTree;
				worldUnitCreateData.fsmId = data.fsm;
				worldUnitCreateData.blueprintId = data.blueprint;
				worldUnitCreateData.alwaysShow = true;
				WorldUnit item = AzurWorld.worldUnitMgr.CreateWorldUnit(worldUnitCreateData);
				m_TempUnits.Add(item);
			}
		}
	}

	public void DestroyTempUnits()
	{
		if (m_TempUnits == null)
		{
			return;
		}
		foreach (WorldUnit tempUnit in m_TempUnits)
		{
			AzurWorld.worldUnitMgr.DestroyWorldUnit(tempUnit);
		}
		m_TempUnits.Clear();
	}
}
