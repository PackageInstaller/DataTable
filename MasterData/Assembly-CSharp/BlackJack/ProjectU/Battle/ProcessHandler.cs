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

	public ProcessHandler(BattleBase _1)
	{
		m_battleInstance = _1;
		OnAdapterEndAction = OnAdapterEnd;
		OnClipEndAction = OnClipEnd;
	}

	public void AddEndClip(ProcessClip _1)
	{
		m_endClipList.Add(_1);
		if (m_curAdapter == null && m_adapterList.Count <= 0)
		{
			for (int i = 0; i < m_endClipList.Count; i++)
			{
				Start(m_endClipList.get_Item(i));
			}
			m_endClipList.Clear();
		}
	}

	public static void HandleProcessImmediately(ActionProcess _1)
	{
		ProcessClip processClip = ActionProcessFactory.CreateProcessClip(_1);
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

	public void HandleProcess(ActionProcess _1)
	{
		if (_1.Type == ProcessType.ProcessType_Replace && m_topAdapter != null && m_topAdapter.HasParentOf(ProcessType.ProcessType_SkillPipelineBegin) && _1 is ActionProcessReplace { m_playImmediatelyInSkillPipeline: false } actionProcessReplace)
		{
			BattleActorChar battleActorChar = (BattleActorChar)actionProcessReplace.m_replaceactor;
			if (!battleActorChar._0024ojC() && !battleActorChar._0024MFC())
			{
				m_replaceProcessList.Add(_1);
				return;
			}
		}
		ActionProcess _2;
		if (_1.Type == ProcessType.ProcessType_BlockBar)
		{
			HandleEnd();
		}
		else if (CheckSpecialProcess(_1, out _2))
		{
			HandleEnd();
			m_cachedProcessList.Add(_2);
			HandleEnd();
		}
		else
		{
			m_cachedProcessList.Add(_1);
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

	public bool BlockContains(List<ActionProcess> _1, ProcessType _1)
	{
		for (int i = 0; i < _1.Count; i++)
		{
			if (_1.get_Item(i).Type == _1)
			{
				return true;
			}
		}
		return false;
	}

	public bool BlockContains<T>(List<ActionProcess> _1)
	{
		for (int i = 0; i < _1.Count; i++)
		{
			if (_1.get_Item(i) is T)
			{
				return true;
			}
		}
		return false;
	}

	public T GetBlockAction<T>(List<ActionProcess> _1) where T : ActionProcess
	{
		for (int i = 0; i < _1.Count; i++)
		{
			if (_1.get_Item(i) is T)
			{
				return _1.get_Item(i) as T;
			}
		}
		return null;
	}

	private void HandleAdapter(ProcessAdapter _1)
	{
		BlockProcessAdapter blockProcessAdapter = _1 as BlockProcessAdapter;
		if (_1 is WrapProcessAdapter wrapProcessAdapter)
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
				CastSkillProcessAdapter castSkillProcessAdapter = _1 as CastSkillProcessAdapter;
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
					m_topAdapter.AddChild(_1);
				}
			}
			else
			{
				Start(_1);
			}
		}
	}

	private void AddSummonProcess(WrapProcessAdapter _1)
	{
		AddSummonWrapProcess(_1, ProcessType.ProcessType_SummonGroupStart);
		AddSummonWrapProcess(_1, ProcessType.ProcessType_SummonOnceStart);
	}

	private void AddSummonWrapProcess(WrapProcessAdapter _1, ProcessType _1)
	{
		_1.FindChildsWrapAdapter(_1, _1: false, m_tempWrapAdapterList);
		foreach (WrapProcessAdapter tempWrapAdapter in m_tempWrapAdapterList)
		{
			CastSkillProcessAdapter castSkillProcessAdapter = m_topAdapter.FindChildAdapterBeforeAdapter<CastSkillProcessAdapter>(tempWrapAdapter);
			if (castSkillProcessAdapter == null)
			{
				continue;
			}
			tempWrapAdapter.TransferActionProcessByProcessType(ProcessType.ProcessType_Summon, m_tempActionProcessList, _1: true);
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
				m_topAdapter.TransferActionProcessByProcessType(ProcessType.ProcessType_OnHit, m_tempActionProcessList, _1: true);
				m_topAdapter.TransferActionProcessByProcessType(ProcessType.ProcessType_Heal, m_tempActionProcessList, _1: true);
				blockProcessAdapter.AddProcess(m_tempActionProcessList);
				m_tempActionProcessList.Clear();
			}
		}
	}

	public void Start(ProcessAdapter _1)
	{
		if (_1 != null)
		{
			_1.actionOnFinished = OnAdapterEndAction;
			m_adapterList.Add(_1);
			if (m_curAdapter == null && !m_isPaused)
			{
				ProcessNextAdapter();
			}
		}
	}

	private void OnAdapterEnd(ProcessAdapter _1)
	{
		if (m_curAdapter != _1)
		{
			UnityEngine.Debug.LogWarning("Cannot End ProcessAdapter which is not Current Process ProcessAdapter. Please Remove it or Skip it:");
		}
		else
		{
			ProcessNextAdapter();
		}
	}

	private bool CheckSpecialProcess(ActionProcess _1, out ActionProcess _1)
	{
		_1 = _1;
		if (m_specialTypeList.ContainsForProcessType(_1.Type))
		{
			return true;
		}
		if (_1.Type == ProcessType.ProcessType_BufTriggerAnnounce)
		{
			ActionProcessBufTriggerAnnounce actionProcessBufTriggerAnnounce = _1 as ActionProcessBufTriggerAnnounce;
			if (ConfigDataLoader.Instance.NeedBufTriggerCastBehaviour(actionProcessBufTriggerAnnounce.m_triggerBufId))
			{
				_1 = new ActionProcessTriggerBuffCastSkill(actionProcessBufTriggerAnnounce);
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

	public ProcessAdapter CreateAdapter(List<ActionProcess> _1)
	{
		ProcessAdapter processAdapter = null;
		if (_1.Count > 0)
		{
			bool flag = _1.Count == 1;
			if (flag)
			{
				ActionProcess actionProcess = _1.get_Item(0);
				processAdapter = CreateAdapter(actionProcess);
			}
			if (processAdapter == null)
			{
				BlockProcessAdapter blockProcessAdapter = null;
				if (BlockContains(_1, ProcessType.ProcessType_Move))
				{
					blockProcessAdapter = Singleton<ClassPoolManager>.Instance.Fetch<MoveProcessAdapter>();
				}
				else if (BlockContains(_1, ProcessType.ProcessType_CastSkill))
				{
					blockProcessAdapter = ((GetBlockAction<ActionProcessTriggerBuffCastSkill>(_1) == null) ? Singleton<ClassPoolManager>.Instance.Fetch<CastSkillProcessAdapter>() : Singleton<ClassPoolManager>.Instance.Fetch<TriggerBuffCastSkillProcessAdapter>());
				}
				else if (!BlockContains(_1, ProcessType.ProcessType_CooperateAttack))
				{
					if (BlockContains<ActionProcessAttackBase>(_1))
					{
						blockProcessAdapter = Singleton<ClassPoolManager>.Instance.Fetch<NormalAttackProcessAdapter>();
					}
					else if (BlockContains(_1, ProcessType.ProcessType_ProcessInMainBattleScene))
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
					ActionProcessAttackBase blockAction = GetBlockAction<ActionProcessAttackBase>(_1);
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
				blockProcessAdapter?.Init(_1);
				processAdapter = blockProcessAdapter;
			}
		}
		if (processAdapter != null)
		{
			processAdapter.battleInstance = m_battleInstance;
		}
		return processAdapter;
	}

	public ProcessAdapter CreateAdapter(ActionProcess _1)
	{
		WrapProcessAdapter wrapProcessAdapter = null;
		switch (_1.Type)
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
		wrapProcessAdapter?.Init(_1);
		return wrapProcessAdapter;
	}

	public void Start(ProcessClip _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (m_isLocked)
		{
			_1.Release();
			return;
		}
		m_clipList.Add(_1);
		if (!isStart)
		{
			ProcessNext();
		}
	}

	public void Insert(ProcessClip _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (m_isLocked)
		{
			_1.Release();
			return;
		}
		m_clipList.Insert(0, _1);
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

	private void OnClipEnd(ProcessClip _1)
	{
		_1.UnInit();
		if (m_curClip != _1)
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

	public void Update(float _1)
	{
		if (m_curClip != null)
		{
			if (m_curClip.needStop)
			{
				m_curClip.End();
			}
			m_curClip.Update(_1);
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

	private void LogProcessClip(ProcessClip _1)
	{
		if (_1 is SequenceProcessClip)
		{
			LogSequenceClip(_1 as SequenceProcessClip);
			return;
		}
		if (_1 is ParallelProcessClip)
		{
			LogParallelClip(_1 as ParallelProcessClip);
			return;
		}
		string format = ConfigDataUtils._0024nGb(StringTableId.StringTableId_XFormat_X_Is_Executing);
		string name = _1.GetType().Name;
		TipWindowUITask.ShowTipWindow(string.Format(format, name));
		Debug.LogError($"无法结束的process:{name}");
	}

	private void LogSequenceClip(SequenceProcessClip _1)
	{
		if (_1.curProcess != null)
		{
			LogProcessClip(_1.curProcess);
		}
	}

	private void LogParallelClip(ParallelProcessClip _1)
	{
		for (int i = 0; i < _1.subProcessList.Count; i++)
		{
			LogProcessClip(_1.subProcessList.get_Item(i));
		}
	}
}
