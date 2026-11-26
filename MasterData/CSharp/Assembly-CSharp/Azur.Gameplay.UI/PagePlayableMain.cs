using System;
using Azur.Gameplay.WorldPlayable;
using UnityEngine;

namespace Azur.Gameplay.UI;

[CSPage("pagePlayableMain")]
public class PagePlayableMain : Page, IEscSystem, IUISystem
{
	protected const string TRANS_SEGMENT_REWARDS = "trans_segmentRewards";

	protected const string TRANS_TIMER = "trans_timer";

	protected const string TRANS_COUNTER = "trans_counter";

	protected const string TRANS_CHALLENGE_START = "trans_challengeStart";

	protected const string TRANS_CHALLENGE_RESULT = "trans_challengeResult";

	protected const string TRANS_POPUP_TEXT = "trans_popupText";

	protected const string TRANS_SKIP_TIP = "trans_skipTip";

	protected const string TRANS_SCOREBOARD = "trans_scoreboard";

	protected const string TRANS_COMMON_SETTLE = "trans_commonSettle";

	protected const string TRANS_EFFECT = "trans_Effect";

	protected RectTransform m_transSegmentRewards;

	protected RectTransform m_transTimer;

	protected RectTransform m_transCounter;

	protected RectTransform m_transChallengeStart;

	protected RectTransform m_transChallengeResult;

	protected RectTransform m_transPopupText;

	protected RectTransform m_transSkipTip;

	protected RectTransform m_transScoreboard;

	protected RectTransform m_transCommonSettle;

	protected RectTransform m_transEffect;

	private int m_ModuleFlagBITCount;

	public override void BindComponent()
	{
		base.BindComponent();
		m_transSegmentRewards = bind.GetComponent<RectTransform>("trans_segmentRewards");
		m_transTimer = bind.GetComponent<RectTransform>("trans_timer");
		m_transCounter = bind.GetComponent<RectTransform>("trans_counter");
		m_transChallengeStart = bind.GetComponent<RectTransform>("trans_challengeStart");
		m_transChallengeResult = bind.GetComponent<RectTransform>("trans_challengeResult");
		m_transPopupText = bind.GetComponent<RectTransform>("trans_popupText");
		m_transSkipTip = bind.GetComponent<RectTransform>("trans_skipTip");
		m_transScoreboard = bind.GetComponent<RectTransform>("trans_scoreboard");
		m_transCommonSettle = bind.GetComponent<RectTransform>("trans_commonSettle");
		m_transEffect = bind.GetComponent<RectTransform>("trans_Effect");
	}

	public override void Created()
	{
		Array values = Enum.GetValues(typeof(EPlayableUIModule));
		m_ModuleFlagBITCount = values.Length;
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		RegisterAllModules();
	}

	public override void OnOpen()
	{
		base.OnOpen();
	}

	public override void OnClose()
	{
		moduleCtrl.CloseAllSubModules();
		base.OnClose();
	}

	private void RegisterAllModules()
	{
		InitSubModules();
		moduleCtrl.Init();
		moduleCtrl.isDestroyImm = true;
		moduleCtrl.InitSubModules(0);
		moduleCtrl.AddSubModule(1, "moduleMainPlayableTimer", m_transTimer, typeof(ModuleMainPlayableTimer));
		moduleCtrl.AddSubModule(2, "moduleMainPlayableCounter", m_transCounter, typeof(ModuleMainPlayableCounter));
		moduleCtrl.AddSubModule(4, "moduleMainPlayableChallengeStart", m_transChallengeStart, typeof(ModuleMainPlayableChallengeStart));
		moduleCtrl.AddSubModule(8, "moduleMainPlayableChallengeResult", m_transChallengeResult, typeof(ModuleMainPlayableChallengeResult));
		moduleCtrl.AddSubModule(16, "modulePlayablePopupText", m_transPopupText, typeof(ModulePlayablePopupText));
		moduleCtrl.AddSubModule(32, "moduleMainPlayableSkipTip", m_transSkipTip, typeof(ModuleMainPlayableSkipTip));
		moduleCtrl.AddSubModule(64, "moduleMainPlayableScoreboard", m_transScoreboard, typeof(ModuleMainPlayableScoreboard));
		moduleCtrl.AddSubModule(128, "moduleMainPlayableCommonSettle", m_transCommonSettle, typeof(ModuleMainPlayableCommonSettle));
		moduleCtrl.AddSubModule(256, "moduleMainPlayableSegmentRewards", m_transSegmentRewards, typeof(ModuleMainPlayableSegmentRewards));
		moduleCtrl.AddSubModule(512, "modulePlayableEffect", m_transEffect, typeof(ModuleMainPlayableEffect));
	}

