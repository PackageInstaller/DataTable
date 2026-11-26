using System.Collections.Generic;
using Azur.Gameplay.World.ScreenUI;
using Azur.Gameplay.WorldPlayable;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.Azur.Interface;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine.Pool;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("玩法控制追踪icon", 0)]
[Color("93FB7A")]
[Category("世界/玩法流程")]
[Description("控制追踪icon追踪玩法子对象")]
public class PlayableControlEntityTips : BasePlayableObjNode
{
	[Name("显示时长", 0)]
	private ValueInput<float> m_Duration;

	[Name("标识id", 0)]
	private ValueInput<int> m_TipId;

	[Name("玩法停止时不停止显示", 0)]
	private ValueInput<bool> m_DisableAutoHideAtStop;

	private bool m_HasShown;

	protected override bool listenPlayableStopEvent => true;

	protected override void RegisterPorts()
	{
		AddFlowInput("显示", OnShowInput);
		AddFlowInput("隐藏", OnHideInput);
		m_Duration = AddValueInput<float>("显示时长");
		m_TipId = AddValueInput<int>("标识id");
		m_DisableAutoHideAtStop = AddValueInput<bool>("玩法停止时不停止显示");
	}

	protected override void OnPlayableStop(PlayableUnit playable)
	{
		ValueInput<bool> disableAutoHideAtStop = m_DisableAutoHideAtStop;
		if (disableAutoHideAtStop == null || !disableAutoHideAtStop.value)
		{
			HideEntityTips();
		}
	}

	protected override void OnStop()
	{
		if (m_HasShown)
		{
			HideEntityTips();
		}
		base.OnStop();
	}

	private void OnShowInput(Flow f)
	{
		ShowEntityTips();
	}

	private void OnHideInput(Flow f)
	{
		HideEntityTips();
	}

	private void ShowEntityTips()
	{
		float value = m_Duration.value;
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit == null || playableUnit.node == null)
		{
			return;
		}
		List<IPlayableObject> results = CollectionPool<List<IPlayableObject>, IPlayableObject>.Get();
		GetPlayableObjects(ref results);
		int cfgId = -1;
		ValueInput<int> tipId = m_TipId;
		if (tipId != null && tipId.value > 0)
		{
			cfgId = m_TipId.value;
		}
		foreach (IPlayableObject item in results)
		{
			if (item.TryGetWorldEntity(out var entityHandle))
			{
				AzurWorld.ScreenUIMgr.CreateScreenUI(entityHandle, ScreenUIDefine.EHideType.Time, value, cfgId);
				m_HasShown = true;
			}
		}
	}

	private void HideEntityTips()
	{
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit != null && playableUnit.node != null)
		{
			List<IPlayableObject> results = CollectionPool<List<IPlayableObject>, IPlayableObject>.Get();
			GetPlayableObjects(ref results);
			foreach (IPlayableObject item in results)
			{
				if (item.TryGetWorldEntity(out var entityHandle))
				{
					AzurWorld.ScreenUIMgr.ForceHideScreenUIByEntityId(entityHandle.entity.data.entityId);
				}
			}
		}
		m_HasShown = false;
	}
}
