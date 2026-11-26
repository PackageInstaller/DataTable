using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[DoNotList]
public abstract class OneTriggerConditionTask : ConditionTask
{
	private bool _hasBeenTriggered;

	[Name("启用一次性模式", 0)]
	public BBParameter<bool> enableOneTimeMode = true;

	protected int _triggerCount;

	protected override string info => GetBaseInfo();

	public bool HasBeenTriggered => _hasBeenTriggered;

	public int TriggerCount => _triggerCount;

	protected virtual string GetBaseInfo()
	{
		if (!enableOneTimeMode.value)
		{
			return "普通条件";
		}
		return "一次性条件";
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		_hasBeenTriggered = false;
		_triggerCount = 0;
	}

	protected override void OnDisable()
	{
		base.OnDisable();
	}

	protected override bool OnCheck()
	{
		if (_hasBeenTriggered && enableOneTimeMode.value)
		{
			return false;
		}
		bool flag = CheckCondition();
		if (flag && enableOneTimeMode.value)
		{
			_hasBeenTriggered = true;
		}
		return flag;
	}

	protected abstract bool CheckCondition();

	public void ResetTrigger()
	{
		_hasBeenTriggered = false;
		_triggerCount = 0;
	}

	public void SetTriggered(bool triggered)
	{
		_hasBeenTriggered = triggered;
		_triggerCount = (triggered ? 1 : 0);
	}

	public void SetTriggerCount(int count)
	{
		_triggerCount = count;
		_hasBeenTriggered = count > 0;
	}
}
