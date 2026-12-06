using UnityEngine;

public class StageSwichConditionData
{
	public StageSwitchConditionType condition;

	public string param;

	public bool isOK;

	public int reachRound;

	public int unitId;

	public GridVector reachGrid;

	public int selfSurvivalCount;

	public int enemySurvivalCount;

	public StageSwichConditionData(StageSwitchConditionType type, string param)
	{
		condition = type;
		this.param = param;
		isOK = false;
		switch (type)
		{
		case StageSwitchConditionType.ReachCertainRound:
			reachRound = int.Parse(param);
			break;
		case StageSwitchConditionType.ReachCertainGrid:
		{
			string[] array = param.Split(',');
			reachGrid = new GridVector(int.Parse(array[0]), int.Parse(array[1]));
			unitId = int.Parse(array[3]);
			break;
		}
		case StageSwitchConditionType.SelfSurvivalCount:
			selfSurvivalCount = int.Parse(param);
			break;
		case StageSwitchConditionType.EnemySurvivalCount:
			enemySurvivalCount = int.Parse(param);
			break;
		case StageSwitchConditionType.CertainUnitEntry:
			unitId = int.Parse(param);
			break;
		case StageSwitchConditionType.CertainUnitDie:
			unitId = int.Parse(param);
			break;
		default:
			Debug.LogError("Unknown type:" + type);
			break;
		}
	}
}
