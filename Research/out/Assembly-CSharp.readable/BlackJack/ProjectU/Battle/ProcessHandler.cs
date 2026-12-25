using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.UI;
using UnityEngine;

namespace BlackJack.ProjectU.Battle;

public class ProcessHandler
{
	private WrapProcessAdapter m_topAdapter;

	private List<ProcessClip> m_clipList = new List<ProcessClip>();

	private List<ProcessClip> m_endClipList = new List<ProcessClip>();

	private ProcessClip m_curClip;

	private bool m_isLocked;

	private bool m_isPaused;

	private List<ActionProcess> m_cachedProcessList = new List<ActionProcess>();

	private List<ProcessAdapter> m_adapterList = new List<ProcessAdapter>();

	private List<ProcessAdapter> m_cachedAdapterList = new List<ProcessAdapter>();

	private List<WrapProcessAdapter> m_tempWrapAdapterList = new List<WrapProcessAdapter>();

	private List<ActionProcess> m_tempActionProcessList = new List<ActionProcess>();

	private List<ActionProcess> m_tempActionProcessList2 = new List<ActionProcess>();

	private List<ActionProcess> m_replaceProcessList = new List<ActionProcess>();

	private ProcessAdapter m_curAdapter;

	private BattleBase m_battleInstance;

	private Action<ProcessAdapter> OnAdapterEndAction;

	private Action<ProcessClip> OnClipEndAction;

	private static readonly List<ProcessType> m_specialTypeList = new List<ProcessType>
	{
		ProcessType.ProcessType_AttackBegin,
		ProcessType.ProcessType_AttackEnd,
		ProcessType.ProcessType_BufTriggerAroundAttackBegin,
		ProcessType.ProcessType_BufTriggerAroundAttackEnd,
		ProcessType.ProcessType_BufTriggerAnnounceGroupBegin,
		ProcessType.ProcessType_BufTriggerAnnounceGroupEnd,
		ProcessType.ProcessType_SceneActionBegin,
		ProcessType.ProcessType_SceneActionEnd,
		ProcessType.ProcessType_SkillPipelineBegin,
		ProcessType.ProcessType_SkillPipelineEnd,
		ProcessType.ProcessType_SkillHead,
		ProcessType.ProcessType_SkillTail,
		ProcessType.ProcessType_InnerSkillHead,
		ProcessType.ProcessType_InnerSkillTail,
		ProcessType.ProcessType_SummonGroupStart,
		ProcessType.ProcessType_SummonGroupEnd,
		ProcessType.ProcessType_SummonOnceStart,
		ProcessType.ProcessType_SummonOnceEnd,
		ProcessType.ProcessType_Summon,
		ProcessType.ProcessType_SkillStageBegin,
		ProcessType.ProcessType_SkillStageEnd,
		ProcessType.ProcessType_ProcessParallelEnd,
		ProcessType.ProcessType_ProcessParallelBegin
	};

	public bool hasTopAdapter => m_topAdapter != null;

	public ProcessAdapter curAdapter => m_curAdapter;

	public bool isStart => m_curClip != null;

	public ProcessClip curClip => m_curClip;

	public bool hasNextProcess => m_clipList.Count > 0;

	public int leftProcessCount => m_clipList.Count;

	public ProcessHandler(BattleBase p1)
	{
		m_battleInstance = p1;
		OnAdapterEndAction = OnAdapterEnd;
		OnClipEndAction = OnClipEnd;
	}

	public void AddEndClip(ProcessClip p1)
	{
		m_endClipList.Add(p1);
		if (m_curAdapter == null && m_adapterList.Count <= 0)
		{
			for (int i = 0; i < m_endClipList.Count; i++)
			{
				Start(m_endClipList.get_Item(i));
			}
			m_endClipList.Clear();
		}
	}

	public static void HandleProcessImmediately(ActionProcess p1)
	{
		ProcessClip processClip = ActionProcessFactory.CreateProcessClip(p1);
		if (processClip != null)
		{
			processClip.Init();
			processClip.actionOnEnd = (Action<ProcessClip>)Delegate.Combine(processClip.actionOnEnd, (Action<ProcessClip>)((ProcessClip processClip2) =>
			{
				processClip2.UnInit();
			}));
			processClip.Start();
		}
	}

