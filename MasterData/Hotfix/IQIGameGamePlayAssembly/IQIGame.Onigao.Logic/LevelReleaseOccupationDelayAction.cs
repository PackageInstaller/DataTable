using System.Collections.Generic;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class LevelReleaseOccupationDelayAction : LgLevelDelayActionBase
{
	private EntityOccupationStatus _occupationStatus;

	public override uint MaxStore => 50u;

	public void Initialize(LevelPlayer player, List<LevelEntity> entities, int delayFrame, EntityOccupationStatus occupationStatus)
	{
		Init(player, entities, delayFrame);
		_occupationStatus = occupationStatus;
	}

	public override void OnExecute()
	{
		_player?.entity.EndOccupationAction(_player, _occupationStatus);
		foreach (LevelEntity entity in _entities)
		{
			entity.EndOccupationAction(_player, _occupationStatus);
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		_occupationStatus = EntityOccupationStatus.None;
	}
}
