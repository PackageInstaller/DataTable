using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

[Singleton]
[DontSerialize]
public class EntityInstanceComponent : BaseComponent
{
	public Dictionary<uint, Entity> AllEntityDic = new Dictionary<uint, Entity>();

	public Dictionary<int, List<Entity>> TypeEntityDic = new Dictionary<int, List<Entity>>();

	public Dictionary<ETeam, List<Entity>> TeamEntityDic = new Dictionary<ETeam, List<Entity>>();

	public HashSet<uint> FrameDeadEntitySet = new HashSet<uint>();

	public override void OnReset()
	{
		AllEntityDic.Clear();
		TypeEntityDic.Clear();
		TeamEntityDic.Clear();
		FrameDeadEntitySet.Clear();
	}
}
