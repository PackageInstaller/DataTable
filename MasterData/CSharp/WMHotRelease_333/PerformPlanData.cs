using System.Collections.Generic;

public class PerformPlanData : IBattleDataClear
{
	public BattlePerform PerformName;

	public BaseUnitCtrl Attacker;

	public MapGridItemCtrl PerformGrid;

	public string ModelName;

	public string TimelineName;

	public List<GridVector> BombOnGrids = new List<GridVector>();

	public List<string> PhaseList = new List<string>();

	public List<BattlePerformData> PerformList = new List<BattlePerformData>();

	public Dictionary<int, ImgTipType> TipTypes = new Dictionary<int, ImgTipType>();

	public virtual void Clear()
	{
		PerformName = BattlePerform.None;
		Attacker = null;
		TimelineName = string.Empty;
		PhaseList.Clear();
		for (int i = 0; i < PerformList.Count; i++)
		{
			BattleDataPool.Inst.ClearBattleData(PerformList.get_Item(i));
		}
		PerformList.Clear();
		BombOnGrids.Clear();
		TipTypes.Clear();
	}

	public void Cancel()
	{
		for (int num = PerformList.Count - 1; num >= 0; num--)
		{
			PerformList.get_Item(num).Undo();
		}
	}
}
