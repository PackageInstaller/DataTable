using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.InsertionDialogue;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Lens.Gameplay.Story;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("播放剧情", 0)]
[Category("世界/通用/剧情")]
[Description("播放剧情")]
public class PlayStory : WorldFlowNode
{
	[Serializable]
	public class DisplayOptionSetting
	{
		[Name("显示选项自定义模式", 0)]
		[Tooltip("WhiteList模式即为选项在选项索引list中才显示，blackList模式则反之")]
		public StoryCallPlayParam.ECustomDisplayMode customMode;

		[Name("片段Id", 0)]
		[Tooltip("短Id,即story_text表中id删去剧情id")]
		public BBParameter<int> fragmentId;

		[Name("选项索引list", 0)]
		[Tooltip("从0开始")]
		public BBParameter<List<int>> optionIndexList;
	}

	[Name("剧情Id", 0)]
	public ValueInput<int> storyId;

	[Name("是否连续播放", 0)]
	private ValueInput<bool> m_IsContinuous;

	[Name("是否是左插对话", 0)]
	[GatherPortsCallback]
	public bool IsFreedomDialog;

	[Name("自定义对话选项显示模式", 0)]
	[Tooltip("是否需要自定义对话剧情显示选项,默认None时不自定义")]
	public StoryCallPlayParam.ECustomDisplayMode customDisplayMode;

	[Name("对话选项显示设置", 0)]
	[ShowIf("m_ShowCustomDisplayMode", 1, false)]
	public List<DisplayOptionSetting> displayOptionSettings;

	private FlowOutput m_DefaultOut;

	private FlowOutput m_FreedomDialogOut;

	private int m_Tag;

	private bool isPlaying;

	private Flow m_Flow;

	private ValueInput<bool> m_HideWorldItem;

	private ValueInput<List<EntityHandle>> m_NpcList;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnInput);
		AddFlowInput("停止播放", OnStopInput);
		storyId = AddValueInput<int>("storyId");
		m_DefaultOut = AddFlowOutput("播放完成");
		if (IsFreedomDialog)
		{
			m_FreedomDialogOut = AddFlowOutput("自由对话剧情播放结束");
		}
		else
		{
			m_IsContinuous = AddValueInput<bool>("是否连续播放").SetDefaultAndSerializedValue(v: false);
			m_HideWorldItem = AddValueInput<bool>("隐藏玩法物件").SetDefaultAndSerializedValue(v: false);
			m_NpcList = AddValueInput<List<EntityHandle>>("NPC列表（按顺序）");
		}
		AddValueOutput("结局Tag", () => m_Tag);
	}

	protected override void OnStop()
	{
		m_Tag = 0;
		if (isPlaying)
		{
			TrySetPlayalbeVisible(visible: true);
			AzurWorld.StoryMgr.Stop();
			isPlaying = false;
		}
		if (IsFreedomDialog)
		{
			AzurWorld.FreedomDialogMgr.UnregisterEvent(EFreedomDialogEvent.Stop, OnFreedomDialogFinish);
		}
	}

	private void OnInput(Flow f)
	{
		if (storyId.value < 0)
		{
			return;
		}
		m_Flow = f;
		if (IsFreedomDialog)
		{
			AzurWorld.FreedomDialogMgr.RegisterEvent(EFreedomDialogEvent.Stop, OnFreedomDialogFinish);
			isPlaying = InsertionDialogueHelper.PlayStoryLeftInsertionDialogue(storyId.value);
			return;
		}
		StoryCallPlayParam storyCallPlayParam = null;
		List<EntityHandle> list = m_NpcList?.value;
		bool flag = customDisplayMode != StoryCallPlayParam.ECustomDisplayMode.None && displayOptionSettings != null && displayOptionSettings.Count > 0;
		if (flag || list != null)
		{
			storyCallPlayParam = new StoryCallPlayParam
			{
				npcList = list
			};
			if (flag)
			{
				storyCallPlayParam.customMode = customDisplayMode;
				storyCallPlayParam.customDisplayFragmentOptionDic = new Dictionary<int, List<int>>();
				foreach (DisplayOptionSetting displayOptionSetting in displayOptionSettings)
				{
					int num = displayOptionSetting.fragmentId?.value ?? 0;
					if (num > 0)
					{
						List<int> list2 = AzurCollectionPool<List<int>, int>.Get();
						if (displayOptionSetting.optionIndexList?.value != null)
						{
							list2.AddRange(displayOptionSetting.optionIndexList.value);
						}
						storyCallPlayParam.customDisplayFragmentOptionDic.set_Item(num, list2);
					}
				}
			}
		}
		TrySetPlayalbeVisible(visible: false);
		StoryManager storyMgr = AzurWorld.StoryMgr;
		int value = storyId.value;
		bool isContinuous = m_IsContinuous?.value ?? false;
		StoryCallPlayParam param = storyCallPlayParam;
		storyMgr.PlayStory(value, OnStoryEnd, isContinuous, null, null, null, param);
		isPlaying = true;
	}

	private void OnStopInput(Flow f)
	{
		StopPlay();
	}

	private void OnStoryEnd(bool isOver, StoryRealEndCallbackParam param)
	{
		isPlaying = false;
		m_Tag = param.endParam.EndTag;
		if (!IsFreedomDialog)
		{
			TrySetPlayalbeVisible(visible: true);
			m_DefaultOut.Call(m_Flow);
		}
	}

	private void OnFreedomDialogFinish(EFreedomDialogEvent id, VarList args)
	{
		if (args.GetInt(0) == storyId.value)
		{
			AzurWorld.FreedomDialogMgr.UnregisterEvent(EFreedomDialogEvent.Stop, OnFreedomDialogFinish);
			m_FreedomDialogOut.Call(m_Flow);
		}
	}

	private void StopPlay()
	{
		if (!IsFreedomDialog)
		{
			TrySetPlayalbeVisible(visible: true);
			AzurWorld.StoryMgr.Stop();
		}
		else
		{
			AzurWorld.FreedomDialogMgr.StopFreedomDialog();
		}
		isPlaying = false;
		m_Tag = 0;
	}

	private void TrySetPlayalbeVisible(bool visible)
	{
		if (m_HideWorldItem != null && m_HideWorldItem.value)
		{
			AzurWorld.Instance.SetNodeVisible("[Node-Playable]", visible);
		}
	}
}
