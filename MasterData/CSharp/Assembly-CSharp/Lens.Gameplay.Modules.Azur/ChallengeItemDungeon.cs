using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.ScreenGuide;

namespace Lens.Gameplay.Modules.Azur;

public class ChallengeItemDungeon : ChallengeItem<ChallengeItemDungeonInitData, ChallengeItemDungeonUpdateData>
{
	public int index;

	public List<int> worldMapIdList = new List<int>();

	public int spawnerId;

	private List<int> m_guideIDs = new List<int>();

	public EGuideIconType guideIconType { get; private set; }

	public override bool IsComplete()
	{
		return m_Status == EChallengeStatus.Success;
	}

	public bool IsRunning()
	{
		return m_Status == EChallengeStatus.Running;
	}

	public override bool IsFail()
	{
		return m_Status == EChallengeStatus.Fail;
	}

	protected override void OnInit(ChallengeItemDungeonInitData initData)
	{
		index = initData.index;
		worldMapIdList.Clear();
		if (initData.worldMapIdList != null && initData.worldMapIdList.Count > 0)
		{
			worldMapIdList.AddRange(initData.worldMapIdList);
		}
		spawnerId = initData.spawnerId;
		singleTextContent = initData.Content;
		itemGroup = initData.itemGroup;
		guideIconType = initData.guideIconType;
		m_Status = EChallengeStatus.Running;
		UpdateScreenGuides();
	}

	protected override void OnRefreshData(ChallengeItemDungeonUpdateData updateData)
	{
		if (updateData.worldMapIdList != null && updateData.worldMapIdList.Count > 0)
		{
			worldMapIdList.Clear();
			foreach (int worldMapId in updateData.worldMapIdList)
			{
				if (worldMapId != 0 && !worldMapIdList.Contains(worldMapId))
				{
					worldMapIdList.Add(worldMapId);
				}
			}
		}
		if (updateData.spawnerId != 0)
		{
			spawnerId = updateData.spawnerId;
		}
		if (!string.IsNullOrEmpty(updateData.Content))
		{
			singleTextContent = updateData.Content;
		}
		_ = m_Status;
		m_Status = updateData.challengeState;
		_ = m_Status;
		UpdateScreenGuides();
	}

	private void UpdateScreenGuides(bool dispose = false)
	{
		for (int i = 0; i < m_guideIDs.Count; i++)
		{
			AzurWorld.ScreenGuideMgr.RemoveItem(m_guideIDs.get_Item(i));
		}
		m_guideIDs.Clear();
		if (!IsRunning() | dispose)
		{
			return;
		}
		if (worldMapIdList != null && worldMapIdList.Count > 0)
		{
			for (int j = 0; j < worldMapIdList.Count; j++)
			{
				ScreenGuideBaseItem screenGuideBaseItem = AzurWorld.ScreenGuideMgr.AddGuideItem(EScreenGuideLogicType.WorldIDTarget, VarList.Get() < worldMapIdList.get_Item(j), EScreenGuideShowFlag.All, guideIconType);
				if (screenGuideBaseItem != null)
				{
					m_guideIDs.Add(screenGuideBaseItem.ID);
				}
			}
		}
		else
		{
			if (spawnerId == 0)
			{
				return;
			}
			foreach (TDWorldmap item in TDWorldmapTable.GetAllDataBySpawnerId(AzurWorld.Instance.CurWorldId, spawnerId))
			{
				ScreenGuideBaseItem screenGuideBaseItem2 = AzurWorld.ScreenGuideMgr.AddGuideItem(EScreenGuideLogicType.WorldIDTarget, VarList.Get() < item.id);
				if (screenGuideBaseItem2 != null)
				{
					m_guideIDs.Add(screenGuideBaseItem2.ID);
				}
			}
		}
	}

	protected override void OnDispose()
	{
		worldMapIdList?.Clear();
		UpdateScreenGuides(dispose: true);
	}
}
