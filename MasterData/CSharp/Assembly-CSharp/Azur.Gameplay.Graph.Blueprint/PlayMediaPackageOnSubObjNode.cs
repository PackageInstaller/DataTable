using Azur.Gameplay.WorldPlayable;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("播放媒体包(可指定子对象)", 0)]
[Category("世界/通用/表现")]
[Description("播放媒体包，可选择玩法子对象的指定节点播放，可基于此节点位置偏移及旋转。\n选择模式为Tag且子对象有多个时选择ID最小的一个。")]
public class PlayMediaPackageOnSubObjNode : BasePlayableObjNode
{
	[Name("媒体包名", 0)]
	[GatherPortsCallback]
	public BBParameter<string> mediaPackageName;

	private ValueInput<string> m_EffectNode;

	private ValueInput<Vector3> m_Offset;

	private ValueInput<Vector3> m_Rotation;

	private ValueInput<Vector3> m_Scale;

	private ValueInput<float> m_Duration;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnInput);
		m_EffectNode = AddValueInput<string>("播放节点").SetDefaultAndSerializedValue("[Effect]");
		m_Offset = AddValueInput<Vector3>("偏移");
		m_Rotation = AddValueInput<Vector3>("旋转");
		m_Scale = AddValueInput<Vector3>("缩放").SetDefaultAndSerializedValue(Vector3.one);
		m_Duration = AddValueInput<float>("持续时间").SetDefaultAndSerializedValue(5f);
	}

	private void OnInput(Flow f)
	{
		if (mediaPackageName == null || string.IsNullOrEmpty(mediaPackageName.value))
		{
			return;
		}
		AliveEntity aliveEntity = null;
		if (selectMode == EObjectSelectMode.Id)
		{
			BBParameter<int> bBParameter = subObjectId;
			if (bBParameter != null && bBParameter.value == -1)
			{
				if (entity != null)
				{
					aliveEntity = this.aliveEntity;
				}
				goto IL_0065;
			}
		}
		if (GetPlayableObject().TryGetWorldEntity(out var entityHandle))
		{
			aliveEntity = entityHandle.GetEntity<AliveEntity>();
		}
		goto IL_0065;
		IL_0065:
		if (aliveEntity != null)
		{
			Transform transform = aliveEntity.transform.GetRawTransform().Find(m_EffectNode?.value);
			Vector3 vector;
			Vector3 eulerAngles;
			Vector3 localScale;
			if (transform != null)
			{
				vector = transform.position;
				eulerAngles = transform.eulerAngles;
				localScale = transform.localScale;
			}
			else
			{
				vector = aliveEntity.transform.position;
				eulerAngles = aliveEntity.transform.eulerAngles;
				localScale = aliveEntity.transform.localScale;
			}
			Vector3 pos = vector + m_Offset.value;
			Vector3 eulerRotation = eulerAngles + m_Rotation.value;
			MediaPackUtility.MediaPackPlayWithCustomParam(scale: new Vector3(localScale.x * m_Scale.value.x, localScale.y * m_Scale.value.y, localScale.z * m_Scale.value.z), mediaPackName: mediaPackageName.value, time: m_Duration.value, pos: pos, eulerRotation: eulerRotation);
		}
	}
}
