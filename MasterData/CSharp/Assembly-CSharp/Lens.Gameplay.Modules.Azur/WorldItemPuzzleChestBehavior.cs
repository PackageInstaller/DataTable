using System.Collections.Generic;

namespace Lens.Gameplay.Modules.Azur;

public class WorldItemPuzzleChestBehavior : WorldItemBehaviorBase
{
	private string m_CurrentStateName;

	private Dictionary<string, WorldItemPuzzleChestState> m_StateDict = new Dictionary<string, WorldItemPuzzleChestState>();

	public List<WorldItemPuzzleChestState> m_States = new List<WorldItemPuzzleChestState>();

	public override void Init()
	{
		base.Init();
		foreach (WorldItemPuzzleChestState state in m_States)
		{
			if (!string.IsNullOrEmpty(state.stateName))
			{
				m_StateDict.set_Item(state.stateName, state);
			}
		}
	}

	public override void Reset()
	{
		base.Reset();
		m_StateDict.Clear();
		m_CurrentStateName = null;
	}

	public override void Play(string stateName)
	{
		base.Play(stateName);
		WorldItemPuzzleChestState state = GetState(stateName);
		if (state == null)
		{
			return;
		}
		m_CurrentStateName = stateName;
		for (int i = 0; i < state.activeList.Count; i++)
		{
			GameObjectActivePair gameObjectActivePair = state.activeList.get_Item(i);
			if (gameObjectActivePair.target != null)
			{
				gameObjectActivePair.target.SetActive(gameObjectActivePair.active);
			}
		}
	}

	public override bool HasState(string stateName)
	{
		if (string.IsNullOrEmpty(stateName))
		{
			return false;
		}
		string[] all = WorldItemPuzzleChestStateName.All;
		for (int i = 0; i < all.Length; i++)
		{
			if (all[i] == stateName)
			{
				return true;
			}
		}
		return false;
	}

	public override string GetCurrentState()
	{
		return m_CurrentStateName ?? string.Empty;
	}

	public override IEnumerable<string> GetAllStateName()
	{
		string[] all = WorldItemPuzzleChestStateName.All;
		for (int i = 0; i < all.Length; i++)
		{
			yield return all[i];
		}
	}

	private WorldItemPuzzleChestState GetState(string stateName)
	{
		if (!m_StateDict.TryGetValue(stateName, out var value))
		{
			return null;
		}
		return value;
	}

	private static WorldItemPuzzleChestState CustomAddStateFunction()
	{
		return new WorldItemPuzzleChestState
		{
			stateName = "未修复"
		};
	}
}
