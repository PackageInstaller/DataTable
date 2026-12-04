using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

[DontSerialize]
public class SubordinationComponent : BaseComponent
{
	public Entity SurbordinationEntity;

	public Dictionary<GameTagEnumExtend, List<Entity>> ManagedEntityDic = new Dictionary<GameTagEnumExtend, List<Entity>>();

	public Dictionary<GameTagEnumExtend, Dictionary<int, List<Entity>>> ManagedListDicByInstanceId = new Dictionary<GameTagEnumExtend, Dictionary<int, List<Entity>>>();

	public Dictionary<GameTagEnumExtend, Dictionary<int, List<Entity>>> ManagedListDicByGroupType = new Dictionary<GameTagEnumExtend, Dictionary<int, List<Entity>>>();

	public override void OnReset()
	{
		SurbordinationEntity = null;
		ManagedEntityDic.Clear();
		ManagedListDicByInstanceId.Clear();
		ManagedListDicByGroupType.Clear();
	}
}
