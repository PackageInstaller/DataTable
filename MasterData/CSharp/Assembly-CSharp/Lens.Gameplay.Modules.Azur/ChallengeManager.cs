using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.UI;
using Gameplay.Manager.UIManager;
using Lens.Framework;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;

namespace Lens.Gameplay.Modules.Azur;

public class ChallengeManager : BasePlay<EChallengeEvent>
{
	private readonly Dictionary<ChallengeMutexKey, ChallengeContext> m_Contexts = new Dictionary<ChallengeMutexKey, ChallengeContext>();

	private readonly List<ChallengeMutexKey> m_ContextStack = new List<ChallengeMutexKey>();

	private readonly Queue<ChallengeOperateHandle> m_PendingRelease = new Queue<ChallengeOperateHandle>();

	private readonly HashSet<ulong> m_PendingReleaseVersions = new HashSet<ulong>();

	private int m_PendingReleaseTimer;

	private static ulong s_ContextVersion;

	private bool m_ChallengePageOpenRequested;

	private bool m_ChallengeTaskHudActive;

	private bool m_UISuppressed;

	private bool m_ShownTimer;

	private int m_PageRequestVersion;

	private ChallengeContext CurrentContext
	{
		get
		{
			if (m_UISuppressed || m_ContextStack.Count <= 0)
			{
				return null;
			}
			return m_Contexts.get_Item(m_ContextStack.get_Item(m_ContextStack.Count - 1));
		}
	}

	public bool ShowResetKeyP => CurrentContext?.showResetKeyP ?? false;

	public int RepeatGuideId { get; private set; }

