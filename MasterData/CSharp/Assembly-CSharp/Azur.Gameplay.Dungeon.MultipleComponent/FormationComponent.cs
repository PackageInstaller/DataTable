using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Dungeon.MultipleComponent;

public class FormationComponent : IDungeonComponent, IClass
{
	private int m_TeamId;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public EDungeonComponentType GetComponentType()
	{
		return EDungeonComponentType.DungeonFormation;
	}

	public void Init(IDungeonComponentData data)
	{
	}

	public void Execute(IDungeonComponentData data)
	{
		if (data is FormationExecuteData formationExecuteData)
		{
			SetTempTeam(formationExecuteData.dungeonSceneId);
		}
	}

	private bool SetTempTeam(int dungeonSceneId)
	{
		if (dungeonSceneId == 0)
		{
			return false;
		}
		TDDungeonScene data = TDBaseTable<TDDungeonSceneTable, TDDungeonScene, int>.GetData(dungeonSceneId);
		if (data == null)
		{
			return false;
		}
		if (data.trialsId == 0)
		{
			return false;
		}
		TemporaryFormation temporaryFormation = TemporaryFormation.Get();
		temporaryFormation.trialsId = data.trialsId;
		m_TeamId = AzurWorld.formationMgr.InsertTemporaryFormation(temporaryFormation);
		return true;
	}

	public void Refresh(IDungeonComponentData data)
	{
	}

	public void Update(float deltaTime)
	{
	}

	public void Stop()
	{
		if (m_TeamId != 0)
		{
			AzurWorld.formationMgr.RemoveTemporaryFormation(m_TeamId);
			m_TeamId = 0;
		}
	}

	public void OnReset()
	{
		Stop();
	}
}
