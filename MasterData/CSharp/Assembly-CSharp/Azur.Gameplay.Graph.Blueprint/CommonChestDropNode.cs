using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.WorldPlayable;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;
using UnityEngine.Pool;

namespace Azur.Gameplay.Graph.Blueprint;

[Serializable]
[Name("通用玩法 掉落宝箱模块", 0)]
[Category("世界/玩法")]
[Description("根据历史最高分数和未领取奖励的分数段，创建对应tag的宝箱对象")]
public class CommonChestDropNode : BasePlayableFlowNode
{
	[Name("分数段宝箱Tag列表", 0)]
	[Tooltip("按分数段顺序配置对应的宝箱tag，index对应配置表playScore的下标")]
	public List<BBParameter<string>> dropChestTags;

	[Name("宝箱领奖索引黑板值参数Key", 0)]
	public BBParameter<string> chestBlackBoardParamKey;

	private CommonChestDrop m_Module;

	protected override void RegisterPorts()
	{
		base.RegisterPorts();
		AddFlowInput("初始化", OnInitInput);
	}

	protected override void OnStart()
	{
		base.OnStart();
		m_Module = GetOrAddModule<CommonChestDrop>();
	}

	protected override void OnStop()
	{
		base.OnStop();
		m_Module = null;
	}

	private void OnInitInput(Flow flow)
	{
		if (m_Module == null)
		{
			MJLog.LogError("玩法掉落宝箱节点 初始化失败: module为空, graph:{0}, graphTarget:{1}", graph?.name, graph?.graphTarget, ELogModule.Playable);
			return;
		}
		List<string> list = CollectionPool<List<string>, string>.Get();
		list.Clear();
		if (dropChestTags != null)
		{
			foreach (BBParameter<string> dropChestTag in dropChestTags)
			{
				if (dropChestTag != null && !string.IsNullOrEmpty(dropChestTag.value))
				{
					list.Add(dropChestTag.value);
				}
			}
		}
		CommonChestDropInitData initData = new CommonChestDropInitData
		{
			dropChestTags = list,
			chestBlackBoardParamKey = chestBlackBoardParamKey?.value
		};
		m_Module.Init(initData);
		list.Clear();
		CollectionPool<List<string>, string>.Release(list);
	}
}
