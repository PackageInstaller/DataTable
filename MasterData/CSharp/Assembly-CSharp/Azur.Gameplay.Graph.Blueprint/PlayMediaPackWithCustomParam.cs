using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("播放媒体包(带自定义参数)", 0)]
[Category("世界/通用/表现")]
[Description("播放媒体包(带自定义Transform参数)")]
public class PlayMediaPackWithCustomParam : WorldFlowNode
{
	private ValueInput<string> m_MediaPackageName;

	private ValueInput<Vector3> m_Offset;

	private ValueInput<Vector3> m_Rotation;

	private ValueInput<Vector3> m_Scale;

	private ValueInput<float> m_Duration;

	private EntityInput<EntityHandle> m_Entity;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnInput);
		m_MediaPackageName = AddValueInput<string>("MediaPackageName", "MediaPackageName");
		m_Offset = AddValueInput<Vector3>("Offset", "Offset");
		m_Rotation = AddValueInput<Vector3>("Rotation", "Rotation");
		m_Scale = AddValueInput<Vector3>("Scale", "Scale");
		m_Scale.SetDefaultAndSerializedValue(Vector3.one);
		m_Duration = AddValueInput<float>("Duration", "Duration");
		m_Duration.SetDefaultAndSerializedValue(5f);
		m_Entity = AddEntityInput<EntityHandle>("Entity", "Entity");
	}

	private void OnInput(Flow f)
	{
		if (m_Entity.value != null && m_Entity.value.IsValid())
		{
			AliveEntity aliveEntity = m_Entity.value.GetEntity<AliveEntity>();
			if (aliveEntity != null)
			{
				Vector3 vector = aliveEntity.transform.position;
				Vector3 eulerAngles = aliveEntity.transform.eulerAngles;
				Vector3 localScale = aliveEntity.transform.localScale;
				Vector3 pos = vector + m_Offset.value;
				Vector3 eulerRotation = eulerAngles + m_Rotation.value;
				MediaPackUtility.MediaPackPlayWithCustomParam(scale: new Vector3(localScale.x * m_Scale.value.x, localScale.y * m_Scale.value.y, localScale.z * m_Scale.value.z), mediaPackName: m_MediaPackageName.value, time: m_Duration.value, pos: pos, eulerRotation: eulerRotation);
			}
		}
	}
}
