using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.WorldPlayable;
using Azur.Gameplay.WorldPlayable.ChallengeGroupTool;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Serializable]
[Color("FBFF88")]
[Name("通用玩法 挑战目标组工具", 0)]
[Category("世界/玩法")]
[Description("按目标阶段显示/隐藏配置Tag对象，并同步显示多条挑战目标UI")]
public class PlayableChallengeGroupToolMainNode : BasePlayableFlowNode
{
	[Serializable]
	public class TarChild
	{
		[Name("Tag", 0)]
		public BBParameter<string> targetSpawnerTag;

		[Name("words配表Key", 0)]
		public BBParameter<string> StringKey;

		[Name("需满足数量", 0)]
		public BBParameter<int> MaxNum;

		[Name("起始数量", 0)]
		public BBParameter<int> StartNum;

		[Name("显示组", 0)]
		public BBParameter<EItemGroup> itemGroup;

		[Name("玩法指示器数据", 0)]
		public BBParameter<PlayableIndicatorData> indicateData;
	}

	[Serializable]
	public class TarParam
	{
		[Name("端口名称", 0)]
		public string portName;

		[Name("挑战目标Key", 0)]
		public BBParameter<string> challengeTargetKey;

		[Name("TarChild列表", 0)]
		public List<TarChild> children = new List<TarChild>();
	}

	[Name("目标数量", 0)]
	[SerializeField]
	[ExposeField]
	[GatherPortsCallback]
	public int targetCount = 1;

	[Name("目标UI显示模式", 0)]
	[SerializeField]
	[ExposeField]
	public EChallengeTargetUIMode uiMode;

	[Name("目标标题Key（仅任务模式）", 0)]
	[SerializeField]
	[ExposeField]
	public BBParameter<string> targetTitleKey;

	[Name("隐藏原因", 0)]
	public EEntityHideSource hideReason = EEntityHideSource.BluePrintCommon;

	[Name("目标组配置", 0)]
	public List<TarParam> targetParams = new List<TarParam>();

	private PlayableChallengeToolComponent m_Module;

	protected override void RegisterPorts()
	{
		base.RegisterPorts();
		AddFlowInput("初始化", OnInitInput);
		for (int i = 0; i < targetCount; i++)
		{
			int index = i;
			string iD = "目标" + (index + 1);
			string targetPortName = GetTargetPortName(index);
			AddFlowInput(targetPortName, (Flow flow) =>
			{
				OnTargetInput(index, flow);
			}, iD);
		}
		AddFlowInput("关闭全部目标", OnCloseAllInput);
		AddFlowInput("隐藏当前目标UI", OnHideCurrentTargetUIInput);
	}

	protected override void OnStart()
	{
		base.OnStart();
		m_Module = GetOrAddChallengeGroupTool();
		if (m_Module == null)
		{
			MJLog.LogError("[挑战目标组工具] 模块创建失败", ELogModule.Playable);
		}
	}

	protected override void OnStop()
	{
		m_Module = null;
		base.OnStop();
	}

	private void OnInitInput(Flow flow)
	{
		if (m_Module == null)
		{
			m_Module = GetOrAddChallengeGroupTool();
		}
		if (m_Module != null)
		{
			PlayableChallengeGroupToolInitData initData = BuildInitData();
			m_Module.Init(initData);
		}
	}

	private void OnTargetInput(int index, Flow flow)
	{
		if (m_Module != null)
		{
			m_Module.StartTarget(index);
		}
	}

	private void OnCloseAllInput(Flow flow)
	{
		if (m_Module != null)
		{
			m_Module.CloseAllTargets();
		}
	}

	private void OnHideCurrentTargetUIInput(Flow flow)
	{
		if (m_Module != null)
		{
			m_Module.HideCurrentTargetUI();
		}
	}

	private PlayableChallengeGroupToolInitData BuildInitData()
	{
		EnsureTargetParamCount();
		PlayableChallengeGroupToolInitData playableChallengeGroupToolInitData = new PlayableChallengeGroupToolInitData();
		playableChallengeGroupToolInitData.playableUnit = Playable;
		playableChallengeGroupToolInitData.hideReason = hideReason;
		playableChallengeGroupToolInitData.uiMode = uiMode;
		playableChallengeGroupToolInitData.targetTitleKey = GetStringValue(targetTitleKey);
		playableChallengeGroupToolInitData.isDungeonPlayable = AzurWorld.DungeonMgr != null && AzurWorld.DungeonMgr.CheckIsDungeonScene();
		for (int i = 0; i < targetCount; i++)
		{
			TarParam tarParam = targetParams.get_Item(i);
			TargetData targetData = new TargetData();
			targetData.challengeTargetKey = GetStringValue(tarParam.challengeTargetKey);
			if (tarParam.children != null)
			{
				for (int j = 0; j < tarParam.children.Count; j++)
				{
					TarChild tarChild = tarParam.children.get_Item(j);
					if (tarChild != null)
					{
						TarChildData tarChildData = new TarChildData();
						tarChildData.tag = GetStringValue(tarChild.targetSpawnerTag);
						tarChildData.targetWordsKey = GetStringValue(tarChild.StringKey);
						tarChildData.maxNum = GetIntValue(tarChild.MaxNum);
						tarChildData.startNum = GetIntValue(tarChild.StartNum);
						tarChildData.itemGroup = ((tarChild.itemGroup != null) ? tarChild.itemGroup.value : EItemGroup.Main);
						tarChildData.indicatorData = ((tarChild.indicateData != null) ? tarChild.indicateData.value : default(PlayableIndicatorData));
						if (uiMode != EChallengeTargetUIMode.Default)
						{
							tarChildData.maxNum = 0;
							tarChildData.startNum = 0;
						}
						targetData.children.Add(tarChildData);
					}
				}
			}
			playableChallengeGroupToolInitData.targets.Add(targetData);
		}
		return playableChallengeGroupToolInitData;
	}

	private void EnsureTargetParamCount()
	{
		if (targetParams == null)
		{
			targetParams = new List<TarParam>();
		}
		while (targetParams.Count < targetCount)
		{
			targetParams.Add(new TarParam());
		}
	}

	private string GetTargetPortName(int index)
	{
		string result = "目标" + (index + 1);
		if (targetParams == null || index >= targetParams.Count)
		{
			return result;
		}
		TarParam tarParam = targetParams.get_Item(index);
		if (tarParam == null || string.IsNullOrEmpty(tarParam.portName))
		{
			return result;
		}
		return tarParam.portName;
	}

	private string GetStringValue(BBParameter<string> param)
	{
		if (param == null || param.isNull)
		{
			return string.Empty;
		}
		return param.value;
	}

	private int GetIntValue(BBParameter<int> param)
	{
		if (param == null || param.isNull)
		{
			return 0;
		}
		return param.value;
	}

	private PlayableChallengeToolComponent GetOrAddChallengeGroupTool()
	{
		PlayableUnit playable = Playable;
		if (playable == null)
		{
			MJLog.LogError("[挑战目标组工具] 获取Playable失败", ELogModule.Playable);
			return null;
		}
		PlayableChallengeToolComponent playableChallengeToolComponent = playable.GetComponent<PlayableChallengeToolComponent>();
		if (playableChallengeToolComponent == null)
		{
			playableChallengeToolComponent = playable.AddComponent<PlayableChallengeToolComponent>();
		}
		return playableChallengeToolComponent;
	}
}