	public void OpenModulesByFlag(EPlayableUIModule flags, Action onAllLoaded = null, bool isForceSync = false)
	{
		int num = (int)flags;
		if (moduleCtrl.curState == num)
		{
			onAllLoaded?.Invoke();
			return;
		}
		if (onAllLoaded == null)
		{
			moduleCtrl.OpenSubModulesByIndex(num, null, isForceSync);
			return;
		}
		bool callbackFired = false;
		moduleCtrl.OpenSubModulesByIndex(num, WrappedCallback, isForceSync);
		WrappedCallback();
		void WrappedCallback()
		{
			if (!callbackFired && AreAllModulesLoaded(flags))
			{
				callbackFired = true;
				onAllLoaded();
			}
		}
	}

	public T GetPlayableModule<T>(string moduleName) where T : class
	{
		return moduleCtrl.GetSubModule(moduleName)?.script as T;
	}

	public UIModule GetModuleRaw(string moduleName)
	{
		return moduleCtrl.GetSubModule(moduleName)?.script;
	}

	public T GetPlayableModule<T>(EPlayableUIModule flag) where T : class
	{
		string moduleName = GetModuleName(flag);
		if (moduleName == null)
		{
			return null;
		}
		return moduleCtrl.GetSubModule(moduleName)?.script as T;
	}

	public bool IsModuleLoaded(EPlayableUIModule flag)
	{
		string moduleName = GetModuleName(flag);
		if (moduleName == null)
		{
			return false;
		}
		UISubModule subModule = moduleCtrl.GetSubModule(moduleName);
		if (subModule != null)
		{
			return subModule.script != null;
		}
		return false;
	}

	public void CloseModuleByFlag(EPlayableUIModule flag)
	{
		string moduleName = GetModuleName(flag);
		if (moduleName != null)
		{
			moduleCtrl.CloseSubModule(moduleName, moduleCtrl.isDestroyImm);
		}
	}

	private bool AreAllModulesLoaded(EPlayableUIModule flags)
	{
		for (int i = 0; i < m_ModuleFlagBITCount; i++)
		{
			EPlayableUIModule ePlayableUIModule = (EPlayableUIModule)(1 << i);
			if ((flags & ePlayableUIModule) != 0 && !IsModuleLoaded(ePlayableUIModule))
			{
				return false;
			}
		}
		return true;
	}

	private string GetModuleName(EPlayableUIModule flag)
	{
		return flag switch
		{
			EPlayableUIModule.Timer => "moduleMainPlayableTimer", 
			EPlayableUIModule.Counter => "moduleMainPlayableCounter", 
			EPlayableUIModule.ChallengeStart => "moduleMainPlayableChallengeStart", 
			EPlayableUIModule.ChallengeResult => "moduleMainPlayableChallengeResult", 
			EPlayableUIModule.PopupText => "modulePlayablePopupText", 
			EPlayableUIModule.SkipTip => "moduleMainPlayableSkipTip", 
			EPlayableUIModule.Scoreboard => "moduleMainPlayableScoreboard", 
			EPlayableUIModule.CommonSettle => "moduleMainPlayableCommonSettle", 
			EPlayableUIModule.SegmentRewards => "moduleMainPlayableSegmentRewards", 
			EPlayableUIModule.Effect => "modulePlayableEffect", 
			_ => null, 
		};
	}

	public void OnEsc()
	{
		UIManager.TryTriggerSystemEsc(UIManager.GetPreTopPage(EUIGroup.Stack));
	}
}