	protected override void OnCreate()
	{
		base.OnCreate();
		GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.CutWorldStart, OnCutWorldStart);
		RegisterRepeatGuideEvents();
	}

	protected override void OnDispose()
	{
		base.OnDispose();
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.CutWorldStart, OnCutWorldStart);
		UnregisterRepeatGuideEvents();
		CloseAllPage(immediately: true);
	}

	private void OnCutWorldStart(EGameFlowEvent id, VarList args)
	{
		CloseAllPage(immediately: true);
	}

	public bool HasMutexKey(ChallengeMutexKey key)
	{
		return m_Contexts.ContainsKey(key);
	}

	public ChallengeOperateHandle ShowChallengeTarget(ChallengeMutexKey key = default(ChallengeMutexKey), bool showTargetPage = true)
	{
		if (!m_Contexts.TryGetValue(key, out var value))
		{
			value = ClassManager.Get<ChallengeContext>();
			value.Init(key, ++s_ContextVersion, () =>
			{
				DetachContextUI(key);
			}, OnContextChanged);
			m_Contexts.Add(key, value);
		}
		if (CurrentContext != value)
		{
			CurrentContext?.Timer.StartTickAfterStartAnim();
			DetachCurrentUI();
		}
		m_ContextStack.Remove(key);
		m_ContextStack.Add(key);
		value.showTargetPage = showTargetPage;
		QueueEmptyContext(value);
		RefreshCurrentContext(immediately: false);
		return MakeHandle(value);
	}

	public ChallengeOperateHandle GetOperateHandle(ChallengeMutexKey key)
	{
		if (!m_Contexts.TryGetValue(key, out var value))
		{
			return default;
		}
		return MakeHandle(value);
	}

	private ChallengeOperateHandle MakeHandle(ChallengeContext context)
	{
		if (context != null)
		{
			return new ChallengeOperateHandle(context.Key, context.ContextVersion);
		}
		return default;
	}

	internal ChallengeContext FindContext(ChallengeMutexKey key, ulong version)
	{
		if (!m_Contexts.TryGetValue(key, out var value) || value.ContextVersion != version)
		{
			return null;
		}
		return value;
	}

	public ChallengeViewData GetCurrentViewData()
	{
		return new ChallengeViewData(MakeHandle(CurrentContext), CurrentContext);
	}

	public ChallengeTimeViewData GetCurrentTimeData()
	{
		return new ChallengeTimeViewData(MakeHandle(CurrentContext), CurrentContext?.Timer);
	}

	public IReadOnlyList<ChallengeItemDungeon> GetCurrentDungeonItems()
	{
		List<ChallengeItemDungeon> list = new List<ChallengeItemDungeon>();
		IReadOnlyList<ChallengeItem> readOnlyList = CurrentContext?.Items;
		if (readOnlyList != null)
		{
			foreach (ChallengeItem item2 in readOnlyList)
			{
				if (item2 is ChallengeItemDungeon item)
				{
					list.Add(item);
				}
			}
		}
		return list;
	}

	public bool CheckChallengeTargetUIOpened()
	{
		return UIManager.IsPageShowed(UIPageName.pageChallengeMain);
	}

	public bool HasActiveChallengeTargetContent()
	{
		return (CurrentContext?.Items.Count ?? 0) > 0;
	}

	public bool HasActiveChallengeContent()
	{
		ChallengeContext currentContext = CurrentContext;
		if (currentContext != null && currentContext.showTargetPage)
		{
			if (!HasActiveChallengeTargetContent())
			{
				return CurrentContext.Timer.Running;
			}
			return true;
		}
		return false;
	}

	public void CloseChallengeTarget(bool immediately = false, string mark = "", ChallengeMutexKey key = default(ChallengeMutexKey))
	{
		if (m_Contexts.TryGetValue(key, out var value))
		{
			CloseContext(key, value.ContextVersion, immediately, mark);
		}
	}

	internal void CloseContext(ChallengeMutexKey key, ulong version, bool immediately, string mark)
	{
		ChallengeContext challengeContext = FindContext(key, version);
		if (challengeContext != null)
		{
			bool flag = CurrentContext == challengeContext;
			if (flag)
			{
				DetachCurrentUI();
			}
			m_Contexts.Remove(key);
			m_ContextStack.Remove(key);
			ClassManager.Free(challengeContext);
			if (flag)
			{
				RefreshCurrentContext(immediately);
			}
		}
	}

	private void DetachContextUI(ChallengeMutexKey key)
	{
		ChallengeContext currentContext = CurrentContext;
		if (currentContext != null && currentContext.Key == key)
		{
			DetachCurrentUI(targetsOnly: true);
		}
	}

	private void DetachCurrentUI(bool targetsOnly = false)
	{
		m_UISuppressed = true;
		try
		{
			PageChallengeMain pageChallengeMain = UIManager.GetPage(UIPageName.pageChallengeMain) as PageChallengeMain;
			if (targetsOnly)
			{
				pageChallengeMain?.TargetModule?.DetachContext();
			}
			else
			{
				pageChallengeMain?.DetachContext();
			}
			EventAdapter<EWorldEvent>.instance.DispatchEvent(EWorldEvent.ChallengeTargetRefresh);
			EventAdapter<EWorldEvent>.instance.DispatchEvent(EWorldEvent.ChallengeTargetGroupRefresh);
			Dispatch(EChallengeEvent.ChallengeRefresh);
		}
		finally
		{
			m_UISuppressed = false;
		}
	}

	private void ReleaseEmptyContexts(float _)
	{
		m_PendingReleaseTimer = 0;
		int count = m_PendingRelease.Count;
		for (int i = 0; i < count; i++)
		{
			if (m_PendingRelease.Count <= 0)
			{
				break;
			}
			ChallengeOperateHandle challengeOperateHandle = m_PendingRelease.Dequeue();
			m_PendingReleaseVersions.Remove(challengeOperateHandle.Version);
			ChallengeContext challengeContext = FindContext(challengeOperateHandle.Key, challengeOperateHandle.Version);
			if (challengeContext != null && challengeContext.IsEmpty)
			{
				challengeOperateHandle.CloseChallengeTarget(immediately: false, "EmptyContext");
			}
		}
	}

	private void QueueEmptyContext(ChallengeContext context)
	{
		if (context.IsEmpty && m_PendingReleaseVersions.Add(context.ContextVersion))
		{
			m_PendingRelease.Enqueue(MakeHandle(context));
		}
		if (m_PendingRelease.Count > 0 && !TimerMgr.instance.Find(m_PendingReleaseTimer))
		{
			m_PendingReleaseTimer = TimerMgr.instance.Once(ReleaseEmptyContexts, 0f, "ChallengeManagerContextRelease");
		}
	}

	private void OnContextChanged(ChallengeContext context, bool timerChanged)
	{
		if (FindContext(context.Key, context.ContextVersion) == null)
		{
			return;
		}
		QueueEmptyContext(context);
		if (timerChanged && (CurrentContext != context || !context.showTargetPage))
		{
			context.Timer.StartTickAfterStartAnim();
		}
		if (CurrentContext != context)
		{
			return;
		}
		if (HasActiveChallengeContent())
		{
			EnsureTargetPage();
		}
		if (CurrentContext == context)
		{
			if (timerChanged)
			{
				RefreshTimer(contextChanged: false);
			}
			else
			{
				RefreshTargets();
			}
		}
	}

	private void RefreshCurrentContext(bool immediately)
	{
		ChallengeContext currentContext = CurrentContext;
		if (currentContext == null)
		{
			m_ShownTimer = false;
			CloseTargetPage(immediately);
			return;
		}
		if (!currentContext.showTargetPage)
		{
			currentContext.Timer.StartTickAfterStartAnim();
			CloseTargetPage(immediately: true);
		}
		else if (HasActiveChallengeContent())
		{
			EnsureTargetPage();
		}
		if (CurrentContext == currentContext)
		{
			RefreshTargets();
			if (CurrentContext == currentContext)
			{
				RefreshTimer(contextChanged: true);
			}
		}
	}

	private void RefreshTargets()
	{
		EventAdapter<EWorldEvent>.instance.DispatchEvent(EWorldEvent.ChallengeTargetRefresh);
		EventAdapter<EWorldEvent>.instance.DispatchEvent(EWorldEvent.ChallengeTargetGroupRefresh);
		Dispatch(EChallengeEvent.ChallengeRefresh);
	}

	private void RefreshTimer(bool contextChanged)
	{
		bool flag = CurrentContext?.Timer.IsShow ?? false;
		bool flag2 = flag != m_ShownTimer;
		m_ShownTimer = flag;
		if (contextChanged | flag2)
		{
			DispatchChallengeTaskHud(HasActiveChallengeContent());
		}
		EventAdapter<EWorldEvent> instance = EventAdapter<EWorldEvent>.instance;
		EWorldEvent eventEnum;
		if (contextChanged | flag2)
		{
			eventEnum = (flag ? EWorldEvent.ChallengeTimeLimitStart : EWorldEvent.ChallengeTimeLimitStop);
		}
		else
		{
			eventEnum = EWorldEvent.ChallengeTimeLimitRefresh;
		}
		instance.DispatchEvent(eventEnum);
	}

	private void EnsureTargetPage()
	{
		PageChallengeMain pageChallengeMain = UIManager.GetPage(UIPageName.pageChallengeMain) as PageChallengeMain;
		if ((pageChallengeMain != null && pageChallengeMain.isShowed) || m_ChallengePageOpenRequested)
		{
			if (pageChallengeMain != null && pageChallengeMain.isShowed && pageChallengeMain.IsClosing)
			{
				EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnChallengeTargetCloseStop);
			}
			if (!m_ChallengeTaskHudActive)
			{
				DispatchChallengeTaskHud(isAdd: true);
			}
		}
		else
		{
			if (UIManager.GetPage<PageMultipleTeam>("PageMultipleTeam") != null)
			{
				return;
			}
			m_ChallengePageOpenRequested = true;
			int requestVersion = ++m_PageRequestVersion;
			ExternalManager.DispatchEvent(EExternalEventType.ChallengeEnter);
			UIManager.Open(UIPageName.pageChallengeMain, null, (bool _) =>
			{
				if (requestVersion == m_PageRequestVersion)
				{
					m_ChallengePageOpenRequested = false;
					if (CurrentContext != null)
					{
						EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnChallengeTargetOpen);
					}
				}
			});
			DispatchChallengeTaskHud(isAdd: true);
		}
	}

	private void CloseTargetPage(bool immediately)
	{
		m_PageRequestVersion++;
		m_ChallengePageOpenRequested = false;
		ExternalManager.DispatchEvent(EExternalEventType.ChallengeExit);
		PageChallengeMain pageChallengeMain = UIManager.GetPage(UIPageName.pageChallengeMain) as PageChallengeMain;
		if ((pageChallengeMain == null || !pageChallengeMain.isShowed) | immediately)
		{
			UIManager.Close(UIPageName.pageChallengeMain);
			DispatchChallengeTaskHud(isAdd: false);
		}
		else if (!pageChallengeMain.IsClosing)
		{
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnChallengeTargetClose);
		}
		Dispatch(EChallengeEvent.ChallengeRefresh);
	}

	public void CloseEmptyTargetPage()
	{
		if (!HasActiveChallengeContent())
		{
			CloseTargetPage(immediately: true);
		}
	}

	private void DispatchChallengeTaskHud(bool isAdd)
	{
		_ = m_ChallengeTaskHudActive;
		m_ChallengeTaskHudActive = isAdd;
		VarList varList = VarList.Get();
		varList.AddInt(4);
		varList.AddBool(isAdd);
		EventAdapter<EMainCityEvents>.instance.Dispatch(EMainCityEvents.ChangeTaskHud, varList);
	}

	public void PlayStartAnim(ChallengeConst.EChallengeStartPageType type, bool isShowTopTip = false, int lastTime = 0)
	{
		PlayStartAnim(type, isShowTopTip, lastTime, null);
	}

	public void PlayStartAnim(ChallengeConst.EChallengeStartPageType type, bool isShowTopTip, int lastTime, Action onCountdownComplete, string countdownAudio = null, string startAudio = null)
	{
		if (type == ChallengeConst.EChallengeStartPageType.PhotoOfWumi)
		{
			UIManager.Open(UIPageName.pageChallenge_PhotoOfWumi);
			return;
		}
		UIManager.Open(UIPageName.pageChallengeStart, null, (bool res) =>
		{
			VarList varList = VarList.Get() < (int)type < isShowTopTip < lastTime;
			varList.AddObject(onCountdownComplete);
			varList.AddString(countdownAudio ?? string.Empty);
			varList.AddString(startAudio ?? string.Empty);
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.ChallengeStartAnim, varList);
		});
	}

	public void ShowChallengeSettle(bool suc, EChallengeSettleSource settleSource = EChallengeSettleSource.Playable)
	{
		if (settleSource == EChallengeSettleSource.PhotoOfWumi)
		{
			UIManager.Open(UIPageName.pageChallengeSuccess_PhotoOfWumi);
		}
		else if (!UIManager.IsPageShowed(UIPageName.pageChallengeSettle))
		{
			UIManager.Open(UIPageName.pageChallengeSettle, null, (bool res) =>
			{
				EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.ChallengeSettle, VarList.Get() < suc < (int)settleSource);
			});
		}
	}

	public void CloseAllPage(bool immediately = false)
	{
		DetachCurrentUI();
		foreach (ChallengeContext value in m_Contexts.Values)
		{
			ClassManager.Free(value);
		}
		m_Contexts.Clear();
		m_ContextStack.Clear();
		m_ShownTimer = false;
		TimerMgr.instance.Stop(m_PendingReleaseTimer);
		m_PendingReleaseTimer = 0;
		m_PendingRelease.Clear();
		m_PendingReleaseVersions.Clear();
		CloseTargetPage(immediately);
		if (immediately)
		{
			UIManager.Close(UIPageName.pageChallengeStart);
			UIManager.Close(UIPageName.pageChallengeSettle);
		}
	}

	public void CloseStartPage(bool immediately = false)
	{
		if (immediately)
		{
			UIManager.Close(UIPageName.pageChallengeStart);
		}
	}

	private void RegisterRepeatGuideEvents()
	{
		EventAdapter<EGuideEvents>.instance.RegisterEvent(EGuideEvents.RepeatGuidStart, OnRepeatGuidStart);
		EventAdapter<EGuideEvents>.instance.RegisterEvent(EGuideEvents.CancelRepeatGuide, OnCancelRepeatGuide);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnDungeonExit, OnDungeonExit);
	}

	private void UnregisterRepeatGuideEvents()
	{
		EventAdapter<EGuideEvents>.instance.UnregisterEvent(EGuideEvents.RepeatGuidStart, OnRepeatGuidStart);
		EventAdapter<EGuideEvents>.instance.UnregisterEvent(EGuideEvents.CancelRepeatGuide, OnCancelRepeatGuide);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnDungeonExit, OnDungeonExit);
	}

	private void OnDungeonExit(EWorldEvent id, VarList args)
	{
		RepeatGuideId = 0;
	}

	private void OnRepeatGuidStart(EGuideEvents id, VarList args)
	{
		RepeatGuideId = args.GetInt(0);
	}

	private void OnCancelRepeatGuide(EGuideEvents id, VarList args)
	{
		RepeatGuideId = 0;
	}
}
