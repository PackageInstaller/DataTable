using Azur.Gameplay;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Scenario;
using UnityEngine;

namespace Lens.Gameplay.UI.Scenario;

[CSPage("pageScenarioTips_Qiandai")]
public class PageScenarioTips_Qiandai : PageScenarioTips
{
	protected const string CELL_TIP_LEVELUP = "cellTipLevelUp";

	protected GameObject goTipLevelUp;

	protected ListComponent<CellTipLevelUp> childrenTipLevelUp;

	protected override bool Enable
	{
		get
		{
			Page topPage = UIManager.GetTopPage(EUIGroup.Stack);
			if (topPage is PageRaisingScenarioMain_Qiandai || topPage is PageScenarioTravel_Qiandai || topPage is PageScenarioShop)
			{
				return true;
			}
			return false;
		}
	}

	public override void Created()
	{
		base.Created();
		RectTransform component = bind.GetComponent<RectTransform>("cellTipLevelUp");
		goTipLevelUp = ((component != null) ? component.gameObject : null);
		if (goTipLevelUp != null)
		{
			InitTemplateCell(goTipLevelUp);
			childrenTipLevelUp = AddComponent<ListComponent<CellTipLevelUp>>();
		}
	}

	protected override bool ShowTrainLvUp(int trainOptionID, int beforeLv = 0)
	{
		if (goTipLevelUp == null || childrenTipLevelUp == null)
		{
			return base.ShowTrainLvUp(trainOptionID, beforeLv);
		}
		RuntimeData runtimeData = AzurWorld.scenarioManager.RuntimeData;
		runtimeData.trainOptionLV.TryGetValue(trainOptionID, out var value);
		TDGameEventsCulTrain value2 = TDBaseTable<TDGameEventsCulTrainTable, TDGameEventsCulTrain, int>.GetInstance().GetConfig(runtimeData.ActivityID, trainOptionID, value);
		if (value2 == null)
		{
			return false;
		}
		if (beforeLv <= 0)
		{
			beforeLv = 1;
		}
		GameObject gameObject = NewChildObject(goTipLevelUp);
		CellTipLevelUp cellTipLevelUp = childrenTipLevelUp.Spawn(gameObject);
		cellTipLevelUp.SetData(value2.name.value, (value2.icon.Length > 3) ? value2.icon[3] : string.Empty, beforeLv, value, trainOptionID);
		cellTipLevelUp.onCloseCallback = RemoveChildTipLevelUp;
		cellTipLevelUp.time = PageScenarioTips.time;
		return OnCellCreated(cellTipLevelUp, gameObject);
	}

	private void RemoveChildTipLevelUp(CellTipLevelUp cell)
	{
		if (childrenTipLevelUp == null)
		{
			return;
		}
		for (int i = 0; i < childrenTipLevelUp.Count; i++)
		{
			if (childrenTipLevelUp.GetCellAt(i) == cell)
			{
				CancelEnteringIfCell(cell);
				KillCellHeightTween(cell);
				childrenTipLevelUp.Despawn(i);
				OnChildRemoved();
				break;
			}
		}
	}

	protected override int GetShownTipCellCount()
	{
		int num = base.GetShownTipCellCount();
		if (childrenTipLevelUp != null)
		{
			num += childrenTipLevelUp.Count;
		}
		return num;
	}

	protected override void ClearShownTips()
	{
		base.ClearShownTips();
		if (childrenTipLevelUp == null)
		{
			return;
		}
		for (int num = childrenTipLevelUp.Count - 1; num >= 0; num--)
		{
			CellTipLevelUp cellAt = childrenTipLevelUp.GetCellAt(num);
			if (cellAt != null)
			{
				cellAt.onCloseCallback = null;
			}
			childrenTipLevelUp.Despawn(num);
		}
	}
}
