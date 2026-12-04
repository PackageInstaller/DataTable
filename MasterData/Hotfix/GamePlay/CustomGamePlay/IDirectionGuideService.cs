using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

public interface IDirectionGuideService : IService
{
	DirectionGuideDataBase AddDirectionGuide(World _world, ref DirectionGuideSpawnData _spawnData);

	void RemoveDirectionGuide(World _world, EDirectionGuideLevelType _levelType, uint _sourceId);

	void RemoveDirectionGuideByIndex(World _world, uint _index);

	DirectionGuideDataBase GetDirectionGuideData(uint _index);

	List<DirectionGuideDataBase> GetLevelTypeGuideDataList(EDirectionGuideLevelType levelLevelType);
}
