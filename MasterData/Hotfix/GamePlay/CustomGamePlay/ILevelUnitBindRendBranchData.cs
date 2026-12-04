using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

public interface ILevelUnitBindRendBranchData
{
	void OnInit(World _world, int _instanceId, int _groupId);

	int GetInstanceId();

	int GetGroupId();

	bool Insert(World _world, int _index, uint _entityId);

	List<LevelUnitBranchNodeData> GetNodeList();

	void OnSplit(List<LevelUnitBranchNodeData> _sourceList, int _pos, int _index, uint _entityId);
}
