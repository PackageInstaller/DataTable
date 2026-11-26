using System;
using System.Collections.Generic;

namespace Lens.Gameplay.BehaviorTree;

[Serializable]
public abstract class BaseTaskData
{
	public int taskType;

	public int id;

	public string className;

	public int[] abortableSiblings;

	public int[] children;

	public int abortType;

	public Dictionary<string, string> treeParamsNames;

	public abstract void Set(string key, object value);

	public abstract string Get(Type type, string key);

	public abstract List<string> GetKeys();
}
