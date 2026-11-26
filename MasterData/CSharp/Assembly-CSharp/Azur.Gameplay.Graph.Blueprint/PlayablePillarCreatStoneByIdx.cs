using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.WorldPlayable;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.Azur.Interface;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Serializable]
[Name("按序号显示隐藏石柱", 0)]
[Category("世界/玩法")]
[Description("按序号显示隐藏石柱")]
public class PlayablePillarCreatStoneByIdx : BasePlayableFlowNode
{
	[Name("当前尝试石柱序号", 0)]
	[Description("从1开始，对应stone1/stone2/stone3/stone4")]
	public BBParameter<int> TryIdx;

	private FlowOutput m_Out;

	private ValueInput<bool> m_show;

	protected override void RegisterPorts()
	{
		base.RegisterPorts();
		AddFlowInput("", OnCreateInput);
		m_Out = AddFlowOutput("完成");
		m_show = AddValueInput<bool>("显示");
	}

	private void OnCreateInput(Flow flow)
	{
		SetStoneVisibleByIdx(TryIdx?.value ?? (-1), m_show?.value ?? true);
		m_Out?.Call(flow);
	}

	private void SetStoneVisibleByIdx(int tryIdx, bool visible)
	{
		if (tryIdx <= 0)
		{
			return;
		}
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit == null)
		{
			MJLog.LogError("[石柱顺序解谜] 设置石柱显隐失败，PlayableUnit为空", ELogModule.Playable);
			return;
		}
		string text = $"stone{tryIdx}";
		List<PlayableObjectBase> resultList = new List<PlayableObjectBase>();
		if (playableUnit.TryGetPlayableObjects(text, ref resultList) && resultList.Count != 0)
		{
			for (int i = 0; i < resultList.Count; i++)
			{
				SetStoneVisible(resultList.get_Item(i), visible);
			}
		}
	}

	private static void SetStoneVisible(IPlayableObject stoneObj, bool visible)
	{
		if (stoneObj is PlayableObject playableObject)
		{
			playableObject.SetVisible(visible, EEntityHideSource.PlayablePreloadHide);
			if (playableObject.TryGetWorldEntity(out var entityHandle) && entityHandle?.entity != null)
			{
				GameObject gameObject = entityHandle.entity.transform.GetRawTransform()?.gameObject;
				if (gameObject != null)
				{
					gameObject.SetActive(visible);
				}
			}
		}
		else
		{
			if (!(stoneObj is PlayableObjectBase playableObject2))
			{
				return;
			}
			playableObject2.SetVisible(visible, EEntityHideSource.PlayablePreloadHide);
			if (playableObject2.TryGetWorldEntity(out var entityHandle2) && entityHandle2?.entity != null)
			{
				GameObject gameObject2 = entityHandle2.entity.transform.GetRawTransform()?.gameObject;
				if (gameObject2 != null)
				{
					gameObject2.SetActive(visible);
				}
			}
			if (playableObject2.TryGetWorldInstance(out var worldInstance) && worldInstance != null)
			{
				worldInstance.SetLogicActive(visible);
				worldInstance.SetViewActive(visible);
				worldInstance.gameObject.SetActive(visible);
			}
		}
	}
}
