using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Story.ResStream;

public class StoryResWindowScheduler
{
	private readonly Dictionary<int, StoryResFragmentWindowControl> m_FragmentControls = new Dictionary<int, StoryResFragmentWindowControl>();

	private readonly List<int> m_NextPrewarmUnits = new List<int>();

	private readonly List<int> m_InitialLoadUnits = new List<int>();

	private StoryResController m_Controller;

	private IReadOnlyList<StoryResUnit> m_Units;

	private StoryResFragmentWindowControl m_CurrentControl;

	private PlayableDirector m_TimeSource;

	private bool[] m_IsNextPrewarmUnit;

	private int m_CurrentFragmentId = -1;

	private int m_ManagedCount;

	private const int k_BuildIntervalFrames = 1;

	private const int k_MaxBuildPerTick = 2;

	private int m_FramesSinceBuild;

	private readonly List<int> m_FrameWindowNeededUnits = new List<int>();

	private readonly List<int> m_DeferredRelease = new List<int>();

	private List<int> m_PreviousNeededUnits = new List<int>();

	private List<int> m_NeededUnits = new List<int>();

	private int[] m_MarkVersionByUnit;

	private int m_MarkVersion;

	private bool m_IsStuckReported;

	private readonly List<int> m_NextSegments = new List<int>();

	private StorySection m_Section;

	public IReadOnlyList<int> InitialLoadUnits => m_InitialLoadUnits;

	public bool IsEnabled
	{
		get
		{
			if (m_Controller != null)
			{
				return m_ManagedCount > 0;
			}
			return false;
		}
	}

	public int CurrentFragmentId => m_CurrentFragmentId;

	public int ManagedCount => m_ManagedCount;

	public int SegmentCount => m_FragmentControls.Count;

	public int NeededCount => m_PreviousNeededUnits.Count;

	public int DeferredReleaseCount => m_DeferredRelease.Count;

	public void Init(StoryResController controller, StorySection section)
	{
		m_Controller = controller;
		m_Section = section;
		m_NextSegments.Clear();
		m_FragmentControls.Clear();
		BuildFragmentControls(section);
		m_NextPrewarmUnits.Clear();
		m_InitialLoadUnits.Clear();
		m_DeferredRelease.Clear();
		m_PreviousNeededUnits.Clear();
		m_NeededUnits.Clear();
		m_FrameWindowNeededUnits.Clear();
		m_CurrentControl = null;
		m_CurrentFragmentId = -1;
		m_TimeSource = null;
		m_ManagedCount = 0;
		m_IsStuckReported = false;
		m_MarkVersion = 0;
		m_FramesSinceBuild = 0;
		m_Units = controller.Units;
		IReadOnlyList<StoryResUnit> units = m_Units;
		m_MarkVersionByUnit = new int[units.Count];
		m_IsNextPrewarmUnit = new bool[units.Count];
		for (int i = 0; i < units.Count; i++)
		{
			IndexUnitWindows(i, units.get_Item(i).entry);
		}
		int num = 0;
		foreach (StoryResFragmentWindowControl value in m_FragmentControls.Values)
		{
			value.BuildRuntimeIndex();
			if (value.WindowCount > num)
			{
				num = value.WindowCount;
			}
		}
		EnsureFrameNeededUnitCapacity(num);
		BuildInitialLoadUnits(units);
	}

	private void BuildFragmentControls(StorySection section)
	{
		if (section == null || section.fragments == null)
		{
			return;
		}
		for (int i = 0; i < section.fragments.Count; i++)
		{
			StoryFragment storyFragment = section.fragments.get_Item(i);
			if (storyFragment == null)
			{
				MJLog.LogError("[StoryProject][f{0}]:【流式加载】fragments[{1}] 是空引用", Time.frameCount, i, ELogModule.Story);
			}
			else if (storyFragment.id < 0)
			{
				MJLog.LogError("[StoryProject][f{0}]:【流式加载】fragment id 无效 index={1} id={2}", Time.frameCount, i, storyFragment.id, ELogModule.Story);
			}
			else if (m_FragmentControls.ContainsKey(storyFragment.id))
			{
				MJLog.LogError("[StoryProject][f{0}]:【流式加载】fragment id 重复 index={1} id={2}", Time.frameCount, i, storyFragment.id, ELogModule.Story);
			}
			else
			{
				m_FragmentControls.Add(storyFragment.id, new StoryResFragmentWindowControl(storyFragment.id));
			}
		}
	}