	public void HandleProcess(ActionProcess p1)
	{
		if (p1.Type == ProcessType.ProcessType_Replace && m_topAdapter != null && m_topAdapter.HasParentOf(ProcessType.ProcessType_SkillPipelineBegin) && p1 is ActionProcessReplace { m_playImmediatelyInSkillPipeline: false } actionProcessReplace)
		{
			BattleActorChar battleActorChar = (BattleActorChar)actionProcessReplace.m_replaceactor;
			if (!battleActorChar._0024kkC() && !battleActorChar._0024iGC())
			{
				m_replaceProcessList.Add(p1);
				return;
			}
		}
		ActionProcess p2;
		if (p1.Type == ProcessType.ProcessType_BlockBar)
		{
			HandleEnd();
		}
		else if (CheckSpecialProcess(p1, out p2))
		{
			HandleEnd();
			m_cachedProcessList.Add(p2);
			HandleEnd();
		}
		else
		{
			m_cachedProcessList.Add(p1);
		}
	}

	public void HandleEnd()
	{
		if (m_cachedProcessList.Count != 0)
		{
			HandleAdapter(CreateAdapter(m_cachedProcessList));
			m_cachedProcessList.Clear();
		}
	}

	public bool BlockContains(List<ActionProcess> p1, ProcessType p2)
	{
		for (int i = 0; i < p1.Count; i++)
		{
			if (p1.get_Item(i).Type == p2)
			{
				return true;
			}
		}
		return false;
	}

	public bool BlockContains<T>(List<ActionProcess> p1)
	{
		for (int i = 0; i < p1.Count; i++)
		{
			if (p1.get_Item(i) is T)
			{
				return true;
			}
		}
		return false;
	}

	public T GetBlockAction<T>(List<ActionProcess> p1) where T : ActionProcess
	{
		for (int i = 0; i < p1.Count; i++)
		{
			if (p1.get_Item(i) is T)
			{
				return p1.get_Item(i) as T;
			}
		}
		return null;
	}

	private void HandleAdapter(ProcessAdapter p1)
	{
		BlockProcessAdapter blockProcessAdapter = p1 as BlockProcessAdapter;
		if (p1 is WrapProcessAdapter wrapProcessAdapter)
		{
			if (m_topAdapter != null)
			{
				m_topAdapter.AddChild(wrapProcessAdapter);
			}
			m_topAdapter = wrapProcessAdapter;
		}
		else
		{
			if (blockProcessAdapter == null)
			{
				return;
			}
			if (m_topAdapter != null)
			{
				if (blockProcessAdapter is SingleBlockProcessAdapter singleBlockProcessAdapter && singleBlockProcessAdapter.processType == m_topAdapter.closeType)
				{
					if (m_topAdapter.openType == ProcessType.ProcessType_SkillPipelineBegin)
					{
						if (m_replaceProcessList.Count > 0)
						{
							m_topAdapter.AddChild(CreateAdapter(m_replaceProcessList));
							m_replaceProcessList.Clear();
						}
					}
					else if (m_topAdapter.openType == ProcessType.ProcessType_AttackBegin)
					{
						HandleAttackBegin();
					}
					m_topAdapter.Close(singleBlockProcessAdapter.process);
					AddSummonProcess(m_topAdapter);
					if (m_topAdapter.parent == null)
					{
						for (int i = 0; i < m_cachedAdapterList.Count; i++)
						{
							m_topAdapter.AddChild(m_cachedAdapterList.get_Item(i));
						}
						m_cachedAdapterList.Clear();
						Start(m_topAdapter);
						m_topAdapter = null;
					}
					else
					{
						WrapProcessAdapter parent = m_topAdapter.parent;
						if (m_topAdapter.openType == ProcessType.ProcessType_InnerSkillHead && m_topAdapter.FindActionProcess<ActionProcessRevive>() != null)
						{
							m_cachedAdapterList.Add(m_topAdapter);
							parent.RemoveChild(m_topAdapter);
						}
						if (m_topAdapter.openType == ProcessType.ProcessType_SkillHead && parent != null)
						{
							for (int j = 0; j < m_cachedAdapterList.Count; j++)
							{
								parent.AddChild(m_cachedAdapterList.get_Item(j));
							}
							m_cachedAdapterList.Clear();
						}
						m_topAdapter = parent;
					}
					blockProcessAdapter.Release();
					return;
				}
				CastSkillProcessAdapter castSkillProcessAdapter = p1 as CastSkillProcessAdapter;
				BlockProcessAdapter blockProcessAdapter2 = m_topAdapter.GetLastAdapter() as BlockProcessAdapter;
				CastSkillProcessAdapter lastAdapter = m_topAdapter.GetLastAdapter<CastSkillProcessAdapter>();
				bool flag = true;
				if (castSkillProcessAdapter != null)
				{
					if (castSkillProcessAdapter.skillInfo != null && castSkillProcessAdapter.skillInfo.SkillFuncType == SkillFuncType.SkillFuncType_BounceFlyingObjectHit)
					{
						castSkillProcessAdapter.isOriginCastSkill = true;
						flag = false;
					}
					if (lastAdapter != null)
					{
						CastSkillProcessAdapter castSkillProcessAdapter2 = null;
						int num;
						if (lastAdapter.originCastSkillId > 0)
						{
							num = lastAdapter.originCastSkillId;
							castSkillProcessAdapter2 = lastAdapter.originCastSkillAdapter;
						}
						else
						{
							num = lastAdapter.skillInfo.ID;
							castSkillProcessAdapter2 = lastAdapter;
						}
						ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(num);
						if (configDataSkillInfo != null && configDataSkillInfo.SkillFuncType == SkillFuncType.SkillFuncType_BounceFlyingObjectHit)
						{
							castSkillProcessAdapter.originCastSkillId = num;
							castSkillProcessAdapter.originCastSkillAdapter = castSkillProcessAdapter2;
							flag = false;
						}
						if (m_topAdapter.openType == ProcessType.ProcessType_SkillStageBegin || m_topAdapter.HasParentOf(ProcessType.ProcessType_SkillStageBegin))
						{
							flag = false;
						}
					}
				}
				if (blockProcessAdapter is ProcessInMainBattleSceneAdapter)
				{
					flag = false;
				}
				if ((blockProcessAdapter2 != null && blockProcessAdapter2.FindActionProcess<ActionProcessCastSkill>() != null) & flag)
				{
					blockProcessAdapter2.AddProcess(blockProcessAdapter.processList);
					blockProcessAdapter.Release();
				}
				else
				{
					m_topAdapter.AddChild(p1);
				}
			}
			else
			{
				Start(p1);
			}
		}
	}

