using Azur.Gameplay.Units.World;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("007979")]
[Name("设置Entity灵体效果", 0)]
[Category("世界/通用/表现")]
[Description("设置Entity灵体效果")]
public class SetEntityGhostfade : WorldFlowNode
{
	[Name("当前灵体对象", 0)]
	public BBParameter<PuzzleSpawnerObject> m_CurGhostfadeObject;

	private ValueInput<EntityHandle> m_Entity;

	private EffectMaterialHelper m_EffectMaterialHelper;

	protected override void RegisterPorts()
	{
		AddFlowInput("open", OnOpen);
		AddFlowInput("close", OnClose);
		m_Entity = AddValueInput<EntityHandle>("需要设置灵体效果的Entity对象");
		m_Entity.SetDefaultAndSerializedValue(entity);
	}

	private void OnOpen(Flow f)
	{
		SetGhostfadeEffect(isOpen: true);
	}

	private void OnClose(Flow f)
	{
		SetGhostfadeEffect(isOpen: false);
	}

	private void SetGhostfadeEffect(bool isOpen)
	{
		PuzzleSpawnerObject value = m_CurGhostfadeObject.value;
		if (value == null || !value.IsValid())
		{
			return;
		}
		WorldInstance worldInstance = value.GetWorldInstance();
		Transform transform = ((worldInstance != null) ? worldInstance.transform : null);
		if (isOpen)
		{
			if (transform == null)
			{
				return;
			}
			EntityHandle value2 = m_Entity.value;
			if (value2 == null)
			{
				return;
			}
			AliveEntity aliveEntity = value2.GetEntity<AliveEntity>();
			if (aliveEntity != null)
			{
				transform.SetParent(aliveEntity.data.transform.GetRawTransform());
				if (transform.TryGetComponent<EffectMaterialHelper>(out m_EffectMaterialHelper))
				{
					m_EffectMaterialHelper.SetModel(aliveEntity.model);
				}
			}
		}
		else
		{
			if (transform != null && transform.TryGetComponent<EffectMaterialHelper>(out m_EffectMaterialHelper))
			{
				m_EffectMaterialHelper.OnFree();
			}
			ClassManager.Free(value);
			m_CurGhostfadeObject.value = null;
		}
	}
}