	private void IndexUnitWindows(int unitIndex, StoryResEntry entry)
	{
		if (entry.isResident)
		{
			return;
		}
		m_ManagedCount++;
		ResWindowRecord[] windows = entry.windows;
		if (windows == null || windows.Length == 0)
		{
			MJLog.LogError("[StoryProject][f{0}]:【流式加载】非驻留 unit 没有窗口 uid={1} src={2}", Time.frameCount, entry.uid, entry.sourcePath, ELogModule.Story);
			return;
		}
		for (int i = 0; i < windows.Length; i++)
		{
			ResWindowRecord window = windows[i];
			StoryResFragmentWindowControl value;
			if (window.fragmentId < 0)
			{
				MJLog.LogError("[StoryProject][f{0}]:【流式加载】窗口 fragmentId 无效 uid={1} 段id={2} src={3}", Time.frameCount, entry.uid, window.fragmentId, entry.sourcePath, ELogModule.Story);
			}
			else if (!m_FragmentControls.TryGetValue(window.fragmentId, out value))
			{
				MJLog.LogError("[StoryProject][f{0}]:【流式加载】窗口指向不存在的 fragment uid={1} fragmentId={2} src={3}", Time.frameCount, entry.uid, window.fragmentId, entry.sourcePath, ELogModule.Story);
			}
			else
			{
				value.AddWindow(unitIndex, in window);
			}
		}
	}

	private void BuildInitialLoadUnits(IReadOnlyList<StoryResUnit> units)
	{
		bool[] included = new bool[units.Count];
		for (int i = 0; i < units.Count; i++)
		{
			if (units.get_Item(i).entry.isResident)
			{
				AddInitialLoadUnit(i, included);
			}
		}
		int key = ResolveFragmentIdByIndex(0);
		if (m_FragmentControls.TryGetValue(key, out var value))
		{
			IReadOnlyList<int> prewarmUnitIndices = value.PrewarmUnitIndices;
			for (int j = 0; j < prewarmUnitIndices.Count; j++)
			{
				AddInitialLoadUnit(prewarmUnitIndices.get_Item(j), included);
			}
		}
	}

	private void AddInitialLoadUnit(int unitIndex, bool[] included)
	{
		if (!included[unitIndex])
		{
			included[unitIndex] = true;
			m_InitialLoadUnits.Add(unitIndex);
		}
	}

	public void Start()
	{
		m_PreviousNeededUnits.Clear();
		IReadOnlyList<StoryResUnit> units = m_Units;
		for (int i = 0; i < units.Count; i++)
		{
			StoryResUnit storyResUnit = units.get_Item(i);
			if (!storyResUnit.entry.isResident && (storyResUnit.IsMounted || storyResUnit.state == EResUnitState.Loading || storyResUnit.state == EResUnitState.Loaded || storyResUnit.state == EResUnitState.Failed))
			{
				m_PreviousNeededUnits.Add(i);
			}
		}
	}

	public void PrewarmFragment(StoryFragment fragment)
	{
		if (!IsEnabled)
		{
			return;
		}
		int key = ResolveFragmentId(fragment);
		if (!m_FragmentControls.TryGetValue(key, out var value))
		{
			return;
		}
		IReadOnlyList<int> prewarmUnitIndices = value.PrewarmUnitIndices;
		for (int i = 0; i < prewarmUnitIndices.Count; i++)
		{
			StoryResUnit storyResUnit = m_Units.get_Item(prewarmUnitIndices.get_Item(i));
			if (storyResUnit.state == EResUnitState.None || storyResUnit.state == EResUnitState.Unloaded)
			{
				storyResUnit.Load(null);
			}
		}
	}

	public void SetCurrentFragment(StoryFragment fragment)
	{
		int num = ResolveFragmentId(fragment);
		if (num != m_CurrentFragmentId)
		{
			m_CurrentFragmentId = num;
			m_FragmentControls.TryGetValue(num, out m_CurrentControl);
			m_CurrentControl?.ResetScan();
			m_IsStuckReported = false;
		}
		m_TimeSource = ((fragment != null) ? fragment.GetDirector : null);
		CollectNextSegments(fragment, num);
		RebuildNextPrewarmUnits();
	}

