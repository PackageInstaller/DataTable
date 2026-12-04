using System.Collections.Generic;

namespace IQIGame.Onigao.GamePlay;

public class LevelEntityPresetConfig
{
	public int id;

	public int entityCid;

	public ObstacleInfo obstacle;

	public IReadOnlyList<int> services;

	public IReadOnlyList<int> executionCounts;

	public string behaviourName;

	public string stateMachineName;

	public int viewRange;

	public int viewAngle;
}
