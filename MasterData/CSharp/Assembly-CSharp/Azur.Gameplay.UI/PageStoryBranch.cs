using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.StatisticPoint;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Story;
using Lens.Gameplay.UI;
using UnityEngine;

namespace Azur.Gameplay.UI;

[CSPage("dialogBranchWindow_NewStory")]
public class PageStoryBranch : UIModule
{
	private const string MODULE_INTERACT = "module_interact";

	private UIBindingBinderWrap<ModuleCommonInteract> m_moduleInteract;

	public const string NAME = "dialogBranchWindow_NewStory";

	private List<InteractItemData> m_branchInteractItemDataList;

	private bool m_IsOpenBlendCustomDuration;

	private float m_OpenBlendDuration;

	private bool m_IsCloseBlendCustomDuration;

	private float m_CloseBlendDuration;

	private PageStoryBranchParams opt => options as PageStoryBranchParams;

	public float playSpeed { get; private set; }

	public override void BindComponent()
	{
		base.BindComponent();
		m_moduleInteract = new UIBindingBinderWrap<ModuleCommonInteract>("module_interact", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleInteract.Dispose();
	}

	private void ReleaseBranchInteractItemDataList()
	{
		if (m_branchInteractItemDataList != null && m_branchInteractItemDataList.Count != 0)
		{
			for (int i = 0; i < m_branchInteractItemDataList.Count; i++)
			{
				ClassManager.Free(m_branchInteractItemDataList.get_Item(i));
			}
			m_branchInteractItemDataList.Clear();
		}
	}

	public override void Created()
	{
		m_branchInteractItemDataList = new List<InteractItemData>();
	}

	public override void OnPreOpen()
	{
	}

	public override void OnOpen()
	{
	}

	public override void OnClose()
	{
		ReleaseBranchInteractItemDataList();
	}

	public void DoPreOpen()
	{
	}

	public void DoOpen()
	{
		InitPlaySpeed();
		SetPageActive(active: true);
		InitBranchButtons();
		_ = Application.isPlaying;
	}

	public void DoClose()
	{
		ReleaseBranchInteractItemDataList();
		SetPlaySpeed(1f, isReset: true);
	}

	public void SetPageActive(bool active)
	{
		gameObject.SetActive(active);
		m_moduleInteract.Value.SetVisible(active);
		m_moduleInteract.Value.SetEnbableInput(active);
	}

	public void SetPlaySpeed(float speed, bool isReset = false)
	{
		if (!Mathf.Approximately(speed, playSpeed) && !(speed <= 0f))
		{
			playSpeed = speed;
		}
	}

	public void SetUIPause(bool isPause)
	{
	}

	private void InitBranchButtons()
	{
		ReleaseBranchInteractItemDataList();
		List<InteractItemData> branchInteractItemDataList = m_branchInteractItemDataList;
		for (int i = 0; i < opt.textList.Count; i++)
		{
			StoryBranchOption storyBranchOption = opt.textList.get_Item(i);
			InteractItemData interactItemData = ClassManager.Get<InteractItemData>();
			interactItemData.txt_content = storyBranchOption.content;
			interactItemData.noReddot = true;
			interactItemData.isGray = storyBranchOption.isGreyed;
			interactItemData.bLock = storyBranchOption.isLocked;
			interactItemData.icon = GetIconPathByType(storyBranchOption.IconType);
			branchInteractItemDataList.Add(interactItemData);
		}
		m_moduleInteract.Value.setData(2, 0, branchInteractItemDataList, OnInteractClick);
	}

	private void OnInteractClick(int index)
	{
		if (index < 0 || index >= opt.textList.Count || !opt.textList.get_Item(index).isLocked)
		{
			OnSelectConfirm(opt.textList, index, opt.callback);
		}
	}

	private static string GetIconPathByType(EStoryIconType iconType)
	{
		if (iconType != EStoryIconType.Default && iconType == EStoryIconType.Jump)
		{
			return "Icon/Interact/tex_story_icon_go.png";
		}
		return "Icon/Interact/tex_story_icon_chat.png";
	}

	private void TriggerStatistic(int dialogID, int pageType, int optionsIndex)
	{
		int num = 1;
		TDStory data = TDBaseTable<TDStoryTable, TDStory, int>.GetData(opt.id);
		if (data != null)
		{
			int storyType = data.storyType;
			if (storyType == 1 || storyType == 2)
			{
				num = 2;
			}
		}
		AzurWorld.StatisticPointMgr.Dispatch(EStatisticPointEvent.EStoryTextOption, VarList.Get() < dialogID < pageType < optionsIndex < num);
	}

	private void InitPlaySpeed()
	{
		playSpeed = 1f;
		float currentStoryPlaySpeed = AzurWorld.StoryMgr.GetCurrentStoryPlaySpeed();
		SetPlaySpeed(currentStoryPlaySpeed);
	}

	private void OnSelectConfirm(List<StoryBranchOption> textList, int index, Action<int, int> callback)
	{
		if (index < 0)
		{
			index = 0;
		}
		else if (index >= textList.Count)
		{
			index = textList.Count - 1;
		}
		TriggerStatistic(opt.dialogID, opt.pageType, index);
		int nextId = textList.get_Item(index).nextId;
		int optionIndex = textList.get_Item(index).optionIndex;
		UIManager.GetPage<PageStory>(opt.pageName)?.CloseBranchModule(() =>
		{
			callback?.Invoke(optionIndex, nextId);
		});
	}
}
