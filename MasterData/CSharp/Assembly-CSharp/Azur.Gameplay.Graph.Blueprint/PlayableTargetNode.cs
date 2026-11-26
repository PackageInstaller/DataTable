using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Serializable]
[Color("87CEEB")]
[Name("【玩法通用UI】操作玩法挑战目标", 0)]
[Category("世界/玩法流程/通用UI")]
[Description("操作玩法挑战目标,包括显示、隐藏")]
public class PlayableTargetNode : BasePlayableFlowNode
{
	public enum ETargetDisplayType
	{
		MainChallengeTarget,
		SubChallengeTarget
	}

	[Serializable]
	public class PlayableCounterChallengeInitData
	{
		[Name("显示目标worldKey", 0)]
		public BBParameter<string> showMsgKey;

		[Name("挑战数量关联值", 0)]
		public BBParameter<int> bindParam;

		[Name("目标值", 0)]
		public BBParameter<int> targetValue;

		[Name("显示方式", 0)]
		public ETargetDisplayType displayType;

		[Name("达到目标值时显示失败", 0)]
		public BBParameter<bool> failWhenReachTarget;
	}

	[Name("挑战目标配置", 0)]
	public List<PlayableCounterChallengeInitData> initDatas = new List<PlayableCounterChallengeInitData>();

	[Name("显示重置玩法按钮", 0)]
	public BBParameter<bool> showResetPlayableBtn = false;

	[Name("禁用玩法停止自动隐藏挑战目标", 0)]
	public bool disableAutoHideWhenStop;

	protected override void RegisterPorts()
	{
		AddFlowInput("显示", OnShowInput);
		AddFlowInput("关闭", OnCloseInput);
	}

	private void OnShowInput(Flow f)
	{
		if (initDatas == null || initDatas.Count == 0)
		{
			return;
		}
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit == null)
		{
			MJLog.LogError("找不到对应玩法,玩法挑战目标节点只能用于玩法蓝图!", ELogModule.Playable);
			return;
		}
		PlayableTargetComponent playableTargetComponent = playableUnit.AddComponent<PlayableTargetComponent>();
		if (playableTargetComponent == null)
		{
			MJLog.LogError("玩法挑战目标组件创建失败,开启挑战目标失败", ELogModule.Playable);
			return;
		}
		bool flag = false;
		foreach (PlayableCounterChallengeInitData initData in initDatas)
		{
			if (initData.bindParam == null || initData.bindParam.isNull || initData.targetValue == null || initData.targetValue.isNull || initData.showMsgKey == null || initData.showMsgKey.isNull)
			{
				continue;
			}
			string text = initData.bindParam.name;
			if (!string.IsNullOrEmpty(text))
			{
				EItemGroup itemGroup = EItemGroup.Subordinate;
				if (initData.displayType == ETargetDisplayType.MainChallengeTarget)
				{
					itemGroup = EItemGroup.Main;
				}
				flag |= playableTargetComponent.AddCounterChallengeTargetItem(text, initData.targetValue.value, initData.showMsgKey.value, itemGroup, initData.failWhenReachTarget?.value ?? false);
			}
		}
		if (flag)
		{
			playableTargetComponent.SetDisableAutoHideWhenStop(disableAutoHideWhenStop);
			playableTargetComponent.OpenChallengeTarget(showResetPlayableBtn?.value ?? false);
		}
	}

	private void OnCloseInput(Flow f)
	{
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit == null)
		{
			MJLog.LogError("找不到对应玩法,玩法挑战目标节点只能用于玩法蓝图!", ELogModule.Playable);
		}
		else
		{
			playableUnit.GetComponent<PlayableTargetComponent>()?.CloseChallengeTarget();
		}
	}
}
