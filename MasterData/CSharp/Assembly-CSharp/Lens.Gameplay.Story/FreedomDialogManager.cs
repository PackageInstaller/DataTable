using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Story;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;

namespace Lens.Gameplay.Story;

public class FreedomDialogManager : BasePlay<EFreedomDialogEvent>, IFreedomDialogManager
{
	private List<string> m_uiIgnoreCheckTmpList = new List<string> { "PageHomeDormRoleInteraction", "pageFishing" };

	private FreedomDialogGroup m_FreedomDialogGroup;

	private int m_freedomDialogConfigId;

	protected override void OnCreate()
	{
	}

	protected override void OnDispose()
	{
		StopFreedomDialog();
	}

	public void OnGameReconnected()
	{
		StopFreedomDialog();
	}

	public bool IsPlayFreedom()
	{
		return m_FreedomDialogGroup != null;
	}

	public bool IsPlayStoryFreedom()
	{
		if (m_FreedomDialogGroup != null)
		{
			return !m_FreedomDialogGroup.IsBattle();
		}
		return false;
	}

	public bool IsPlayBlockingFreedom()
	{
		if (m_FreedomDialogGroup != null)
		{
			return m_FreedomDialogGroup.IsBlockingUIStyle();
		}
		return false;
	}

	public bool PlayFreedomDialog(int freedomDialogConfigId, IExternalCallbackParam externalCbParam = null)
	{
		if (!CheckUIPlay())
		{
			externalCbParam?.OnPlayStart(succeed: true, freedomDialogConfigId);
			Dispatch(EFreedomDialogEvent.Stop, VarList.Get() < freedomDialogConfigId);
			externalCbParam?.OnPlayEnd(succeed: true, freedomDialogConfigId);
			return false;
		}
		if (m_FreedomDialogGroup != null)
		{
			StopFreedomDialog();
		}
		m_freedomDialogConfigId = freedomDialogConfigId;
		m_FreedomDialogGroup = ClassManager.Get<FreedomDialogGroup>();
		m_FreedomDialogGroup.Play(freedomDialogConfigId, PlayEnd, externalCbParam);
		UIManager.RegisterEvent(EUIStatus.Opened, OnPageOpened);
		Dispatch(EFreedomDialogEvent.Start, VarList.Get() < freedomDialogConfigId);
		return true;
	}

	public bool CheckFreedomDialogIsNew(int freedomDialogConfigId)
	{
		return TDStoryConvenientTable.HasStoryId(freedomDialogConfigId);
	}

	public bool TryPlayFreedomDialogStory(int storyId, int storyType, Action<bool, StoryRealEndCallbackParam> storyRealEndCallback = null, Action<StoryReturnParam> sectionBeginCb = null, Action<StoryReturnParam> sectionEndCb = null)
	{
		StopFreedomDialog(skipAnim: true);
		if (!CheckFreedomDialogIsNew(storyId))
		{
			return false;
		}
		if (storyType != 2)
		{
			return false;
		}
		StoryRealEndCallbackParam realEndCallbackParam = new StoryRealEndCallbackParam
		{
			stopTag = 0,
			endParam = new StoryReturnParam()
		};
		FreedomDialogStoryCallbackParam freedomDialogStoryCallbackParam = ClassManager.Get<FreedomDialogStoryCallbackParam>();
		freedomDialogStoryCallbackParam.Initialize(realEndCallbackParam, storyRealEndCallback, sectionBeginCb, sectionEndCb);
		PlayFreedomDialog(storyId, freedomDialogStoryCallbackParam);
		return true;
	}

	public bool StopFreedomDialog(int freedomDialogueConfigId, bool skipAnim = false)
	{
		if (m_freedomDialogConfigId != freedomDialogueConfigId)
		{
			return false;
		}
		return StopFreedomDialog(skipAnim);
	}

	public bool StopFreedomDialog(bool skipAnim = false)
	{
		FreedomDialogGroup freedomDialogGroup = m_FreedomDialogGroup;
		if (freedomDialogGroup == null)
		{
			return true;
		}
		int freedomDialogConfigId = m_freedomDialogConfigId;
		m_FreedomDialogGroup = null;
		m_freedomDialogConfigId = 0;
		UIManager.UnregisterEvent(EUIStatus.Opened, OnPageOpened);
		try
		{
			freedomDialogGroup.Stop(skipAnim);
		}
		finally
		{
			try
			{
				ClassManager.Free(freedomDialogGroup);
			}
			finally
			{
				Dispatch(EFreedomDialogEvent.Stop, VarList.Get() < freedomDialogConfigId);
			}
		}
		return true;
	}

	private void OnPageOpened(EUIStatus status, VarList args)
	{
		if (status == EUIStatus.Opened)
		{
			string text = args.GetString(0);
			if (!(text == "dialogFreedomWindow_NewStory") && !UIManager.GetPageConfig(text).control.controlMove)
			{
				StopFreedomDialog();
			}
		}
	}

	private void PlayEnd(bool isSuccess)
	{
		StopFreedomDialog();
	}

	private bool CheckUIPlay()
	{
		Page showedTopPage = UIManager.GetShowedTopPage(EUIGroup.Stack);
		if (showedTopPage != null && !showedTopPage.config.control.controlMove && !m_uiIgnoreCheckTmpList.Contains(showedTopPage.name))
		{
			return false;
		}
		showedTopPage = UIManager.GetShowedTopPage(EUIGroup.Freedom);
		if (showedTopPage != null && !showedTopPage.config.control.controlMove && !m_uiIgnoreCheckTmpList.Contains(showedTopPage.name))
		{
			return false;
		}
		return true;
	}
}