	private void AddSummonProcess(WrapProcessAdapter p1)
	{
		AddSummonWrapProcess(p1, ProcessType.ProcessType_SummonGroupStart);
		AddSummonWrapProcess(p1, ProcessType.ProcessType_SummonOnceStart);
	}

	private void AddSummonWrapProcess(WrapProcessAdapter p1, ProcessType p2)
	{
		p1.FindChildsWrapAdapter(p2, p2: false, m_tempWrapAdapterList);
		foreach (WrapProcessAdapter tempWrapAdapter in m_tempWrapAdapterList)
		{
			CastSkillProcessAdapter castSkillProcessAdapter = m_topAdapter.FindChildAdapterBeforeAdapter<CastSkillProcessAdapter>(tempWrapAdapter);
			if (castSkillProcessAdapter == null)
			{
				continue;
			}
			tempWrapAdapter.TransferActionProcessByProcessType(ProcessType.ProcessType_Summon, m_tempActionProcessList, p3: true);
			foreach (ActionProcess tempActionProcess in m_tempActionProcessList)
			{
				castSkillProcessAdapter.AddProcess(tempActionProcess);
			}
			m_tempActionProcessList.Clear();
		}
		m_tempWrapAdapterList.Clear();
	}

	private void HandleAttackBegin()
	{
		if (m_topAdapter.openProcess is ActionProcessAttackBegin { m_ignoreCastProcess: not false } && m_topAdapter.parent != null)
		{
			BlockProcessAdapter blockProcessAdapter = m_topAdapter.parent.FindChildBlockAdapter(ProcessType.ProcessType_CastSkill);
			if (blockProcessAdapter != null)
			{
				m_topAdapter.TransferActionProcessByProcessType(ProcessType.ProcessType_OnHit, m_tempActionProcessList, p3: true);
				m_topAdapter.TransferActionProcessByProcessType(ProcessType.ProcessType_Heal, m_tempActionProcessList, p3: true);
				blockProcessAdapter.AddProcess(m_tempActionProcessList);
				m_tempActionProcessList.Clear();
			}
		}
	}

