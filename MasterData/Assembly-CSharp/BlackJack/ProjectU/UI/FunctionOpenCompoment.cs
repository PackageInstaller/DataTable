using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Guide;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FunctionOpenCompoment : MonoBehaviour
{
	[SerializeField]
	[Header("功能按钮id")]
	private int m_configId;

	[SerializeField]
	[Header("强制隐藏")]
	private bool m_forceHide;

	private CommonUIStateController m_uiStateCtrl;

	private Button m_uiButton;

	private bool m_isNewFuncPanelOpened;

	private GameFunctionType m_functionType;

	private int m_guideGroupId;

	private bool m_isUnLock;

	private FunctionLockType m_functionLockType = FunctionLockType.FunctionLockType_UIStateLock;

	private bool m_isLoaded;

	public GameFunctionType functionType
	{
		get
		{
			LoadConfig();
			return m_functionType;
		}
	}

	public bool IsUnLock()
	{
		LoadConfig();
		return m_isUnLock;
	}

	private void Awake()
	{
		LoadConfig();
		if (m_uiStateCtrl == null)
		{
			m_uiStateCtrl = GetComponent<CommonUIStateController>();
		}
		if (m_uiButton == null)
		{
			m_uiButton = GetComponent<Button>();
		}
		if (m_guideGroupId > 0)
		{
			Singleton<EventManager>.Instance._0024QNb<GameFunctionType>(EventID.FuncOpenShowEnd, OnFuncOpenShowEnd);
			Singleton<EventManager>.Instance._0024QNb<int>(EventID.GuideStepGroupSendComplete, OnGuideStepGroupSendComplete);
		}
	}

	private void OnDestroy()
	{
		if (m_guideGroupId > 0)
		{
			Singleton<EventManager>.Instance._0024tNb<GameFunctionType>(EventID.FuncOpenShowEnd, OnFuncOpenShowEnd);
			Singleton<EventManager>.Instance._0024tNb<int>(EventID.GuideStepGroupSendComplete, OnGuideStepGroupSendComplete);
		}
	}

	private void OnGuideStepGroupSendComplete(int _1)
	{
		LoadConfig();
		if (_1 == m_guideGroupId)
		{
			m_isNewFuncPanelOpened = true;
			RefreshUI();
		}
	}

	private void OnFuncOpenShowEnd(GameFunctionType _1)
	{
		LoadConfig();
		if (_1 == m_functionType)
		{
			m_isNewFuncPanelOpened = true;
			RefreshUI();
		}
	}

	public void RefreshUI()
	{
		LoadConfig();
		int  = 0;
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		bool flag = !m_forceHide && projectUPlayerContext.GamePlayer._0024bUD(m_functionType, out );
		flag &= CheckOtherCondition();
		bool flag2 = false;
		if (m_guideGroupId > 0 && !Singleton<GuideManager>.Instance.CheckStepGroupComplete(m_guideGroupId, _1: false))
		{
			flag2 = Singleton<GuideManager>.Instance.CheckStepGroupCondition(m_guideGroupId);
		}
		if (m_guideGroupId > 0)
		{
			if (m_functionType == GameFunctionType.GameFunctionType_CampToWorldMap && (!flag2 || m_isNewFuncPanelOpened) && !flag)
			{
				Debug.Log("[FuncOpen] CampToWorldMap Not Open");
			}
			SetUnlockState(flag && (!flag2 || m_isNewFuncPanelOpened));
		}
		else
		{
			SetUnlockState(flag);
		}
	}

	private void SetUnlockState(bool _1)
	{
		m_isUnLock = _1;
		switch (m_functionLockType)
		{
		case FunctionLockType.FunctionLockType_UIStateLock:
			if (m_uiStateCtrl != null && m_uiStateCtrl.GetUIStateDescByName("Unlock") != null)
			{
				m_uiStateCtrl.SetToUIStateExtra(_1 ? "Unlock" : "Lock");
			}
			break;
		case FunctionLockType.FunctionLockType_Hide:
			gameObject.SetActiveSafely(_1);
			break;
		}
	}

	private bool CheckOtherCondition()
	{
		return UIUtility.CheckFunOtherCond(Enum.IsDefined(typeof(GameFunctionType), m_functionType) ? m_functionType : GameFunctionType.GameFunctionType_None);
	}

	private void LoadConfig()
	{
		if (!m_isLoaded)
		{
			ConfigDataFunctionOpenComponent configDataFunctionOpenComponent = ConfigDataLoader.Instance.GetConfigDataFunctionOpenComponent(m_configId);
			if (configDataFunctionOpenComponent != null)
			{
				m_isLoaded = true;
				m_functionType = configDataFunctionOpenComponent.GameFunctionType;
				m_isUnLock = configDataFunctionOpenComponent.IsUnlock;
				m_guideGroupId = configDataFunctionOpenComponent.GuideGroupId;
				m_functionLockType = configDataFunctionOpenComponent.LockType;
			}
		}
	}
}
