using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.WorldPlayable;
using Lens.Framework.Extension;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.Azur.Interface;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("03fcfc")]
[Name("保龄球 初始化反弹障碍", 0)]
[Category("世界/玩法")]
[Description("保龄球 初始化反弹障碍")]
public class PlayableBowlingCreateRebound : WorldEventNode
{
	private ValueInput<List<int>> m_PlayableObjects;

	private ValueInput<string> m_Tag;

	private List<IPlayableObject> m_ReboundObjects = new List<IPlayableObject>();

	protected override void RegisterPorts()
	{
		AddFlowInput("初始化", SetReboundObjects);
		m_PlayableObjects = AddValueInput<List<int>>("玩法子对象ID");
		m_Tag = AddValueInput<string>("Tag");
	}

	private void SetReboundObjects(Flow flow)
	{
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit == null)
		{
			return;
		}
		if (!string.IsNullOrWhiteSpace(m_Tag.value))
		{
			playableUnit.FindIPlayableObjects(m_Tag.value, ref m_ReboundObjects);
			{
				foreach (IPlayableObject reboundObject in m_ReboundObjects)
				{
					SetReboundObject(reboundObject);
				}
				return;
			}
		}
		List<int> value = m_PlayableObjects.value;
		if (value == null)
		{
			return;
		}
		foreach (int item in value)
		{
			SetReboundObject(playableUnit.FindIPlayableObject(item));
		}
	}

	private void SetReboundObject(IPlayableObject playableObject)
	{
		if (playableObject == null || !playableObject.TryGetWorldEntity(out var entityHandle))
		{
			return;
		}
		GameObject gameObject = entityHandle.entity.transform.gameObject;
		entityHandle.entity.data.SetCollisionType(4194304);
		Collider componentInChildren = gameObject.GetComponentInChildren<Collider>();
		if ((object)componentInChildren == null)
		{
			MJLog.LogError("保龄球玩法 物件未添加 Collider", ELogModule.Playable);
			return;
		}
		CollisionSoundTag orAddComponent = componentInChildren.gameObject.GetOrAddComponent<CollisionSoundTag>();
		orAddComponent.colliderType = EColliderDefinitionType.ReboundObstacle;
		IModel component = gameObject.GetComponent<IModel>();
		if (component is ModelControl modelControl)
		{
			modelControl.components.Add(orAddComponent);
		}
		else if (component is ItemModelControl itemModelControl)
		{
			itemModelControl.otherComponents.Add(orAddComponent);
		}
	}
}
