using System;
using System.Collections.Generic;
using Framework.Action;

namespace GameLogic.GameModules.CombatModule;

public class DCombatActionManager : ActionManager, IDisposable, DCombatDefine.IFrameUpdator
{
	private Dictionary<string, List<ActionData>> _cache = new Dictionary<string, List<ActionData>>();

	public void Dispose()
	{
		Term();
		foreach (KeyValuePair<string, List<ActionData>> item in _cache)
		{
			foreach (ActionData item2 in item.Value)
			{
				DestroyActionData(item2);
			}
		}
	}

	public ActionData GetActionData(uint rs, string actionData, int actionId)
	{
		ActionData actionData2 = null;
		if (_cache.TryGetValue(actionData, out var value) && value != null && value.Count != 0)
		{
			actionData2 = value.get_Item(value.Count - 1);
			value.RemoveAt(value.Count - 1);
			actionData2.Reset();
			AttachActionData(actionData2, rs);
		}
		if (actionData2 == null)
		{
			actionData2 = CreateActionData(actionData);
			if (actionData2 != null)
			{
				actionData2.ActionId = actionId;
				AttachActionData(actionData2, rs);
			}
		}
		return actionData2;
	}

	public void RecycleActionData(ActionData ad)
	{
		if (ad != null)
		{
			DetachActionData(ad);
			if (!_cache.TryGetValue(ad.name, out var value))
			{
				value = new List<ActionData>();
				_cache.set_Item(ad.name, value);
			}
			value.Add(ad);
		}
	}

	public int GetTimeScale()
	{
		return 0;
	}

	public void Update(DCombatDefine.FrameWatch time)
	{
	}

	public void Play()
	{
	}

	public void Stop()
	{
	}

	protected DCombatActionManager()
	{
		Init();
	}
}
