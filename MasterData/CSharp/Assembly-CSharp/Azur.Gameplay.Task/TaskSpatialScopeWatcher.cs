using Azur.Gameplay.Flows;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Task;

internal sealed class TaskSpatialScopeWatcher
{
	private readonly TaskSpatialScopeData m_Data;

	private uint m_AreaUid;

	public bool IsInside { get; private set; }

	public TaskSpatialScopeWatcher(TaskSpatialScopeData data)
	{
		m_Data = data;
	}

	public void Update()
	{
		if (m_Data == null || !m_Data.enabled)
		{
			IsInside = true;
		}
		else if (m_Data.sceneId <= 0 || AzurWorld.Instance.CurWorldId != m_Data.sceneId || GameFlow.inLoading || !WorldSceneManager.IsLoadingComplete(null))
		{
			RemoveAreaCheck();
		}
		else if (m_AreaUid == 0)
		{
			TaskRangeAreaUtility.TryAddAreaCheck(m_Data.shapeType, m_Data.areaId, m_Data.position, m_Data.scale, out m_AreaUid, OnAreaIn, OnAreaOut);
		}
	}

	public void Dispose()
	{
		RemoveAreaCheck();
	}

	private void RemoveAreaCheck()
	{
		IsInside = false;
		if (m_AreaUid != 0)
		{
			AzurWorld.areaManager.RemoveAreaCheck(m_AreaUid);
			m_AreaUid = 0u;
		}
	}

	private void OnAreaIn(IAreaUint unit, bool isPlayerChange)
	{
		if (TaskRangeAreaUtility.IsControllingHeroUnit(unit))
		{
			IsInside = true;
		}
	}

	private void OnAreaOut(IAreaUint unit, bool isPlayerChange)
	{
		if (isPlayerChange || TaskRangeAreaUtility.IsControllingHeroUnit(unit))
		{
			IsInside = false;
		}
	}
}
