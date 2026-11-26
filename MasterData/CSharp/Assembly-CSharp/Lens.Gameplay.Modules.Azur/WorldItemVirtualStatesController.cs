using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class WorldItemVirtualStatesController : MonoBehaviour
{
	public const string C_DEFAULT_CONTROLLER_NAME = "1";

	[SerializeField]
	private string m_ControllerName = "1";

	[SerializeField]
	private int m_ControllerUniqueIndex = -1;

	[SerializeField]
	private string m_InitState = string.Empty;

	[SerializeField]
	private List<WorldItemVirtualState> m_States = new List<WorldItemVirtualState>();

	private readonly Dictionary<string, int> m_StateName2Index = new Dictionary<string, int>();

	private List<WorldItemVirtualStatePerformance> m_CurrentPerformances = new List<WorldItemVirtualStatePerformance>();

	private readonly List<WorldItemVirtualStateSimpleAction> m_CurrentPreActions = new List<WorldItemVirtualStateSimpleAction>();

	private readonly List<WorldItemVirtualStateSimpleAction> m_CurrentPostActions = new List<WorldItemVirtualStateSimpleAction>();

	private Action<string> m_OnAllPerformancesComplete;

	private Action<string> m_OnPerformancesCanceled;

	private string m_CurrentState = string.Empty;

	private bool m_NeedPreTick;

	private bool m_AllBehaviourCompleteNotified;

	public static bool ShowPrePostActions => false;

	public string InitState => m_InitState;

	public string CurrentState => m_CurrentState;

	public bool NeedPreTick => m_NeedPreTick;

	public IReadOnlyList<WorldItemVirtualState> States => m_States;

	public int ControllerUniqueIndex => m_ControllerUniqueIndex;

	public string ControllerName
	{
		get
		{
			if (!string.IsNullOrEmpty(m_ControllerName))
			{
				return m_ControllerName;
			}
			return "1";
		}
	}

	public void Init(Action<string> onAllPerformancesComplete = null, Action<string> onPerformancesCanceled = null)
	{
		m_OnAllPerformancesComplete = onAllPerformancesComplete;
		m_OnPerformancesCanceled = onPerformancesCanceled;
		BuildStateCache();
		NormalizeInitState();
		InitPerformances();
	}

	public void Dispose()
	{
		m_StateName2Index.Clear();
		m_CurrentPerformances.Clear();
		m_CurrentState = string.Empty;
		m_CurrentPreActions.Clear();
		m_CurrentPostActions.Clear();
		m_OnAllPerformancesComplete = null;
		m_OnPerformancesCanceled = null;
		m_AllBehaviourCompleteNotified = false;
		DisposePerformances();
	}

	public void PreTick(float deltaTime)
	{
		List<WorldItemVirtualStatePerformance> currentPerformances = m_CurrentPerformances;
		if (currentPerformances == null)
		{
			return;
		}
		for (int i = 0; i < currentPerformances.Count; i++)
		{
			WorldItemBehaviourBaseV2 worldItemBehaviourBaseV = currentPerformances.get_Item(i)?.behaviour;
			if ((bool)worldItemBehaviourBaseV && worldItemBehaviourBaseV.NeedPreTick)
			{
				worldItemBehaviourBaseV.PreTick(deltaTime);
			}
		}
	}

	public void Tick(float deltaTime)
	{
		List<WorldItemVirtualStatePerformance> currentPerformances = m_CurrentPerformances;
		if (currentPerformances == null)
		{
			return;
		}
		bool flag = false;
		for (int i = 0; i < currentPerformances.Count; i++)
		{
			WorldItemBehaviourBaseV2 worldItemBehaviourBaseV = currentPerformances.get_Item(i)?.behaviour;
			if ((bool)worldItemBehaviourBaseV)
			{
				worldItemBehaviourBaseV.Tick(deltaTime);
				if (worldItemBehaviourBaseV.IsPlaying)
				{
					flag = true;
				}
			}
		}
		if (flag)
		{
			m_AllBehaviourCompleteNotified = false;
		}
		else if (!m_AllBehaviourCompleteNotified)
		{
			m_AllBehaviourCompleteNotified = true;
			ExecuteStateSimpleActions(m_CurrentPostActions);
			OnAllPerformancesComplete(m_CurrentState);
		}
	}

	public bool HasState(string stateName)
	{
		if (string.IsNullOrEmpty(stateName))
		{
			return false;
		}
		if (m_StateName2Index.Count == 0)
		{
			BuildStateCache();
		}
		return m_StateName2Index.ContainsKey(stateName);
	}

	public bool SetVirtualState(string stateName, bool forcePlay = false, bool directly2End = false)
	{
		if (string.IsNullOrEmpty(stateName))
		{
			return false;
		}
		if (m_StateName2Index.Count == 0)
		{
			BuildStateCache();
		}
		if (!m_StateName2Index.TryGetValue(stateName, out var value))
		{
			return false;
		}
		if (string.Equals(m_CurrentState, stateName, StringComparison.Ordinal) && !forcePlay)
		{
			return true;
		}
		StopCurrentStatePerformances();
		WorldItemVirtualState worldItemVirtualState = m_States.get_Item(value);
		m_CurrentState = stateName;
		CacheCurrentStateActions(worldItemVirtualState);
		ExecuteStateSimpleActions(m_CurrentPreActions);
		m_CurrentPerformances.AddRange(worldItemVirtualState.performances);
		if (directly2End)
		{
			PlayStatePerformancesDirectly2End(m_CurrentPerformances, stateName);
		}
		else
		{
			PlayStatePerformances(m_CurrentPerformances, stateName);
		}
		return true;
	}

	private void StopCurrentStatePerformances()
	{
		List<WorldItemVirtualStatePerformance> currentPerformances = m_CurrentPerformances;
		if (currentPerformances == null)
		{
			return;
		}
		bool flag = false;
		for (int i = 0; i < currentPerformances.Count; i++)
		{
			WorldItemBehaviourBaseV2 worldItemBehaviourBaseV = currentPerformances.get_Item(i)?.behaviour;
			if ((bool)worldItemBehaviourBaseV)
			{
				if (worldItemBehaviourBaseV.IsPlaying)
				{
					flag = true;
				}
				worldItemBehaviourBaseV.StopAll();
			}
		}
		if (flag)
		{
			ExecuteStateSimpleActions(m_CurrentPostActions);
			OnPerformancesCanceled(m_CurrentState);
		}
		m_AllBehaviourCompleteNotified = false;
		m_CurrentPreActions.Clear();
		m_CurrentPostActions.Clear();
		m_CurrentPerformances.Clear();
	}

	protected virtual void OnAllPerformancesComplete(string stateName)
	{
		m_OnAllPerformancesComplete?.Invoke(stateName);
	}

	protected virtual void OnPerformancesCanceled(string stateName)
	{
		m_OnPerformancesCanceled?.Invoke(stateName);
	}

	private static void PlayStatePerformances(List<WorldItemVirtualStatePerformance> performances, string stateName)
	{
		if (performances == null)
		{
			return;
		}
		for (int i = 0; i < performances.Count; i++)
		{
			WorldItemVirtualStatePerformance worldItemVirtualStatePerformance = performances.get_Item(i);
			WorldItemBehaviourBaseV2 worldItemBehaviourBaseV = worldItemVirtualStatePerformance?.behaviour;
			if ((bool)worldItemBehaviourBaseV)
			{
				string text = worldItemVirtualStatePerformance.performName;
				if (string.IsNullOrEmpty(text))
				{
					text = stateName;
				}
				worldItemBehaviourBaseV.Play(text);
			}
		}
	}

	private static void PlayStatePerformancesDirectly2End(List<WorldItemVirtualStatePerformance> performances, string stateName)
	{
		if (performances == null)
		{
			return;
		}
		for (int i = 0; i < performances.Count; i++)
		{
			WorldItemVirtualStatePerformance worldItemVirtualStatePerformance = performances.get_Item(i);
			WorldItemBehaviourBaseV2 worldItemBehaviourBaseV = worldItemVirtualStatePerformance?.behaviour;
			if ((bool)worldItemBehaviourBaseV)
			{
				string text = worldItemVirtualStatePerformance.performName;
				if (string.IsNullOrEmpty(text))
				{
					text = stateName;
				}
				worldItemBehaviourBaseV.Play(text);
				worldItemBehaviourBaseV.SetNormalizedTime(text, 1f);
			}
		}
	}

	private static void ExecuteStateSimpleActions(List<WorldItemVirtualStateSimpleAction> actions)
	{
		if (actions == null)
		{
			return;
		}
		for (int i = 0; i < actions.Count; i++)
		{
			WorldItemVirtualStateSimpleAction worldItemVirtualStateSimpleAction = actions.get_Item(i);
			WorldItemSimpleActionBase worldItemSimpleActionBase = worldItemVirtualStateSimpleAction?.action;
			if ((bool)worldItemSimpleActionBase)
			{
				worldItemSimpleActionBase.Execute(worldItemVirtualStateSimpleAction.actionName);
			}
		}
	}

	private void CacheCurrentStateActions(WorldItemVirtualState state)
	{
		m_CurrentPreActions.Clear();
		m_CurrentPostActions.Clear();
		if (state != null)
		{
			if (state.preActions != null)
			{
				m_CurrentPreActions.AddRange(state.preActions);
			}
			if (state.postActions != null)
			{
				m_CurrentPostActions.AddRange(state.postActions);
			}
		}
	}

	private void BuildStateCache()
	{
		m_StateName2Index.Clear();
		for (int i = 0; i < m_States.Count; i++)
		{
			WorldItemVirtualState worldItemVirtualState = m_States.get_Item(i);
			if (worldItemVirtualState != null && !string.IsNullOrEmpty(worldItemVirtualState.stateName))
			{
				m_StateName2Index.set_Item(worldItemVirtualState.stateName, i);
			}
		}
	}

	private void NormalizeInitState()
	{
		if (m_StateName2Index.Count == 0)
		{
			m_InitState = string.Empty;
		}
		else
		{
			if (!string.IsNullOrEmpty(m_InitState) && m_StateName2Index.ContainsKey(m_InitState))
			{
				return;
			}
			for (int i = 0; i < m_States.Count; i++)
			{
				WorldItemVirtualState worldItemVirtualState = m_States.get_Item(i);
				if (worldItemVirtualState != null && !string.IsNullOrEmpty(worldItemVirtualState.stateName))
				{
					m_InitState = worldItemVirtualState.stateName;
					return;
				}
			}
			m_InitState = string.Empty;
		}
	}

	private void InitPerformances()
	{
		m_NeedPreTick = false;
		WorldItemDataAggregate component = GetComponent<WorldItemDataAggregate>();
		HashSet<WorldItemBehaviourBaseV2> hashSet = AzurCollectionPool<HashSet<WorldItemBehaviourBaseV2>, WorldItemBehaviourBaseV2>.Get();
		hashSet.Clear();
		for (int i = 0; i < m_States.Count; i++)
		{
			WorldItemVirtualState worldItemVirtualState = m_States.get_Item(i);
			if (worldItemVirtualState == null || worldItemVirtualState.performances == null)
			{
				continue;
			}
			List<WorldItemVirtualStatePerformance> performances = worldItemVirtualState.performances;
			for (int j = 0; j < performances.Count; j++)
			{
				WorldItemBehaviourBaseV2 worldItemBehaviourBaseV = performances.get_Item(j)?.behaviour;
				if ((bool)worldItemBehaviourBaseV && hashSet.Add(worldItemBehaviourBaseV))
				{
					worldItemBehaviourBaseV.Init(component);
				}
			}
			m_NeedPreTick |= worldItemVirtualState.CheckNeedPreTick();
		}
		AzurCollectionPool<HashSet<WorldItemBehaviourBaseV2>, WorldItemBehaviourBaseV2>.Release(hashSet);
	}

	private void DisposePerformances()
	{
		HashSet<WorldItemBehaviourBaseV2> hashSet = AzurCollectionPool<HashSet<WorldItemBehaviourBaseV2>, WorldItemBehaviourBaseV2>.Get();
		hashSet.Clear();
		for (int i = 0; i < m_States.Count; i++)
		{
			WorldItemVirtualState worldItemVirtualState = m_States.get_Item(i);
			if (worldItemVirtualState == null || worldItemVirtualState.performances == null)
			{
				continue;
			}
			List<WorldItemVirtualStatePerformance> performances = worldItemVirtualState.performances;
			for (int j = 0; j < performances.Count; j++)
			{
				WorldItemBehaviourBaseV2 worldItemBehaviourBaseV = performances.get_Item(j)?.behaviour;
				if ((bool)worldItemBehaviourBaseV && hashSet.Add(worldItemBehaviourBaseV))
				{
					worldItemBehaviourBaseV.Dispose();
				}
			}
		}
		AzurCollectionPool<HashSet<WorldItemBehaviourBaseV2>, WorldItemBehaviourBaseV2>.Release(hashSet);
	}

	private IEnumerable<string> GetStateNameDropdown()
	{
		for (int i = 0; i < m_States.Count; i++)
		{
			WorldItemVirtualState worldItemVirtualState = m_States.get_Item(i);
			if (worldItemVirtualState != null && !string.IsNullOrEmpty(worldItemVirtualState.stateName))
			{
				yield return worldItemVirtualState.stateName;
			}
		}
	}

	private void BeginDrawStateListElement(int index)
	{
	}

	private void EndDrawStateListElement(int index)
	{
	}
}