	private void RebuildNextPrewarmUnits()
	{
		for (int i = 0; i < m_NextPrewarmUnits.Count; i++)
		{
			m_IsNextPrewarmUnit[m_NextPrewarmUnits.get_Item(i)] = false;
		}
		m_NextPrewarmUnits.Clear();
		for (int j = 0; j < m_NextSegments.Count; j++)
		{
			if (!m_FragmentControls.TryGetValue(m_NextSegments.get_Item(j), out var value))
			{
				continue;
			}
			IReadOnlyList<int> prewarmUnitIndices = value.PrewarmUnitIndices;
			for (int k = 0; k < prewarmUnitIndices.Count; k++)
			{
				int num = prewarmUnitIndices.get_Item(k);
				if (!m_IsNextPrewarmUnit[num])
				{
					m_IsNextPrewarmUnit[num] = true;
					m_NextPrewarmUnits.Add(num);
				}
			}
		}
	}

	public void Update(float deltaTime)
	{
		if (IsEnabled && m_CurrentFragmentId >= 0)
		{
			BuildFrameNeededUnits();
			ApplyNeededUnits();
		}
	}

	public void Reset()
	{
		m_Controller = null;
		m_Units = null;
		m_Section = null;
		m_NextSegments.Clear();
		m_FragmentControls.Clear();
		m_NextPrewarmUnits.Clear();
		m_InitialLoadUnits.Clear();
		m_DeferredRelease.Clear();
		m_PreviousNeededUnits.Clear();
		m_NeededUnits.Clear();
		m_FrameWindowNeededUnits.Clear();
		m_MarkVersionByUnit = null;
		m_IsNextPrewarmUnit = null;
		m_MarkVersion = 0;
		m_FramesSinceBuild = 0;
		m_CurrentControl = null;
		m_TimeSource = null;
		m_CurrentFragmentId = -1;
		m_ManagedCount = 0;
		m_IsStuckReported = false;
	}

	private double BuildFrameNeededUnits()
	{
		BeginNeededFrame();
		double num = ((m_TimeSource != null) ? m_TimeSource.time : 0.0);
		m_CurrentControl?.CollectNeededUnits(num, m_FrameWindowNeededUnits);
		for (int i = 0; i < m_FrameWindowNeededUnits.Count; i++)
		{
			MarkNeeded(m_FrameWindowNeededUnits.get_Item(i));
		}
		for (int j = 0; j < m_NextPrewarmUnits.Count; j++)
		{
			MarkNeeded(m_NextPrewarmUnits.get_Item(j));
		}
		return num;
	}

	private void BeginNeededFrame()
	{
		m_FrameWindowNeededUnits.Clear();
		m_NeededUnits.Clear();
		if (m_MarkVersion == int.MaxValue)
		{
			Array.Clear(m_MarkVersionByUnit, 0, m_MarkVersionByUnit.Length);
			m_MarkVersion = 1;
		}
		else
		{
			m_MarkVersion++;
		}
	}

	private void EnsureFrameNeededUnitCapacity(int capacity)
	{
		if (m_FrameWindowNeededUnits.Capacity < capacity)
		{
			m_FrameWindowNeededUnits.Capacity = capacity;
		}
	}

	private void MarkNeeded(int unitIndex)
	{
		if (m_MarkVersionByUnit[unitIndex] != m_MarkVersion)
		{
			m_MarkVersionByUnit[unitIndex] = m_MarkVersion;
			m_NeededUnits.Add(unitIndex);
		}
	}

	private bool IsNeeded(int unitIndex)
	{
		return m_MarkVersionByUnit[unitIndex] == m_MarkVersion;
	}

	private void ApplyNeededUnits()
	{
		ReleaseNoLongerNeeded();
		LoadAndBuildNeeded();
		List<int> neededUnits = m_NeededUnits;
		List<int> previousNeededUnits = m_PreviousNeededUnits;
		m_PreviousNeededUnits = neededUnits;
		m_NeededUnits = previousNeededUnits;
	}

	private void ReleaseNoLongerNeeded()
	{
		ProcessDeferredRelease();
		IReadOnlyList<StoryResUnit> units = m_Units;
		for (int i = 0; i < m_PreviousNeededUnits.Count; i++)
		{
			int num = m_PreviousNeededUnits.get_Item(i);
			if (!IsNeeded(num))
			{
				StoryResUnit storyResUnit = units.get_Item(num);
				if (storyResUnit.state == EResUnitState.Loading)
				{
					AddDeferredRelease(num);
				}
				else
				{
					ReleaseUnit(storyResUnit);
				}
			}
		}
	}

