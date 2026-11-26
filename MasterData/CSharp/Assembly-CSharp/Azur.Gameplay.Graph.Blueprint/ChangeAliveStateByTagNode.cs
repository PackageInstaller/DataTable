using System.Collections.Generic;
using Azur.Gameplay.WorldPlayable;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.Azur.Playable;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;
using UnityEngine.Pool;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("根据Tag创建或删除", 0)]
[Color("93FB7A")]
[Category("世界/玩法流程")]
[Description("根据Tag创建或删除")]
public class ChangeAliveStateByTagNode : BasePlayableFlowNode
{
	[SerializeField]
	protected string m_Tag;

	private FlowInput m_CreateInput;

	private FlowInput m_RemoveInput;

	private FlowOutput m_FlowOutput;

	private ValueInput<bool> m_AddDistributeAoiWhenCreate;

	protected override void RegisterPorts()
	{
		base.RegisterPorts();
		m_CreateInput = AddFlowInput("创建", OnFlowCreate);
		m_RemoveInput = AddFlowInput("删除", OnFlowRemove);
		m_FlowOutput = AddFlowOutput("Out");
		m_AddDistributeAoiWhenCreate = AddValueInput<bool>("玩法停止后仍存在");
	}

	private void OnFlowCreate(Flow flow)
	{
		PlayableUnit playable = Playable;
		bool flag = m_AddDistributeAoiWhenCreate?.value ?? false;
		foreach (PlayableObject item in playable.FindAllPlayableObject())
		{
			if (!(item.tag == m_Tag))
			{
				continue;
			}
			AliveStateComponent component = item.GetComponent<AliveStateComponent>();
			if (component != null)
			{
				component.Create();
				if (flag)
				{
					playable.AddDistributedAoiItem(item);
				}
			}
		}
		if (Playable.useNewPlayableFramework)
		{
			List<PlayableObjectBase> resultList = CollectionPool<List<PlayableObjectBase>, PlayableObjectBase>.Get();
			resultList.Clear();
			if (Playable.TryGetPlayableObjects(m_Tag, ref resultList))
			{
				foreach (PlayableObjectBase item2 in resultList)
				{
					if (item2 is PlayableObjectSpawner { sealedUnit: var sealedUnit })
					{
						(sealedUnit?.GetComponent<AzurUnitInstanceComponentBase>())?.CreateInstance();
					}
				}
			}
			CollectionPool<List<PlayableObjectBase>, PlayableObjectBase>.Release(resultList);
		}
		m_FlowOutput.Call(flow);
	}

	private void OnFlowRemove(Flow flow)
	{
		foreach (PlayableObject item in Playable.FindAllPlayableObject())
		{
			if (item.tag == m_Tag)
			{
				item.GetComponent<AliveStateComponent>()?.Remove();
			}
		}
		if (Playable.useNewPlayableFramework)
		{
			List<PlayableObjectBase> resultList = CollectionPool<List<PlayableObjectBase>, PlayableObjectBase>.Get();
			resultList.Clear();
			if (Playable.TryGetPlayableObjects(m_Tag, ref resultList))
			{
				foreach (PlayableObjectBase item2 in resultList)
				{
					if (item2 is PlayableObjectSpawner { sealedUnit: var sealedUnit })
					{
						(sealedUnit?.GetComponent<AzurUnitInstanceComponentBase>())?.DestroyInstance();
					}
				}
			}
			CollectionPool<List<PlayableObjectBase>, PlayableObjectBase>.Release(resultList);
		}
		m_FlowOutput.Call(flow);
	}
}