	public void Start(ProcessAdapter p1)
	{
		if (p1 != null)
		{
			p1.actionOnFinished = OnAdapterEndAction;
			m_adapterList.Add(p1);
			if (m_curAdapter == null && !m_isPaused)
			{
				ProcessNextAdapter();
			}
		}
	}

	private void OnAdapterEnd(ProcessAdapter p1)
	{
		if (m_curAdapter != p1)
		{
			UnityEngine.Debug.LogWarning("Cannot End ProcessAdapter which is not Current Process ProcessAdapter. Please Remove it or Skip it:");
		}
		else
		{
			ProcessNextAdapter();
		}
	}

	private bool CheckSpecialProcess(ActionProcess p1, out ActionProcess p2)
	{
		p2 = p1;
		if (m_specialTypeList.ContainsForProcessType(p1.Type))
		{
			return true;
		}
		if (p1.Type == ProcessType.ProcessType_BufTriggerAnnounce)
		{
			ActionProcessBufTriggerAnnounce actionProcessBufTriggerAnnounce = p1 as ActionProcessBufTriggerAnnounce;
			if (ConfigDataLoader.Instance.NeedBufTriggerCastBehaviour(actionProcessBufTriggerAnnounce.m_triggerBufId))
			{
				p2 = new ActionProcessTriggerBuffCastSkill(actionProcessBufTriggerAnnounce);
				return true;
			}
		}
		return false;
	}

	public void ProcessNextAdapter()
	{
		if (m_curAdapter != null)
		{
			m_curAdapter.Release();
			m_curAdapter = null;
		}
		if (m_adapterList.Count > 0 && !m_isPaused)
		{
			ProcessAdapter processAdapter = m_adapterList.get_Item(0);
			m_adapterList.RemoveAt(0);
			m_curAdapter = processAdapter;
			Start(processAdapter.GetClip());
		}
		if (m_curAdapter == null)
		{
			for (int i = 0; i < m_endClipList.Count; i++)
			{
				Start(m_endClipList.get_Item(i));
			}
			m_endClipList.Clear();
		}
	}

	public ProcessAdapter CreateAdapter(List<ActionProcess> p1)
	{
		ProcessAdapter processAdapter = null;
		if (p1.Count > 0)
		{
			bool flag = p1.Count == 1;
			if (flag)
			{
				ActionProcess p2 = p1.get_Item(0);
				processAdapter = CreateAdapter(p2);
			}
			if (processAdapter == null)
			{
				BlockProcessAdapter blockProcessAdapter = null;
				if (BlockContains(p1, ProcessType.ProcessType_Move))
				{
					blockProcessAdapter = Singleton<ClassPoolManager>.Instance.Fetch<MoveProcessAdapter>();
				}
				else if (BlockContains(p1, ProcessType.ProcessType_CastSkill))
				{
					blockProcessAdapter = ((GetBlockAction<ActionProcessTriggerBuffCastSkill>(p1) == null) ? Singleton<ClassPoolManager>.Instance.Fetch<CastSkillProcessAdapter>() : Singleton<ClassPoolManager>.Instance.Fetch<TriggerBuffCastSkillProcessAdapter>());
				}
				else if (!BlockContains(p1, ProcessType.ProcessType_CooperateAttack))
				{
					if (BlockContains<ActionProcessAttackBase>(p1))
					{
						blockProcessAdapter = Singleton<ClassPoolManager>.Instance.Fetch<NormalAttackProcessAdapter>();
					}
					else if (BlockContains(p1, ProcessType.ProcessType_ProcessInMainBattleScene))
					{
						blockProcessAdapter = Singleton<ClassPoolManager>.Instance.Fetch<ProcessInMainBattleSceneAdapter>();
					}
					else
					{
						blockProcessAdapter = ((!flag) ? Singleton<ClassPoolManager>.Instance.Fetch<BlockProcessAdapter>() : Singleton<ClassPoolManager>.Instance.Fetch<SingleBlockProcessAdapter>());
					}
				}
				else
				{
					ActionProcessAttackBase blockAction = GetBlockAction<ActionProcessAttackBase>(p1);
					ConfigDataCooperateAttackPerformance configDataCooperateAttackPerformance = ConfigDataLoader.Instance.GetConfigDataCooperateAttackPerformance(blockAction.m_skillId);
					if (configDataCooperateAttackPerformance.CooperateType == CooperateType.CooperateType_ChangeSign)
					{
						blockProcessAdapter = Singleton<ClassPoolManager>.Instance.Fetch<CooperateLoopBuffProcessAdapter>();
					}
					else if (configDataCooperateAttackPerformance.CooperateType == CooperateType.CooperateType_Debuff)
					{
						blockProcessAdapter = Singleton<ClassPoolManager>.Instance.Fetch<CooperateAttachDebuffProcessAdapter>();
					}
					else if (configDataCooperateAttackPerformance.CooperateType == CooperateType.CooperateType_AddBuff)
					{
						blockProcessAdapter = Singleton<ClassPoolManager>.Instance.Fetch<CooperateAttachBuffProcessAdapter>();
					}
					else if (configDataCooperateAttackPerformance.CooperateType == CooperateType.CooperateType_Attack)
					{
						blockProcessAdapter = Singleton<ClassPoolManager>.Instance.Fetch<CooperateAttackProcessAdapter>();
					}
				}
				blockProcessAdapter?.Init(p1);
				processAdapter = blockProcessAdapter;
			}
		}
		if (processAdapter != null)
		{
			processAdapter.battleInstance = m_battleInstance;
		}
		return processAdapter;
	}