	private void ProcessDeferredRelease()
	{
		IReadOnlyList<StoryResUnit> units = m_Units;
		for (int num = m_DeferredRelease.Count - 1; num >= 0; num--)
		{
			int num2 = m_DeferredRelease.get_Item(num);
			if (IsNeeded(num2))
			{
				RemoveDeferredReleaseAt(num);
			}
			else
			{
				StoryResUnit storyResUnit = units.get_Item(num2);
				if (storyResUnit.state != EResUnitState.Loading)
				{
					ReleaseUnit(storyResUnit);
					RemoveDeferredReleaseAt(num);
				}
			}
		}
	}

	private void RemoveDeferredReleaseAt(int index)
	{
		int index2 = m_DeferredRelease.Count - 1;
		m_DeferredRelease.set_Item(index, m_DeferredRelease.get_Item(index2));
		m_DeferredRelease.RemoveAt(index2);
	}

	private void AddDeferredRelease(int unitIndex)
	{
		if (!m_DeferredRelease.Contains(unitIndex))
		{
			m_DeferredRelease.Add(unitIndex);
		}
	}

	private void ReleaseUnit(StoryResUnit unit)
	{
		if (unit.state != EResUnitState.None && unit.state != EResUnitState.Unloaded)
		{
			m_Controller.UnloadUnit(unit);
		}
	}

	private int TakeBuildBudget()
	{
		m_FramesSinceBuild++;
		if (m_FramesSinceBuild < 1)
		{
			return 0;
		}
		m_FramesSinceBuild = 0;
		return 2;
	}

	private void LoadAndBuildNeeded()
	{
		IReadOnlyList<StoryResUnit> units = m_Units;
		int num = TakeBuildBudget();
		int num2 = 0;
		for (int i = 0; i < m_NeededUnits.Count; i++)
		{
			StoryResUnit storyResUnit = units.get_Item(m_NeededUnits.get_Item(i));
			if (storyResUnit.IsMounted || storyResUnit.state == EResUnitState.Failed)
			{
				continue;
			}
			if (storyResUnit.state == EResUnitState.None || storyResUnit.state == EResUnitState.Unloaded)
			{
				storyResUnit.Load(null);
			}
			if (num > 0 && storyResUnit.IsLoaded)
			{
				m_Controller.BuildUnit(storyResUnit);
				if (storyResUnit.IsMounted)
				{
					num--;
				}
				else
				{
					num2++;
				}
			}
		}
		if (num2 > 0 && !m_IsStuckReported)
		{
			m_IsStuckReported = true;
		}
	}

	private int ResolveFragmentId(StoryFragment fragment)
	{
		if (!(fragment != null))
		{
			return -1;
		}
		return fragment.id;
	}

	private int ResolveFragmentIdByIndex(int fragmentIndex)
	{
		if (m_Section == null || m_Section.fragments == null || fragmentIndex < 0 || fragmentIndex >= m_Section.fragments.Count)
		{
			return -1;
		}
		return ResolveFragmentId(m_Section.fragments.get_Item(fragmentIndex));
	}

	private void CollectNextSegments(StoryFragment fragment, int currentId)
	{
		m_NextSegments.Clear();
		if (fragment == null || m_Section == null || m_Section.CurrentFragment != fragment)
		{
			return;
		}
		m_Section.GetNextIndex(out var nextIndex, out var _);
		AddNextSegment(ResolveFragmentIdByIndex(nextIndex), currentId);
		List<DialogData> dialogDataList = GetDialogDataList(fragment);
		if (dialogDataList == null)
		{
			return;
		}
		for (int i = 0; i < dialogDataList.Count; i++)
		{
			List<int> list = ((dialogDataList.get_Item(i) != null) ? dialogDataList.get_Item(i).OptionNextIDList : null);
			if (list != null)
			{
				for (int j = 0; j < list.Count; j++)
				{
					AddNextSegment(list.get_Item(j), currentId);
				}
			}
		}
	}

	private void AddNextSegment(int fragmentId, int currentId)
	{
		if (fragmentId >= 0 && fragmentId != currentId && !m_NextSegments.Contains(fragmentId))
		{
			m_NextSegments.Add(fragmentId);
		}
	}

	private static List<DialogData> GetDialogDataList(StoryFragment fragment)
	{
		if (fragment is BranchFragment branchFragment)
		{
			return branchFragment.listDialogData;
		}
		if (fragment is DialogFragment dialogFragment)
		{
			return dialogFragment.listDialogData;
		}
		return null;
	}
}
