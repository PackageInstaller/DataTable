using Azur.Gameplay.ErrorCode;
using Azur.Gameplay.Table;

namespace Azur.Gameplay.Flows;

public class UnloadPreviousWorldMapTableTask : FlowTask
{
	private float m_Progress;

	protected override void OnStart()
	{
		if (!TDWorldmapTable.hasAdditionalWorldMap)
		{
			m_Progress = 1f;
			return;
		}
		m_Progress = 0f;
		TDWorldmapTable.ClearSubTablesExceptLoadedCity();
	}

	protected override void OnUpdate()
	{
		if (m_Progress >= 1f)
		{
			return;
		}
		if (!TDWorldmapTable.hasAdditionalWorldMap)
		{
			m_Progress = 1f;
			return;
		}
		TDWorldmapTable.ClearSubTablesExceptLoadedCity();
		if (TDWorldmapTable.hasAdditionalWorldMap)
		{
			ErrorCode(EClientErrorCode.ClearSubTablesExceptLoadedCityFailed, TDWordsTable.Get("tasks_unload_world_map_error"));
		}
		m_Progress = 1f;
	}

	protected override void OnEnd()
	{
	}

	public override float GetTaskProgress()
	{
		return m_Progress;
	}

	public override bool IsTaskComplete()
	{
		return m_Progress >= 1f;
	}

	protected override void ResetTask()
	{
		m_Progress = 0f;
	}
}