	public ProcessAdapter CreateAdapter(ActionProcess p1)
	{
		WrapProcessAdapter wrapProcessAdapter = null;
		switch (p1.Type)
		{
		case ProcessType.ProcessType_SkillPipelineBegin:
			wrapProcessAdapter = Singleton<ClassPoolManager>.Instance.Fetch<SkillPipelineProcessAdapter>();
			break;
		case ProcessType.ProcessType_SkillHead:
			wrapProcessAdapter = Singleton<ClassPoolManager>.Instance.Fetch<SkillProcessAdapter>();
			break;
		case ProcessType.ProcessType_InnerSkillHead:
			wrapProcessAdapter = Singleton<ClassPoolManager>.Instance.Fetch<InnerSkillProcessAdapter>();
			break;
		case ProcessType.ProcessType_AttackBegin:
			wrapProcessAdapter = Singleton<ClassPoolManager>.Instance.Fetch<AttackProcessAdapter>();
			break;
		case ProcessType.ProcessType_SceneActionBegin:
			wrapProcessAdapter = Singleton<ClassPoolManager>.Instance.Fetch<SceneActionProcessAdapter>();
			break;
		case ProcessType.ProcessType_SummonGroupStart:
			wrapProcessAdapter = Singleton<ClassPoolManager>.Instance.Fetch<SummonGroupProcessAdapter>();
			break;
		case ProcessType.ProcessType_BufTriggerAnnounceGroupBegin:
			wrapProcessAdapter = Singleton<ClassPoolManager>.Instance.Fetch<BufTriggerAnnounceGroupProcessAdapter>();
			break;
		case ProcessType.ProcessType_SummonOnceStart:
			wrapProcessAdapter = Singleton<ClassPoolManager>.Instance.Fetch<SummonProcessAdapter>();
			break;
		case ProcessType.ProcessType_SkillStageBegin:
			wrapProcessAdapter = Singleton<ClassPoolManager>.Instance.Fetch<SkillStageAdapter>();
			break;
		case ProcessType.ProcessType_ProcessParallelBegin:
			wrapProcessAdapter = Singleton<ClassPoolManager>.Instance.Fetch<ProcessParallelAdapter>();
			break;
		}
		wrapProcessAdapter?.Init(p1);
		return wrapProcessAdapter;
	}

	public void Start(ProcessClip p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (m_isLocked)
		{
			p1.Release();
			return;
		}
		m_clipList.Add(p1);
		if (!isStart)
		{
			ProcessNext();
		}
	}

	public void Insert(ProcessClip p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (m_isLocked)
		{
			p1.Release();
			return;
		}
		m_clipList.Insert(0, p1);
		if (!isStart)
		{
			ProcessNext();
		}
	}

	public void Pause()
	{
		m_isPaused = true;
	}

	public void Resume()
	{
		if (m_isPaused)
		{
			m_isPaused = false;
			if (m_curAdapter == null)
			{
				ProcessNextAdapter();
			}
		}
	}

