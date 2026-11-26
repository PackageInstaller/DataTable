using UnityEngine;

namespace Lens.Framework.Utility;

public readonly struct MonoBehaviourLifecycleEventArgs(MonoBehaviourLifecycleWatcher watcher, MonoBehaviour targetBehaviour, EMonoBehaviourLifecycleEvent eventType, bool hasStarted, string hierarchyPath, string extraInfo)
{
	public readonly MonoBehaviourLifecycleWatcher watcher = watcher;

	public readonly MonoBehaviour targetBehaviour = targetBehaviour;

	public readonly GameObject gameObject = watcher.gameObject;

	public readonly Transform transform = watcher.transform;

	public readonly EMonoBehaviourLifecycleEvent eventType = eventType;

	public readonly int frameCount = Time.frameCount;

	public readonly float realtimeSinceStartup = Time.realtimeSinceStartup;

	public readonly bool behaviourEnabled = watcher.enabled;

	public readonly bool activeSelf = watcher.gameObject.activeSelf;

	public readonly bool activeInHierarchy = watcher.gameObject.activeInHierarchy;

	public readonly bool hasStarted = hasStarted;

	public readonly string hierarchyPath = hierarchyPath;

	public readonly string extraInfo = extraInfo;

	public override string ToString()
	{
		string text = ((targetBehaviour == null) ? "null" : targetBehaviour.GetType().Name);
		if (string.IsNullOrEmpty(extraInfo))
		{
			return $"{eventType} | target={text} | path={hierarchyPath} | frame={frameCount} | time={realtimeSinceStartup:F3} | enabled={behaviourEnabled} | activeSelf={activeSelf} | activeInHierarchy={activeInHierarchy} | started={hasStarted}";
		}
		return $"{eventType} | {extraInfo} | target={text} | path={hierarchyPath} | frame={frameCount} | time={realtimeSinceStartup:F3} | enabled={behaviourEnabled} | activeSelf={activeSelf} | activeInHierarchy={activeInHierarchy} | started={hasStarted}";
	}
}