	private void OnClipEnd(ProcessClip p1)
	{
		p1.UnInit();
		if (m_curClip != p1)
		{
			UnityEngine.Debug.LogWarning("Cannot End ProcessClip which is not Current Process Clip. Please Remove it or Skip it:");
		}
		else
		{
			ProcessNext();
		}
	}

	public void Lock()
	{
		m_isLocked = true;
	}

	public void Unlock()
	{
		m_isLocked = false;
	}

	public void ProcessNext()
	{
		m_curClip = null;
		try
		{
			if (m_clipList.Count > 0)
			{
				while (m_clipList.Count > 0)
				{
					ProcessClip processClip = m_clipList.get_Item(0);
					m_clipList.RemoveAt(0);
					processClip.isInstant = BattleStaticVar.isSkippingBattlePerformance;
					processClip.Init();
					if (processClip.canStart)
					{
						processClip.Start();
						if (processClip.isStart)
						{
							m_curClip = processClip;
							ProcessClip processClip2 = m_curClip;
							processClip2.actionOnEnd = (Action<ProcessClip>)Delegate.Combine(processClip2.actionOnEnd, OnClipEndAction);
							break;
						}
						processClip.UnInit();
					}
					else
					{
						processClip.Skip();
						processClip.UnInit();
					}
				}
			}
			else
			{
				if (m_curAdapter != null || m_adapterList.Count != 0)
				{
					return;
				}
				while (m_endClipList.Count > 0)
				{
					ProcessClip processClip3 = m_endClipList.get_Item(0);
					m_endClipList.RemoveAt(0);
					processClip3.isInstant = BattleStaticVar.isSkippingBattlePerformance;
					processClip3.Init();
					if (processClip3.canStart)
					{
						m_curClip = processClip3;
						processClip3.Start();
						break;
					}
					processClip3.Skip();
					processClip3.UnInit();
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(ex.ToString());
			if (Singleton<BattleManager>.HasInstance)
			{
				Singleton<BattleManager>.Instance.ShowExceptionMsgBoxOnException();
			}
		}
	}

	public void Update(float p1)
	{
		if (m_curClip != null)
		{
			if (m_curClip.needStop)
			{
				m_curClip.End();
			}
			m_curClip.Update(p1);
		}
	}

	public void Clear()
	{
		m_cachedAdapterList.Clear();
		m_cachedProcessList.Clear();
		m_endClipList.Clear();
		while (m_topAdapter != null)
		{
			WrapProcessAdapter parent = m_topAdapter.parent;
			m_topAdapter.Release();
			m_topAdapter = parent;
		}
		for (int i = 0; i < m_adapterList.Count; i++)
		{
			m_adapterList.get_Item(i).Release();
		}
		m_adapterList.Clear();
		if (m_curAdapter != null)
		{
			m_curAdapter.Release();
			m_curAdapter = null;
		}
		for (int j = 0; j < m_clipList.Count; j++)
		{
			m_clipList.get_Item(j).UnInit();
		}
		m_clipList.Clear();
		if (m_curClip != null)
		{
			m_curClip.UnInit();
			m_curClip = null;
		}
		m_isPaused = false;
	}

	public void LogRunningProcess()
	{
		if (m_curClip != null)
		{
			LogProcessClip(m_curClip);
		}
	}

	private void LogProcessClip(ProcessClip p1)
	{
		if (p1 is SequenceProcessClip)
		{
			LogSequenceClip(p1 as SequenceProcessClip);
			return;
		}
		if (p1 is ParallelProcessClip)
		{
			LogParallelClip(p1 as ParallelProcessClip);
			return;
		}
		string format = ConfigDataUtils._0024thb(StringTableId.StringTableId_XFormat_X_Is_Executing);
		string name = p1.GetType().Name;
		TipWindowUITask.ShowTipWindow(string.Format(format, name));
		Debug.LogError($"无法结束的process:{name}");
	}

	private void LogSequenceClip(SequenceProcessClip p1)
	{
		if (p1.curProcess != null)
		{
			LogProcessClip(p1.curProcess);
		}
	}

	private void LogParallelClip(ParallelProcessClip p1)
	{
		for (int i = 0; i < p1.subProcessList.Count; i++)
		{
			LogProcessClip(p1.subProcessList.get_Item(i));
		}
	}
}
